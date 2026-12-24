namespace VGame.YIUI.Settings
{
	public abstract class SettingsSliderItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "SettingsSliderItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/SettingsSliderItem.prefab";

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSlider_OperateSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((SettingsSliderItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((SettingsSliderItemBase)(this)).u_ComSlider_OperateSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSlider_OperateSlider")));
			((SettingsSliderItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
