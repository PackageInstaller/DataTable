namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class BattleProfile<TPair>
	{
		[Tooltip("勾选：战斗直接使用非战斗配置")]
		public bool followOutOfBattle = (byte)(1) != 0;

		public TPair[] settingPairs = Array.Empty<TPair>();

		public BattleProfile()
		{
		}

		public BattleProfile(bool followOutOfBattle, TPair[] settingPairs)
		{
			this.followOutOfBattle = followOutOfBattle;
			this.settingPairs = settingPairs ?? Array.Empty<TPair>();
		}
	}
}
