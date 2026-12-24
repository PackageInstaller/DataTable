namespace VGame.YIUI.NewbieGuideStyle
{
	public abstract class NewbieGuideStylePanelBase : BasePanel
	{
		public enum EPosition
		{
			Down,
			Up,
			None
		}

		public const string PkgName = "NewbieGuideStyle";

		public const string ResName = "NewbieGuideStylePanel";

		public const string ResLoadPath = "VGameUI/NewbieGuideStyle/Prefabs/NewbieGuideStylePanel.prefab";

		public static string Item_NewbieGuide_Arrow = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/Item_NewbieGuide_Arrow.prefab";

		public static string Item_NewbieGuide_Finger = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/Item_NewbieGuide_Finger.prefab";

		public static string Item_NewbieGuide_Point = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/Item_NewbieGuide_Point.prefab";

		public static string NewbieGuideStyleItem = "VGameUI/NewbieGuideStyle/Prefabs/DependentRes/NewbieGuideStyleItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(1);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Xor((-2121671537), (-2121671549));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComNewbieGuideStylePanelUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComPosition { get; private set; }

		public Image u_ComHoleImageImage { get; private set; }

		public NewbieGuideHoleRaycastFilter u_ComHoleImageNewbieGuideHoleRaycastFilter { get; private set; }

		public MultiMaskUI u_ComHoleImageMultiMaskUI { get; private set; }

		public RectTransform u_ComAllViewParentRectTransform { get; private set; }

		public UIAnimationAdapter u_ComLock_TipsUIAnimationAdapter { get; private set; }

		public RectTransform u_ComRT_TipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComRef_W_TextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComClickRectTransform { get; private set; }

		public RectTransform u_ComDelayClickRectTransform { get; private set; }

		public UIEventP0 u_EventU_ComBtn_Continue { get; private set; }

		protected UIEventHandleP0 u_EventU_ComBtn_ContinueHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_NewbieGuide_Arrow);
			lstRes.Add(Item_NewbieGuide_Finger);
			lstRes.Add(Item_NewbieGuide_Point);
			lstRes.Add(NewbieGuideStyleItem);
		}

		protected sealed override void UIBind()
		{
			((NewbieGuideStylePanelBase)(this)).u_ComNewbieGuideStylePanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNewbieGuideStylePanelUIAnimationAdapter")));
			((NewbieGuideStylePanelBase)(this)).u_ComPosition = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPosition")));
			((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComHoleImageImage")));
			((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter = (NewbieGuideHoleRaycastFilter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<NewbieGuideHoleRaycastFilter>((string)("u_ComHoleImageNewbieGuideHoleRaycastFilter")));
			((NewbieGuideStylePanelBase)(this)).u_ComHoleImageMultiMaskUI = (MultiMaskUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<MultiMaskUI>((string)("u_ComHoleImageMultiMaskUI")));
			((NewbieGuideStylePanelBase)(this)).u_ComAllViewParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAllViewParentRectTransform")));
			((NewbieGuideStylePanelBase)(this)).u_ComLock_TipsUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLock_TipsUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((NewbieGuideStylePanelBase)(this)).u_ComLock_TipsUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((NewbieGuideStylePanelBase)(this)).u_ComRT_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_TipsRectTransform")));
			((NewbieGuideStylePanelBase)(this)).u_ComRef_W_TextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRef_W_TextTextMeshProUGUI")));
			((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClickRectTransform")));
			((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDelayClickRectTransform")));
			((NewbieGuideStylePanelBase)(this)).u_EventU_ComBtn_Continue = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComBtn_Continue")));
			((NewbieGuideStylePanelBase)(this)).u_EventU_ComBtn_ContinueHandle = (UIEventHandleP0)(((UIEventP0)(((NewbieGuideStylePanelBase)(this)).u_EventU_ComBtn_Continue)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComBtn_ContinueAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((NewbieGuideStylePanelBase)(this)).u_EventU_ComBtn_Continue)).Remove((UIEventHandleP0)(((NewbieGuideStylePanelBase)(this)).u_EventU_ComBtn_ContinueHandle));
		}

		protected virtual void OnEventU_ComBtn_ContinueAction()
		{
		}

		public virtual void ApplyStatePosition(EPosition stateEnum)
		{
			((UIStateBinder)(((NewbieGuideStylePanelBase)(this)).u_ComPosition)).ApplyState(((int)stateEnum));
		}
	}
}
