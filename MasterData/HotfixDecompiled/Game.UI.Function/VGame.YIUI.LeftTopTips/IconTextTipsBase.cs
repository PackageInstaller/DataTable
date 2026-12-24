namespace VGame.YIUI.LeftTopTips
{
	public abstract class IconTextTipsBase : BaseComponent
	{
		public enum ELeftTopTipsStatus
		{
			Normal,
			YellowBG,
			Grey
		}

		public const string PkgName = "LeftTopTips";

		public const string ResName = "IconTextTips";

		public const string ResLoadPath = "VGameUI/LeftTopTips/Prefabs/DependentRes/IconTextTips.prefab";

		public Image u_ComIconImage { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI { get; private set; }

		public Animator u_ComIconTextTipsAnimator { get; private set; }

		public UIStateBinder u_ComLeftTopTipsStatus { get; private set; }

		public Image u_ComIconMaskImage { get; private set; }

		public Image u_ComIconRightTopImage { get; private set; }

		protected sealed override void UIBind()
		{
			((IconTextTipsBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((IconTextTipsBase)(this)).u_ComTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI")));
			((IconTextTipsBase)(this)).u_ComIconTextTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComIconTextTipsAnimator")));
			((IconTextTipsBase)(this)).u_ComLeftTopTipsStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLeftTopTipsStatus")));
			((IconTextTipsBase)(this)).u_ComIconMaskImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconMaskImage")));
			((IconTextTipsBase)(this)).u_ComIconRightTopImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconRightTopImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateLeftTopTipsStatus(ELeftTopTipsStatus stateEnum)
		{
			((UIStateBinder)(((IconTextTipsBase)(this)).u_ComLeftTopTipsStatus)).ApplyState(((int)stateEnum));
		}
	}
}
