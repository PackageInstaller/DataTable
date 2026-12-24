namespace VGame.YIUI.CultivationScheduleWatch
{
	public abstract class CultivationWatchTitleItemBase : BaseComponent
	{
		public const string PkgName = "CultivationScheduleWatch";

		public const string ResName = "CultivationWatchTitleItem";

		public const string ResLoadPath = "VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchTitleItem.prefab";

		public Image u_ComImg_NormalBgImage { get; private set; }

		public Image u_ComImg_ExtraBgImage { get; private set; }

		public TextMeshProUGUI u_ComText_TitleTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationWatchTitleItemBase)(this)).u_ComImg_NormalBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_NormalBgImage")));
			((CultivationWatchTitleItemBase)(this)).u_ComImg_ExtraBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ExtraBgImage")));
			((CultivationWatchTitleItemBase)(this)).u_ComText_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TitleTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
