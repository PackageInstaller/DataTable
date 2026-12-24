namespace VGame.YIUI.GloryMemory
{
	public abstract class SlotDetailsViewBase : BaseView
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "SlotDetailsView";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/SlotDetailsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_FansNumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTips_UpgradeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public Item_CharacterDetails u_UIItem_CharacterDetails_1 { get; private set; }

		public Item_CharacterDetails u_UIItem_CharacterDetails_2 { get; private set; }

		public Item_CharacterDetails u_UIItem_CharacterDetails_3 { get; private set; }

		public Item_CharacterDetails u_UIItem_CharacterDetails_4 { get; private set; }

		public Item_TeamRating_3 u_UIItem_TeamRating_3 { get; private set; }

		public Item_TeamLogo u_UIItem_TeamLogo { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public List<Item_CharacterDetails> Item_CharacterDetailsList { get; private set; }

		public UIEventP0 u_EventOpenCoreBox { get; private set; }

		protected UIEventHandleP0 u_EventOpenCoreBoxHandle { get; private set; }

		public UIEventP0 u_EventClickUpgradeTip { get; private set; }

		protected UIEventHandleP0 u_EventClickUpgradeTipHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((SlotDetailsViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((SlotDetailsViewBase)(this)).u_ComTxt_FansNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_FansNumTextMeshProUGUI")));
			((SlotDetailsViewBase)(this)).u_ComTips_UpgradeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_UpgradeRectTransform")));
			((SlotDetailsViewBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((SlotDetailsViewBase)(this)).u_EventOpenCoreBox = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenCoreBox")));
			((SlotDetailsViewBase)(this)).u_EventOpenCoreBoxHandle = (UIEventHandleP0)(((UIEventP0)(((SlotDetailsViewBase)(this)).u_EventOpenCoreBox)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenCoreBoxAction))));
			((SlotDetailsViewBase)(this)).u_EventClickUpgradeTip = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickUpgradeTip")));
			((SlotDetailsViewBase)(this)).u_EventClickUpgradeTipHandle = (UIEventHandleP0)(((UIEventP0)(((SlotDetailsViewBase)(this)).u_EventClickUpgradeTip)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickUpgradeTipAction))));
			((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_1 = (Item_CharacterDetails)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharacterDetails>((string)("u_UIItem_CharacterDetails_1")));
			((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_2 = (Item_CharacterDetails)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharacterDetails>((string)("u_UIItem_CharacterDetails_2")));
			((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_3 = (Item_CharacterDetails)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharacterDetails>((string)("u_UIItem_CharacterDetails_3")));
			((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_4 = (Item_CharacterDetails)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharacterDetails>((string)("u_UIItem_CharacterDetails_4")));
			((SlotDetailsViewBase)(this)).u_UIItem_TeamRating_3 = (Item_TeamRating_3)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamRating_3>((string)("Item_TeamRating_3")));
			((SlotDetailsViewBase)(this)).u_UIItem_TeamLogo = (Item_TeamLogo)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamLogo>((string)("Item_TeamLogo")));
			((SlotDetailsViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((SlotDetailsViewBase)(this)).Item_CharacterDetailsList = (List<Item_CharacterDetails>)(new List<Item_CharacterDetails>(ExprUtility.Add((2018297415), (-2018297411)))
			{
				((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_1,
				((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_2,
				((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_3,
				((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_4
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SlotDetailsViewBase)(this)).u_EventOpenCoreBox)).Remove((UIEventHandleP0)(((SlotDetailsViewBase)(this)).u_EventOpenCoreBoxHandle));
			((UIEventP0)(((SlotDetailsViewBase)(this)).u_EventClickUpgradeTip)).Remove((UIEventHandleP0)(((SlotDetailsViewBase)(this)).u_EventClickUpgradeTipHandle));
		}

		protected virtual void OnEventOpenCoreBoxAction()
		{
		}

		protected virtual void OnEventClickUpgradeTipAction()
		{
		}
	}
}
