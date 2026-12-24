namespace VGame.YIUI.Common
{
	public abstract class PowerProgress20Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "PowerProgress20";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/PowerProgress20.prefab";

		public Image u_ComImg_BgImage { get; private set; }

		public Image u_ComImg_Power_ShadowImage { get; private set; }

		public Image u_ComImg_PowerLevel_OverloadImage { get; private set; }

		public Image u_ComImg_PowerLevel_ReduceImage { get; private set; }

		public Image u_ComImg_PowerLevelImage { get; private set; }

		protected sealed override void UIBind()
		{
			((PowerProgress20Base)(this)).u_ComImg_BgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_BgImage")));
			((PowerProgress20Base)(this)).u_ComImg_Power_ShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Power_ShadowImage")));
			((PowerProgress20Base)(this)).u_ComImg_PowerLevel_OverloadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_OverloadImage")));
			((PowerProgress20Base)(this)).u_ComImg_PowerLevel_ReduceImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_ReduceImage")));
			((PowerProgress20Base)(this)).u_ComImg_PowerLevelImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevelImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
