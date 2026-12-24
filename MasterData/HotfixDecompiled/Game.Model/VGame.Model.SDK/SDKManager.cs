namespace VGame.Model.SDK
{
	public class SDKManager
	{
		private static SDKManager _instance;

		private Dictionary<string, ISDKModule> _modules = new Dictionary<string, ISDKModule>();

		private Scene _clientScene;

		public static SDKManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new SDKManager();
				}
				return _instance;
			}
		}

		private SDKManager()
		{
		}

		public void Initialize(Scene clientScene)
		{
			_clientScene = clientScene;
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new LoginSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("Login"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new NoticeSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("Notice"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new ReportSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("Report"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new SurveyPopupSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("SurveyPopup"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new CosSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("CosXml"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new PushModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("Push"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new WebViewSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("WebView"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new ShareSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("Share"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new WeGameSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("WeGame"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new TssSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("Tss"));
			((SDKManager)(SDKManager.Instance)).RegisterModule((ISDKModule)(new FoldScreenSDKModule()));
			((SDKManager)(SDKManager.Instance)).InitializeModule((string)("FoldScreen"));
		}

		public void RegisterModule(ISDKModule module)
		{
			int num = ((module != null) ? 0 : 3);
						goto __obf_state_1225_1;
			__obf_state_1225_0:
				if (_modules.ContainsKey(((ISDKModule)(module)).ModuleName))
				{
					goto __obf_state_1225_1;
				}
				goto IL_0075;
			__obf_state_1225_1:
				Log.LogWarning((string)(ZString.Format((string)("[SDKManager] Module:{0} already registered, replacing... "), (string)(((ISDKModule)(module)).ModuleName))));
				goto IL_0075;
			__obf_state_1225_default:
				Log.LogError((string)("[SDKManager] Cannot register null module"));
				return;
			__obf_state_1225_2:
				{
					_modules[((ISDKModule)(module)).ModuleName] = module;
					return;
				}
			IL_0075:
				goto __obf_state_1225_2;


		}

		public void InitializeModule(string moduleName)
		{
			try
			{
				switch (0)
				{
				}
				((ISDKModule)(_modules[moduleName])).Initialize((Scene)(_clientScene));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)(ZString.Format((string)("[SDKManager] Failed to initialize module: {0},message:{1}"), (string)(moduleName), (string)(ex2.Message))));
			}
		}

		public T GetModule<T>() where T : class, ISDKModule
		{
			foreach (ISDKModule value in _modules.Values)
			{
				if (value is T result)
				{
					return result;
				}
			}
			return null;
		}

		public ISDKModule GetModule(string moduleName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_modules.ContainsKey(moduleName))
					{
						return null;
					}
					break;
				case 1:
					return _modules[moduleName];
				}
				num = 1;
			}
		}

		public bool IsModuleInitialized(string moduleName)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ISDKModule)(_modules[moduleName])).IsInitialized;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (_modules.ContainsKey(moduleName) ? 1 : 0);
			}
		}

		public void DisposeModule(string moduleName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_modules.ContainsKey(moduleName))
					{
						break;
					}
					return;
				case 1:
					((ISDKModule)(_modules[moduleName])).Dispose();
					return;
				}
				num = 1;
			}
		}

		public void DisposeAll()
		{
			switch (0)
			{
			}
			Dictionary<string, ISDKModule>.ValueCollection.Enumerator enumerator = _modules.Values.GetEnumerator();
			try
			{
				while (true)
				{
					switch (0)
					{
					default:
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						switch (0)
						{
						}
						ISDKModule current = enumerator.Current;
						try
						{
							switch (0)
							{
							}
							((ISDKModule)(current)).Dispose();
						}
						catch (Exception)
						{
							switch (0)
							{
							case 0:
								break;
							}
						}
						continue;
					}
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			_modules.Clear();
		}

		public string[] GetAllModuleNames()
		{
			string[] array = new string[_modules.Count];
			_modules.Keys.CopyTo(array, 0);
			return array;
		}
	}
}
