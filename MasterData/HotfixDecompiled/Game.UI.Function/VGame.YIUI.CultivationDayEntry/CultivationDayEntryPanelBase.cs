namespace VGame.YIUI.CultivationDayEntry
{
	public abstract class CultivationDayEntryPanelBase : BasePanel
	{
		public enum EWeather
		{
			Sun,
			Rain,
			Night
		}

		public const string PkgName = "CultivationDayEntry";

		public const string ResName = "CultivationDayEntryPanel";

		public const string ResLoadPath = "VGameUI/CultivationDayEntry/Prefabs/CultivationDayEntryPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(0);

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		public TextMeshProUGUI u_ComText_DayPrevTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_DayNextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_ConditionTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComContainer_CultivationTitleRectTransform { get; private set; }

		public RectTransform u_ComContainer_MatchTitleRectTransform { get; private set; }

		public RectTransform u_ComImg_DayRectTransform { get; private set; }

		public RectTransform u_ComImg_NightRectTransform { get; private set; }

		public RectTransform u_ComBirthdayPartyRectTransform { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_BirthdayTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumeratorTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Condition_0YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Condition_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Condition_2YIUIPrefabSlot { get; private set; }

		public TextRolling u_ComTxt_NumeratorTextRolling { get; private set; }

		public UIStateBinder u_ComUI_CultivationDayEntryUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Animator u_ComContainer_DayAnimator { get; private set; }

		public CultivationDayEntryCondition u_UICultivationDayEntryCondition_1 { get; private set; }

		public CultivationDayEntryCondition u_UICultivationDayEntryCondition_2 { get; private set; }

		public CultivationDayEntryCondition u_UICultivationDayEntryCondition_3 { get; private set; }

		public List<CultivationDayEntryCondition> CultivationDayEntryConditionList { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationDayEntryPanelBase)(this)).u_ComText_DayPrevTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DayPrevTextMeshProUGUI")));
			((CultivationDayEntryPanelBase)(this)).u_ComText_DayNextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DayNextTextMeshProUGUI")));
			((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ConditionTitleTextMeshProUGUI")));
			((CultivationDayEntryPanelBase)(this)).u_ComContainer_CultivationTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_CultivationTitleRectTransform")));
			((CultivationDayEntryPanelBase)(this)).u_ComContainer_MatchTitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_MatchTitleRectTransform")));
			((CultivationDayEntryPanelBase)(this)).u_ComImg_DayRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DayRectTransform")));
			((CultivationDayEntryPanelBase)(this)).u_ComImg_NightRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_NightRectTransform")));
			((CultivationDayEntryPanelBase)(this)).u_ComBirthdayPartyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBirthdayPartyRectTransform")));
			((CultivationDayEntryPanelBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((CultivationDayEntryPanelBase)(this)).u_ComTxt_BirthdayTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BirthdayTextMeshProUGUI")));
			((CultivationDayEntryPanelBase)(this)).u_ComTxt_NumeratorTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumeratorTextMeshProUGUI")));
			((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_0YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Condition_0YIUIPrefabSlot")));
			((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Condition_1YIUIPrefabSlot")));
			((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Condition_2YIUIPrefabSlot")));
			((CultivationDayEntryPanelBase)(this)).u_ComTxt_NumeratorTextRolling = (TextRolling)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextRolling>((string)("u_ComTxt_NumeratorTextRolling")));
			((CultivationDayEntryPanelBase)(this)).u_ComUI_CultivationDayEntryUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUI_CultivationDayEntryUIStateBinder")));
			((CultivationDayEntryPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CultivationDayEntryPanelBase)(this)).u_ComContainer_DayAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComContainer_DayAnimator")));
			((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_1 = (CultivationDayEntryCondition)(YIUIFactory.InstantiateResetToFullScreen<CultivationDayEntryCondition>((RectTransform)(((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_0YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICultivationDayEntryCondition_1"), (UIBase)(((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_1));
			((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_0YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_1;
			((UIBase)(((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_1)).SetState((StateBindTreeNode)(((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_0YIUIPrefabSlot.StateBindTreeNode));
			((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_2 = (CultivationDayEntryCondition)(YIUIFactory.InstantiateResetToFullScreen<CultivationDayEntryCondition>((RectTransform)(((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICultivationDayEntryCondition_2"), (UIBase)(((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_2));
			((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_1YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_2;
			((UIBase)(((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_2)).SetState((StateBindTreeNode)(((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_1YIUIPrefabSlot.StateBindTreeNode));
			((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_3 = (CultivationDayEntryCondition)(YIUIFactory.InstantiateResetToFullScreen<CultivationDayEntryCondition>((RectTransform)(((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICultivationDayEntryCondition_3"), (UIBase)(((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_3));
			((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_2YIUIPrefabSlot.rumTimeChildUIBase = ((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_3;
			((UIBase)(((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_3)).SetState((StateBindTreeNode)(((CultivationDayEntryPanelBase)(this)).u_ComSlot_Condition_2YIUIPrefabSlot.StateBindTreeNode));
			((CultivationDayEntryPanelBase)(this)).CultivationDayEntryConditionList = (List<CultivationDayEntryCondition>)(new List<CultivationDayEntryCondition>(3)
			{
				((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_1,
				((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_2,
				((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateWeather(EWeather stateEnum)
		{
			((UIStateBinder)(((CultivationDayEntryPanelBase)(this)).u_ComUI_CultivationDayEntryUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
