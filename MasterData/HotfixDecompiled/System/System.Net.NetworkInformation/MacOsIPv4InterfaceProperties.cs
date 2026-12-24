namespace System.Net.NetworkInformation
{
	internal sealed class MacOsIPv4InterfaceProperties : UnixIPv4InterfaceProperties
	{
		public MacOsIPv4InterfaceProperties(MacOsNetworkInterface iface)
			: base(iface)
		{
		}
	}
}
