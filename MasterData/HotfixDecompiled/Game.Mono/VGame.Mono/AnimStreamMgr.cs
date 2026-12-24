namespace VGame.Mono
{
	public class AnimStreamMgr
	{
		private static AnimStreamMgr _instance;

		private const string ConfigPath = "AnimStreamSettings.asset";

		public static AnimStreamMgr Instance
		{
			get
			{
				int num = 2;
				AnimStreamMgr result = default;
				while (true)
				{
					AnimStreamMgr animStreamMgr;
					switch (num)
					{
					case 1:
						animStreamMgr = (_instance = new AnimStreamMgr());
						goto IL_0044;
					default:
						animStreamMgr = _instance;
						if (animStreamMgr == null)
						{
							result = animStreamMgr;
							num = 1;
							break;
						}
						goto IL_0044;
					case 0:
						{
							return result;
						}
						IL_0044:
						result = animStreamMgr;
						num = 0;
						break;
					}
				}
			}
		}

		private AnimStreamMgr()
		{
		}

		public void Init()
		{
		}

		public void ApplySettings()
		{
			int useAnimStream = 1;
			TraceRt.ViewDirect((285441106));
			RuntimeSettings.UseAnimStream = (byte)useAnimStream != 0;
		}
	}
}
