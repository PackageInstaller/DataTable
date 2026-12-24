namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_BtnBase : BaseComponent
	{
		public enum Etype
		{
			黄色,
			白色,
			灰色,
			黑色
		}

		public enum EWithNumber
		{
			NoNummber,
			WithNummber
		}

		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_Btn";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/DependentRes/CultivationSettlement_Btn.prefab";

		public UIStateBinder u_ComBtn_Cultivation_BigUIStateBinder { get; private set; }

		public UIStateBinder u_ComWithNumber { get; private set; }

		public UIAnimationAdapter u_ComCultivationSettlement_BtnUIAnimationAdapter { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public RectTransform u_ComNode_CirclesRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_BtnTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumberTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventOnClick { get; private set; }

		protected UIEventHandleP0 u_EventOnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_BtnBase)(this)).u_ComBtn_Cultivation_BigUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_Cultivation_BigUIStateBinder")));
			((CultivationSettlement_BtnBase)(this)).u_ComWithNumber = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWithNumber")));
			((CultivationSettlement_BtnBase)(this)).u_ComCultivationSettlement_BtnUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSettlement_BtnUIAnimationAdapter")));
			((CultivationSettlement_BtnBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((CultivationSettlement_BtnBase)(this)).u_ComNode_CirclesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_CirclesRectTransform")));
			((CultivationSettlement_BtnBase)(this)).u_ComTxt_BtnTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BtnTextMeshProUGUI")));
			((CultivationSettlement_BtnBase)(this)).u_ComTxt_NumberTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumberTextMeshProUGUI")));
			((CultivationSettlement_BtnBase)(this)).u_EventOnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClick")));
			((CultivationSettlement_BtnBase)(this)).u_EventOnClickHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSettlement_BtnBase)(this)).u_EventOnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationSettlement_BtnBase)(this)).u_EventOnClick)).Remove((UIEventHandleP0)(((CultivationSettlement_BtnBase)(this)).u_EventOnClickHandle));
		}

		protected virtual void OnEventOnClickAction()
		{
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((CultivationSettlement_BtnBase)(this)).u_ComBtn_Cultivation_BigUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateWithNumber(EWithNumber stateEnum)
		{
			((UIStateBinder)(((CultivationSettlement_BtnBase)(this)).u_ComWithNumber)).ApplyState(((int)stateEnum));
		}
	}
}
