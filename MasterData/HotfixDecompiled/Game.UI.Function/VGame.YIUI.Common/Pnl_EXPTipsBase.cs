namespace VGame.YIUI.Common
{
	public abstract class Pnl_EXPTipsBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Pnl_EXPTips";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Pnl_EXPTips.prefab";

		public Animator u_ComPnl_EXPTipsAnimator { get; private set; }

		public UIButton u_ComRT_DetailUIButton { get; private set; }

		public RectTransform u_ComImgRectTransform { get; private set; }

		public TextMeshProUGUI u_ComW_HoldOnDescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_HoldOnTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComExtraContentRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Pnl_EXPTipsBase)(this)).u_ComPnl_EXPTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_EXPTipsAnimator")));
			((Pnl_EXPTipsBase)(this)).u_ComRT_DetailUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComRT_DetailUIButton")));
			((Pnl_EXPTipsBase)(this)).u_ComImgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgRectTransform")));
			((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnDescTextMeshProUGUI")));
			((Pnl_EXPTipsBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnTitleTextMeshProUGUI")));
			((Pnl_EXPTipsBase)(this)).u_ComExtraContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComExtraContentRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
