namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class Item_ActivateDemandBase : BaseComponent
	{
		public enum EDemand
		{
			Activated,
			Nomal,
			Locked
		}

		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "Item_ActivateDemand";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_ActivateDemand.prefab";

		public UIStateBinder u_ComDemand { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_DemandTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ActivateCostNum { get; private set; }

		public TextMeshProUGUI u_ComTxt_ActivateContentText { get; private set; }

		public TextMeshProUGUI u_ComTxt_ActivateTimeText { get; private set; }

		public TextMeshProUGUI u_ComTxt_ActivateClaimedText { get; private set; }

		public YIUIPrefabSlot u_ComSlot_ActivatedTogSwitch { get; private set; }

		public TextMeshProUGUI u_ComTxt_DemandTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_NormalCostNum { get; private set; }

		public TextMeshProUGUI u_ComTxt_NormalContentText { get; private set; }

		public YIUIPrefabSlot u_ComSlot_NormalTogSwitch { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_DemandTextMeshProUGUI_2 { get; private set; }

		public TextMeshProUGUI u_ComTxt_LockedCostNum { get; private set; }

		public TextMeshProUGUI u_ComTxt_LockedContentText { get; private set; }

		public TextMeshProUGUI u_ComTxt_LockedTipsText { get; private set; }

		public Tog_CommonSwitch u_UITog_CommonSwitch_1 { get; private set; }

		public Tog_CommonSwitch u_UITog_CommonSwitch_2 { get; private set; }

		public List<Tog_CommonSwitch> Tog_CommonSwitchList { get; private set; }

		public UIEventP0 u_EventClickItem { get; private set; }

		protected UIEventHandleP0 u_EventClickItemHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ActivateDemandBase)(this)).u_ComDemand = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDemand")));
			((Item_ActivateDemandBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_DemandTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DemandTextMeshProUGUI")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateCostNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ActivateCostNum")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateContentText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ActivateContentText")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateTimeText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ActivateTimeText")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_ActivateClaimedText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ActivateClaimedText")));
			((Item_ActivateDemandBase)(this)).u_ComSlot_ActivatedTogSwitch = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_ActivatedTogSwitch")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_DemandTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DemandTextMeshProUGUI_1")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_NormalCostNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NormalCostNum")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_NormalContentText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NormalContentText")));
			((Item_ActivateDemandBase)(this)).u_ComSlot_NormalTogSwitch = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_NormalTogSwitch")));
			((Item_ActivateDemandBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_DemandTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DemandTextMeshProUGUI_2")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_LockedCostNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LockedCostNum")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_LockedContentText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LockedContentText")));
			((Item_ActivateDemandBase)(this)).u_ComTxt_LockedTipsText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LockedTipsText")));
			((Item_ActivateDemandBase)(this)).u_EventClickItem = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickItem")));
			((Item_ActivateDemandBase)(this)).u_EventClickItemHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ActivateDemandBase)(this)).u_EventClickItem)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickItemAction))));
			((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_1 = (Tog_CommonSwitch)(YIUIFactory.InstantiateResetToFullScreen<Tog_CommonSwitch>((RectTransform)(((Item_ActivateDemandBase)(this)).u_ComSlot_ActivatedTogSwitch.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITog_CommonSwitch_1"), (UIBase)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_1));
			((Item_ActivateDemandBase)(this)).u_ComSlot_ActivatedTogSwitch.rumTimeChildUIBase = ((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_1;
			((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2 = (Tog_CommonSwitch)(YIUIFactory.InstantiateResetToFullScreen<Tog_CommonSwitch>((RectTransform)(((Item_ActivateDemandBase)(this)).u_ComSlot_NormalTogSwitch.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UITog_CommonSwitch_2"), (UIBase)(((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2));
			((Item_ActivateDemandBase)(this)).u_ComSlot_NormalTogSwitch.rumTimeChildUIBase = ((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2;
			((Item_ActivateDemandBase)(this)).Tog_CommonSwitchList = (List<Tog_CommonSwitch>)(new List<Tog_CommonSwitch>(2)
			{
				((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_1,
				((Item_ActivateDemandBase)(this)).u_UITog_CommonSwitch_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ActivateDemandBase)(this)).u_EventClickItem)).Remove((UIEventHandleP0)(((Item_ActivateDemandBase)(this)).u_EventClickItemHandle));
		}

		protected virtual void OnEventClickItemAction()
		{
		}

		public virtual void ApplyStateDemand(EDemand stateEnum)
		{
			((UIStateBinder)(((Item_ActivateDemandBase)(this)).u_ComDemand)).ApplyState(((int)stateEnum));
		}
	}
}
