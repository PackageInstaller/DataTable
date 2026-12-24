namespace VGame.YIUI.CalendarInterface
{
	public abstract class GameProgressItemBase : BaseComponent
	{
		public enum Eu_ComGameProgressItemUIStateBinder
		{
			Nomal,
			Special
		}

		public const string PkgName = "CalendarInterface";

		public const string ResName = "GameProgressItem";

		public const string ResLoadPath = "VGameUI/CalendarInterface/Prefabs/DependentRes/Item/GameProgressItem.prefab";

		public UIStateBinder u_ComGameProgressItemUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComGameProgressTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCompletedRectTransform { get; private set; }

		public RectTransform u_ComUnfinishedRectTransform { get; private set; }

		public RectTransform u_ComCurrentRectTransform { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public RectTransform u_ComArrowRectTransform { get; private set; }

		public RectTransform u_ComArrowNomalRectTransform { get; private set; }

		public RectTransform u_ComArrowSpeicialRectTransform { get; private set; }

		public RectTransform u_ComTapsRectTransform { get; private set; }

		public RectTransform u_ComWinRectTransform { get; private set; }

		public RectTransform u_ComLoseRectTransform { get; private set; }

		public RectTransform u_ComCurrentRectTransform_1 { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLockRectTransform { get; private set; }

		public UIDataValueString u_DataRound_Name { get; private set; }

		public UIDataValueString u_DataCompetition_Type { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((GameProgressItemBase)(this)).u_ComGameProgressItemUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGameProgressItemUIStateBinder")));
			((GameProgressItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((GameProgressItemBase)(this)).u_ComGameProgressTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComGameProgressTxtTextMeshProUGUI")));
			((GameProgressItemBase)(this)).u_ComCompletedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCompletedRectTransform")));
			((GameProgressItemBase)(this)).u_ComUnfinishedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUnfinishedRectTransform")));
			((GameProgressItemBase)(this)).u_ComCurrentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCurrentRectTransform")));
			((GameProgressItemBase)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((GameProgressItemBase)(this)).u_ComArrowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowRectTransform")));
			((GameProgressItemBase)(this)).u_ComArrowNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowNomalRectTransform")));
			((GameProgressItemBase)(this)).u_ComArrowSpeicialRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowSpeicialRectTransform")));
			((GameProgressItemBase)(this)).u_ComTapsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTapsRectTransform")));
			((GameProgressItemBase)(this)).u_ComWinRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComWinRectTransform")));
			((GameProgressItemBase)(this)).u_ComLoseRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoseRectTransform")));
			((GameProgressItemBase)(this)).u_ComCurrentRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCurrentRectTransform_1")));
			((GameProgressItemBase)(this)).u_ComTxtTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI_1")));
			((GameProgressItemBase)(this)).u_ComTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsRectTransform")));
			((GameProgressItemBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((GameProgressItemBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((GameProgressItemBase)(this)).u_DataRound_Name = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataRound_Name")));
			((GameProgressItemBase)(this)).u_DataCompetition_Type = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataCompetition_Type")));
			((GameProgressItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((GameProgressItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((GameProgressItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((GameProgressItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((GameProgressItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateu_ComGameProgressItemUIStateBinder(Eu_ComGameProgressItemUIStateBinder stateEnum)
		{
			((UIStateBinder)(((GameProgressItemBase)(this)).u_ComGameProgressItemUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
