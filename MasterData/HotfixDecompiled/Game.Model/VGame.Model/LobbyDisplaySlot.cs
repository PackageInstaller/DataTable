namespace VGame.Model
{
	public struct LobbyDisplaySlot(cfg.ip_character.IPCharacterEnum ip, LobbyDisplayPriority priority, LobbyDisplayKind kind = LobbyDisplayKind.Normal, int performID = 0, int storyID = 0, int activityPerformID = 0)
	{
		public cfg.ip_character.IPCharacterEnum IP = ip;

		public LobbyDisplayPriority Priority = priority;

		public LobbyDisplayKind Kind = kind;

		public int PerformID = performID;

		public int StoryID = storyID;

		public int ActivityPerformID = activityPerformID;
	}
}
