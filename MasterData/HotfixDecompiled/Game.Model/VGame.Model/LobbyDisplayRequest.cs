namespace VGame.Model
{
	public sealed class LobbyDisplayRequest
	{
		public readonly List<LobbyDisplayEntry> Entries = new List<LobbyDisplayEntry>();

		public static LobbyDisplayRequest ForStoryAvatar(cfg.ip_character.IPCharacterEnum ip, int storyID)
		{
			return new LobbyDisplayRequest
			{
				Entries = { LobbyDisplayEntry.StoryAvatar((cfg.ip_character.IPCharacterEnum)((int)ip), (storyID)) }
			};
		}
	}
}
