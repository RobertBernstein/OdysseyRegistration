// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BaseRegistrationController.cs" company="Tardis Technologies">
//   Copyright 2025 Tardis Technologies. All rights reserved.
// </copyright>
// <summary>
//   The base controller for all registration controllers in the Odyssey of the Mind registration system.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

// Decompiled with JetBrains decompiler
// Type: OdysseyMvc4.Controllers.BaseRegistrationController
// Assembly: OdysseyMvc4, Version=1.0.5460.36587, Culture=neutral, PublicKeyToken=null
// MVID: 7B658547-521F-44CB-80FA-52857CB94B72
// Assembly location: C:\Users\rob\OneDrive\Odyssey\OdysseyProd\registration\bin\OdysseyMvc4.dll

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using ElmahCore;
using Microsoft.AspNetCore.Mvc;
using OdysseyMvc2024.Models;
using OdysseyMvc2024.ViewData;

namespace OdysseyMvc2024.Controllers
{
    /// <summary>
    /// Base controller for all registration workflows in the Odyssey system.
    /// Provides common functionality for multi-page registration processes.
    /// All registration controllers should inherit from this class.
    /// </summary>
    [SuppressMessage("Design", "CA1515:Consider making public types internal", Justification = "ASP.NET MVC controller types are intentionally public.")]
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Legacy flow logs via ELMAH and returns deterministic registration-state behavior.")]
    [SuppressMessage("Design", "CA1024:Use properties where appropriate", Justification = "Method retained for backward compatibility with legacy call sites.")]
    [SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "FriendlyRegistrationName property and GetFriendlyRegistrationName method are retained for legacy compatibility.")]
    public abstract class BaseRegistrationController(IOdysseyRepository repository) : Controller
    {
        /// <summary>
        /// The object that provides access to the database.
        /// </summary>
        protected IOdysseyRepository Repository { get; } = repository ?? throw new ArgumentNullException(nameof(repository));

        protected static readonly string[] TshirtSizeChoices = ["S", "M", "L", "XL", "XXL", "XXXL"];

        [HttpGet]
        public ActionResult BadEmail()
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);

            // TODO: (Rob, 05/25/2025) This is a temporary fix to get the BadEmail page working.  We should
            // probably create a BadEmailViewData class that inherits from BaseViewData and use that
            // instead of BaseViewData.
            // TOD: (Rob, 05/25/2025) Why did I return View() here? That doesn't return the BadEmail view!
            //return View();

            // TODO: Test that this is the correct path to the BadEmail page, Rob - 01/18/2015.
            return this.View("~/Views/Shared/BadEmail.cshtml");
        }

        /// <summary>
        /// Construct all the components of an e-mail message
        /// </summary>
        /// <param name="from">
        /// The sender of the e-mail message.
        /// </param>
        /// <param name="subject">
        /// The subject of the e-mail message.
        /// </param>
        /// <param name="body">
        /// The contents of the e-mail message.
        /// </param>
        /// <param name="to">
        /// The recipient(s) of the e-mail message; separate multiple recipients with commas (,).
        /// </param>
        /// <param name="bcc">
        /// The blind carbon copy recipient(s) of the e-mail message; separate multiple recipients with commas (,).
        /// </param>
        /// <param name="cc">
        /// The carbon copy recipient(s) of the e-mail message; separate multiple recipients with commas (,).
        /// </param>
        /// <returns>
        /// The constructed e-mail message.
        /// </returns>
        protected MailMessage? BuildMessage(
          string from,
          string subject,
          string body,
          string to,
          string bcc,
          string cc)
        {
            ArgumentNullException.ThrowIfNull(to);

            var mailMessage = new MailMessage
            {
                From = new MailAddress(from),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
                Priority = MailPriority.Normal
            };

            // Set the recipient address of the mail message.
            string str = to;
            char[] chArray = [','];
            foreach (string recipient in str.Split(chArray))
            {
                try
                {
                    mailMessage.To.Add(new MailAddress(recipient));
                }
                catch (FormatException ex)
                {
                    // Log the exception using Elmah
                    ElmahExtensions.RaiseError(ex);
                    mailMessage.Dispose();
                    return null;
                }
            }

            // Check if the bcc value is null or an empty string
            if (!string.IsNullOrWhiteSpace(bcc))
            {
                // Set the Bcc address of the mail message
                mailMessage.Bcc.Add(new MailAddress(bcc));
            }

            // Check if the cc value is null or an empty value
            if (!string.IsNullOrWhiteSpace(cc))
            {
                // Set the CC address of the mail message
                mailMessage.CC.Add(new MailAddress(cc));
            }

            return mailMessage;
        }

        /// <summary>
        /// Handle HTTP GET requests for the Closed page.
        /// </summary>
        /// <returns>
        /// An ActionResult that sends the caller back to the same page with the viewData
        /// populated.
        /// </returns>
        [HttpGet]
        public ActionResult Closed()
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);
            return View((object)baseViewData);
        }

        /// <summary>
        /// Handle HTTP POST requests for the Closed page.
        /// </summary>
        /// <returns>
        /// An ActionResult that sends the caller back to the home page.
        /// </returns>
        /// <remarks>
        /// The ActionName attribute specifies the name of the function for which the MVC routing will search.
        /// </remarks>
        [ActionName("Closed")]
        [HttpPost]
        public ActionResult ClosedPost()
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);
            return Redirect(baseViewData.Config["HomePage"]);
        }

        /// <summary>
        /// Determines the appropriate CSS file to use based on the current request host.
        /// </summary>
        /// <remarks>
        /// This method checks <see cref="HttpRequest.Host"/> to determine which CSS file to apply. For local testing,
        /// start the project and browse to <c>http://novasouth.localhost:5106</c>; the Kestrel profile listens on port 5106.
        /// If the operating system does not resolve the host automatically, map <c>novasouth.localhost</c> to 127.0.0.1
        /// in the Windows hosts file.
        /// </remarks>
        /// <returns>
        /// A string representing the relative path to the CSS file. Returns "~/css/NovaSouth.css" if the host
        /// contains "novasouth" (case-insensitive); otherwise, returns "~/css/NovaNorth.css".
        /// </returns>
        private string DetermineSiteCssFile()
        {
            string hostname = HttpContext.Request.Host.Host;

            return hostname.Contains("novasouth", StringComparison.InvariantCultureIgnoreCase)
                ? Url.Content("~/css/NovaSouth.css")  // from wwwroot directory
                : Url.Content("~/css/NovaNorth.css"); // from wwwroot directory
        }

        /// <summary>
        /// Determines the site name based on the current HTTP request's host.
        /// </summary>
        /// <remarks>
        /// The method retrieves the host from the current HTTP context and processes it to
        /// derive the site name. The result is always in lowercase.
        /// </remarks>
        /// <returns>
        /// A string representing the site name. If the host starts with "www.", the "www." prefix is removed. If the
        /// page link is unavailable, the default site name "novanorth.org" is returned.
        /// </returns>
        private string DetermineSiteName()
        {
            string hostname = HttpContext.Request.Host.Host;

            string siteName = !string.IsNullOrEmpty(Url.PageLink())
                ? hostname
                : "novanorth.org";

            if (siteName.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
            {
                siteName = siteName[4..];
            }

            return siteName;
        }

        /// <summary>
        /// Handle HTTP GET requests for the Down page.
        /// </summary>
        /// <returns>
        /// An ActionResult that sends the caller back to the same page with the viewData
        /// populated.
        /// </returns>
        [HttpGet]
        public ActionResult Down()
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);
            return View((object)baseViewData);
        }

        /// <summary>
        /// Handle HTTP POST requests for the Down page.
        /// </summary>
        /// <returns>
        /// A RedirectResult that sends the user back to the home page.
        /// </returns>
        /// <remarks>
        /// The ActionName attribute specifies the name of the function for which the MVC routing will search.
        /// </remarks>
        [ActionName("Down")]
        [HttpPost]
        public ActionResult DownPost()
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);
            return Redirect(baseViewData.Config["HomePage"]);
        }

        /// <summary>
        /// Handle HTTP GET requests for the Error page.
        /// </summary>
        /// <returns>
        /// An ActionResult that sends the caller back to the same page with the viewData
        /// populated.
        /// </returns>
        [HttpGet]
        public ActionResult Error()
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);
            return View((object)baseViewData);
        }

        /// <summary>
        /// Generates a user-friendly name for the current registration type, , e.g. Judges, Tournament.
        /// </summary>
        /// <remarks>This method returns a descriptive string based on the value of the <see
        /// cref="CurrentRegistrationType"/> property. If the registration type is <see
        /// cref="BaseRegistrationController.RegistrationType.None"/>, an empty string is returned. For the <see
        /// cref="BaseRegistrationController.RegistrationType.CoachesTraining"/> type, a specific name is returned. For
        /// all other registration types, the name is derived from the type's string representation, followed by "
        /// Registration".</remarks>
        /// <returns>
        /// A user-friendly string representing the current registration type, or an empty string if the registration
        /// type is <see cref="BaseRegistrationController.RegistrationType.None"/>.
        /// </returns>
        /// <remarks>
        /// TODO: Write tests for this.
        /// </remarks>
        public string GetFriendlyRegistrationName()
        {
            // Make sure that CurrentRegistrationType has been set before calling this method.
            // TODO: we should probably assert here if CurrentRegistrationType has not been set.
            // TODO: we should definitely log an error here if CurrentRegistrationType has not been set.
            if (this.CurrentRegistrationType == RegistrationType.None)
            {
                // If the registration type is None, return an empty string.
                return string.Empty;
            }

            return this.CurrentRegistrationType == RegistrationType.CoachesTraining
                ? "Coaches Training Registration"
                : $"{this.CurrentRegistrationType} Registration";
        }

        /// <summary>
        /// Gets the registration type name that is displayed to the user when they browse to the web page, e.g.
        /// Judges, Tournament.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/> displayed to the user for the current registration type when they browse to the
        /// web page.
        /// </returns>
        /// <remarks>
        /// This method is an alias for <see cref="GetFriendlyRegistrationName"/> to maintain backward compatibility
        /// with OdysseyMvc4.
        /// </remarks>
        public string GetDisplayableRegistrationName() => GetFriendlyRegistrationName();

        /// <summary>
        /// Determine whether the specified registration is closed based on the Config table in the database, where
        /// "closed" is defined as the current date and time being after the registration close date and time.
        /// </summary>
        /// <param name="registrationType">
        /// The registration type.
        /// </param>
        /// <returns>
        /// true if registration is closed, false otherwise.
        /// </returns>
        public bool IsRegistrationClosed(RegistrationType registrationType)
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);

            DateTime registrationCloseDateTime;
            try
            {
                registrationCloseDateTime = ParseRegistrationDateTime(baseViewData.Config, registrationType, "RegistrationCloseDateTime");
            }
            catch (Exception ex)
            {
                // TODO: Log the exception.
                // If we cannot even read the closing time from the database, close down registration!
                // Log the exception.
                ElmahExtensions.RaiseError(ex);
                return true;
            }

            // TODO: Add app setting to decide what timezone to consider local.
            // Adjust for the configured local timezone
            // TODO: (Rob, 05/25/2025) This is hard coded to Eastern Time. We should probably make this configurable.
            // TODO: (Rob, 05/25/2025) Test this!
            TimeZoneInfo localTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"); // Example for Eastern Time
            DateTime currentEasternTime = TimeZoneInfo.ConvertTime(DateTime.Now, localTimeZone);

            // Compare the registration close date and time with the current time in the local timezone.
            // When the comparison is less than 0, it means the registration close date and time is in
            // the past, hence registration is closed.
            return DateTime.Compare(registrationCloseDateTime, currentEasternTime) < 0;
        }

        /// <summary>
        /// Determine whether the specified registration is coming soon based on the Config table in the database,
        /// where "coming soon" is defined as the current date and time being before the registration open date and
        /// time.
        /// </summary>
        /// <param name="registrationType">
        /// The registration type.
        /// </param>
        /// <returns>
        /// true if registration is coming soon, false otherwise.
        /// </returns>
        public bool IsRegistrationComingSoon(RegistrationType registrationType)
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);

            DateTime registrationOpenDate;
            try
            {
                registrationOpenDate = ParseRegistrationDateTime(baseViewData.Config, registrationType, "RegistrationOpenDateTime");
            }
            catch (Exception ex)
            {
                // TODO: Log the exception.
                // If we cannot even read the opening time from the database, assume we've passed the opening date.
                ElmahExtensions.RaiseError(ex);
                return false;
            }

            // TODO: Adjust for Eastern Time if not in Eastern Time, e.g. Pacific Time
            DateTime currentEasternTime = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time")); // Adjusted for Eastern Time
            return DateTime.Compare(currentEasternTime, registrationOpenDate) < 0;
        }

        private static DateTime ParseRegistrationDateTime(IDictionary<string, string> config, RegistrationType registrationType, string configSuffix)
        {
            ArgumentNullException.ThrowIfNull(config);

            string configKey = registrationType.ToString() + configSuffix;
            if (!config.TryGetValue(configKey, out string? configuredDateTime) || string.IsNullOrWhiteSpace(configuredDateTime))
            {
                throw new InvalidOperationException($"Missing required registration config value '{configKey}'.");
            }

            if (!DateTime.TryParse(configuredDateTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDateTime))
            {
                throw new FormatException($"Invalid registration config value '{configKey}' with value '{configuredDateTime}'.");
            }

            return parsedDateTime;
        }

        /// <summary>
        /// Is the current registration type set to be administratively down? This is determined by setting the
        /// `Is[current-registration-type-name]Down` fields in the Config table to True in the database. This is
        /// different from IsRegistrationClosed, which is determined by the registration close date and time, and from
        /// IsRegistrationComingSoon, which is determined by the registration open date and time.
        /// </summary>
        /// <param name="registrationType">
        /// The registration type name, e.g., Judges, Tournament, Volunteer, CoachesTraining.
        /// </param>
        /// <returns>
        /// true if the registration is administratively down, false otherwise.
        /// </returns>
        public bool IsRegistrationDown(RegistrationType registrationType)
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);

            if (!bool.TryParse(baseViewData.Config[$"Is{registrationType}RegistrationDown"], out bool registrationIsDown))
            {
                // If parsing fails, log the issue and assume registration is not down.
                ElmahExtensions.RaiseError(new FormatException($"Failed to parse Is{registrationType}RegistrationDown as a boolean."));
                registrationIsDown = false;
            }

            return registrationIsDown;
        }

        /// <summary>
        /// Sends the provided e-mail message.
        /// </summary>
        /// <param name="viewData">
        /// Provides access to the Config information for the current registration.
        /// </param>
        /// <param name="mailMessage">
        /// The e-mail to send.
        /// </param>
        /// <returns>
        /// null on success, an error message otherwise.
        /// </returns>
        public string? SendMessage(BaseViewData viewData, MailMessage mailMessage)
        {
            ArgumentNullException.ThrowIfNull(viewData);
            ArgumentNullException.ThrowIfNull(mailMessage);

            // TODO: Check for an empty WebmasterEmailPassword here. - 10/30/2025.
            // TODO: Log if pw is empty.
            SmtpClient smtpClient = new()
            {
                // Fix for CS8602: Dereference of a possibly null reference.
                Host = viewData.Config?["EmailServer"] ?? throw new InvalidOperationException("EmailServer configuration is missing."),
                Credentials = new NetworkCredential(
                    viewData.Config?["WebmasterEmail"] ?? throw new InvalidOperationException("WebmasterEmail configuration is missing."),
                    viewData.Config?["WebmasterEmailPassword"] ?? throw new InvalidOperationException("WebmasterEmailPassword configuration is missing."))
            };

            // Send the mail message
            try
            {
                smtpClient.Send(mailMessage);
            }
            catch (SmtpFailedRecipientsException exception)
            {
                // TODO: (Rob, 05/25/2025) I had removed this from the ASP.NET MVC 4 code. Should we use this instead or as well?
                //ErrorSignal.FromCurrentContext().Raise(exception);

                // Log the exception using Elmah
                ElmahExtensions.RaiseError(exception);

                foreach (SmtpFailedRecipientException smtpFailedRecipientException in exception.InnerExceptions)
                {
                    switch (smtpFailedRecipientException.StatusCode)
                    {
                        case SmtpStatusCode.MailboxBusy:
                        case SmtpStatusCode.MailboxUnavailable:
                            Thread.Sleep(5000);
                            smtpClient.Send(mailMessage);
                            // TODO: (Rob, 05/25/2025) Log the retry attempt. Or, should this be a break?
                            ElmahExtensions.RaiseError(new Exception("Retrying to send email after mailbox unavailable."));
                            continue;
                        default:
                            return string.Format(CultureInfo.InvariantCulture, "Failed to deliver message to {0}", smtpFailedRecipientException.FailedRecipient);
                    }
                }
            }
            catch (SmtpException smtpException)
            {
                // TODO: (Rob, 05/25/2025) I had removed this from the ASP.NET MVC 4 code. Should we use this instead or as well?
                //ErrorSignal.FromCurrentContext().Raise(smtpException);

                // Log the exception using Elmah
                ElmahExtensions.RaiseError(smtpException);
                return smtpException.StatusCode.ToString();
            }

            return null;
        }

        /// <summary>
        /// Set the configuration information required by every ViewData class/object.
        /// </summary>
        /// <param name="viewData">
        /// The view data.
        /// </param>
        protected void SetBaseViewData(BaseViewData viewData)
        {
            ArgumentNullException.ThrowIfNull(viewData);

            // Validate config info before assignment
            if (Repository.Config == null)
            {
                throw new InvalidOperationException("Configuration information is not available in the repository. Please ensure the database contains configuration data for the current region.");
            }

            // Validate tournament info before assignment
            if (Repository.TournamentInfo == null)
            {
                throw new InvalidOperationException("Tournament information is not available in the repository. Please ensure the database contains tournament data for the current region.");
            }

            viewData.Config = Repository.Config;
            viewData.RegionName = Repository.RegionName;
            viewData.RegionNumber = Repository.RegionNumber;
            viewData.TournamentInfo = Repository.TournamentInfo;
            viewData.FriendlyRegistrationName = FriendlyRegistrationName;
            viewData.SiteName = DetermineSiteName();
            viewData.PathToSiteCssFile = DetermineSiteCssFile();
        }

        /// <summary>
        /// Handle HTTP GET requests for the Soon page.
        /// </summary>
        /// <returns>
        /// An ActionResult that sends the caller back to the same page with the viewData
        /// populated.
        /// </returns>
        [HttpGet]
        public ActionResult Soon()
        {
            BaseViewData baseViewData = new()
            {
                Config = Repository.Config,
                TournamentInfo = Repository.TournamentInfo
            };

            SetBaseViewData(baseViewData);
            return View((object)baseViewData);
        }

        /// <summary>
        /// Gets whether this registration system is coming soon, down, closed, or available.
        /// </summary>
        public BaseRegistrationController.RegistrationState CurrentRegistrationState
        {
            get
            {
                // Enable a user to bypass these checks
                ////if (!string.IsNullOrWhiteSpace(Request.QueryString["Test"]) &&
                ////    Request.QueryString["Test"] == DataLayer.OdysseyConfig["TestGuid"])
                ////{
                ////    return RegistrationState.Available;
                ////}

                BaseViewData baseViewData = new()
                {
                    Config = Repository.Config,
                    TournamentInfo = Repository.TournamentInfo
                };

                SetBaseViewData(baseViewData);

                // Is it too early to register?
                if (IsRegistrationComingSoon(CurrentRegistrationType))
                {
                    return RegistrationState.Soon;
                }

                // Is registration temporarily disabled?
                if (IsRegistrationDown(CurrentRegistrationType))
                {
                    return RegistrationState.Down;
                }

                // Is it too late to register?
                return IsRegistrationClosed(CurrentRegistrationType)
                    ? RegistrationState.Closed
                    : RegistrationState.Available;
            }
        }

        /// <summary>
        /// Gets or sets the current registration type.
        /// </summary>
        public RegistrationType CurrentRegistrationType { get; set; }

        /// <summary>
        /// Gets or sets the friendly, i.e. displayable, registration name.
        /// </summary>
        public required string FriendlyRegistrationName { get; set; }

        /// <summary>
        /// Determines the availability of a registration system.
        /// </summary>
        [SuppressMessage("Design", "CA1515:Consider making public types internal", Justification = "Public enum retained for compatibility with existing controller and view usage.")]
        public enum RegistrationState
        {
            /// <summary>
            /// The registration system is available.
            /// </summary>
            Available,

            /// <summary>
            /// The registration system is closed for the year.
            /// </summary>
            Closed,

            /// <summary>
            /// The registration system is temporarily down.
            /// </summary>
            Down,

            /// <summary>
            /// The registration system is not open for the season yet.
            /// </summary>
            Soon
        }

        /// <summary>
        /// The registration type.
        /// </summary>
        [SuppressMessage("Design", "CA1515:Consider making public types internal", Justification = "Public enum retained for compatibility with existing controller and view usage.")]
        public enum RegistrationType
        {
            /// <summary>
            /// The default, i.e. no registration type.  This should never be used.
            /// </summary>
            None,

            /// <summary>
            /// Identifies Tournament Registration.
            /// </summary>
            Tournament,

            /// <summary>
            /// Identifies Judges Registration.
            /// </summary>
            Judges,

            /// <summary>
            /// Identifies Coaches Training Registration.
            /// </summary>
            CoachesTraining,

            /// <summary>
            /// Identifies Volunteer Registration.
            /// </summary>
            Volunteer
        }
    }
}
