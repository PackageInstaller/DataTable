namespace VGame.YIUI.CultivationSurvey
{
	public abstract class CultivationSurveyItemBase : BaseComponent
	{
		public enum ETaskState
		{
			Lock,
			unLcok_CannotDo,
			unLcok_CanDo,
			Completed
		}

		public const string PkgName = "CultivationSurvey";

		public const string ResName = "CultivationSurveyItem";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/CultivationSurveyItem.prefab";

		public UIStateBinder u_ComTaskState { get; private set; }

		public UIAnimationAdapter u_ComCultivationSurveyItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComSectionsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComIcon_InvestigateRectTransform { get; private set; }

		public RectTransform u_ComIcon_ExpiredRectTransform { get; private set; }

		public TextMeshProUGUI u_ComStatusTextMeshProUGUI { get; private set; }

		public SectionItem u_UISectionItem { get; private set; }

		public SectionItem u_UISectionItem_1 { get; private set; }

		public SectionItem u_UISectionItem_2 { get; private set; }

		public SectionItem u_UISectionItem_3 { get; private set; }

		public List<SectionItem> SectionItemList { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSurveyItemBase)(this)).u_ComTaskState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTaskState")));
			((CultivationSurveyItemBase)(this)).u_ComCultivationSurveyItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSurveyItemUIAnimationAdapter")));
			((CultivationSurveyItemBase)(this)).u_ComSectionsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSectionsRectTransform")));
			((CultivationSurveyItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CultivationSurveyItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((CultivationSurveyItemBase)(this)).u_ComIcon_InvestigateRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_InvestigateRectTransform")));
			((CultivationSurveyItemBase)(this)).u_ComIcon_ExpiredRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_ExpiredRectTransform")));
			((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStatusTextMeshProUGUI")));
			((CultivationSurveyItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((CultivationSurveyItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSurveyItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((CultivationSurveyItemBase)(this)).u_UISectionItem = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem")));
			((CultivationSurveyItemBase)(this)).u_UISectionItem_1 = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem_1")));
			((CultivationSurveyItemBase)(this)).u_UISectionItem_2 = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem_2")));
			((CultivationSurveyItemBase)(this)).u_UISectionItem_3 = (SectionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SectionItem>((string)("SectionItem_3")));
			((CultivationSurveyItemBase)(this)).SectionItemList = (List<SectionItem>)(new List<SectionItem>(4)
			{
				((CultivationSurveyItemBase)(this)).u_UISectionItem,
				((CultivationSurveyItemBase)(this)).u_UISectionItem_1,
				((CultivationSurveyItemBase)(this)).u_UISectionItem_2,
				((CultivationSurveyItemBase)(this)).u_UISectionItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationSurveyItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((CultivationSurveyItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateTaskState(ETaskState stateEnum)
		{
			((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState(((int)stateEnum));
		}
	}
}
