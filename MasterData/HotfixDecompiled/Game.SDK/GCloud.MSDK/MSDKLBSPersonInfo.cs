namespace GCloud.MSDK
{
	public class MSDKLBSPersonInfo : MSDKPersonInfo
	{
		private double distance;

		private int isFriend;

		private long timestamp;

		[JsonProp("distance")]
		public double Distance
		{
			get
			{
				return distance;
			}
			set
			{
				distance = value;
			}
		}

		[JsonProp("isFriend")]
		public int IsFriend
		{
			get
			{
				return isFriend;
			}
			set
			{
				isFriend = value;
			}
		}

		[JsonProp("timestamp")]
		public long TimeStamp
		{
			get
			{
				return timestamp;
			}
			set
			{
				timestamp = value;
			}
		}

		public MSDKLBSPersonInfo()
		{
		}

		public MSDKLBSPersonInfo(string param)
			: base(param)
		{
		}

		public MSDKLBSPersonInfo(object json)
			: base(json)
		{
		}
	}
}
