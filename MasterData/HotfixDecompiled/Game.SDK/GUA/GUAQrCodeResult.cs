namespace GUA
{
	public class GUAQrCodeResult : GUABaseResult
	{
		private int channelID;

		private string channel;

		private string qrCodeUrl;

		public int ChannelID
		{
			get
			{
				return channelID;
			}
			set
			{
				channelID = value;
			}
		}

		public string Channel
		{
			get
			{
				return channel;
			}
			set
			{
				channel = value;
			}
		}

		public string QrCodeUrl
		{
			get
			{
				return qrCodeUrl;
			}
			set
			{
				qrCodeUrl = value;
			}
		}

		public GUAQrCodeResult()
		{
		}

		public GUAQrCodeResult(string json)
		{
		}
	}
}
