namespace VGame.FunctionView
{
	public static class VGameSceneTagReport
	{
		private static VGameSceneManager _sceneManager;

		private static ReportSDKModule _reportModule;

		private static string _fallbackTag;

		private static string _currentTag;

		public static void Start(string levelName, string fallbackTag)
		{
			int num = 5;
			object reportModule = default;
			SDKManager sDKManager = default;
			object fallbackTag2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = null;
					goto IL_00a9;
				case 0:
					_reportModule = (ReportSDKModule)reportModule;
					if (_reportModule != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					obj = ((SDKManager)(sDKManager)).GetModule<ReportSDKModule>();
					goto IL_00a9;
				case 2:
					((ReportSDKModule)(_reportModule)).MarkLevelLoad((string)(levelName));
					fallbackTag2 = ((!string.IsNullOrWhiteSpace(fallbackTag)) ? fallbackTag : levelName);
					num = 1;
					continue;
				case 1:
					{
						_fallbackTag = (string)fallbackTag2;
						_sceneManager = VGameSceneManager.Instance;
						((VGameSceneManager)(_sceneManager)).CurrentSceneChanged += (Action<VGameScene>)(new Action<VGameScene>(OnCurrentSceneChanged));
						VGameSceneTagReport.OnCurrentSceneChanged((VGameScene)(((VGameSceneManager)(_sceneManager)).GetCurrentScene()));
						return;
					}
					IL_00a9:
					reportModule = obj;
					num = 0;
					continue;
				}
				VGameSceneTagReport.Stop();
				SDKManager sDKManager2 = SDKManager.Instance;
				if (sDKManager2 == null)
				{
					sDKManager = sDKManager2;
					num = 3;
				}
				else
				{
					sDKManager = sDKManager2;
					num = 4;
				}
			}
		}

		public static void Stop()
		{
			int num;
			if (_sceneManager != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				_sceneManager = null;
				_reportModule = null;
				_fallbackTag = null;
				_currentTag = null;
				return;
			}
			((VGameSceneManager)(_sceneManager)).CurrentSceneChanged -= (Action<VGameScene>)(new Action<VGameScene>(OnCurrentSceneChanged));
			goto IL_003e;
		}

		public static void End()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ReportSDKModule)(_reportModule)).EndLevelTag();
					((ReportSDKModule)(_reportModule)).MarkLevelFin();
					return;
				}
				VGameSceneTagReport.Stop();
				if (_reportModule != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private static void OnCurrentSceneChanged(VGameScene scene)
		{
			string text = default;
						goto __obf_state_385_default;
			__obf_state_385_default:
				if (!(UnityEngine.Object)(scene) == (UnityEngine.Object)(null) && _reportModule != null)
				{
					goto __obf_state_385_1;
				}
				return;
			__obf_state_385_2:
				((ReportSDKModule)(_reportModule)).EndLevelTag();
				_currentTag = null;
				goto IL_00a5;
			__obf_state_385_1:
				text = VGameSceneTagReport.GetTag((VGameScene)(scene));
				if (!string.Equals(_currentTag, text, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					if (_currentTag != null)
					{
						goto __obf_state_385_2;
					}
					goto IL_00a5;
				}
				return;
			__obf_state_385_3:
				{
					((ReportSDKModule)(_reportModule)).BeginLevelTag((string)(text));
					_currentTag = text;
					return;
				}
			IL_00a5:
				goto __obf_state_385_3;


		}

		private static string GetTag(VGameScene scene)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Behaviour)(scene)).isActiveAndEnabled)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					return ((UnityEngine.Object)(((UnityEngine.Component)(scene)).gameObject)).name;
				default:
					if ((UnityEngine.Object)(scene) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return _fallbackTag;
		}
	}
}
