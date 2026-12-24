namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_TeamDataItemBase : BaseComponent
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_TeamDataItem";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_TeamDataItem.prefab";

		public Animator u_ComCultivationSettlement_TeamDataItemAnimator { get; private set; }

		public Image u_ComIcon_HostImage { get; private set; }

		public TextMeshProUGUI u_ComText_CharacterNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCaptainRectTransform { get; private set; }

		public CultivationAttribute u_UIAttribute_1 { get; private set; }

		public CultivationAttribute u_UIAttribute_2 { get; private set; }

		public CultivationAttribute u_UIAttribute_3 { get; private set; }

		public List<CultivationAttribute> CultivationAttributeList { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_TeamDataItemBase)(this)).u_ComCultivationSettlement_TeamDataItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationSettlement_TeamDataItemAnimator")));
			((CultivationSettlement_TeamDataItemBase)(this)).u_ComIcon_HostImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_HostImage")));
			((CultivationSettlement_TeamDataItemBase)(this)).u_ComText_CharacterNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_CharacterNameTextMeshProUGUI")));
			((CultivationSettlement_TeamDataItemBase)(this)).u_ComCaptainRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCaptainRectTransform")));
			((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_1 = (CultivationAttribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttribute>((string)("Attribute_1")));
			((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_2 = (CultivationAttribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttribute>((string)("Attribute_2")));
			((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_3 = (CultivationAttribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttribute>((string)("Attribute_3")));
			((CultivationSettlement_TeamDataItemBase)(this)).CultivationAttributeList = (List<CultivationAttribute>)(new List<CultivationAttribute>(3)
			{
				((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_1,
				((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_2,
				((CultivationSettlement_TeamDataItemBase)(this)).u_UIAttribute_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
