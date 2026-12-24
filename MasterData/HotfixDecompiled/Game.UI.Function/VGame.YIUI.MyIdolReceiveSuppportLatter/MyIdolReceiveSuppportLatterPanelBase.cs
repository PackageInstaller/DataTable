namespace VGame.YIUI.MyIdolReceiveSuppportLatter
{
	public abstract class MyIdolReceiveSuppportLatterPanelBase : BasePanel
	{
		public const string PkgName = "MyIdolReceiveSuppportLatter";

		public const string ResName = "MyIdolReceiveSuppportLatterPanel";

		public const string ResLoadPath = "VGameUI/MyIdolReceiveSuppportLatter/Prefabs/MyIdolReceiveSuppportLatterPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComSupportLatterTitleTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLatterListRectTransform { get; private set; }

		public RectTransform u_ComLatterList_NewRectTransform { get; private set; }

		public RectTransform u_ComItemPoolRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComSupportLatterTitleTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSupportLatterTitleTextTextMeshProUGUI")));
			((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComLatterListRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLatterListRectTransform")));
			((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComLatterList_NewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLatterList_NewRectTransform")));
			((MyIdolReceiveSuppportLatterPanelBase)(this)).u_ComItemPoolRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemPoolRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
