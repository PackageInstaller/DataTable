namespace VGame.YIUI.Settings
{
	public sealed class ViewBtnItem : ViewBtnItemBase
	{
		private CClientSetting settingData;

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

		protected override void OnEventOnClickViewURLAction()
		{
			((WebViewSDKModule)(((SDKManager)(SDKManager.Instance)).GetModule<WebViewSDKModule>())).OpenEmbeddedUrl((string)(((CClientSetting)(settingData)).UrlPath), (MSDKWebViewOrientation)(3), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
		}

		public void SetData(CClientSetting data)
		{
			settingData = data;
		}
	}
}
