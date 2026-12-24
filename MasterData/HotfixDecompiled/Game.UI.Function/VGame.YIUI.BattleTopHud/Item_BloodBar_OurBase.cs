namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_BloodBar_OurBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_BloodBar_Our";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_BloodBar_Our.prefab";

		public Image u_ComImg_ShieldImage { get; private set; }

		public RectTransform u_ComImg_BloodRectTransform { get; private set; }

		public Animator u_ComItem_BloodBar_OurAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_BloodValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_IndicatorRectTransform { get; private set; }

		public UIStateBinder u_ComBloodPos { get; private set; }

		public TextMeshProUGUI u_ComTxt_ShieldValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_IndicatorRectTransform_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ShieldImage")));
			((Item_BloodBar_OurBase)(this)).u_ComImg_BloodRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BloodRectTransform")));
			((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_BloodBar_OurAnimator")));
			((Item_BloodBar_OurBase)(this)).u_ComTxt_DecoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI")));
			((Item_BloodBar_OurBase)(this)).u_ComTxt_DecoTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI_1")));
			((Item_BloodBar_OurBase)(this)).u_ComTxt_BloodValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BloodValueTextMeshProUGUI")));
			((Item_BloodBar_OurBase)(this)).u_ComImg_IndicatorRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_IndicatorRectTransform")));
			((Item_BloodBar_OurBase)(this)).u_ComBloodPos = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBloodPos")));
			((Item_BloodBar_OurBase)(this)).u_ComTxt_ShieldValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ShieldValueTextMeshProUGUI")));
			((Item_BloodBar_OurBase)(this)).u_ComImg_IndicatorRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_IndicatorRectTransform_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
