namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class DeviceProfileConfig
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<AndroidCpuGradeRule, int> <>9__31_0;

			public static Func<DeviceProfileGradeRule, int> <>9__32_0;

			internal int <CopyAndroidCpuGrades>b__31_0(AndroidCpuGradeRule item)
			{
				return ((AndroidCpuGradeRule)(item)).Grade;
			}

			internal int <CopyDeviceProfiles>b__32_0(DeviceProfileGradeRule item)
			{
				return ((DeviceProfileGradeRule)(item)).Grade;
			}
		}

		private static readonly DeviceProfileConfig EmptyConfig = new DeviceProfileConfig(null, null, null, null, null, null, null, null, null);

		public IReadOnlyList<AndroidCpuAliasRule> AndroidCpuAliases { get; }

		public IReadOnlyList<AndroidCpuGradeRule> AndroidCpuGrades { get; }

		public IReadOnlyList<DeviceProfileSpecialRule> SpecialDevices { get; }

		public IReadOnlyList<DeviceProfileGradeRule> DeviceProfiles { get; }

		public IReadOnlyList<IOSDeviceIdRule> IOSDeviceIds { get; }

		public IReadOnlyList<PCDeviceGradeRule> PCCpuGrades { get; }

		public IReadOnlyList<PCDeviceGradeRule> PCGpuGrades { get; }

		public IReadOnlyList<PCCpuHedtRule> PCCpuHedtRules { get; }

		public IReadOnlyList<PCCpuGenerationRule> PCCpuGenerationRules { get; }

		public static DeviceProfileConfig Empty => EmptyConfig;

		public DeviceProfileConfig(IEnumerable<AndroidCpuAliasRule> androidCpuAliases, IEnumerable<AndroidCpuGradeRule> androidCpuGrades, IEnumerable<DeviceProfileSpecialRule> specialDevices, IEnumerable<DeviceProfileGradeRule> deviceProfiles, IEnumerable<IOSDeviceIdRule> iosDeviceIds, IEnumerable<PCDeviceGradeRule> pcCpuGrades, IEnumerable<PCDeviceGradeRule> pcGpuGrades, IEnumerable<PCCpuHedtRule> pcCpuHedtRules, IEnumerable<PCCpuGenerationRule> pcCpuGenerationRules)
		{
			AndroidCpuAliases = DeviceProfileConfig.Copy<AndroidCpuAliasRule>((IEnumerable<AndroidCpuAliasRule>)(androidCpuAliases));
			AndroidCpuGrades = DeviceProfileConfig.CopyAndroidCpuGrades((IEnumerable<AndroidCpuGradeRule>)(androidCpuGrades));
			SpecialDevices = DeviceProfileConfig.Copy<DeviceProfileSpecialRule>((IEnumerable<DeviceProfileSpecialRule>)(specialDevices));
			DeviceProfiles = DeviceProfileConfig.CopyDeviceProfiles((IEnumerable<DeviceProfileGradeRule>)(deviceProfiles));
			IOSDeviceIds = DeviceProfileConfig.Copy<IOSDeviceIdRule>((IEnumerable<IOSDeviceIdRule>)(iosDeviceIds));
			PCCpuGrades = DeviceProfileConfig.Copy<PCDeviceGradeRule>((IEnumerable<PCDeviceGradeRule>)(pcCpuGrades));
			PCGpuGrades = DeviceProfileConfig.Copy<PCDeviceGradeRule>((IEnumerable<PCDeviceGradeRule>)(pcGpuGrades));
			PCCpuHedtRules = DeviceProfileConfig.Copy<PCCpuHedtRule>((IEnumerable<PCCpuHedtRule>)(pcCpuHedtRules));
			PCCpuGenerationRules = DeviceProfileConfig.Copy<PCCpuGenerationRule>((IEnumerable<PCCpuGenerationRule>)(pcCpuGenerationRules));
		}

		private static IReadOnlyList<AndroidCpuGradeRule> CopyAndroidCpuGrades(IEnumerable<AndroidCpuGradeRule> source)
		{
			List<AndroidCpuGradeRule> list;
			if (source == null)
			{
				list = new List<AndroidCpuGradeRule>();
				goto IL_0062;
			}
			int num = 3;
			goto IL_0008;
			IL_0062:
			List<AndroidCpuGradeRule> list2 = list;
			num = 2;
			goto IL_0008;
			IL_0008:
			List<AndroidCpuGradeRule> list3 = default;
			Func<AndroidCpuGradeRule, int> func = default;
			while (true)
			{
				List<AndroidCpuGradeRule> list4;
				Func<AndroidCpuGradeRule, int> func2;
				switch (num)
				{
				case 0:
					list4 = list3;
					func2 = (<>c.<>9__31_0 = (AndroidCpuGradeRule item) => ((AndroidCpuGradeRule)(item)).Grade);
					goto IL_0075;
				case 2:
					list4 = list2;
					func2 = <>c.<>9__31_0;
					if (func2 == null)
					{
						func = func2;
						list3 = list4;
						num = 0;
						continue;
					}
					goto IL_0075;
				case 1:
					{
						return new ReadOnlyCollection<AndroidCpuGradeRule>(((IEnumerable<AndroidCpuGradeRule>)(((IEnumerable<AndroidCpuGradeRule>)(list3)).OrderByDescending((Func<AndroidCpuGradeRule, int>)(func)))).ToList());
					}
					IL_0075:
					func = func2;
					list3 = list4;
					num = 1;
					continue;
				}
				break;
			}
			list = new List<AndroidCpuGradeRule>(source);
			goto IL_0062;
		}

		private static IReadOnlyList<DeviceProfileGradeRule> CopyDeviceProfiles(IEnumerable<DeviceProfileGradeRule> source)
		{
			int num;
			if (source != null)
			{
				num = 3;
				goto IL_0008;
			}
			List<DeviceProfileGradeRule> list = new List<DeviceProfileGradeRule>();
			goto IL_0062;
			IL_0062:
			List<DeviceProfileGradeRule> list2 = list;
			num = 0;
			goto IL_0008;
			IL_0008:
			List<DeviceProfileGradeRule> list3 = default;
			Func<DeviceProfileGradeRule, int> func = default;
			while (true)
			{
				List<DeviceProfileGradeRule> list4;
				Func<DeviceProfileGradeRule, int> func2;
				switch (num)
				{
				case 1:
					list4 = list3;
					func2 = (<>c.<>9__32_0 = (DeviceProfileGradeRule item) => ((DeviceProfileGradeRule)(item)).Grade);
					goto IL_0075;
				case 0:
					list4 = list2;
					func2 = <>c.<>9__32_0;
					if (func2 == null)
					{
						func = func2;
						list3 = list4;
						num = 1;
						continue;
					}
					goto IL_0075;
				case 2:
					{
						return new ReadOnlyCollection<DeviceProfileGradeRule>(((IEnumerable<DeviceProfileGradeRule>)(((IEnumerable<DeviceProfileGradeRule>)(list3)).OrderByDescending((Func<DeviceProfileGradeRule, int>)(func)))).ToList());
					}
					IL_0075:
					func = func2;
					list3 = list4;
					num = 2;
					continue;
				}
				break;
			}
			list = new List<DeviceProfileGradeRule>(source);
			goto IL_0062;
		}

		private static IReadOnlyList<T> Copy<T>(IEnumerable<T> source)
		{
			return new ReadOnlyCollection<T>((source == null) ? new List<T>() : new List<T>(source));
		}
	}
}
