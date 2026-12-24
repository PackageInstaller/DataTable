namespace VGame.YIUI.Common
{
	public abstract class Item_SectionBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Section";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Section.prefab";

		public RectTransform u_ComCompletedRectTransform { get; private set; }

		public UIStateBinder u_ComIsSelect { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SectionBase)(this)).u_ComCompletedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCompletedRectTransform")));
			((Item_SectionBase)(this)).u_ComIsSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelect")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
