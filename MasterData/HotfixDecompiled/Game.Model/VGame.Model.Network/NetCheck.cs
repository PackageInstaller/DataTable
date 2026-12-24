namespace VGame.Model.Network
{
	public class NetCheck
	{
		public static int ForceSetIsWifi;

		public static bool IsWifi()
		{
			int num;
			if (ForceSetIsWifi != 0)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					num = ((ForceSetIsWifi != -1) ? 1 : 0);
					continue;
				case 0:
					return (byte)(0) != 0;
				case 1:
					break;
				case 2:
					return (byte)(1) != 0;
				case 3:
					return Application.internetReachability == (NetworkReachability)2;
				}
				if (ForceSetIsWifi != (1))
				{
					break;
				}
				num = 2;
			}
			goto IL_0076;
		}

		public static bool IsAvailable()
		{
			return (uint)Application.internetReachability > (uint)(0);
		}
	}
}
