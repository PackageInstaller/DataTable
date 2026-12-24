namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_ScreenShowViewBase : BaseView
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_ScreenShowView";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlement_ScreenShowView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public Animator u_ComCultivationSettlement_ScreenShowViewAnimator { get; private set; }

		public RectTransform u_ComTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_titleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTips_UpgradeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public MemoryCoverComp u_UIMemoryCoverComp { get; private set; }

		public UIEventP0 u_EventClickUpgradeTip { get; private set; }

		protected UIEventHandleP0 u_EventClickUpgradeTipHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_ScreenShowViewBase)(this)).u_ComCultivationSettlement_ScreenShowViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationSettlement_ScreenShowViewAnimator")));
			((CultivationSettlement_ScreenShowViewBase)(this)).u_ComTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsRectTransform")));
			((CultivationSettlement_ScreenShowViewBase)(this)).u_ComTxt_titleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_titleTextMeshProUGUI")));
			((CultivationSettlement_ScreenShowViewBase)(this)).u_ComTips_UpgradeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTips_UpgradeRectTransform")));
			((CultivationSettlement_ScreenShowViewBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((CultivationSettlement_ScreenShowViewBase)(this)).u_EventClickUpgradeTip = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickUpgradeTip")));
			((CultivationSettlement_ScreenShowViewBase)(this)).u_EventClickUpgradeTipHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSettlement_ScreenShowViewBase)(this)).u_EventClickUpgradeTip)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickUpgradeTipAction))));
			((CultivationSettlement_ScreenShowViewBase)(this)).u_UIMemoryCoverComp = (MemoryCoverComp)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MemoryCoverComp>((string)("MemoryCoverComp")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationSettlement_ScreenShowViewBase)(this)).u_EventClickUpgradeTip)).Remove((UIEventHandleP0)(((CultivationSettlement_ScreenShowViewBase)(this)).u_EventClickUpgradeTipHandle));
		}

		protected virtual void OnEventClickUpgradeTipAction()
		{
		}
	}
}
