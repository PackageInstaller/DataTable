namespace VGame.ModelView.Profile.DeviceProfile
{
	public static class DeviceIntercept
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<int> <>9__0_0;

			internal int <RegisterGate>b__0_0()
			{
				DeviceProfileManager.PrepareGradeForIntercept();
				return (int)((DeviceProfileManager)(DeviceProfileManager.Instance)).GetDeviceGrade();
			}
		}

		public static void RegisterGate()
		{
			int num = 1;
			Func<int> hotfixGradeProvider = default;
			while (true)
			{
				Func<int> func;
				switch (num)
				{
				default:
					DeviceInterceptSettings.SyncToPatchConfig();
					func = <>c.<>9__0_0;
					if (func == null)
					{
						hotfixGradeProvider = func;
						num = 0;
						break;
					}
					goto IL_0059;
				case 0:
					func = (<>c.<>9__0_0 = () =>
					{
						DeviceProfileManager.PrepareGradeForIntercept();
						return (int)((DeviceProfileManager)(DeviceProfileManager.Instance)).GetDeviceGrade();
					});
					goto IL_0059;
				case 2:
					{
						PatchDeviceIntercept.HotfixGradeProvider = hotfixGradeProvider;
						PatchDeviceIntercept.Gate = Check;
						return;
					}
					IL_0059:
					hotfixGradeProvider = func;
					num = 2;
					break;
				}
			}
		}

		public static void Check(PatchManager mgr, bool afterUpdate, Action onPass)
		{
			DeviceInterceptSettings.SyncToPatchConfig();
			PatchDeviceIntercept.Check((PatchManager)(mgr), ((afterUpdate ? ((byte)1) : ((byte)0))) != 0, (Action)(onPass));
		}
	}
}
