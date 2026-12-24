namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class BattleTeamEditorTacticSlotData
	{
		public TacticInfo Tactic;

		public List<int> FeatureIds = new List<int>();

		public bool Enabled;

		public bool ShowCounterLabel;

		public bool IsMasked;

		public bool IsBackup;

		public bool IsDraggable;
	}
}
