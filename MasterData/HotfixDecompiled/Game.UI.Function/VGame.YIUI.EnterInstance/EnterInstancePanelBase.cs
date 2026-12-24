namespace VGame.YIUI.EnterInstance
{
	public abstract class EnterInstancePanelBase : BasePanel
	{
		public enum EGloryState
		{
			Normal,
			Lock
		}

		public const string PkgName = "EnterInstance";

		public const string ResName = "EnterInstancePanel";

		public const string ResLoadPath = "VGameUI/EnterInstance/Prefabs/EnterInstancePanel.prefab";

		public static string Panel_BackPath = "VGameUI/Common/Prefabs/Panel_Back.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComEnterInstancePanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComGloryState { get; private set; }

		public UIButton u_ComBtn_MainstoryUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Tip_1TextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_1 { get; private set; }

		public UIButton u_ComBtn_GloryUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipTextMeshProUGUI_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BackYIUIPrefabSlot { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public UIEventP0 u_EventClickMainstory { get; private set; }

		protected UIEventHandleP0 u_EventClickMainstoryHandle { get; private set; }

		public UIEventP0 u_EventClickGlory { get; private set; }

		protected UIEventHandleP0 u_EventClickGloryHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Panel_BackPath);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((EnterInstancePanelBase)(this)).u_ComEnterInstancePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComEnterInstancePanelUIAnimationAdapter")));
			((EnterInstancePanelBase)(this)).u_ComGloryState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGloryState")));
			((EnterInstancePanelBase)(this)).u_ComBtn_MainstoryUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_MainstoryUIButton")));
			((EnterInstancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((EnterInstancePanelBase)(this)).u_ComTxt_TipTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipTextMeshProUGUI")));
			((EnterInstancePanelBase)(this)).u_ComTxt_Tip_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Tip_1TextMeshProUGUI")));
			((EnterInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((EnterInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((EnterInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_1")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((EnterInstancePanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((EnterInstancePanelBase)(this)).u_ComBtn_GloryUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_GloryUIButton")));
			((EnterInstancePanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_1")));
			((EnterInstancePanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array3[0] = ((EnterInstancePanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((EnterInstancePanelBase)(this)).u_ComTxt_TipTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipTextMeshProUGUI_1")));
			((EnterInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BackYIUIPrefabSlot")));
			((EnterInstancePanelBase)(this)).u_EventClickMainstory = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickMainstory")));
			((EnterInstancePanelBase)(this)).u_EventClickMainstoryHandle = (UIEventHandleP0)(((UIEventP0)(((EnterInstancePanelBase)(this)).u_EventClickMainstory)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickMainstoryAction))));
			((EnterInstancePanelBase)(this)).u_EventClickGlory = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickGlory")));
			((EnterInstancePanelBase)(this)).u_EventClickGloryHandle = (UIEventHandleP0)(((UIEventP0)(((EnterInstancePanelBase)(this)).u_EventClickGlory)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickGloryAction))));
			((EnterInstancePanelBase)(this)).u_UIPanel_Back = (Panel_Back)(YIUIFactory.InstantiateResetToFullScreen<Panel_Back>((RectTransform)(((EnterInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Back"), (UIBase)(((EnterInstancePanelBase)(this)).u_UIPanel_Back));
			((EnterInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.rumTimeChildUIBase = ((EnterInstancePanelBase)(this)).u_UIPanel_Back;
			((UIBase)(((EnterInstancePanelBase)(this)).u_UIPanel_Back)).SetState((StateBindTreeNode)(((EnterInstancePanelBase)(this)).u_ComSlot_BackYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((EnterInstancePanelBase)(this)).u_EventClickMainstory)).Remove((UIEventHandleP0)(((EnterInstancePanelBase)(this)).u_EventClickMainstoryHandle));
			((UIEventP0)(((EnterInstancePanelBase)(this)).u_EventClickGlory)).Remove((UIEventHandleP0)(((EnterInstancePanelBase)(this)).u_EventClickGloryHandle));
		}

		protected virtual void OnEventClickMainstoryAction()
		{
		}

		protected virtual void OnEventClickGloryAction()
		{
		}

		public virtual void ApplyStateGloryState(EGloryState stateEnum)
		{
			((UIStateBinder)(((EnterInstancePanelBase)(this)).u_ComGloryState)).ApplyState(((int)stateEnum));
		}
	}
}
