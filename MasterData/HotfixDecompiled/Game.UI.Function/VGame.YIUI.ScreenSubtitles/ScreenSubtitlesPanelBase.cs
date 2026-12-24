namespace VGame.YIUI.ScreenSubtitles
{
	public abstract class ScreenSubtitlesPanelBase : BasePanel
	{
		public const string PkgName = "ScreenSubtitles";

		public const string ResName = "ScreenSubtitlesPanel";

		public const string ResLoadPath = "VGameUI/ScreenSubtitles/Prefabs/ScreenSubtitlesPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(1);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public TextMeshProUGUI u_ComTop_Text1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTop_Text2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCenter_Text1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCenter_Text2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComBottom_Text1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComBottom_Text2TextMeshProUGUI { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((ScreenSubtitlesPanelBase)(this)).u_ComTop_Text1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTop_Text1TextMeshProUGUI")));
			((ScreenSubtitlesPanelBase)(this)).u_ComTop_Text2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTop_Text2TextMeshProUGUI")));
			((ScreenSubtitlesPanelBase)(this)).u_ComCenter_Text1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCenter_Text1TextMeshProUGUI")));
			((ScreenSubtitlesPanelBase)(this)).u_ComCenter_Text2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCenter_Text2TextMeshProUGUI")));
			((ScreenSubtitlesPanelBase)(this)).u_ComBottom_Text1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComBottom_Text1TextMeshProUGUI")));
			((ScreenSubtitlesPanelBase)(this)).u_ComBottom_Text2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComBottom_Text2TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
