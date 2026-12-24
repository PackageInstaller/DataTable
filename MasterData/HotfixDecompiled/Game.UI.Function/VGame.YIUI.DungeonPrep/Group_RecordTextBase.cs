namespace VGame.YIUI.DungeonPrep
{
	public abstract class Group_RecordTextBase : BaseComponent
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "Group_RecordText";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Group_RecordText.prefab";

		public YIUIMatchUIElementSlot u_ComList_Text_1YIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComList_Text_2YIUIMatchUIElementSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_RecordTextBase)(this)).u_ComList_Text_1YIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComList_Text_1YIUIMatchUIElementSlot")));
			((Group_RecordTextBase)(this)).u_ComList_Text_2YIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComList_Text_2YIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
