namespace VGame.FunctionView
{
	public class VGameUIMiniLoadingHelper : YIUIMiniLoadingHelper
	{
		private bool isOpenMiniLoading;

		public BindableProperty<bool> ShowMask = new BindableProperty<bool>((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

		public BindableProperty<string> Content = new BindableProperty<string>();

		public BindableProperty<bool> ShowLoad = new BindableProperty<bool>((byte)(0) != 0);

		public BindableProperty<bool> SwitchShowHide = new BindableProperty<bool>((byte)(0) != 0);

		protected override void ShowMiniLoading()
		{
						goto __obf_state_347_default;
			__obf_state_347_default:
				if (!isOpenMiniLoading)
				{
					goto __obf_state_347_1;
				}
				goto IL_0075;
			__obf_state_347_1:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("MiniLoadingPanel"), (EWindowOpenOption)(0)))).Coroutine();
				isOpenMiniLoading = (byte)(1) != 0;
				goto IL_0075;
			__obf_state_347_0:
				{
					((BindableProperty<bool>)(SwitchShowHide)).Value = (((byte)(1))) != 0;
					((BindableProperty<bool>)(ShowMask)).Value = (((byte)(0))) != 0;
					((BindableProperty<string>)(Content)).Value = (string)(string.Empty);
					((BindableProperty<bool>)(ShowLoad)).Value = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				}
			IL_0075:
				goto __obf_state_347_0;


		}

		protected override void HideMiniLoading()
		{
			((BindableProperty<bool>)(SwitchShowHide)).Value = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		protected override void ShowMiniLoadingWitParam(bool showMask, string content)
		{
			((YIUIMiniLoadingHelper)(this)).ShowMiniLoading();
			((BindableProperty<bool>)(ShowMask)).Value = ((showMask ? ((byte)1) : ((byte)0))) != 0;
			((BindableProperty<string>)(Content)).Value = (string)(content);
			((BindableProperty<bool>)(ShowLoad)).Value = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		protected override void ShowMiniLoadingWitParam(bool showMask, string content, bool showLoad)
		{
			((YIUIMiniLoadingHelper)(this)).ShowMiniLoading();
			((BindableProperty<bool>)(ShowMask)).Value = ((showMask ? ((byte)1) : ((byte)0))) != 0;
			((BindableProperty<string>)(Content)).Value = (string)(content);
			((BindableProperty<bool>)(ShowLoad)).Value = ((showLoad ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
