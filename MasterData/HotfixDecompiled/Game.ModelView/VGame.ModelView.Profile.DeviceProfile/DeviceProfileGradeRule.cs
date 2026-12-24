namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class DeviceProfileGradeRule
	{
		public DeviceProfilePlatform Platform { get; }

		public int Grade { get; }

		public IReadOnlyList<string> CpuNames { get; }

		public int CpuFrequency { get; }

		public int MemoryInGB { get; }

		public IReadOnlyList<string> GpuNameRegexes { get; }

		public IReadOnlyList<string> CpuNameRegexes { get; }

		public DeviceProfileGradeRule(DeviceProfilePlatform platform, int grade, IEnumerable<string> cpuNames, int cpuFrequency, int memoryInGB, IEnumerable<string> gpuNameRegexes, IEnumerable<string> cpuNameRegexes)
		{
			Platform = platform;
			Grade = grade;
			CpuNames = DeviceProfileGradeRule.Copy((IEnumerable<string>)(cpuNames));
			CpuFrequency = cpuFrequency;
			MemoryInGB = memoryInGB;
			GpuNameRegexes = DeviceProfileGradeRule.Copy((IEnumerable<string>)(gpuNameRegexes));
			CpuNameRegexes = DeviceProfileGradeRule.Copy((IEnumerable<string>)(cpuNameRegexes));
		}

		private static IReadOnlyList<string> Copy(IEnumerable<string> source)
		{
			int num;
			if (source != null)
			{
				num = 0;
				goto IL_0008;
			}
			List<string> list = new List<string>();
			goto IL_0034;
			IL_0034:
			List<string> list2 = list;
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return new ReadOnlyCollection<string>(list2);
			}
			list = new List<string>(source);
			goto IL_0034;
		}
	}
}
