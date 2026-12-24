namespace VGame.YIUI.Common
{
	public sealed class Popup_EXPTips : Popup_EXPTipsBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void ShowTips(RectTransform rect, string name, string desc)
		{
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
			((Pnl_EXPTips)(((Popup_EXPTipsBase)(this)).u_UIPnl_EXPTips)).AutoCentriShow((RectTransform)(rect), (string)(name), (string)(desc));
		}

		protected override void OnEventHideAction()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
		}
	}
}
