namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_CharacterFavorItemBase : BaseComponent
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_CharacterFavorItem";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_CharacterFavorItem.prefab";

		public UIAnimationAdapter u_ComCultivationSettlement_CharacterFavorItemUIAnimationAdapter { get; private set; }

		public RawImage u_ComHeaderImage { get; private set; }

		public RectTransform u_ComTeamBGRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLevelUpgradeRectTransform { get; private set; }

		public UnityEngine.UI.Slider u_ComExpSliderSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIDataValueInt u_DataLevelText { get; private set; }

		public UIDataValueString u_DataExpText { get; private set; }

		public UIDataValueString u_DataTeamText { get; private set; }

		public UIDataValueBool u_DataShowLevelUpgrade { get; private set; }

		public UIDataValueBool u_DataShowTeamBG { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComCultivationSettlement_CharacterFavorItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSettlement_CharacterFavorItemUIAnimationAdapter")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComHeaderImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComHeaderImage")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTeamBGRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTeamBGRectTransform")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComLevelUpgradeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLevelUpgradeRectTransform")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComExpSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComExpSliderSlider")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataLevelText = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataLevelText")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataExpText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataExpText")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataTeamText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTeamText")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataShowLevelUpgrade = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataShowLevelUpgrade")));
			((CultivationSettlement_CharacterFavorItemBase)(this)).u_DataShowTeamBG = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataShowTeamBG")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
