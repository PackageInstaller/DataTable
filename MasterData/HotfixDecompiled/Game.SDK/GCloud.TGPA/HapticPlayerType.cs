namespace GCloud.TGPA
{
	public enum HapticPlayerType
	{
		StandardHapticPlayer = 1,
		IOSPatternPlayer = StandardHapticPlayer,
		[Obsolete("RichTapPlayer is deprecated!", false)]
		RichTapPlayer = 2,
		AndroidPatternPlayer = 3
	}
}
