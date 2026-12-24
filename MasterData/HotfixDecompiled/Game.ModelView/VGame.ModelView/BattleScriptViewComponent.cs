namespace VGame.ModelView
{
	public class BattleScriptViewComponent : Entity, IAwake, IStart, IUpdate, IDestroy
	{
		public EHudShowState hudDesiredState;

		public bool hudLocked = (byte)(1) != 0;

		public Action<EVT_HideLoading> onHideLoading;

		public EBattleState lastBattleState;

		public EDecisionSubState lastDecisionSubState;

		public bool battleTeamEditorOpened;

		public int _pvpCountDownId;

		public bool bBattleFinish;

		public bool bFinishCutSceneEnd;

		public bool bCallBattleSettle;

		public bool bSettleCutsceneRequested;

		public int baseFaceLod = 1;

		public DecisionViewContext DecisionViewContext { get; set; } = new DecisionViewContext();
	}
}
