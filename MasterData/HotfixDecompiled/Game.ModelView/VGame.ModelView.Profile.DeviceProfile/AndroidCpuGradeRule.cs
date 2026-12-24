namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class AndroidCpuGradeRule
	{
		public int Grade { get; }

		public string CpuNameRegex { get; }

		public int CpuRegexValue { get; }

		public AndroidCpuGradeRule(int grade, string cpuNameRegex, int cpuRegexValue)
		{
			Grade = grade;
			CpuNameRegex = cpuNameRegex;
			CpuRegexValue = cpuRegexValue;
		}
	}
}
