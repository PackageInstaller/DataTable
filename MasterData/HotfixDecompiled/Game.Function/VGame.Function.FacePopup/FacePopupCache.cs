namespace VGame.Function.FacePopup
{
	public static class FacePopupCache
	{
		private const string Tag = "FacePopup";

		private const string SHOWN_TODAY_PREFIX = "FacePopup.ShownToday.";

		public static bool HasShownToday(int popupId)
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((LocalStorageComponent)(localStorageComponent)).GetStringAccountPref((string)(FacePopupCache.BuildShownTodayKey()), (string)("")).Contains(ZString.Concat((string)("|"), (popupId), (string)("|")));
				}
				localStorageComponent = FacePopupCache.GetStorage();
				num = ((localStorageComponent != null) ? 2 : 0);
			}
		}

		public static void MarkShownToday(int popupId)
		{
			LocalStorageComponent localStorageComponent = default;
			string text = default;
			string text2 = default;
			string text3 = default;
						goto __obf_state_218_default;
			__obf_state_218_default:
				localStorageComponent = FacePopupCache.GetStorage();
				if (localStorageComponent == null)
				{
					return;
				}
				goto __obf_state_218_1;
			__obf_state_218_1:
				text = FacePopupCache.BuildShownTodayKey();
				text2 = ((LocalStorageComponent)(localStorageComponent)).GetStringAccountPref((string)(text), (string)(""));
				text3 = ZString.Concat((string)("|"), (popupId), (string)("|"));
				if (!text2.Contains(text3))
				{
					goto __obf_state_218_0;
				}
				return;
			__obf_state_218_0:
				((LocalStorageComponent)(localStorageComponent)).SetStringAccountPref((string)(text), (string)(ZString.Concat((string)(text2), (string)(text3))), (string)("FacePopup"));
				return;


		}

		public static void GMResetShownToday()
		{
			int num = 0;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					localStorageComponent = FacePopupCache.GetStorage();
					if (localStorageComponent == null)
					{
						return;
					}
					break;
				case 1:
					((LocalStorageComponent)(localStorageComponent)).DeleteAccountPref((string)(FacePopupCache.BuildShownTodayKey()));
					((LocalStorageComponent)(localStorageComponent)).FlushAccountPrefs();
					return;
				}
				num = 1;
			}
		}

		public static void GMClearAll()
		{
			int num = 1;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					localStorageComponent = FacePopupCache.GetStorage();
					if (localStorageComponent == null)
					{
						return;
					}
					break;
				case 0:
					((LocalStorageComponent)(localStorageComponent)).DeleteAccountPrefsByTag((string)("FacePopup"));
					((LocalStorageComponent)(localStorageComponent)).FlushAccountPrefs();
					return;
				}
				num = 0;
			}
		}

		private static LocalStorageComponent GetStorage()
		{
			int num = 0;
			LocalStorageComponent localStorageComponent = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = null;
					goto IL_007d;
				case 1:
					localStorageComponent = (LocalStorageComponent)obj;
					if (localStorageComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0052;
				case 3:
					obj2 = ((Entity)(scene)).LocalStorageComp();
					goto IL_007d;
				case 2:
					{
						if (((LocalStorageComponent)(localStorageComponent)).GetAccountUid() == 0L)
						{
							goto IL_0052;
						}
						return localStorageComponent;
					}
					IL_007d:
					obj = obj2;
					num = 1;
					continue;
					IL_0052:
					return null;
				}
				Scene scene2 = SceneUtil.FirstClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 4;
				}
				else
				{
					scene = scene2;
					num = 3;
				}
			}
		}

		private static string BuildShownTodayKey()
		{
			return ZString.Concat((string)("FacePopup.ShownToday."), (string)(FacePopupCache.GetDateKey()));
		}

		public static string GetDateKey()
		{
			return FacePopupCache.GetServerDate().ToString("yyyyMMdd");
		}

		public static DateTime GetServerDate()
		{
			int num = 1;
			ulong num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ServerTimeClock)(((ZoneSession)(((Entity)(SceneUtil.FirstClientScene())).GetComponent<ZoneSession>())).ServerTimeClock)).GetServerTime();
					if (num2 > (ulong)ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					return DateTime.Today;
				case 0:
					return DateTimeOffset.FromUnixTimeSeconds((long)num2).LocalDateTime.Date;
				}
				num = 0;
			}
		}
	}
}
