namespace System.Net.NetworkInformation
{
	internal class LinuxIPv4InterfaceStatistics : IPv4InterfaceStatistics
	{
		private LinuxNetworkInterface linux;

		public LinuxIPv4InterfaceStatistics(LinuxNetworkInterface parent)
		{
			linux = parent;
		}
	}
}
