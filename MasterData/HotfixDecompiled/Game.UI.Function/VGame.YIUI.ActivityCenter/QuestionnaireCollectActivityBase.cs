namespace VGame.YIUI.ActivityCenter
{
	public abstract class QuestionnaireCollectActivityBase : BaseComponent
	{
		public enum EClaimStatus
		{
			Normal,
			Claim,
			Claimed
		}

		public enum ETimeColor
		{
			White,
			Red
		}

		public enum Etype
		{
			Yellow,
			White,
			Gray,
			Black
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "QuestionnaireCollectActivity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/QuestionnaireCollectActivity.prefab";

		public UIAnimationAdapter u_ComQuestionnaireCollectActivityUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public UIStateBinder u_ComTimeColor { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CountdownTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComQuestionnaireState { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid { get; private set; }

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big { get; private set; }

		protected sealed override void UIBind()
		{
			((QuestionnaireCollectActivityBase)(this)).u_ComQuestionnaireCollectActivityUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComQuestionnaireCollectActivityUIAnimationAdapter")));
			((QuestionnaireCollectActivityBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((QuestionnaireCollectActivityBase)(this)).u_ComTimeColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTimeColor")));
			((QuestionnaireCollectActivityBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((QuestionnaireCollectActivityBase)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
			((QuestionnaireCollectActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CountdownTextMeshProUGUI")));
			((QuestionnaireCollectActivityBase)(this)).u_ComQuestionnaireState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComQuestionnaireState")));
			((QuestionnaireCollectActivityBase)(this)).u_UIBtn_Common_Mid = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Common_Mid")));
			((QuestionnaireCollectActivityBase)(this)).u_UIItem_CommonItem_1_Big = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateClaimStatus(EClaimStatus stateEnum)
		{
			((UIStateBinder)(((QuestionnaireCollectActivityBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTimeColor(ETimeColor stateEnum)
		{
			((UIStateBinder)(((QuestionnaireCollectActivityBase)(this)).u_ComTimeColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((QuestionnaireCollectActivityBase)(this)).u_ComQuestionnaireState)).ApplyState(((int)stateEnum));
		}
	}
}
