namespace System.Net.NetworkInformation
{
	internal class SystemMulticastIPAddressInformation : MulticastIPAddressInformation
	{
		private SystemIPAddressInformation innerInfo;

		public override IPAddress Address => innerInfo.Address;

		public override bool IsTransient => innerInfo.IsTransient;

		public override bool IsDnsEligible => innerInfo.IsDnsEligible;

		public SystemMulticastIPAddressInformation(SystemIPAddressInformation addressInfo)
		{
			innerInfo = addressInfo;
		}
	}
}
