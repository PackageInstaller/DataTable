namespace VGame.YIUI.Pad
{
	public abstract class Node_BottomBase : BaseComponent
	{
		public const string PkgName = "Pad";

		public const string ResName = "Node_Bottom";

		public const string ResLoadPath = "VGameUI/Pad/Prefabs/DependentRes/Item/Node_Bottom.prefab";

		public TextMeshProUGUI u_ComTxt_MainTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CollectTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LikeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI { get; private set; }

		public Animator u_ComBtn_LikeAnimator { get; private set; }

		public Animator u_ComBtn_CollectAnimator { get; private set; }

		public UIButton u_ComBtn_LikeYIUIButton { get; private set; }

		public UIStateBinder u_ComBottomState { get; private set; }

		public UIButton u_ComBtn_CommentUIButton { get; private set; }

		public UIButton u_ComBtn_CollectYIUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Node_BottomBase)(this)).u_ComTxt_MainTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MainTitleTextMeshProUGUI")));
			((Node_BottomBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Node_BottomBase)(this)).u_ComTxt_CollectTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CollectTextMeshProUGUI")));
			((Node_BottomBase)(this)).u_ComTxt_LikeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LikeTextMeshProUGUI")));
			((Node_BottomBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI")));
			((Node_BottomBase)(this)).u_ComBtn_LikeAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_LikeAnimator")));
			((Node_BottomBase)(this)).u_ComBtn_CollectAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_CollectAnimator")));
			((Node_BottomBase)(this)).u_ComBtn_LikeYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_LikeYIUIButton")));
			((Node_BottomBase)(this)).u_ComBottomState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBottomState")));
			((Node_BottomBase)(this)).u_ComBtn_CommentUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CommentUIButton")));
			((Node_BottomBase)(this)).u_ComBtn_CollectYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CollectYIUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
