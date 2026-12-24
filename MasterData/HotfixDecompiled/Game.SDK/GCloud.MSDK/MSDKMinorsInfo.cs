namespace GCloud.MSDK
{
	public class MSDKMinorsInfo : JsonSerializable
	{
		private int mode;

		private int enabled;

		private int ageRange;

		[JsonProp("mode")]
		public int Mode
		{
			get
			{
				return mode;
			}
			set
			{
				mode = value;
			}
		}

		[JsonProp("enabled")]
		public int Enabled
		{
			get
			{
				return enabled;
			}
			set
			{
				enabled = value;
			}
		}

		[JsonProp("ageRange")]
		public int AgeRange
		{
			get
			{
				return ageRange;
			}
			set
			{
				ageRange = value;
			}
		}

		public MSDKMinorsInfo()
		{
		}

		public MSDKMinorsInfo(string param)
			: base(param)
		{
		}

		public MSDKMinorsInfo(object json)
			: base(json)
		{
		}
	}
}
