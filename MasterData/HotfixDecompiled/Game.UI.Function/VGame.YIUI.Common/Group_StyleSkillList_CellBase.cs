namespace VGame.YIUI.Common
{
	public abstract class Group_StyleSkillList_CellBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Group_StyleSkillList_Cell";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Group_StyleSkillList_Cell.prefab";

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_StyleSkillList_CellBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
