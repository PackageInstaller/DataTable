namespace VGame.YIUI.Phone
{
	public abstract class ChatOptionItemBase : BaseComponent
	{
		public enum EOptionStates
		{
			Normal,
			Selected,
			NeverChosen,
			CanNotChoose
		}

		public const string PkgName = "Phone";

		public const string ResName = "ChatOptionItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatOptionItem.prefab";

		public UIAnimationAdapter u_ComChatOptionItemUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComOptionStates { get; private set; }

		public TextMeshProUGUI u_ComTxtOptionTextMeshProUGUI { get; private set; }

		public Toggle u_ComBtnSelectToggle { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatOptionItemBase)(this)).u_ComChatOptionItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComChatOptionItemUIAnimationAdapter")));
			((ChatOptionItemBase)(this)).u_ComOptionStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComOptionStates")));
			((ChatOptionItemBase)(this)).u_ComTxtOptionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtOptionTextMeshProUGUI")));
			((ChatOptionItemBase)(this)).u_ComBtnSelectToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComBtnSelectToggle")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateOptionStates(EOptionStates stateEnum)
		{
			((UIStateBinder)(((ChatOptionItemBase)(this)).u_ComOptionStates)).ApplyState(((int)stateEnum));
		}
	}
}
