namespace VGame.Function
{
	[FriendOf(typeof(PVPArenaComponent))]
	public class PVPArenaComponentAwakeSystem : AwakeSystem<PVPArenaComponent>
	{
		protected override void Awake(PVPArenaComponent self)
		{
			Log.Info((string)("[PVPArenaComponent] Awake"));
			self.CurrentPhase = (EPVPArenaPhase)ExprUtility.Multiply((-1691519837), (0));
			self.PreviousPhase = (EPVPArenaPhase)(0);
			self.PlayerTeamCharacterIds = new List<int>();
			self.OpponentTeamCharacterIds = new List<int>();
			((PVPArenaComponent)(self)).EnableFrameSync = (((byte)(1))) != 0;
			((PVPArenaComponent)(self)).ZoneName = (string)("天平赛");
			((PVPArenaComponent)(self)).TeamIcon = (string)("来财");
			((PVPArenaComponent)(self)).TeamName = (string)("");
			self.CurWinCount = 0;
		}
	}
}
