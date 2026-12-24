namespace VGame.YIUI.CharacterDetails
{
	public abstract class CultivationStarsViewBase : BaseView
	{
		public const string PkgName = "CharacterDetails";

		public const string ResName = "CultivationStarsView";

		public const string ResLoadPath = "VGameUI/CharacterDetails/Prefabs/CultivationStarsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public Animator u_ComCultivationStarsViewAnimator { get; private set; }

		public UIButton u_ComCloseBtnUIButton { get; private set; }

		public RectTransform u_ComLeftPanelRectTransform { get; private set; }

		public Image u_ComIcon_CharacterImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCaptain_SkillsRectTransform { get; private set; }

		public RectTransform u_ComSpecial_StatusRectTransform { get; private set; }

		public Item_Attribute u_UIItem_Attribute_1 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_2 { get; private set; }

		public Item_Attribute u_UIItem_Attribute_3 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_0 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_1 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_2 { get; private set; }

		public Item_IncreaseMedal u_UIItem_IncreaseMedal_3 { get; private set; }

		public CultivationStatusBrief u_UIStatus { get; private set; }

		public List<Item_Attribute> Item_AttributeList { get; private set; }

		public List<Item_IncreaseMedal> Item_IncreaseMedalList { get; private set; }

		public UIEventP0 u_EventCloseTips { get; private set; }

		protected UIEventHandleP0 u_EventCloseTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationStarsViewBase)(this)).u_ComCultivationStarsViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationStarsViewAnimator")));
			((CultivationStarsViewBase)(this)).u_ComCloseBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseBtnUIButton")));
			((CultivationStarsViewBase)(this)).u_ComLeftPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeftPanelRectTransform")));
			((CultivationStarsViewBase)(this)).u_ComIcon_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_CharacterImage")));
			((CultivationStarsViewBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((CultivationStarsViewBase)(this)).u_ComCaptain_SkillsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCaptain_SkillsRectTransform")));
			((CultivationStarsViewBase)(this)).u_ComSpecial_StatusRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSpecial_StatusRectTransform")));
			((CultivationStarsViewBase)(this)).u_EventCloseTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseTips")));
			((CultivationStarsViewBase)(this)).u_EventCloseTipsHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationStarsViewBase)(this)).u_EventCloseTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseTipsAction))));
			((CultivationStarsViewBase)(this)).u_UIItem_Attribute_1 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_1")));
			((CultivationStarsViewBase)(this)).u_UIItem_Attribute_2 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_2")));
			((CultivationStarsViewBase)(this)).u_UIItem_Attribute_3 = (Item_Attribute)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Attribute>((string)("Item_Attribute_3")));
			((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_0 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_0")));
			((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_1 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_1")));
			((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_2 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_2")));
			((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_3 = (Item_IncreaseMedal)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_IncreaseMedal>((string)("Item_IncreaseMedal_3")));
			((CultivationStarsViewBase)(this)).u_UIStatus = (CultivationStatusBrief)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationStatusBrief>((string)("Status")));
			((CultivationStarsViewBase)(this)).Item_AttributeList = (List<Item_Attribute>)(new List<Item_Attribute>(3)
			{
				((CultivationStarsViewBase)(this)).u_UIItem_Attribute_1,
				((CultivationStarsViewBase)(this)).u_UIItem_Attribute_2,
				((CultivationStarsViewBase)(this)).u_UIItem_Attribute_3
			});
			((CultivationStarsViewBase)(this)).Item_IncreaseMedalList = (List<Item_IncreaseMedal>)(new List<Item_IncreaseMedal>(4)
			{
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_0,
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_1,
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_2,
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationStarsViewBase)(this)).u_EventCloseTips)).Remove((UIEventHandleP0)(((CultivationStarsViewBase)(this)).u_EventCloseTipsHandle));
		}

		protected virtual void OnEventCloseTipsAction()
		{
		}
	}
}
