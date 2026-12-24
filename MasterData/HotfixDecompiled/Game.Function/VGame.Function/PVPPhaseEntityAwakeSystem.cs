namespace VGame.Function
{
	[FriendOf(typeof(PVPPhaseEntity))]
	public class PVPPhaseEntityAwakeSystem : AwakeSystem<PVPPhaseEntity, EPVPArenaPhase>
	{
		protected override void Awake(PVPPhaseEntity self, EPVPArenaPhase phaseType)
		{
			((PVPPhaseEntity)(self)).PhaseType = (EPVPArenaPhase)((int)phaseType);
			Log.Info((string)(ZString.Format((string)("[PVPPhaseEntity] Awake Phase: {0}"), (EPVPArenaPhase)((int)phaseType))));
		}
	}
}
