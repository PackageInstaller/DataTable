namespace VGame.YIUI.CultivationSurvey
{
	public abstract class TargetTaskItemBase : BaseComponent
	{
		public enum EClueStates
		{
			Normal,
			Finished
		}

		public const string PkgName = "CultivationSurvey";

		public const string ResName = "TargetTaskItem";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/TargetTaskItem.prefab";

		public UIStateBinder u_ComClueStates { get; private set; }

		public UIAnimationAdapter u_ComTargetTaskItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_CompletedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ClueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIDataValueBool u_DataFinished { get; private set; }

		protected sealed override void UIBind()
		{
			((TargetTaskItemBase)(this)).u_ComClueStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComClueStates")));
			((TargetTaskItemBase)(this)).u_ComTargetTaskItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTargetTaskItemUIAnimationAdapter")));
			((TargetTaskItemBase)(this)).u_ComImg_CompletedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_CompletedRectTransform")));
			((TargetTaskItemBase)(this)).u_ComTxt_ClueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ClueTextMeshProUGUI")));
			((TargetTaskItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((TargetTaskItemBase)(this)).u_DataFinished = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataFinished")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateClueStates(EClueStates stateEnum)
		{
			((UIStateBinder)(((TargetTaskItemBase)(this)).u_ComClueStates)).ApplyState(((int)stateEnum));
		}
	}
}
