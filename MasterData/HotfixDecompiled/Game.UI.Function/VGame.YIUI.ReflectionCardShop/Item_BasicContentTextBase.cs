namespace VGame.YIUI.ReflectionCardShop
{
	public abstract class Item_BasicContentTextBase : BaseComponent
	{
		public const string PkgName = "ReflectionCardShop";

		public const string ResName = "Item_BasicContentText";

		public const string ResLoadPath = "VGameUI/ReflectionCardShop/Prefabs/DependentRes/Item/Item_BasicContentText.prefab";

		public RectTransform u_ComImg_PointRectTransform { get; private set; }

		public RectTransform u_ComTxt_BasicContentRectTransform { get; private set; }

		public UIStateBinder u_ComBasicContentStates { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BasicContentTextBase)(this)).u_ComImg_PointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_PointRectTransform")));
			((Item_BasicContentTextBase)(this)).u_ComTxt_BasicContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_BasicContentRectTransform")));
			((Item_BasicContentTextBase)(this)).u_ComBasicContentStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBasicContentStates")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
