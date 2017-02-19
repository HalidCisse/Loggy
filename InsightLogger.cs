using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Reflection;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;

namespace Loggy
{
    internal class InsightLogger : ILoggy
    {
        

        public void SetKey(string instrumentationKey, string userAgent = default (string))
        {
            _telemetryClient.InstrumentationKey = instrumentationKey;
            _telemetryClient.Context.User.UserAgent = userAgent;
        }

        public void SetIdentity(string id, string fullName = default(string), string email = default(string))
        {   
            _telemetryClient.Context.User.AccountId           = email;
            _telemetryClient.Context.User.AuthenticatedUserId = id;
            _telemetryClient.Context.Properties["Full Name"]  = fullName;
        }

        public void TrackEvent(string eventName, params (string propertyName, string value)[] properties)
        {
            var eventTelemetry = new EventTelemetry(eventName);
            properties?.ToList().ForEach(p=> eventTelemetry.Properties.Add(p.propertyName, p.value));            
            _telemetryClient.TrackEvent(eventTelemetry);
        }

        public void TrackMetric(string metricName, double value, params (string propertyName, string value)[] properties)
        {
            var eventTelemetry = new MetricTelemetry(metricName, value);
            properties?.ToList().ForEach(p => eventTelemetry.Properties.Add(p.propertyName, p.value));
            _telemetryClient.TrackMetric(eventTelemetry);
        }

        public void TrackPageView(string pageName, params (string propertyName, string value)[] properties)
        {
            _telemetryClient.TrackPageView(pageName);
        }

        public void Track(Exception exception, LogLevel level)
        {
            var metrics = new Dictionary<string, double> {{ "Non-fatal Exception", 1 }, { level.ToString(), 1 } };
            var properties = new Dictionary<string, string> {{ nameof(LogLevel),  level.ToString()} };
            _telemetryClient.TrackException(exception, properties, metrics);

            Flush();
        }

        public void Track(Exception exception, string path, LogLevel level)
        {   
            var metrics = new Dictionary<string, double> { { "Non-fatal Exception", 1 }, { level.ToString(), 1 } };
            var properties = new Dictionary<string, string> { { "path", path }, { nameof(LogLevel), level.ToString() } };
            _telemetryClient.TrackException(exception, properties, metrics);

            Flush();
        }

        public void Track(string exception, string path, LogLevel level, params (string key, string value)[] properties1)
        {
            var metrics = new Dictionary<string, double> { { "Non-fatal Exception", 1 }, { LogLevel.Info.ToString(), 1} };
            var properties = new Dictionary<string, string> { { "path", path }, { nameof(LogLevel), LogLevel.Info.ToString() } };
            _telemetryClient.TrackException(new Exception(exception), properties, metrics);

            Flush();
        }

        public void Track(string exception, LogLevel level, params (string key, string value)[] properties)
        {
            var metrics = new Dictionary<string, double> { { "Non-fatal Exception", 1 }, { level.ToString(), 1 } };
            var props   = new Dictionary<string, string> { { nameof(LogLevel), level.ToString() } };

            properties?.ToList().ForEach(p => props.Add(p.key, p.value));

            _telemetryClient.TrackException(new Exception(exception), props, metrics);

            Flush();
        }

        public void Track(Exception exception, LogLevel level, params (string key, string value)[] properties)
        {
            var metrics = new Dictionary<string, double> {{ "Non-fatal Exception", 1 }, { level.ToString(), 1 }};
            var props   = new Dictionary<string, string> {{ nameof(LogLevel), level.ToString() }};

            properties?.ToList().ForEach(p => props.Add(p.key, p.value));
            _telemetryClient.TrackException(exception, props, metrics);

            Flush();
        }

        public void Flush() => _telemetryClient.Flush();

        ~InsightLogger()
        {
            Flush();
        }

        private readonly TelemetryClient _telemetryClient;

        internal InsightLogger()
        {
            try
            {
                _telemetryClient = new TelemetryClient();

                var totalRam = "";
                var manufacturer = "";
                var model = "";

                var sessionKey = Guid.NewGuid().ToString();
                var userName = Environment.UserName;

                var osName = ((from ManagementObject os in new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem")
                                  .Get()
                               select os["Caption"].ToString())
                                  .FirstOrDefault() ?? Environment.OSVersion.ToString()) + (Environment.Is64BitOperatingSystem ? " x64" : " x32");

                string version = $"v.{ Assembly.GetEntryAssembly().GetName().Version}";
                string application = $"{ Assembly.GetEntryAssembly().GetName().Name} {version}";

                foreach (var o in new ManagementClass("Win32_ComputerSystem").GetInstances())
                {
                    var management = (ManagementObject)o;
                    manufacturer = management["Manufacturer"]?.ToString();
                    model = management["Model"]?.ToString();
                    totalRam = Convert.ToString(Math.Round(Convert.ToDouble(management["TotalPhysicalMemory"]) / 1048576 / 1024, 0), CultureInfo.InvariantCulture) + " GB";
                    break;
                }

                _telemetryClient.Context.User.Id = userName;
                _telemetryClient.Context.User.UserAgent = application;
                _telemetryClient.Context.Component.Version = version;
                _telemetryClient.Context.Session.Id = sessionKey;
                _telemetryClient.Context.Device.Type = "PC";
                _telemetryClient.Context.Device.OemName = manufacturer;
                _telemetryClient.Context.Device.Model = model;
                _telemetryClient.Context.Device.OperatingSystem = osName;

                _telemetryClient.Context.Properties.Add("Application version", version);
                _telemetryClient.Context.Properties.Add("Machine Name", Environment.MachineName);
                _telemetryClient.Context.Properties.Add("User Domain Name", Environment.UserDomainName);
                _telemetryClient.Context.Properties.Add("OS OSVersion", Environment.OSVersion.VersionString);
                _telemetryClient.Context.Properties.Add("Total Ram", totalRam);
                _telemetryClient.Context.Properties.Add("Processor Arc", Environment.Is64BitOperatingSystem ? "x64" : "x32");
                _telemetryClient.Context.Properties.Add("Processor Type", Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"));
                _telemetryClient.Context.Properties.Add("Language", CultureInfo.InstalledUICulture.EnglishName);
            }
            catch (Exception)
            {
                //ignore
            }
        }
    }
}
