namespace VGame.YIUI.CommonConsumePopup
{
	public abstract class CommonConsumePopupPanelBase : BasePanel
	{
		public const string PkgName = "CommonConsumePopup";

		public const string ResName = "CommonConsumePopupPanel";

		public const string ResLoadPath = "VGameUI/CommonConsumePopup/Prefabs/CommonConsumePopupPanel.prefab";

		public static string Item_CheckBoxPath = "VGameUI/Common/Prefabs/Item/Item_CheckBox.prefab";

		public static string Btn_Common_PopupPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Popup.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComCommonConsumePopupPanelUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGroup_ExtraContent { get; private set; }

		public TextMeshProUGUI u_ComTxt_ExtraContent { get; private set; }

		public VGame.YIUI.Common.CommonPopup u_UICommonPopup { get; private set; }

		public Item_CommonItem_1_Big u_UIItem_CommonItem_1_Big { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_CheckBoxPath);
			lstRes.Add(Btn_Common_PopupPath);
		}

		protected sealed override void UIBind()
		{
			((CommonConsumePopupPanelBase)(this)).u_ComCommonConsumePopupPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonConsumePopupPanelUIAnimationAdapter")));
			((CommonConsumePopupPanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((CommonConsumePopupPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((CommonConsumePopupPanelBase)(this)).u_ComGroup_ExtraContent = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGroup_ExtraContent")));
			((CommonConsumePopupPanelBase)(this)).u_ComTxt_ExtraContent = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ExtraContent")));
			((CommonConsumePopupPanelBase)(this)).u_UICommonPopup = (CommonPopup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonPopup>((string)("CommonPopup")));
			((CommonConsumePopupPanelBase)(this)).u_UIItem_CommonItem_1_Big = (Item_CommonItem_1_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1_Big>((string)("Item_CommonItem_1_Big")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
