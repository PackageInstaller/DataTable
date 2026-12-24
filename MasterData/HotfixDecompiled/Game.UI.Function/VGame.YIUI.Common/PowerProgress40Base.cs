namespace VGame.YIUI.Common
{
	public abstract class PowerProgress40Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "PowerProgress40";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/PowerProgress40.prefab";

		public Image u_ComImg_Bg_TopImage { get; private set; }

		public Image u_ComImg_Bg_BttomImage { get; private set; }

		public Image u_ComImg_Power_Shadow_TopImage { get; private set; }

		public Image u_ComImg_Power_Shadow_BttomImage { get; private set; }

		public Image u_ComImg_PowerLevel_Overload_TopImage { get; private set; }

		public Image u_ComImg_PowerLevel_Overload_BttomImage { get; private set; }

		public Image u_ComImg_PowerLevel_Reduce_TopImage { get; private set; }

		public Image u_ComImg_PowerLevel_TopImage { get; private set; }

		public Image u_ComImg_PowerLevel_Reduce_BttomImage { get; private set; }

		public Image u_ComImg_PowerLevel_BttomImage { get; private set; }

		protected sealed override void UIBind()
		{
			((PowerProgress40Base)(this)).u_ComImg_Bg_TopImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Bg_TopImage")));
			((PowerProgress40Base)(this)).u_ComImg_Bg_BttomImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Bg_BttomImage")));
			((PowerProgress40Base)(this)).u_ComImg_Power_Shadow_TopImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Power_Shadow_TopImage")));
			((PowerProgress40Base)(this)).u_ComImg_Power_Shadow_BttomImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Power_Shadow_BttomImage")));
			((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Overload_TopImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_Overload_TopImage")));
			((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Overload_BttomImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_Overload_BttomImage")));
			((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Reduce_TopImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_Reduce_TopImage")));
			((PowerProgress40Base)(this)).u_ComImg_PowerLevel_TopImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_TopImage")));
			((PowerProgress40Base)(this)).u_ComImg_PowerLevel_Reduce_BttomImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_Reduce_BttomImage")));
			((PowerProgress40Base)(this)).u_ComImg_PowerLevel_BttomImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PowerLevel_BttomImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
