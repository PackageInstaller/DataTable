namespace VGame.Model.Lobby
{
	public struct CharacterPerformanceKey
	{
		public int characterID;

		public int spotID;

		public CPerformance performance;

		public CStoryAvatarPerformance avatarPerformance;

		public int avatarStoryID;

		public int avatarTransitionLogicID;

		public CLobbyLivePerformance livePerformance;

		public CMainActivityPerformance activityPerformance;

		public bool IsStoryAvatar => avatarPerformance != null;

		public bool IsLobbyLive => livePerformance != null;

		public bool IsActivityPerformance => activityPerformance != null;
	}
}
