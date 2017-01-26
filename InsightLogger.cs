using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Reflection;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;

namespace Loggy
{
    internal class InsightLogger : ILoggy
    {
        private readonly TelemetryClient _telemetryClient;
        private string _sessionKey;
        private string _userName;
        private string _osName;
        private string _version;
        private string _application;
        private string _manufacturer;
        private string _model;


        internal InsightLogger()
        {
            _telemetryClient = new TelemetryClient();
            GatherDetails();
            SetupTelemetry();
        }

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
            properties?.ToList().ForEach(p=> eventTelemetry.Properties.Add(p.Item1, p.Item1));            
            _telemetryClient.TrackEvent(eventTelemetry);
        }

        public void TrackMetric(string metricName, double value, params (string propertyName, string value)[] properties)
        {
            var eventTelemetry = new MetricTelemetry(metricName, value);
            properties?.ToList().ForEach(p => eventTelemetry.Properties.Add(p.Item1, p.Item1));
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

            properties?.ToList().ForEach(p => props.Add(p.Item1, p.Item1));

            _telemetryClient.TrackException(new Exception(exception), props, metrics);

            Flush();
        }

        public void Track(Exception exception, LogLevel level, params (string key, string value)[] properties)
        {
            var metrics = new Dictionary<string, double> {{ "Non-fatal Exception", 1 }, { level.ToString(), 1 }};
            var props   = new Dictionary<string, string> {{ nameof(LogLevel), level.ToString() }};

            properties?.ToList().ForEach(p => props.Add(p.Item1, p.Item1));
            _telemetryClient.TrackException(exception, props, metrics);

            Flush();
        }

        public void Flush() => _telemetryClient.Flush();

        ~InsightLogger()
        {
            Flush();
        }

        private void SetupTelemetry()
        {
            _telemetryClient.Context.Properties.Add("Application Version", _version);
            _telemetryClient.Context.User.Id                = _userName;
            _telemetryClient.Context.User.UserAgent         = _application;
            _telemetryClient.Context.Component.Version      = _version;
            _telemetryClient.Context.Session.Id             = _sessionKey;
            _telemetryClient.Context.Device.OemName         = _manufacturer;
            _telemetryClient.Context.Device.Model           = _model;
            _telemetryClient.Context.Device.OperatingSystem = _osName;
        }

        private void GatherDetails()
        {
            _sessionKey  = Guid.NewGuid().ToString();
            _userName    = Environment.UserName;
            _osName      = GetWindowsFriendlyName();
            _version     = $"v.{ Assembly.GetEntryAssembly().GetName().Version}";
            _application = $"{ Assembly.GetEntryAssembly().GetName().Name} {_version}";

            try
            {
                foreach (var o in new ManagementClass("Win32_ComputerSystem").GetInstances())
                {
                    var management = (ManagementObject) o;
                    _manufacturer  = management["Manufacturer"]?.ToString();
                    _model         = management["Model"]?.ToString();
                    _osName        = management["Caption"]?.ToString();
                    break;
                }
            }
            // ReSharper disable once UnusedVariable
            catch (Exception exception)
            {
                System.Diagnostics.Debug.WriteLine(exception);
            }
        }

        private static string GetWindowsFriendlyName()
        {
            var name = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem").Get()
                .OfType<ManagementClass>()
                .Select(x => x.GetPropertyValue("Caption"))
                .FirstOrDefault();

            return name?.ToString() ?? Environment.OSVersion.ToString();
        }
    }
}
