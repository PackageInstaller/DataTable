namespace VGame.YIUI.DungeonPrep
{
	public abstract class Group_Difficulty_ListBase : BaseComponent
	{
		public const string PkgName = "DungeonPrep";

		public const string ResName = "Group_Difficulty_List";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Group_Difficulty_List.prefab";

		public YIUIMatchUIElementSlot u_ComSlot_DifficultyYIUIMatchUIElementSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_Difficulty_ListBase)(this)).u_ComSlot_DifficultyYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_DifficultyYIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
