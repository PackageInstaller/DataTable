namespace VGame.YIUI.Common
{
	public abstract class Panel_ExpBarBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Panel_ExpBar";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Panel_ExpBar.prefab";

		public UnityEngine.UI.Slider u_ComExpSlider_EmptySlider { get; private set; }

		public UnityEngine.UI.Slider u_ComExpSliderSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Value_EmptyTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Panel_ExpBarBase)(this)).u_ComExpSlider_EmptySlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComExpSlider_EmptySlider")));
			((Panel_ExpBarBase)(this)).u_ComExpSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComExpSliderSlider")));
			((Panel_ExpBarBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Panel_ExpBarBase)(this)).u_ComTxt_Value_EmptyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Value_EmptyTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
