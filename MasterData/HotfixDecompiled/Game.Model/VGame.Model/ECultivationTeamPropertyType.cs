namespace VGame.Model
{
	[Flags]
	public enum ECultivationTeamPropertyType
	{
		None = 0,
		Fans = 1,
		Points = 2,
		Rating = 4,
		Match = 8,
		ScheduleWatchCharacter = 0x10,
		NightHealingCharacter = 0x20,
		BubbleStory = 0x40,
		AssistCharacter = 0x80,
		Inquiry = 0x100,
		LiveGuestCharacter = 0x200,
		All = -1
	}
}
