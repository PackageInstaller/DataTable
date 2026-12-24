namespace VGame.YIUI.CultivationScheduleWatch
{
	public abstract class CultivationWatchAttributeGradeItemBase : BaseComponent
	{
		public const string PkgName = "CultivationScheduleWatch";

		public const string ResName = "CultivationWatchAttributeGradeItem";

		public const string ResLoadPath = "VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchAttributeGradeItem.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Image u_ComBg_ItemImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComPanel_TagRectTransform { get; private set; }

		public Animator u_ComCultivationWatchAttributeGradeItemAnimator { get; private set; }

		public UIDataValueInt u_DataExtra { get; private set; }

		public CultivationAttributeGrowthItem u_UICommonGrowthItem { get; private set; }

		public HeadSmallItem u_UIHeadSmallItem { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationWatchAttributeGradeItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_ComBg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_ItemImage")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_ComPanel_TagRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_TagRectTransform")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_ComCultivationWatchAttributeGradeItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationWatchAttributeGradeItemAnimator")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_DataExtra = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataExtra")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_UICommonGrowthItem = (CultivationAttributeGrowthItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttributeGrowthItem>((string)("CommonGrowthItem")));
			((CultivationWatchAttributeGradeItemBase)(this)).u_UIHeadSmallItem = (HeadSmallItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<HeadSmallItem>((string)("HeadSmallItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
