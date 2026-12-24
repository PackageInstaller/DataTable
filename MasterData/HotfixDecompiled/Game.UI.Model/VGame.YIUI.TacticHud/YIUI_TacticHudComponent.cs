namespace VGame.YIUI.TacticHud
{
	public class YIUI_TacticHudComponent : Entity, IAwake, IDestroy
	{
		public EGlobalTacticChangeStatus GlobalTacticChangeStatus;

		public ELocalTacticChangeStatus LocalTacticChangeStatus;

		public int TacticChangeType = -1;

		public int TacticChangeTimeoutMs;

		public double WaitCountDownResidue;

		public bool ForceShow;
	}
}
