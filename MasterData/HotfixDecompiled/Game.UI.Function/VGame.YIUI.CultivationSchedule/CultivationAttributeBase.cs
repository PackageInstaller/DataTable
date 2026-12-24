namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationAttributeBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationAttribute";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationAttribute.prefab";

		public TextMeshProUGUI u_ComText_AttributeNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_AttributeValueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_GradeTextMeshProUGUI { get; private set; }

		public Image u_ComImg_AttributeModifiedImage { get; private set; }

		public Image u_ComImg_AttributeOriginImage { get; private set; }

		public TextMeshProUGUI u_ComText_AttributeAddedValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCultivationAttributeRectTransform { get; private set; }

		public Animator u_ComCultivationAttributeAnimator { get; private set; }

		public RectTransform u_ComClickRectTransform { get; private set; }

		public RectTransform u_ComImg_FrameRectTransform { get; private set; }

		public CultivationAttributeGrowthItem u_UICultivationAttributeGrowthItem { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationAttributeBase)(this)).u_ComText_AttributeNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeNameTextMeshProUGUI")));
			((CultivationAttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeValueTextMeshProUGUI")));
			((CultivationAttributeBase)(this)).u_ComText_GradeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_GradeTextMeshProUGUI")));
			((CultivationAttributeBase)(this)).u_ComImg_AttributeModifiedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_AttributeModifiedImage")));
			((CultivationAttributeBase)(this)).u_ComImg_AttributeOriginImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_AttributeOriginImage")));
			((CultivationAttributeBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_AttributeAddedValueTextMeshProUGUI")));
			((CultivationAttributeBase)(this)).u_ComCultivationAttributeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCultivationAttributeRectTransform")));
			((CultivationAttributeBase)(this)).u_ComCultivationAttributeAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationAttributeAnimator")));
			((CultivationAttributeBase)(this)).u_ComClickRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickRectTransform")));
			((CultivationAttributeBase)(this)).u_ComImg_FrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_FrameRectTransform")));
			((CultivationAttributeBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((CultivationAttributeBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationAttributeBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((CultivationAttributeBase)(this)).u_UICultivationAttributeGrowthItem = (CultivationAttributeGrowthItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationAttributeGrowthItem>((string)("CultivationAttributeGrowthItem")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationAttributeBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((CultivationAttributeBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
