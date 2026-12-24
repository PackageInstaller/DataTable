namespace VGame.YIUI.CommonPopup
{
	public abstract class ItemGroupBase : BaseComponent
	{
		public const string PkgName = "CommonPopup";

		public const string ResName = "ItemGroup";

		public const string ResLoadPath = "VGameUI/CommonPopup/Prefabs/DependentRes/ItemGroup.prefab";

		public RectTransform u_ComItemGroupRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((ItemGroupBase)(this)).u_ComItemGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemGroupRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
