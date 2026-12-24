namespace VGame.YIUI.Common
{
	public abstract class CultivationHeaderCompBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "CultivationHeaderComp";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/CultivationHeaderComp.prefab";

		public Animator u_ComHeaderCultivationViewAnimator { get; private set; }

		public RectTransform u_ComContainer_LeftRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComContainer_CenterRectTransform { get; private set; }

		public RectTransform u_ComContainer_StarsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_StarsTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCoontainer_AddedStarsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_AddedStarsTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContainer_FansRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_FansTextMeshProUGUI { get; private set; }

		public RectTransform u_ComText_UnitRectTransform { get; private set; }

		public RectTransform u_ComCoontainer_AddedFansRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_AddedFansTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContainer_MoneyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_MoneyTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContainer_AddedMoneyRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_AddedMoneyTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContainer_RightRectTransform { get; private set; }

		public Item_DateInfoBoard u_UIItem_DateInfoBoard { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventCondition { get; private set; }

		protected UIEventHandleP0 u_EventConditionHandle { get; private set; }

		public UIEventP0 u_EventContainer_RightHandle { get; private set; }

		protected UIEventHandleP0 u_EventContainer_RightHandleHandle { get; private set; }

		public UIEventP0 u_EventClickFans { get; private set; }

		protected UIEventHandleP0 u_EventClickFansHandle { get; private set; }

		public UIEventP0 u_EventClickMoney { get; private set; }

		protected UIEventHandleP0 u_EventClickMoneyHandle { get; private set; }

		public UIEventP0 u_EventClickStar { get; private set; }

		protected UIEventHandleP0 u_EventClickStarHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationHeaderCompBase)(this)).u_ComHeaderCultivationViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComHeaderCultivationViewAnimator")));
			((CultivationHeaderCompBase)(this)).u_ComContainer_LeftRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_LeftRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((CultivationHeaderCompBase)(this)).u_ComContainer_CenterRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_CenterRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComContainer_StarsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_StarsRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComText_StarsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_StarsTextMeshProUGUI")));
			((CultivationHeaderCompBase)(this)).u_ComCoontainer_AddedStarsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoontainer_AddedStarsRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComText_AddedStarsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AddedStarsTextMeshProUGUI")));
			((CultivationHeaderCompBase)(this)).u_ComContainer_FansRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_FansRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComText_FansTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_FansTextMeshProUGUI")));
			((CultivationHeaderCompBase)(this)).u_ComText_UnitRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComText_UnitRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComCoontainer_AddedFansRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCoontainer_AddedFansRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComText_AddedFansTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AddedFansTextMeshProUGUI")));
			((CultivationHeaderCompBase)(this)).u_ComContainer_MoneyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_MoneyRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComText_MoneyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_MoneyTextMeshProUGUI")));
			((CultivationHeaderCompBase)(this)).u_ComContainer_AddedMoneyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_AddedMoneyRectTransform")));
			((CultivationHeaderCompBase)(this)).u_ComText_AddedMoneyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AddedMoneyTextMeshProUGUI")));
			((CultivationHeaderCompBase)(this)).u_ComContainer_RightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_RightRectTransform")));
			((CultivationHeaderCompBase)(this)).u_EventCondition = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCondition")));
			((CultivationHeaderCompBase)(this)).u_EventConditionHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventCondition)).Add((UIEventDelegate)(new UIEventDelegate(OnEventConditionAction))));
			((CultivationHeaderCompBase)(this)).u_EventContainer_RightHandle = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventContainer_RightHandle")));
			((CultivationHeaderCompBase)(this)).u_EventContainer_RightHandleHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventContainer_RightHandle)).Add((UIEventDelegate)(new UIEventDelegate(OnEventContainer_RightHandleAction))));
			((CultivationHeaderCompBase)(this)).u_EventClickFans = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickFans")));
			((CultivationHeaderCompBase)(this)).u_EventClickFansHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventClickFans)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickFansAction))));
			((CultivationHeaderCompBase)(this)).u_EventClickMoney = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickMoney")));
			((CultivationHeaderCompBase)(this)).u_EventClickMoneyHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventClickMoney)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickMoneyAction))));
			((CultivationHeaderCompBase)(this)).u_EventClickStar = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickStar")));
			((CultivationHeaderCompBase)(this)).u_EventClickStarHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventClickStar)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickStarAction))));
			((CultivationHeaderCompBase)(this)).u_UIItem_DateInfoBoard = (Item_DateInfoBoard)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_DateInfoBoard>((string)("Item_DateInfoBoard")));
			((CultivationHeaderCompBase)(this)).u_UIPanel_Back = (Panel_Back)(YIUIFactory.InstantiateResetToFullScreen<Panel_Back>((RectTransform)(((CultivationHeaderCompBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Back"), (UIBase)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back));
			((CultivationHeaderCompBase)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((CultivationHeaderCompBase)(this)).u_UIPanel_Back;
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventCondition)).Remove((UIEventHandleP0)(((CultivationHeaderCompBase)(this)).u_EventConditionHandle));
			((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventContainer_RightHandle)).Remove((UIEventHandleP0)(((CultivationHeaderCompBase)(this)).u_EventContainer_RightHandleHandle));
			((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventClickFans)).Remove((UIEventHandleP0)(((CultivationHeaderCompBase)(this)).u_EventClickFansHandle));
			((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventClickMoney)).Remove((UIEventHandleP0)(((CultivationHeaderCompBase)(this)).u_EventClickMoneyHandle));
			((UIEventP0)(((CultivationHeaderCompBase)(this)).u_EventClickStar)).Remove((UIEventHandleP0)(((CultivationHeaderCompBase)(this)).u_EventClickStarHandle));
		}

		protected virtual void OnEventConditionAction()
		{
		}

		protected virtual void OnEventContainer_RightHandleAction()
		{
		}

		protected virtual void OnEventClickFansAction()
		{
		}

		protected virtual void OnEventClickMoneyAction()
		{
		}

		protected virtual void OnEventClickStarAction()
		{
		}
	}
}
