namespace VGame.YIUI
{
	public sealed class LobbyStoryInput
	{
		public IReadOnlyList<CharacterPerformanceKey> Keys;

		public int SceneID;

		public int StateID;

		public cfg.Cultivation.EScheduleMomentType Moment = (cfg.Cultivation.EScheduleMomentType)2;

		public IReadOnlyList<int> UnlockedSpecialCharacterIDs;
	}
}
