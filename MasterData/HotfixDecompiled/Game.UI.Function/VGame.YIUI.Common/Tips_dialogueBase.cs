namespace VGame.YIUI.Common
{
	public abstract class Tips_dialogueBase : BaseComponent
	{
		public enum EFlipState
		{
			BlueTeam,
			RedTeam
		}

		public enum ETextColor
		{
			White,
			Blue
		}

		public const string PkgName = "Common";

		public const string ResName = "Tips_dialogue";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Tips_dialogue.prefab";

		public UIStateBinder u_ComFlipState { get; private set; }

		public UIStateBinder u_ComTextColor { get; private set; }

		public UIAnimationAdapter u_ComTips_dialogueUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_dialogueBase)(this)).u_ComFlipState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComFlipState")));
			((Tips_dialogueBase)(this)).u_ComTextColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTextColor")));
			((Tips_dialogueBase)(this)).u_ComTips_dialogueUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTips_dialogueUIAnimationAdapter")));
			((Tips_dialogueBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateFlipState(EFlipState stateEnum)
		{
			((UIStateBinder)(((Tips_dialogueBase)(this)).u_ComFlipState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTextColor(ETextColor stateEnum)
		{
			((UIStateBinder)(((Tips_dialogueBase)(this)).u_ComTextColor)).ApplyState(((int)stateEnum));
		}
	}
}
