namespace VGame.YIUI.CultivationDayEntry
{
	public abstract class CultivationDayEntryConditionBase : BaseComponent
	{
		public enum EComplianceStatus
		{
			State0_Nomal,
			State1_Achieved,
			State2_NotAchieved
		}

		public const string PkgName = "CultivationDayEntry";

		public const string ResName = "CultivationDayEntryCondition";

		public const string ResLoadPath = "VGameUI/CultivationDayEntry/Prefabs/Item/CultivationDayEntryCondition.prefab";

		public RectTransform u_ComImg_CompleteMarkRectTransform { get; private set; }

		public RectTransform u_ComImg_NotAchievedRectTransform { get; private set; }

		public RectTransform u_ComImg_PointRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_ConditionTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComComplianceStatus { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationDayEntryConditionBase)(this)).u_ComImg_CompleteMarkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_CompleteMarkRectTransform")));
			((CultivationDayEntryConditionBase)(this)).u_ComImg_NotAchievedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_NotAchievedRectTransform")));
			((CultivationDayEntryConditionBase)(this)).u_ComImg_PointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_PointRectTransform")));
			((CultivationDayEntryConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ConditionTextMeshProUGUI")));
			((CultivationDayEntryConditionBase)(this)).u_ComComplianceStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComComplianceStatus")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStateComplianceStatus(EComplianceStatus stateEnum)
		{
			((UIStateBinder)(((CultivationDayEntryConditionBase)(this)).u_ComComplianceStatus)).ApplyState(((int)stateEnum));
		}
	}
}
