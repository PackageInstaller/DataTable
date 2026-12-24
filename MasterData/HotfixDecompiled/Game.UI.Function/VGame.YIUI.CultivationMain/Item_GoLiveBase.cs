namespace VGame.YIUI.CultivationMain
{
	public abstract class Item_GoLiveBase : BaseComponent
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "Item_GoLive";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/Item_GoLive.prefab";

		public TextMeshProUGUI u_ComText_MainTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_ArrangeTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_GoLiveBase)(this)).u_ComText_MainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_MainTextMeshProUGUI")));
			((Item_GoLiveBase)(this)).u_ComText_ArrangeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ArrangeTextMeshProUGUI")));
			((Item_GoLiveBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_GoLiveBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_GoLiveBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_GoLiveBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_GoLiveBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
