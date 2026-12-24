namespace VGame.YIUI.CultivationScheduleWatch
{
	public abstract class CultivationWatchPressureItemBase : BaseComponent
	{
		public const string PkgName = "CultivationScheduleWatch";

		public const string ResName = "CultivationWatchPressureItem";

		public const string ResLoadPath = "VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchPressureItem.prefab";

		public Image u_ComImg_AvatarImage { get; private set; }

		public TextMeshProUGUI u_ComText_PressureTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationWatchPressureItemBase)(this)).u_ComImg_AvatarImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_AvatarImage")));
			((CultivationWatchPressureItemBase)(this)).u_ComText_PressureTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_PressureTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
