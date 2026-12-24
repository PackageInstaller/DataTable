namespace VGame.YIUI.CultivationChapter
{
	public abstract class CultivationChapterPanelBase : BasePanel
	{
		public enum EBlackWhite
		{
			White,
			Black
		}

		public const string PkgName = "CultivationChapter";

		public const string ResName = "CultivationChapterPanel";

		public const string ResLoadPath = "VGameUI/CultivationChapter/Prefabs/CultivationChapterPanel.prefab";

		public static string ConditionItem = "VGameUI/CultivationChapter/Prefabs/DependentRes/Items/ConditionItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)ExprUtility.Multiply((-1691519837), (0));

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public UIStateBinder u_ComBlackWhite { get; private set; }

		public UIAnimationAdapter u_ComCultivationChapterPanelUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImageBlurRectTransform { get; private set; }

		public TextMeshProUGUI u_ComCharpterNumTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_close_1Button { get; private set; }

		public UIDataValueString u_DataText1 { get; private set; }

		public UIDataValueString u_DataText2 { get; private set; }

		public UIDataValueString u_DataText3 { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(ConditionItem);
		}

		protected sealed override void UIBind()
		{
			((CultivationChapterPanelBase)(this)).u_ComBlackWhite = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBlackWhite")));
			((CultivationChapterPanelBase)(this)).u_ComCultivationChapterPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationChapterPanelUIAnimationAdapter")));
			((CultivationChapterPanelBase)(this)).u_ComImageBlurRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImageBlurRectTransform")));
			((CultivationChapterPanelBase)(this)).u_ComCharpterNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCharpterNumTextMeshProUGUI")));
			((CultivationChapterPanelBase)(this)).u_ComBtn_close_1Button = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_close_1Button")));
			((CultivationChapterPanelBase)(this)).u_DataText1 = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataText1")));
			((CultivationChapterPanelBase)(this)).u_DataText2 = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataText2")));
			((CultivationChapterPanelBase)(this)).u_DataText3 = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataText3")));
			((CultivationChapterPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CultivationChapterPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationChapterPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationChapterPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CultivationChapterPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}

		public virtual void ApplyStateBlackWhite(EBlackWhite stateEnum)
		{
			((UIStateBinder)(((CultivationChapterPanelBase)(this)).u_ComBlackWhite)).ApplyState(((int)stateEnum));
		}
	}
}
