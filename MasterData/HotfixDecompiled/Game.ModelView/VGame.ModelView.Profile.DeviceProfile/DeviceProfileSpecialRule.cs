namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class DeviceProfileSpecialRule
	{
		public DeviceProfilePlatform Platform { get; }

		public DeviceProfileMatchType MatchType { get; }

		public string MatchValue { get; }

		public int Grade { get; }

		public DeviceProfileSpecialRule(DeviceProfilePlatform platform, DeviceProfileMatchType matchType, string matchValue, int grade)
		{
			Platform = platform;
			MatchType = matchType;
			MatchValue = matchValue;
			Grade = grade;
		}
	}
}
