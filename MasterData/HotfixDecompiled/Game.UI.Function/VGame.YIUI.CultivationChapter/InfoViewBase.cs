namespace VGame.YIUI.CultivationChapter
{
	public abstract class InfoViewBase : BaseView
	{
		public const string PkgName = "CultivationChapter";

		public const string ResName = "InfoView";

		public const string ResLoadPath = "VGameUI/CultivationChapter/Prefabs/InfoView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)(0);

		public TextMeshProUGUI u_ComText_DayPrevTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComConditionItem0UIStateBinder { get; private set; }

		public UIStateBinder u_ComConditionItem1UIStateBinder { get; private set; }

		public UIStateBinder u_ComConditionItem2UIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComText_Condition0TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Condition1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Condition2TextMeshProUGUI { get; private set; }

		public Animator u_ComContainer_InfoTipsAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((InfoViewBase)(this)).u_ComText_DayPrevTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DayPrevTextMeshProUGUI")));
			((InfoViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((InfoViewBase)(this)).u_ComConditionItem0UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComConditionItem0UIStateBinder")));
			((InfoViewBase)(this)).u_ComConditionItem1UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComConditionItem1UIStateBinder")));
			((InfoViewBase)(this)).u_ComConditionItem2UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComConditionItem2UIStateBinder")));
			((InfoViewBase)(this)).u_ComText_Condition0TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Condition0TextMeshProUGUI")));
			((InfoViewBase)(this)).u_ComText_Condition1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Condition1TextMeshProUGUI")));
			((InfoViewBase)(this)).u_ComText_Condition2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Condition2TextMeshProUGUI")));
			((InfoViewBase)(this)).u_ComContainer_InfoTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComContainer_InfoTipsAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
