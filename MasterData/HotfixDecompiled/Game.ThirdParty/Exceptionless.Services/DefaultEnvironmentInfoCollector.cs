namespace Exceptionless.Services
{
	public class DefaultEnvironmentInfoCollector : IEnvironmentInfoCollector
	{
		private static EnvironmentInfo _environmentInfo;

		protected ExceptionlessConfiguration Config { get; }

		protected IExceptionlessLog Log { get; }

		private bool IsMonoRuntime
		{
			get
			{
				try
				{
					return Type.GetType("Mono.Runtime") != null;
				}
				catch (Exception)
				{
					return false;
				}
			}
		}

		public DefaultEnvironmentInfoCollector(ExceptionlessConfiguration config, IExceptionlessLog log)
		{
			Config = config;
			Log = log;
		}

		public virtual EnvironmentInfo GetEnvironmentInfo()
		{
			if (_environmentInfo != null)
			{
				PopulateThreadInfo(_environmentInfo);
				PopulateMemoryInfo(_environmentInfo);
				return _environmentInfo;
			}
			EnvironmentInfo environmentInfo = new EnvironmentInfo();
			PopulateApplicationInfo(environmentInfo);
			PopulateRuntimeInfo(environmentInfo);
			PopulateProcessInfo(environmentInfo);
			PopulateThreadInfo(environmentInfo);
			PopulateMemoryInfo(environmentInfo);
			_environmentInfo = environmentInfo;
			return _environmentInfo;
		}

		private void PopulateApplicationInfo(EnvironmentInfo info)
		{
			try
			{
				info.Data.Add("AppDomainName", AppDomain.CurrentDomain.FriendlyName);
			}
			catch (Exception ex)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get AppDomain friendly name. Error message: {0}", ex.Message);
			}
			if (!Config.IncludeIpAddress)
			{
				return;
			}
			try
			{
				IPHostEntry hostEntry = Dns.GetHostEntry(Dns.GetHostName());
				if (hostEntry != null && hostEntry.AddressList.Any())
				{
					info.IpAddress = string.Join(", ", (from a in hostEntry.AddressList
						where a.AddressFamily == AddressFamily.InterNetwork
						select a.ToString()).ToArray());
				}
			}
			catch (Exception ex2)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get ip address. Error message: {0}", ex2.Message);
			}
		}

		private void PopulateProcessInfo(EnvironmentInfo info)
		{
			try
			{
				info.ProcessorCount = Environment.ProcessorCount;
			}
			catch (Exception ex)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get processor count. Error message: {0}", ex.Message);
			}
			try
			{
				using Process process = Process.GetCurrentProcess();
				info.ProcessName = process.ProcessName;
				info.ProcessId = process.Id.ToString(NumberFormatInfo.InvariantInfo);
			}
			catch (Exception ex2)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get process name or id. Error message: {0}", ex2.Message);
			}
			try
			{
				info.CommandLine = Environment.CommandLine;
			}
			catch (Exception ex3)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get command line. Error message: {0}", ex3.Message);
			}
		}

		private void PopulateThreadInfo(EnvironmentInfo info)
		{
			try
			{
				info.ThreadId = Thread.CurrentThread.ManagedThreadId.ToString(NumberFormatInfo.InvariantInfo);
			}
			catch (Exception ex)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get thread id. Error message: {0}", ex.Message);
			}
			try
			{
				info.ThreadName = Thread.CurrentThread.Name;
			}
			catch (Exception ex2)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get current thread name. Error message: {0}", ex2.Message);
			}
		}

		private void PopulateMemoryInfo(EnvironmentInfo info)
		{
			try
			{
				using Process process = Process.GetCurrentProcess();
				info.ProcessMemorySize = process.PrivateMemorySize64;
			}
			catch (Exception ex)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get process memory size. Error message: {0}", ex.Message);
			}
			try
			{
				if (IsMonoRuntime && PerformanceCounterCategory.Exists("Mono Memory"))
				{
					PerformanceCounter performanceCounter = new PerformanceCounter("Mono Memory", "Total Physical Memory");
					info.TotalPhysicalMemory = Convert.ToInt64(performanceCounter.RawValue);
					PerformanceCounter performanceCounter2 = new PerformanceCounter("Mono Memory", "Available Physical Memory");
					info.AvailablePhysicalMemory = Convert.ToInt64(performanceCounter2.RawValue);
				}
			}
			catch (Exception ex2)
			{
				Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get physical memory. Error message: {0}", ex2.Message);
			}
		}

		private void PopulateRuntimeInfo(EnvironmentInfo info)
		{
			info.OSName = GetOSName(RuntimeInformation.OSDescription);
			info.OSVersion = GetVersion(RuntimeInformation.OSDescription)?.ToString();
			info.Architecture = RuntimeInformation.OSArchitecture.ToString();
			info.Data["FrameworkDescription"] = RuntimeInformation.FrameworkDescription;
			info.Data["ProcessArchitecture"] = RuntimeInformation.ProcessArchitecture.ToString();
			if (Config.IncludeMachineName)
			{
				try
				{
					info.MachineName = Environment.MachineName;
				}
				catch (Exception ex)
				{
					Log.FormattedWarn(typeof(DefaultEnvironmentInfoCollector), "Unable to get machine name. Error message: {0}", ex.Message);
				}
			}
		}

		private string GetOSName(string osDescription)
		{
			if (string.IsNullOrEmpty(osDescription))
			{
				return null;
			}
			Version version = GetVersion(osDescription);
			if (version != null)
			{
				return osDescription.Replace(version.ToString(), version.ToString((version.Minor == 0) ? 1 : 2));
			}
			return osDescription;
		}

		private Version GetVersion(string description)
		{
			if (string.IsNullOrEmpty(description))
			{
				return null;
			}
			string[] array = description.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 0 && Version.TryParse(array[array.Length - 1], out var result))
			{
				return result;
			}
			return null;
		}
	}
}
