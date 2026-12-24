namespace VGame.Model.Network
{
	public static class ServerTimeUtil
	{
		public unsafe static long GetCurrentUnixSeconds()
		{
			int num = 6;
			ZoneSession zoneSession = default;
			object obj4 = default;
			ulong num2 = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj2;
				switch (num)
				{
				case 2:
					zoneSession = (ZoneSession)obj4;
					if (zoneSession != null)
					{
						num = 0;
						break;
					}
					obj3 = null;
					goto IL_00f9;
				case 7:
					obj2 = null;
					goto IL_00ec;
				case 3:
					if (num2 > (ulong)(0))
					{
						return (long)num2;
					}
					goto IL_0075;
				default:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 7;
					}
					else
					{
						scene = scene2;
						num = 5;
					}
					break;
				}
				case 0:
					obj3 = ((ZoneSession)(zoneSession)).ServerTimeClock;
					goto IL_00f9;
				case 5:
					obj2 = ((Entity)(scene)).GetComponent<ZoneSession>();
					goto IL_00ec;
				case 1:
					if (obj != null)
					{
						num = 8;
						break;
					}
					goto IL_0075;
				case 8:
					if (((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).TryGetServerTime(out *(ulong*)((UIntPtr)(&num2))))
					{
						num = 3;
						break;
					}
					goto IL_0075;
				case 4:
					{
						return DateTimeOffset.Now.ToUnixTimeSeconds();
					}
					IL_0075:
					num = 4;
					break;
					IL_00ec:
					obj4 = obj2;
					num = 2;
					break;
					IL_00f9:
					obj = obj3;
					num = 1;
					break;
				}
			}
		}
	}
}
