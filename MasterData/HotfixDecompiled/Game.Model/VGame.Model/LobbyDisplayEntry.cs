namespace VGame.Model
{
	public struct LobbyDisplayEntry
	{
		public cfg.ip_character.IPCharacterEnum IP;

		public LobbyDisplayKind Kind;

		public int PerformID;

		public int StoryID;

		public static LobbyDisplayEntry Normal(cfg.ip_character.IPCharacterEnum ip, int performID = 0)
		{
			return new LobbyDisplayEntry
			{
				IP = ip,
				Kind = (LobbyDisplayKind)(0),
				PerformID = performID
			};
		}

		public static LobbyDisplayEntry StoryAvatar(cfg.ip_character.IPCharacterEnum ip, int storyID)
		{
			return new LobbyDisplayEntry
			{
				IP = ip,
				Kind = (LobbyDisplayKind)ExprUtility.Xor((-2097817526), (-2097817525)),
				StoryID = storyID
			};
		}
	}
}
