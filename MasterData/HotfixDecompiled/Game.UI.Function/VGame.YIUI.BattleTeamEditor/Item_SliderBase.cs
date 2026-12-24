namespace VGame.YIUI.BattleTeamEditor
{
	public abstract class Item_SliderBase : BaseComponent
	{
		public const string PkgName = "BattleTeamEditor";

		public const string ResName = "Item_Slider";

		public const string ResLoadPath = "VGameUI/BattleTeamEditor/Prefabs/DependentRes/Item/Item_Slider.prefab";

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public Image u_ComFillImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_1TextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_SliderUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SliderBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Item_SliderBase)(this)).u_ComFillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComFillImage")));
			((Item_SliderBase)(this)).u_ComTxt_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_1TextMeshProUGUI")));
			((Item_SliderBase)(this)).u_ComItem_SliderUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_SliderUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
