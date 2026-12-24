namespace VGame.Function
{
	[FriendOf(typeof(PVPMatchComponent))]
	public class PVPMatchingComponentAwakeSystem : AwakeSystem<PVPMatchComponent>
	{
		protected override void Awake(PVPMatchComponent self)
		{
			((PVPMatchComponent)(self)).MatchStartTime = (0);
			((PVPMatchComponent)(self)).MatchTimeout = (600);
			((PVPMatchComponent)(self)).OpponentPlayerId = (0);
			((PVPMatchComponent)(self)).OpponentTeamCharacterIds = (List<int>)(new List<int>());
			((PVPMatchComponent)(self)).Cancelling = (((byte)(0))) != 0;
		}
	}
}
