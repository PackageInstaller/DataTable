namespace GCloud
{
	public class DetailNetworkInfo : ApolloBufferBase
	{
		public DetailNetworkState DetailState;

		public Carrier Carrier;

		public string CarrierCode;

		public string SSID;

		public string BSSID;

		public string CurrentAPN;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(DetailState);
			writer.Write(Carrier);
			writer.Write(CarrierCode);
			writer.Write(SSID);
			writer.Write(BSSID);
			writer.Write(CurrentAPN);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref DetailState);
			reader.Read(ref Carrier);
			reader.Read(ref CarrierCode);
			reader.Read(ref SSID);
			reader.Read(ref BSSID);
			reader.Read(ref CurrentAPN);
		}
	}
}
