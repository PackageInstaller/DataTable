namespace VGame.YIUI.CharacterDetails
{
	public abstract class BattleStarsViewBase : BaseView
	{
		public enum EItemState
		{
			Normal,
			Lock,
			Activate
		}

		public const string PkgName = "CharacterDetails";

		public const string ResName = "BattleStarsView";

		public const string ResLoadPath = "VGameUI/CharacterDetails/Prefabs/BattleStarsView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public Animator u_ComBattleStarsViewAnimator { get; private set; }

		public RectTransform u_ComLeftPanelRectTransform { get; private set; }

		public RectTransform u_ComClose_StyleViewRectTransform { get; private set; }

		public UIStateBinder u_ComItemState { get; private set; }

		public Image u_ComIcon_CharacterImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public ResistanceStats_Small u_UIResistanceStats { get; private set; }

		public StyleViewComponent u_UIStyleViewComponent { get; private set; }

		public UIEventP0 u_EventCloseTips { get; private set; }

		protected UIEventHandleP0 u_EventCloseTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleStarsViewBase)(this)).u_ComBattleStarsViewAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBattleStarsViewAnimator")));
			((BattleStarsViewBase)(this)).u_ComLeftPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLeftPanelRectTransform")));
			((BattleStarsViewBase)(this)).u_ComClose_StyleViewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClose_StyleViewRectTransform")));
			((BattleStarsViewBase)(this)).u_ComItemState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemState")));
			((BattleStarsViewBase)(this)).u_ComIcon_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_CharacterImage")));
			((BattleStarsViewBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((BattleStarsViewBase)(this)).u_EventCloseTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseTips")));
			((BattleStarsViewBase)(this)).u_EventCloseTipsHandle = (UIEventHandleP0)(((UIEventP0)(((BattleStarsViewBase)(this)).u_EventCloseTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseTipsAction))));
			((BattleStarsViewBase)(this)).u_UIResistanceStats = (ResistanceStats_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ResistanceStats_Small>((string)("ResistanceStats")));
			((BattleStarsViewBase)(this)).u_UIStyleViewComponent = (StyleViewComponent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<StyleViewComponent>((string)("StyleViewComponent")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BattleStarsViewBase)(this)).u_EventCloseTips)).Remove((UIEventHandleP0)(((BattleStarsViewBase)(this)).u_EventCloseTipsHandle));
		}

		protected virtual void OnEventCloseTipsAction()
		{
		}

		public virtual void ApplyStateItemState(EItemState stateEnum)
		{
			((UIStateBinder)(((BattleStarsViewBase)(this)).u_ComItemState)).ApplyState(((int)stateEnum));
		}
	}
}
