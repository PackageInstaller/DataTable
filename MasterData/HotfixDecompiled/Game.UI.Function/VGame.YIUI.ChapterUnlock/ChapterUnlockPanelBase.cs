namespace VGame.YIUI.ChapterUnlock
{
	public abstract class ChapterUnlockPanelBase : BasePanel
	{
		public const string PkgName = "ChapterUnlock";

		public const string ResName = "ChapterUnlockPanel";

		public const string ResLoadPath = "VGameUI/ChapterUnlock/Prefabs/ChapterUnlockPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComChapterUnlockPanelUIAnimationAdapter { get; private set; }

		public Image u_ComImg_PictureImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public Btn_Common_Mid u_UIBtn_Confirm { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((ChapterUnlockPanelBase)(this)).u_ComChapterUnlockPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComChapterUnlockPanelUIAnimationAdapter")));
			((ChapterUnlockPanelBase)(this)).u_ComImg_PictureImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PictureImage")));
			((ChapterUnlockPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((ChapterUnlockPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((ChapterUnlockPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((ChapterUnlockPanelBase)(this)).u_UIBtn_Confirm = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Confirm")));
			((ChapterUnlockPanelBase)(this)).u_UIBtn_Common_Mid = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Common_Mid")));
			((ChapterUnlockPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((ChapterUnlockPanelBase)(this)).u_UIBtn_Confirm,
				((ChapterUnlockPanelBase)(this)).u_UIBtn_Common_Mid
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
