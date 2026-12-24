namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_StoryShowViewBase : BaseView
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_StoryShowView";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlement_StoryShowView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public Animator u_ComCultivationSettlement_ScreenShowViewAnimator { get; private set; }

		public RectTransform u_ComWinMaskRectTransform { get; private set; }

		public RectTransform u_ComLoseMaskRectTransform { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_RankingTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamTextMeshProUGUI { get; private set; }

		public RawImage u_ComImg_MemoryCardRawImage { get; private set; }

		public RectTransform u_ComMaskRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComCultivationSettlement_ScreenShowViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationSettlement_ScreenShowViewAnimator")));
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComWinMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComWinMaskRectTransform")));
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComLoseMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoseMaskRectTransform")));
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComTxt_RankingTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RankingTextMeshProUGUI")));
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComTxt_TeamTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamTextMeshProUGUI")));
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComImg_MemoryCardRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_MemoryCardRawImage")));
			((CultivationSettlement_StoryShowViewBase)(this)).u_ComMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
