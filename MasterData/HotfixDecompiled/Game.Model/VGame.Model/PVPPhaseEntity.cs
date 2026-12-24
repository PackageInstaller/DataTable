namespace VGame.Model
{
	public class PVPPhaseEntity : Entity, IAwake<EPVPArenaPhase>, IDestroy
	{
		public EPVPArenaPhase PhaseType { get; set; }
	}
}
