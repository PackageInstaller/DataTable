namespace Exceptionless.Models.Data
{
	public class EnvironmentInfo : IData
	{
		public int ProcessorCount { get; set; }

		public long TotalPhysicalMemory { get; set; }

		public long AvailablePhysicalMemory { get; set; }

		public string CommandLine { get; set; }

		public string ProcessName { get; set; }

		public string ProcessId { get; set; }

		public long ProcessMemorySize { get; set; }

		public string ThreadName { get; set; }

		public string ThreadId { get; set; }

		public string Architecture { get; set; }

		public string OSName { get; set; }

		public string OSVersion { get; set; }

		public string IpAddress { get; set; }

		public string MachineName { get; set; }

		public string InstallId { get; set; }

		public string RuntimeVersion { get; set; }

		public DataDictionary Data { get; set; }

		public EnvironmentInfo()
		{
			Data = new DataDictionary();
		}

		protected bool Equals(EnvironmentInfo other)
		{
			if (ProcessorCount == other.ProcessorCount && TotalPhysicalMemory == other.TotalPhysicalMemory && AvailablePhysicalMemory == other.AvailablePhysicalMemory && string.Equals(CommandLine, other.CommandLine) && string.Equals(ProcessName, other.ProcessName) && string.Equals(ProcessId, other.ProcessId) && ProcessMemorySize == other.ProcessMemorySize && string.Equals(ThreadName, other.ThreadName) && string.Equals(ThreadId, other.ThreadId) && string.Equals(Architecture, other.Architecture) && string.Equals(OSName, other.OSName) && string.Equals(OSVersion, other.OSVersion) && string.Equals(IpAddress, other.IpAddress) && string.Equals(MachineName, other.MachineName) && string.Equals(InstallId, other.InstallId) && string.Equals(RuntimeVersion, other.RuntimeVersion))
			{
				return object.Equals(Data, other.Data);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((EnvironmentInfo)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((((((((((((((((ProcessorCount * 397) ^ TotalPhysicalMemory.GetHashCode()) * 397) ^ ((CommandLine != null) ? CommandLine.GetHashCode() : 0)) * 397) ^ ((ProcessName != null) ? ProcessName.GetHashCode() : 0)) * 397) ^ ((ProcessId != null) ? ProcessId.GetHashCode() : 0)) * 397) ^ ((Architecture != null) ? Architecture.GetHashCode() : 0)) * 397) ^ ((OSName != null) ? OSName.GetHashCode() : 0)) * 397) ^ ((OSVersion != null) ? OSVersion.GetHashCode() : 0)) * 397) ^ ((IpAddress != null) ? IpAddress.GetHashCode() : 0)) * 397) ^ ((MachineName != null) ? MachineName.GetHashCode() : 0)) * 397) ^ ((InstallId != null) ? InstallId.GetHashCode() : 0)) * 397) ^ ((RuntimeVersion != null) ? RuntimeVersion.GetHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0);
		}
	}
}
