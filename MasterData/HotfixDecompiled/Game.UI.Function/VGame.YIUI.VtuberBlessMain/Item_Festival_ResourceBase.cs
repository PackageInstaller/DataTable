namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Item_Festival_ResourceBase : BaseComponent
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Item_Festival_Resource";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_Resource.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickIcon { get; private set; }

		protected UIEventHandleP0 u_EventClickIconHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Festival_ResourceBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Festival_ResourceBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Festival_ResourceBase)(this)).u_EventClickIcon = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickIcon")));
			((Item_Festival_ResourceBase)(this)).u_EventClickIconHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Festival_ResourceBase)(this)).u_EventClickIcon)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickIconAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Festival_ResourceBase)(this)).u_EventClickIcon)).Remove((UIEventHandleP0)(((Item_Festival_ResourceBase)(this)).u_EventClickIconHandle));
		}

		protected virtual void OnEventClickIconAction()
		{
		}
	}
}
