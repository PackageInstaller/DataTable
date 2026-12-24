namespace VGame.YIUI.MiniLoading
{
	[PanelEvent]
	public sealed class MiniLoadingPanel : MiniLoadingPanelBase
	{
		private VGameUIMiniLoadingHelper vGameUIMiniLoadingHelper;

		protected override void Initialize()
		{
			vGameUIMiniLoadingHelper = YIUIMiniLoadingHelper.Instance as VGameUIMiniLoadingHelper;
			((BindableProperty<bool>)(vGameUIMiniLoadingHelper.ShowMask)).RegisterWithInitValue((Action<bool>)(new Action<bool>(onShowMask)));
			((BindableProperty<string>)(vGameUIMiniLoadingHelper.Content)).RegisterWithInitValue((Action<string>)(new Action<string>(onShowContent)));
			((BindableProperty<bool>)(vGameUIMiniLoadingHelper.ShowLoad)).RegisterWithInitValue((Action<bool>)(new Action<bool>(onShowLoad)));
			((BindableProperty<bool>)(vGameUIMiniLoadingHelper.SwitchShowHide)).RegisterWithInitValue((Action<bool>)(new Action<bool>(OnShowHide)));
		}

		private void onShowMask(bool p1)
		{
			((UIDataValueBase<bool>)(((MiniLoadingPanelBase)(this)).u_DataShowMask)).SetValue(((p1 ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
		}

		private void onShowContent(string p1)
		{
			((UIDataValueBase<string>)(((MiniLoadingPanelBase)(this)).u_DataContent)).SetValue((string)(p1), (((byte)(0))) != 0, (((byte)(1))) != 0);
		}

		private void onShowLoad(bool p1)
		{
			((UIDataValueBase<bool>)(((MiniLoadingPanelBase)(this)).u_DataShowLoad)).SetValue(((p1 ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
		}

		private void OnShowHide(bool p1)
		{
			switch ((!p1) ? 0 : 1)
			{
			default:
				((CanvasGroup)(((MiniLoadingPanelBase)(this)).u_ComMiniLoadingPanelCanvasGroup)).alpha = (1908845755);
				((CanvasGroup)(((MiniLoadingPanelBase)(this)).u_ComMiniLoadingPanelCanvasGroup)).blocksRaycasts = (((byte)(1))) != 0;
				((CanvasGroup)(((MiniLoadingPanelBase)(this)).u_ComMiniLoadingPanelCanvasGroup)).interactable = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				break;
			case 0:
				((CanvasGroup)(((MiniLoadingPanelBase)(this)).u_ComMiniLoadingPanelCanvasGroup)).alpha = (1913848805);
				((CanvasGroup)(((MiniLoadingPanelBase)(this)).u_ComMiniLoadingPanelCanvasGroup)).blocksRaycasts = (((byte)(0))) != 0;
				((CanvasGroup)(((MiniLoadingPanelBase)(this)).u_ComMiniLoadingPanelCanvasGroup)).interactable = (((byte)(0))) != 0;
				break;
			}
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
			((BindableProperty<bool>)(vGameUIMiniLoadingHelper.ShowMask)).UnRegister((Action<bool>)(new Action<bool>(onShowMask)));
			((BindableProperty<string>)(vGameUIMiniLoadingHelper.Content)).UnRegister((Action<string>)(new Action<string>(onShowContent)));
			((BindableProperty<bool>)(vGameUIMiniLoadingHelper.ShowLoad)).UnRegister((Action<bool>)(new Action<bool>(onShowLoad)));
			((BindableProperty<bool>)(vGameUIMiniLoadingHelper.SwitchShowHide)).UnRegister((Action<bool>)(new Action<bool>(OnShowHide)));
		}
	}
}
