namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class AndroidCpuAliasRule
	{
		public string ChipName { get; }

		public float MaxCpuFreq { get; }

		public string CpuName { get; }

		public AndroidCpuAliasRule(string chipName, float maxCpuFreq, string cpuName)
		{
			ChipName = chipName;
			MaxCpuFreq = maxCpuFreq;
			CpuName = cpuName;
		}
	}
}
