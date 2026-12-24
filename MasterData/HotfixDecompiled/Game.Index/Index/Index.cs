namespace Index
{
	public class Index : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <CopyResourceToPersistentDataPath>d__38 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			private string <sourcePath>5__2;

			private string <targetPath>5__3;

			private FileInfo[] <>7__wrap3;

			private int <>7__wrap4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CopyResourceToPersistentDataPath>d__38(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -1;
					goto IL_0292;
				}
				<>1__state = -1;
				<sourcePath>5__2 = Path.Combine(Application.streamingAssetsPath, "");
				<targetPath>5__3 = Application.persistentDataPath;
				UnityEngine.Debug.LogFormat("hsxhuang: {0}", "Application.streamingAssetsPath " + <sourcePath>5__2);
				UnityEngine.Debug.LogFormat("hsxhuang: {0}", "Application.persistentDataPath " + <targetPath>5__3);
				try
				{
					if (!Directory.Exists(<targetPath>5__3))
					{
						Directory.CreateDirectory(<targetPath>5__3);
						UnityEngine.Debug.LogFormat("hsxhuang: {0}", "开始创建文件夹 " + <targetPath>5__3);
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("[Index] CreateDirectory failed: " + <targetPath>5__3 + ", error: " + ex.Message);
					return false;
				}
				UnityEngine.Debug.LogFormat("hsxhuang: {0}", "开始获取StreamingAssets文件夹下的所有文件（包括子目录）");
				FileInfo[] array = null;
				try
				{
					array = new DirectoryInfo(<sourcePath>5__2).GetFiles("*", SearchOption.AllDirectories);
				}
				catch (Exception ex2)
				{
					UnityEngine.Debug.LogError("[Index] List files failed: " + <sourcePath>5__2 + ", error: " + ex2.Message);
					return false;
				}
				if (array == null || array.Length == 0)
				{
					UnityEngine.Debug.LogFormat("hsxhuang: {0}", "没有需要拷贝的文件");
					return false;
				}
				UnityEngine.Debug.LogFormat("hsxhuang: {0} 下的文件数量为 {1}", <sourcePath>5__2, array.Length);
				<>7__wrap3 = array;
				<>7__wrap4 = 0;
				goto IL_02a0;
				IL_0292:
				<>7__wrap4++;
				goto IL_02a0;
				IL_02a0:
				if (<>7__wrap4 < <>7__wrap3.Length)
				{
					FileInfo fileInfo = <>7__wrap3[<>7__wrap4];
					if (fileInfo != null && !fileInfo.FullName.Contains(".meta"))
					{
						string text = null;
						try
						{
							text = fileInfo.FullName.Replace("\\", "/").Replace(<sourcePath>5__2, <targetPath>5__3);
							string directoryName = Path.GetDirectoryName(text);
							if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
							{
								Directory.CreateDirectory(directoryName);
							}
							if (File.Exists(text))
							{
								File.Delete(text);
							}
							File.Copy(fileInfo.FullName, text);
						}
						catch (Exception ex3)
						{
							UnityEngine.Debug.LogError("[Index] Copy file failed: " + fileInfo.FullName + " -> " + text + ", error: " + ex3.Message);
						}
						<>2__current = null;
						<>1__state = 1;
						return true;
					}
					goto IL_0292;
				}
				<>7__wrap3 = null;
				UnityEngine.Debug.LogFormat("hsxhuang: {0}", "文件拷贝到沙盒目录完成");
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <QuitAsync>d__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <QuitAsync>d__37(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				switch (<>1__state)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					YIUIFramework.Singleton<PanelMgr>.DisposeInst();
					ET.Singleton<ClientBridge>.Instance?.OnApplicationQuit();
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					ET.Game.Close();
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[Header("启动")]
		public int sceneId = 4;

		public bool directLogin = true;

		public string defaultTeamSaveData = "PV_Self";

		public bool openBgVideo = true;

		[SerializeField]
		public bool autoRegister = true;

		[Header("预加载")]
		public bool preloadShaderOnStart;

		public bool battleShaderWarmup = true;

		[Header("调试")]
		public bool PreloadAll;

		private bool _updateInput;

		private static Index _instance;

		private AsyncOperationHandle<GameObject> _splashHandle;

		private GameObject _splashGo;

		private GameObject _videoBgGo;

		private AsyncOperationHandle<GameObject> _videoBgHandle;

		private bool _videoBgHandleValid;

		public static Index Instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(11))
				{
					return WrappersManagerImpl.GetPatch(11).__Gen_Wrap_4();
				}
				return _instance;
			}
		}

		public bool HasVideoBg
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(101))
				{
					return WrappersManagerImpl.GetPatch(101).__Gen_Wrap_6(this);
				}
				return _videoBgGo != null;
			}
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(88))
			{
				WrappersManagerImpl.GetPatch(88).__Gen_Wrap_0(this);
				return;
			}
			if (_instance != null && _instance != this)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			_instance = this;
			WindowTitleLocalizer.Apply();
			Define.directLogin = false;
			AppDomain.CurrentDomain.UnhandledException += (object sender, UnhandledExceptionEventArgs e) =>
			{
				Log.Error(e.ExceptionObject.ToString());
			};
			ET.Game.InitCoreSingletons(new UnityLogger());
			ET.Singleton<TimeInfo>.Instance.FrameCountProvider = () => Time.frameCount;
			PCWindowController.Install();
			DeepLinkApplier.Initialize();
			EarlyRelayConnect.TryStart();
			EarlyDbgGwConnect.TryStart();
			VersionWatermarkDisplay.Create();
			if (GameOptions.EnableWeGameLaunch && GameOptions.WeGameGameId != 0L)
			{
				if (!WeGameNative.Initialize(GameOptions.WeGameGameId))
				{
					WeGameNative.ShowInitFailedDialog();
					Application.Quit();
				}
				else
				{
					WeGameNative.OnPlatformQuitRequested += OnWeGamePlatformQuit;
				}
			}
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(94))
			{
				WrappersManagerImpl.GetPatch(94).__Gen_Wrap_0(this);
				return;
			}
			InitCrashSight();
			MSDKBeaconUtil.Init();
			DeviceBatteryManager.Init();
			Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.High;
			StartSplashSequence();
		}

		private static void InitCrashSight()
		{
			if (WrappersManagerImpl.IsPatched(95))
			{
				WrappersManagerImpl.GetPatch(95).__Gen_Wrap_1();
				return;
			}
			CrashSightAgent.ConfigDebugMode(enable: false);
			CrashSightAgent.ConfigCrashServerUrl("https://android.crashsight.qq.com/pb/async");
			CrashSightAgent.InitWithAppId("dff95a29e4");
			CrashSightAgent.SetAppVersion(VersionManager.AppVersion);
		}

		private void StartSplashSequence()
		{
			if (WrappersManagerImpl.IsPatched(96))
			{
				WrappersManagerImpl.GetPatch(96).__Gen_Wrap_0(this);
				return;
			}
			MSDKBeaconUtil.ReportSplashStart();
			_splashHandle = Addressables.LoadAssetAsync<GameObject>("Patch/SplashUI.prefab");
			GameObject gameObject = _splashHandle.WaitForCompletion();
			if (gameObject == null)
			{
				Log.LogWarning("[Index] SplashUI.prefab load failed, skip splash");
				OnSplashComplete();
				return;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			gameObject2.name = "SplashUI";
			_splashGo = gameObject2;
			SplashUI component = gameObject2.GetComponent<SplashUI>();
			if (component != null)
			{
				component.onComplete = OnSplashComplete;
				component.StartSequence();
				Log.Info("[Index] SplashUI started");
			}
			else
			{
				Log.LogWarning("[Index] SplashUI component not found");
				UnityEngine.Object.Destroy(gameObject2);
				OnSplashComplete();
			}
		}

		private void OnSplashComplete()
		{
			if (WrappersManagerImpl.IsPatched(97))
			{
				WrappersManagerImpl.GetPatch(97).__Gen_Wrap_0(this);
				return;
			}
			Log.Info("[Index] Splash complete, continue startup");
			if (_splashGo != null)
			{
				UnityEngine.Object.Destroy(_splashGo);
				_splashGo = null;
			}
			if (_splashHandle.IsValid())
			{
				Addressables.Release(_splashHandle);
			}
			StartClientBridge();
		}

		private void StartClientBridge()
		{
			if (WrappersManagerImpl.IsPatched(98))
			{
				WrappersManagerImpl.GetPatch(98).__Gen_Wrap_0(this);
				return;
			}
			TryMountVideoBackground();
			ET.Game.AddSingleton<ClientBridge>().Start();
		}

		public void TryMountVideoBackground()
		{
			if (WrappersManagerImpl.IsPatched(99))
			{
				WrappersManagerImpl.GetPatch(99).__Gen_Wrap_0(this);
			}
			else if (openBgVideo)
			{
				MountVideoBackground();
			}
		}

		public void ShowVideoBg()
		{
			if (WrappersManagerImpl.IsPatched(102))
			{
				WrappersManagerImpl.GetPatch(102).__Gen_Wrap_0(this);
			}
			else if (openBgVideo)
			{
				if (_videoBgGo == null)
				{
					MountVideoBackground();
				}
				else if (!_videoBgGo.activeSelf)
				{
					_videoBgGo.SetActive(value: true);
				}
			}
		}

		public void HideVideoBg()
		{
			if (WrappersManagerImpl.IsPatched(103))
			{
				WrappersManagerImpl.GetPatch(103).__Gen_Wrap_0(this);
				return;
			}
			if (_videoBgGo != null)
			{
				UnityEngine.Object.Destroy(_videoBgGo);
				_videoBgGo = null;
			}
			if (_videoBgHandleValid)
			{
				if (_videoBgHandle.IsValid())
				{
					Addressables.Release(_videoBgHandle);
				}
				_videoBgHandleValid = false;
			}
		}

		private void MountVideoBackground()
		{
			if (WrappersManagerImpl.IsPatched(100))
			{
				WrappersManagerImpl.GetPatch(100).__Gen_Wrap_0(this);
				return;
			}
			if (_videoBgGo != null)
			{
				Log.LogWarning("[Index] VideoBg already exists, skip mount");
				return;
			}
			Transform transform = base.transform.Find("Global");
			if (transform == null)
			{
				Log.LogWarning("[Index] Global node not found");
				return;
			}
			Transform transform2 = transform.Find("YIUIRoot/YIUICamera");
			Camera worldCamera = ((transform2 != null) ? transform2.GetComponent<Camera>() : null);
			GameObject gameObject = new GameObject("VideoBg");
			gameObject.layer = LayerMask.NameToLayer("UI");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
			Canvas canvas = gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceCamera;
			canvas.worldCamera = worldCamera;
			canvas.planeDistance = 100f;
			canvas.sortingOrder = -100;
			canvas.vertexColorAlwaysGammaSpace = true;
			CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = new Vector2(2340f, 1080f);
			canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			canvasScaler.matchWidthOrHeight = 0f;
			_videoBgHandle = Addressables.LoadAssetAsync<GameObject>("Patch/VideoBackground.prefab");
			_videoBgHandleValid = true;
			GameObject gameObject2 = _videoBgHandle.WaitForCompletion();
			if (gameObject2 == null)
			{
				Log.LogWarning("[Index] VideoBackground.prefab load failed");
				UnityEngine.Object.Destroy(gameObject);
				Addressables.Release(_videoBgHandle);
				_videoBgHandleValid = false;
				return;
			}
			GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2, gameObject.transform);
			gameObject3.name = "VideoBackground";
			RectTransform component = gameObject3.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchorMin = new Vector2(0f, 0.5f);
				component.anchorMax = new Vector2(1f, 0.5f);
				component.anchoredPosition = Vector2.zero;
				component.sizeDelta = new Vector2(0f, 0f);
			}
			_videoBgGo = gameObject;
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(104))
			{
				WrappersManagerImpl.GetPatch(104).__Gen_Wrap_0(this);
				return;
			}
			WeGameNative.FireEvents();
			if (!_updateInput)
			{
				InputSystem.Update();
				_updateInput = true;
			}
			ET.Game.Update(Time.deltaTime, Time.realtimeSinceStartup);
		}

		private void FixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(105))
			{
				WrappersManagerImpl.GetPatch(105).__Gen_Wrap_0(this);
				return;
			}
			if (!_updateInput)
			{
				InputSystem.Update();
				_updateInput = true;
			}
			ET.Game.BeforeFixedUpdate(EngineTime.fixedDeltaTime_Orignal);
			ET.Game.FixedUpdate();
			ET.Game.LateFixedUpdate();
		}

		private void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(106))
			{
				WrappersManagerImpl.GetPatch(106).__Gen_Wrap_0(this);
				return;
			}
			_updateInput = false;
			ET.Game.LateUpdate();
			ET.Game.FrameFinishUpdate();
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (WrappersManagerImpl.IsPatched(107))
			{
				WrappersManagerImpl.GetPatch(107).__Gen_Wrap_21(this, hasFocus);
				return;
			}
			if (hasFocus)
			{
				ScreenKeepAwake.OnEnterForeground();
			}
			ET.Singleton<ClientBridge>.Instance?.OnApplicationFocus(hasFocus);
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (WrappersManagerImpl.IsPatched(108))
			{
				WrappersManagerImpl.GetPatch(108).__Gen_Wrap_21(this, pauseStatus);
				return;
			}
			if (pauseStatus)
			{
				ScreenKeepAwake.OnEnterBackground();
			}
			else
			{
				ScreenKeepAwake.OnEnterForeground();
			}
			ET.Singleton<ClientBridge>.Instance?.OnApplicationPause(pauseStatus);
			if (pauseStatus)
			{
				TssSDK.OnPause();
			}
			else
			{
				TssSDK.OnResume();
			}
			SuspendWwiseAudio(pauseStatus);
		}

		private static void SuspendWwiseAudio(bool pauseStatus)
		{
			if (WrappersManagerImpl.IsPatched(110))
			{
				WrappersManagerImpl.GetPatch(110).__Gen_Wrap_15(pauseStatus);
			}
			else if (AkSoundEngine.IsInitialized())
			{
				if (pauseStatus)
				{
					AkSoundEngine.Suspend(in_bRenderAnyway: false);
				}
				else
				{
					AkSoundEngine.WakeupFromSuspend();
				}
				AkSoundEngine.RenderAudio();
			}
		}

		private void OnApplicationQuit()
		{
			if (WrappersManagerImpl.IsPatched(111))
			{
				WrappersManagerImpl.GetPatch(111).__Gen_Wrap_0(this);
				return;
			}
			WeGameNative.OnPlatformQuitRequested -= OnWeGamePlatformQuit;
			WeGameNative.Shutdown();
			StartCoroutine(QuitAsync());
		}

		private void OnWeGamePlatformQuit()
		{
			if (WrappersManagerImpl.IsPatched(93))
			{
				WrappersManagerImpl.GetPatch(93).__Gen_Wrap_0(this);
			}
			else
			{
				Application.Quit();
			}
		}

		[IteratorStateMachine(typeof(<QuitAsync>d__37))]
		private IEnumerator QuitAsync()
		{
			if (WrappersManagerImpl.IsPatched(112))
			{
				return WrappersManagerImpl.GetPatch(112).__Gen_Wrap_29(this);
			}
			return new <QuitAsync>d__37(0);
		}

		[IteratorStateMachine(typeof(<CopyResourceToPersistentDataPath>d__38))]
		private IEnumerator CopyResourceToPersistentDataPath()
		{
			if (WrappersManagerImpl.IsPatched(119))
			{
				return WrappersManagerImpl.GetPatch(119).__Gen_Wrap_29(this);
			}
			return new <CopyResourceToPersistentDataPath>d__38(0);
		}
	}
}
