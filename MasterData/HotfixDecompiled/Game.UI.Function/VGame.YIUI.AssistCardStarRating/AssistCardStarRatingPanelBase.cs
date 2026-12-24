namespace VGame.YIUI.AssistCardStarRating
{
	public abstract class AssistCardStarRatingPanelBase : BasePanel
	{
		public enum ETwoStatus
		{
			StarRating,
			Level
		}

		public const string PkgName = "AssistCardStarRating";

		public const string ResName = "AssistCardStarRatingPanel";

		public const string ResLoadPath = "VGameUI/AssistCardStarRating/Prefabs/AssistCardStarRatingPanel.prefab";

		public static string AssistCardStarRatingBgItem = "VGameUI/AssistCardStarRating/Prefabs/DependentRes/AssistCardStarRatingBgItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIStateBinder u_ComTwoStatus { get; private set; }

		public UIAnimationAdapter u_ComAssistCardStarRatingPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComAssistCardStarRatingBgItemUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_LevelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Level_2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Level_3TextMeshProUGUI { get; private set; }

		public Item_LayoutStar u_UIItem_LayoutStar { get; private set; }

		public Item_AssistCard_Big u_UIItem_AssistCard_Big { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(AssistCardStarRatingBgItem);
		}

		protected sealed override void UIBind()
		{
			((AssistCardStarRatingPanelBase)(this)).u_ComTwoStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTwoStatus")));
			((AssistCardStarRatingPanelBase)(this)).u_ComAssistCardStarRatingPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComAssistCardStarRatingPanelUIAnimationAdapter")));
			((AssistCardStarRatingPanelBase)(this)).u_ComAssistCardStarRatingBgItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComAssistCardStarRatingBgItemUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((AssistCardStarRatingPanelBase)(this)).u_ComAssistCardStarRatingBgItemUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((AssistCardStarRatingPanelBase)(this)).u_ComTxt_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LevelTextMeshProUGUI")));
			((AssistCardStarRatingPanelBase)(this)).u_ComTxt_Level_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Level_2TextMeshProUGUI")));
			((AssistCardStarRatingPanelBase)(this)).u_ComTxt_Level_3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Level_3TextMeshProUGUI")));
			((AssistCardStarRatingPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((AssistCardStarRatingPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((AssistCardStarRatingPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((AssistCardStarRatingPanelBase)(this)).u_UIItem_LayoutStar = (Item_LayoutStar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_LayoutStar>((string)("Item_LayoutStar")));
			((AssistCardStarRatingPanelBase)(this)).u_UIItem_AssistCard_Big = (Item_AssistCard_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_AssistCard_Big>((string)("Item_AssistCard_Big")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((AssistCardStarRatingPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((AssistCardStarRatingPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		public virtual void ApplyStateTwoStatus(ETwoStatus stateEnum)
		{
			((UIStateBinder)(((AssistCardStarRatingPanelBase)(this)).u_ComTwoStatus)).ApplyState(((int)stateEnum));
		}
	}
}
