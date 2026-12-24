namespace VGame.YIUI.Common
{
	public abstract class BuffItemViewBase : BaseView
	{
		public const string PkgName = "Common";

		public const string ResName = "BuffItemView";

		public const string ResLoadPath = "VGameUI/Common/HUD/BuffItemView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public Image u_ComW_BuffImageImage { get; private set; }

		public TextMeshProUGUI u_ComW_NumTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComW_BuffImageCanvasGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((BuffItemViewBase)(this)).u_ComW_BuffImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_BuffImageImage")));
			((BuffItemViewBase)(this)).u_ComW_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_NumTextMeshProUGUI")));
			((BuffItemViewBase)(this)).u_ComW_BuffImageCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComW_BuffImageCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
