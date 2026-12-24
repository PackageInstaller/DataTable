namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_TabActivityBase : BaseComponent
	{
		public enum ERedDotPosition
		{
			Normal,
			Selected
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_TabActivity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_TabActivity.prefab";

		public UIAnimationAdapter u_ComItem_TabActivityUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComRedDotPosition { get; private set; }

		public TextMeshProUGUI u_ComTxt_TabNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TabNameTextMeshProUGUI_1 { get; private set; }

		public VGameRedDotBindSingle u_ComVGameRedDotBindSingleVGameRedDotBindSingle { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TabActivityBase)(this)).u_ComItem_TabActivityUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_TabActivityUIAnimationAdapter")));
			((Item_TabActivityBase)(this)).u_ComRedDotPosition = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRedDotPosition")));
			((Item_TabActivityBase)(this)).u_ComTxt_TabNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TabNameTextMeshProUGUI")));
			((Item_TabActivityBase)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_TabActivityBase)(this)).u_ComTxt_TabNameTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TabNameTextMeshProUGUI_1")));
			((Item_TabActivityBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle = (VGameRedDotBindSingle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindSingle>((string)("u_ComVGameRedDotBindSingleVGameRedDotBindSingle")));
			((Item_TabActivityBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_TabActivityBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TabActivityBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TabActivityBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_TabActivityBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}

		public virtual void ApplyStateRedDotPosition(ERedDotPosition stateEnum)
		{
			((UIStateBinder)(((Item_TabActivityBase)(this)).u_ComRedDotPosition)).ApplyState(((int)stateEnum));
		}
	}
}
