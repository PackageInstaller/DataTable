namespace VGame.YIUI.Common
{
	public abstract class CommonPopup_SmallContentBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "CommonPopup_SmallContent";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/CommonPopup_SmallContent.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_2YIUIPrefabSlot { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_1 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_2 { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		protected sealed override void UIBind()
		{
			((CommonPopup_SmallContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CommonPopup_SmallContentBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI")));
			((CommonPopup_SmallContentBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_1YIUIPrefabSlot")));
			((CommonPopup_SmallContentBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_2YIUIPrefabSlot")));
			((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_1 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((CommonPopup_SmallContentBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_1"), (UIBase)(((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_1));
			((CommonPopup_SmallContentBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_1;
			((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_2 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((CommonPopup_SmallContentBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_2"), (UIBase)(((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_2));
			((CommonPopup_SmallContentBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot.rumTimeChildUIBase = ((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_2;
			((CommonPopup_SmallContentBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_1,
				((CommonPopup_SmallContentBase)(this)).u_UIBtn_Common_Mid_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
