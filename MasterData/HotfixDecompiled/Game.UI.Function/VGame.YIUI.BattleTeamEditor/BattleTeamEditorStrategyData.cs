namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorStrategyData
	{
		public bool HasData;

		public bool CanOpenDetails;

		public bool IsMine;

		public bool IsInBattle;

		public EAgainstTag TacticType;

		public bool IsCounterWin;

		public bool IsCounterLose;

		public string CurAttrValueText = string.Empty;

		public float CurAttrValue;

		public readonly List<int> FeatureIds = new List<int>(5);
	}
}
