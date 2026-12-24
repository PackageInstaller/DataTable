namespace VGame.Function
{
	public sealed class LobbyEnterCompleteNotificationData : DelayedNotificationData
	{
		public bool SkipLobbyPanel { get; }

		public bool SkipLobbyStory { get; }

		public LobbyEnterCompleteNotificationData(ENotificationScopeType scope, bool skipLobbyPanel = false, bool skipLobbyStory = false)
			: base(scope, (ENotificationBlockType)(1), (ENotificationCategoryType)240, ExprUtility.Multiply((-1691519837), (0)))
		{
			SkipLobbyPanel = skipLobbyPanel;
			SkipLobbyStory = skipLobbyStory;
		}
	}
}
