namespace VGame.YIUI.CultivationScheduleWatch
{
	public abstract class CultivationWatchTeamItemBase : BaseComponent
	{
		public const string PkgName = "CultivationScheduleWatch";

		public const string ResName = "CultivationWatchTeamItem";

		public const string ResLoadPath = "VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchTeamItem.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Image u_ComBg_ItemImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComPanel_TagRectTransform { get; private set; }

		public Animator u_ComCultivationWatchTeamItemAnimator { get; private set; }

		public UIStateBinder u_ComCultivationWatchTeamItemUIStateBinder { get; private set; }

		public UIDataValueInt u_DataExtra { get; private set; }

		public UIDataValueInt u_DataType { get; private set; }

		public CultivationAttributeGrowthItem u_UICommonGrowthItem { get; private set; }

		public HeadSmallItem u_UIHeadSmallItem { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationWatchTeamItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CultivationWatchTeamItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((CultivationWatchTeamItemBase)(this)).u_ComBg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_ItemImage")));
			((CultivationWatchTeamItemBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((CultivationWatchTeamItemBase)(this)).u_ComPanel_TagRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_TagRectTransform")));
			((CultivationWatchTeamItemBase)(this)).u_ComCultivationWatchTeamItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationWatchTeamItemAnimator")));
			((CultivationWatchTeamItemBase)(this)).u_ComCultivationWatchTeamItemUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCultivationWatchTeamItemUIStateBinder")));
			((CultivationWatchTeamItemBase)(this)).u_DataExtra = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataExtra")));
			((CultivationWatchTeamItemBase)(this)).u_DataType = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataType")));
			((CultivationWatchTeamItemBase)(this)).u_UICommonGrowthItem = (CultivationAttributeGrowthItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttributeGrowthItem>((string)("CommonGrowthItem")));
			((CultivationWatchTeamItemBase)(this)).u_UIHeadSmallItem = (HeadSmallItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<HeadSmallItem>((string)("HeadSmallItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
