namespace VGame.YIUI.Common
{
	public abstract class Popup_CommonContent_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Popup_CommonContent_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Popup_CommonContent_1.prefab";

		public RectTransform u_ComBtn_CloseRectTransform { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_2YIUIPrefabSlot { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_1 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_2 { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		protected sealed override void UIBind()
		{
			((Popup_CommonContent_1Base)(this)).u_ComBtn_CloseRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_CloseRectTransform")));
			((Popup_CommonContent_1Base)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((Popup_CommonContent_1Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Popup_CommonContent_1Base)(this)).u_ComSlot_Btn_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_1YIUIPrefabSlot")));
			((Popup_CommonContent_1Base)(this)).u_ComSlot_Btn_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_2YIUIPrefabSlot")));
			((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((Popup_CommonContent_1Base)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_1"), (UIBase)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1));
			((Popup_CommonContent_1Base)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rumTimeChildUIBase = ((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1;
			((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((Popup_CommonContent_1Base)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_2"), (UIBase)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2));
			((Popup_CommonContent_1Base)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rumTimeChildUIBase = ((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2;
			((Popup_CommonContent_1Base)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1,
				((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
