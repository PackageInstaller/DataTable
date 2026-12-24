namespace VGame.YIUI.Common
{
	public abstract class Item_TabBase : BaseComponent
	{
		public enum ETabStatus
		{
			Normal,
			Select
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Tab";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Tab.prefab";

		public UIStateBinder u_ComTabItemUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComTabItemUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_RedPointFullRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointFullUIAnimationAdapter { get; private set; }

		public VGameRedDotBindSingle u_ComVGameRedDotBindSingleVGameRedDotBindSingle { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClickTab { get; private set; }

		protected UIEventHandleP0 u_EventClickTabHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TabBase)(this)).u_ComTabItemUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabItemUIStateBinder")));
			((Item_TabBase)(this)).u_ComTabItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTabItemUIAnimationAdapter")));
			((Item_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_TabBase)(this)).u_ComItem_RedPointFullRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointFullRectTransform")));
			((Item_TabBase)(this)).u_ComItem_RedPointFullUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointFullUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Item_TabBase)(this)).u_ComItem_RedPointFullUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_TabBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle = (VGameRedDotBindSingle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindSingle>((string)("u_ComVGameRedDotBindSingleVGameRedDotBindSingle")));
			((Item_TabBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((Item_TabBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((Item_TabBase)(this)).u_EventClickTab = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTab")));
			((Item_TabBase)(this)).u_EventClickTabHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TabBase)(this)).u_EventClickTab)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTabAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TabBase)(this)).u_EventClickTab)).Remove((UIEventHandleP0)(((Item_TabBase)(this)).u_EventClickTabHandle));
		}

		protected virtual void OnEventClickTabAction()
		{
		}

		public virtual void ApplyStateTabStatus(ETabStatus stateEnum)
		{
			((UIStateBinder)(((Item_TabBase)(this)).u_ComTabItemUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
