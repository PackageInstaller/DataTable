namespace GCloud
{
	public class GCloudCommon
	{
		public static byte MsgVersion = 1;

		private static uint msgSeq = 1u;

		private static InitializeInfo initializeInfo;

		public const string PluginName = "gcloud";

		public const string ABasePluginName = "gcloudcore";

		public static uint MsgSeq
		{
			get
			{
				msgSeq += 2u;
				return msgSeq;
			}
		}

		public static InitializeInfo InitializeInfo
		{
			get
			{
				if (initializeInfo == null)
				{
					throw new Exception("IGCloud.Instance.Initialize must be called before using GCloud!");
				}
				return initializeInfo;
			}
			set
			{
				initializeInfo = value;
			}
		}
	}
}
