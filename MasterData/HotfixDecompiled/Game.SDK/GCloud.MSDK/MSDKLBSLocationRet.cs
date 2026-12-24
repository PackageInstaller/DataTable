namespace GCloud.MSDK
{
	public class MSDKLBSLocationRet : MSDKBaseRet
	{
		private double longitude;

		private double latitude;

		[JsonProp("longitude")]
		public double Longitude
		{
			get
			{
				return longitude;
			}
			set
			{
				longitude = value;
			}
		}

		[JsonProp("latitude")]
		public double Latitude
		{
			get
			{
				return latitude;
			}
			set
			{
				latitude = value;
			}
		}

		public MSDKLBSLocationRet()
		{
		}

		public MSDKLBSLocationRet(string param)
			: base(param)
		{
		}

		public MSDKLBSLocationRet(object json)
			: base(json)
		{
		}
	}
}
