namespace GCloud.MSDK
{
	public class MSDKPushRet : MSDKBaseRet
	{
		private int type;

		private string notification;

		[JsonProp("type")]
		public int Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
			}
		}

		[JsonProp("notification")]
		public string Notification
		{
			get
			{
				return notification;
			}
			set
			{
				notification = value;
			}
		}

		public MSDKPushRet()
		{
		}

		public MSDKPushRet(string param)
			: base(param)
		{
		}

		public MSDKPushRet(object json)
			: base(json)
		{
		}
	}
}
