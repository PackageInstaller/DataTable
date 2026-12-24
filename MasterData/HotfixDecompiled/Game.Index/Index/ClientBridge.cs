namespace Index
{
	public class ClientBridge : ET.Singleton<ClientBridge>
	{
		private enum InitializationPhase
		{
			NotStarted,
			InitializingEncryption,
			LoadingAssemblies,
			InitializingRendering,
			Ready,
			Failed
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunAfterPatchFlow>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ClientBridge <>4__this;

			private void MoveNext()
			{
				ClientBridge clientBridge = <>4__this;
				try
				{
					clientBridge.StartGame("");
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public App app;

		public static Assembly modelAssembly;

		public static List<Assembly> CurrentAssemblies = new List<Assembly>();

		private static bool exist = false;

		private bool _inited;

		private static InitializationPhase s_InitializationPhase;

		private const string RuntimeRenderPipelineAssetAddress = "URP/URPAsset_PC.asset";

		private static AsyncOperationHandle<RenderPipelineAsset> s_runtimeRenderPipelineAssetHandle;

		private static bool s_runtimeRenderPipelineAssetHandleValid;

		private static readonly object[] param0 = new object[0];

		private static readonly object[] param1b = new object[1] { true };

		private static readonly Dictionary<string, Assembly> hotUpdateDllDict = new Dictionary<string, Assembly>();

		private static readonly string[] EventSystemAotAssemblyNames = new string[3] { "Game.Battle.Model", "Game.Battle.Function", "Game.BattleAPI" };

		public static readonly HashSet<string> DifferentialHybridAssemblyNames = new HashSet<string>
		{
			"Game.Base", "Game.BaseExt", "Game.Foundation", "Game.Function", "Game.FunctionView", "Game.Model", "Game.ModelView", "Game.Mono", "Game.Battle.Function", "Game.Battle.Model",
			"Game.BattleAPI", "Game.UI.Function", "Game.UI.Model", "DebugView.Runtime", "Game.GM", "StompyRobot", "StompyRobot.SRDebugger", "StoryFlowSys", "Game.RenderCore.Runtime", "Game.RenderCore.Extends",
			"Game.RenderCore.Extends.Event"
		};

		public static readonly HashSet<string> ProductionOptionalAssemblies = new HashSet<string> { "StompyRobot.SRDebugger", "StompyRobot", "Game.GM" };

		private MemoryStream fs;

		private MemoryStream p;

		private static Patch.PatchManager s_patchManager;

		private static HashSet<string> launchErrorCodeSet = new HashSet<string>();

		public const string HotUpdateRootDirName = "ResUpdate";

		private Type typ;

		public static bool HotUpdateReady
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(6))
				{
					return WrappersManagerImpl.GetPatch(6).__Gen_Wrap_3();
				}
				return s_InitializationPhase == InitializationPhase.Ready;
			}
		}

		public static bool Exist
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(8))
				{
					return WrappersManagerImpl.GetPatch(8).__Gen_Wrap_3();
				}
				return exist;
			}
		}

		private static List<string> AOTMetaAssemblyFiles { get; } = new List<string> { "mscorlib", "System", "System.Core", "Microsoft.Extensions.Logging", "Zlogger", "Unity.RemoteFileExplorer" };

		public static string platformDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(24))
				{
					return WrappersManagerImpl.GetPatch(24).__Gen_Wrap_5();
				}
				return HotUpdateDirNames.PlatformDir;
			}
		}

		public static event Action PostDLLLoad;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void PrepareRuntimeRendering()
		{
			if (WrappersManagerImpl.IsPatched(7))
			{
				WrappersManagerImpl.GetPatch(7).__Gen_Wrap_1();
				return;
			}
			s_InitializationPhase = InitializationPhase.NotStarted;
			hotUpdateDllDict.Clear();
			launchErrorCodeSet.Clear();
			modelAssembly = null;
		}

		public static void NotifyMapLoadingPanelOpened()
		{
			if (WrappersManagerImpl.IsPatched(9))
			{
				WrappersManagerImpl.GetPatch(9).__Gen_Wrap_1();
			}
			else if (s_patchManager != null)
			{
				s_patchManager.DestroyPatchUI();
			}
		}

		public void Start()
		{
			if (WrappersManagerImpl.IsPatched(10))
			{
				WrappersManagerImpl.GetPatch(10).__Gen_Wrap_0(this);
				return;
			}
			app = App.Instance;
			app.Init();
			exist = true;
			_inited = false;
			Patch.PatchManager patchManager = (s_patchManager = new GameObject("PatchMgr").AddComponent<Patch.PatchManager>());
			Define.GMEnable = GameOptions.EnableDebug;
			Transform transform = Index.Instance.gameObject.transform.Find("Global");
			if (!PatchOptions.EnableSkipPatch && transform != null)
			{
				Transform transform2 = transform.Find("YIUIRoot/YIUICamera");
				Camera uICamera = ((transform2 != null) ? transform2.GetComponent<Camera>() : null);
				patchManager.SetUICamera(uICamera);
			}
			patchManager.onAfterPatch = (Action<string>)Delegate.Combine(patchManager.onAfterPatch, (Action<string>)((string token) =>
			{
				RunAfterPatchFlow(token).Coroutine();
			}));
		}

		[AsyncStateMachine(typeof(<RunAfterPatchFlow>d__29))]
		private ETTask RunAfterPatchFlow(string token)
		{
			if (WrappersManagerImpl.IsPatched(13))
			{
				return WrappersManagerImpl.GetPatch(13).__Gen_Wrap_19(this, token);
			}
			<RunAfterPatchFlow>d__29 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void StartGame(string token)
		{
			if (WrappersManagerImpl.IsPatched(15))
			{
				WrappersManagerImpl.GetPatch(15).__Gen_Wrap_18(this, token);
				return;
			}
			LoadHotUpdateDll();
			if (!HotUpdateReady)
			{
				ShowLaunchErrorPopup();
				return;
			}
			typ = modelAssembly?.GetTypes().FirstOrDefault((Type type) => type.IsDefined(typeof(ClientEntryAttribute), inherit: false));
			param1b[0] = false;
			if (typ == null)
			{
				UnityEngine.Debug.LogError("ClientEntry type not found in assembly: " + modelAssembly?.FullName);
				AddLaunchErrorCode("E_1003");
			}
			MethodInfo method = typ?.GetMethod("DllPostLoad");
			if (method == null)
			{
				UnityEngine.Debug.LogError("DllPostLoad method not found in ClientEntry type. Available methods: " + string.Join(", ", (typ != null) ? ((IEnumerable)(from m in typ.GetMethods()
					select m.Name)) : ((IEnumerable)"")));
				AddLaunchErrorCode("E_1004");
			}
			if (launchErrorCodeSet.Count > 0)
			{
				ShowLaunchErrorPopup();
				return;
			}
			Action action = () =>
			{
				method.Invoke(null, param1b);
				_inited = true;
				PostDLLLoad?.Invoke();
			};
			if (s_patchManager != null)
			{
				PatchDeviceIntercept.Run(s_patchManager, afterUpdate: true, action);
			}
			else
			{
				action();
			}
		}

		public static void LoadHotUpdateDll()
		{
			if (WrappersManagerImpl.IsPatched(18))
			{
				WrappersManagerImpl.GetPatch(18).__Gen_Wrap_1();
			}
			else if (s_InitializationPhase == InitializationPhase.NotStarted)
			{
				s_InitializationPhase = InitializationPhase.InitializingEncryption;
				try
				{
					InitializeObfuzRuntime();
					s_InitializationPhase = InitializationPhase.LoadingAssemblies;
					LoadHotUpdateDllAndInitialize();
				}
				catch (Exception arg)
				{
					InitializationPhase initializationPhase = s_InitializationPhase;
					s_InitializationPhase = InitializationPhase.Failed;
					AddLaunchErrorCode("E_1001");
					UnityEngine.Debug.LogError($"[DHEInit] Initialization failed at {initializationPhase}; business startup blocked. {arg}");
				}
			}
		}

		private static void InitializeObfuzRuntime()
		{
			if (WrappersManagerImpl.IsPatched(19))
			{
				WrappersManagerImpl.GetPatch(19).__Gen_Wrap_1();
				return;
			}
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				type = assemblies[i].GetType("Obfuz.ObfuzRuntimeInitialization", throwOnError: false);
				if (type != null)
				{
					break;
				}
			}
			if (type == null)
			{
				throw new TypeLoadException("Obfuz.ObfuzRuntimeInitialization");
			}
			MethodInfo method = type.GetMethod("Initialize", BindingFlags.Static | BindingFlags.Public);
			if (method == null)
			{
				throw new MissingMethodException(type.FullName, "Initialize");
			}
			method.Invoke(null, null);
		}

		private static void LoadHotUpdateDllAndInitialize()
		{
			if (WrappersManagerImpl.IsPatched(20))
			{
				WrappersManagerImpl.GetPatch(20).__Gen_Wrap_1();
				return;
			}
			if (PatchSettings.isHybridCLR)
			{
				LoadMetadataForAOTAssemblies();
			}
			byte[] array = ReadDllBytes("a9eeeec9693252e4e8ebd112c488997d.bytes", decrypt: false);
			List<string> list = new List<string>();
			if (array != null)
			{
				list.AddRange(HotUpdateConfig.ParseAssemblyNames(array));
				if (list.Count == 0)
				{
					AddLaunchErrorCode("E_1005");
				}
			}
			else
			{
				AddLaunchErrorCode("E_1005");
			}
			if (launchErrorCodeSet.Count > 0)
			{
				s_InitializationPhase = InitializationPhase.Failed;
				return;
			}
			if (list.Count != list.Distinct(StringComparer.Ordinal).Count())
			{
				throw new InvalidOperationException("a9eeeec9693252e4e8ebd112c488997d.bytes contains duplicate assembly names.");
			}
			string[] array2 = new string[3] { "Game.RenderCore.Runtime", "Game.RenderCore.Extends", "Game.RenderCore.Extends.Event" };
			foreach (string text in array2)
			{
				if (!list.Contains(text))
				{
					throw new InvalidOperationException("Required DHE assembly missing from load config: " + text);
				}
				if (IFixAssemblies.All.Contains(text) || IFixHotPatchService.IsLoaded(text))
				{
					throw new InvalidOperationException("RenderCore cannot use both DHE and iFix: " + text);
				}
			}
			List<Assembly> list2 = new List<Assembly>
			{
				typeof(ET.Game).Assembly,
				typeof(Index).Assembly
			};
			foreach (string item in list)
			{
				Assembly assembly = getAssembly(item);
				if (assembly == null)
				{
					if (!ProductionOptionalAssemblies.Contains(item))
					{
						Log.LogError(ZString.Format("HotUpdateDllLoadFailed: {0}", item));
						AddLaunchErrorCode("E_1001");
						s_InitializationPhase = InitializationPhase.Failed;
						return;
					}
				}
				else
				{
					if (item == "Game.Function")
					{
						modelAssembly = assembly;
					}
					list2.Add(assembly);
					hotUpdateDllDict[item] = assembly;
				}
			}
			if (launchErrorCodeSet.Count > 0)
			{
				s_InitializationPhase = InitializationPhase.Failed;
				return;
			}
			s_InitializationPhase = InitializationPhase.InitializingRendering;
			InitializeRuntimeRenderingAfterAssembliesLoaded();
			LoadRuntimeRenderPipelineAsset();
			ET.Singleton<EventSystem>.Instance.Add(AssemblyHelper.GetAssemblyTypes(list2.ToArray()));
			HotUpdateModuleBootstrap.Register(list2);
			SRDebuggerBridge.Initialize(PatchSettings.isHybridCLR);
			s_InitializationPhase = InitializationPhase.Ready;
			DllPackLoader.Reset();
			UnityEngine.Debug.Log("[DHEInit] Ready: assemblies loaded, Obfuz runtime initialized, Volume stacks refreshed, RenderCore initialized.");
		}

		private static void LoadRuntimeRenderPipelineAsset()
		{
			if (WrappersManagerImpl.IsPatched(43))
			{
				WrappersManagerImpl.GetPatch(43).__Gen_Wrap_1();
				return;
			}
			if (s_runtimeRenderPipelineAssetHandleValid && s_runtimeRenderPipelineAssetHandle.IsValid() && s_runtimeRenderPipelineAssetHandle.Result != null)
			{
				ApplyRuntimeRenderPipelineAsset(s_runtimeRenderPipelineAssetHandle.Result);
				return;
			}
			AsyncOperationHandle<RenderPipelineAsset> handle = Addressables.LoadAssetAsync<RenderPipelineAsset>("URP/URPAsset_PC.asset");
			RenderPipelineAsset renderPipelineAsset = handle.WaitForCompletion();
			if (handle.Status != AsyncOperationStatus.Succeeded || renderPipelineAsset == null)
			{
				string arg = ((handle.OperationException != null) ? handle.OperationException.Message : "<none>");
				AsyncOperationStatus status = handle.Status;
				if (handle.IsValid())
				{
					Addressables.Release(handle);
				}
				throw new InvalidOperationException(string.Format("Failed to load runtime URP asset from Addressables: {0}, status={1}, error={2}", "URP/URPAsset_PC.asset", status, arg));
			}
			s_runtimeRenderPipelineAssetHandle = handle;
			s_runtimeRenderPipelineAssetHandleValid = true;
			ApplyRuntimeRenderPipelineAsset(renderPipelineAsset);
		}

		private static void ApplyRuntimeRenderPipelineAsset(RenderPipelineAsset asset)
		{
			if (WrappersManagerImpl.IsPatched(44))
			{
				WrappersManagerImpl.GetPatch(44).__Gen_Wrap_0(asset);
				return;
			}
			GraphicsSettings.renderPipelineAsset = asset;
			int qualityLevel = QualitySettings.GetQualityLevel();
			int num = QualitySettings.names.Length;
			for (int i = 0; i < num; i++)
			{
				QualitySettings.SetQualityLevel(i, applyExpensiveChanges: false);
				QualitySettings.renderPipeline = asset;
			}
			QualitySettings.SetQualityLevel(qualityLevel, applyExpensiveChanges: false);
			UnityEngine.Debug.Log($"[DHEInit] Runtime render pipeline asset applied to GraphicsSettings and {num} quality levels: {asset.name}");
		}

		private static void InitializeRuntimeRenderingAfterAssembliesLoaded()
		{
			if (WrappersManagerImpl.IsPatched(37))
			{
				WrappersManagerImpl.GetPatch(37).__Gen_Wrap_1();
				return;
			}
			VolumeManager.RefreshComponentTypes();
			VolumeManager volumeManager = VolumeManager.instance;
			int num = 0;
			string[] array = new string[3] { "Game.RenderCore.Runtime", "Game.RenderCore.Extends", "Game.RenderCore.Extends.Event" };
			foreach (string text in array)
			{
				Type[] types = hotUpdateDllDict[text].GetTypes();
				foreach (Type type in types)
				{
					if (type.CustomAttributes.Any((CustomAttributeData attribute) => attribute.AttributeType.FullName == "Unity.Jobs.DOTSCompilerGeneratedAttribute"))
					{
						MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
						foreach (MethodInfo methodInfo in methods)
						{
							if (methodInfo.IsDefined(typeof(RuntimeInitializeOnLoadMethodAttribute), inherit: false))
							{
								methodInfo.Invoke(null, null);
							}
						}
					}
					if (type.IsAbstract || !type.IsSubclassOf(typeof(VolumeComponent)))
					{
						continue;
					}
					VolumeComponent component = volumeManager.stack.GetComponent(type);
					if (component == null)
					{
						throw new InvalidOperationException("Volume type was not registered after DHE load: " + type.FullName + ", assembly=" + text);
					}
					for (int num3 = 0; num3 < component.parameters.Count; num3++)
					{
						if (component.parameters[num3] == null)
						{
							throw new InvalidOperationException($"Uninitialized Volume parameter after DHE load: {type.FullName}, index={num3}");
						}
					}
					num++;
				}
			}
			Type type2 = hotUpdateDllDict["Game.RenderCore.Runtime"].GetType("VGame.RenderCore.RenderCoreRuntimeInitialization", throwOnError: true);
			MethodInfo method = type2.GetMethod("Initialize", BindingFlags.Static | BindingFlags.Public);
			if (method == null)
			{
				throw new MissingMethodException(type2.FullName, "Initialize");
			}
			method.Invoke(null, null);
			UnityEngine.Debug.Log($"[DHEInit] RenderCore Volume types validated: {num}; total={volumeManager.baseComponentTypeArray.Length}");
		}

		private static void AddEventSystemAotAssemblies(List<Assembly> assemblies)
		{
			if (WrappersManagerImpl.IsPatched(56))
			{
				WrappersManagerImpl.GetPatch(56).__Gen_Wrap_0(assemblies);
				return;
			}
			Assembly[] assemblies2 = AppDomain.CurrentDomain.GetAssemblies();
			Dictionary<string, Assembly> dictionary = new Dictionary<string, Assembly>(StringComparer.Ordinal);
			Assembly[] array = assemblies2;
			foreach (Assembly assembly in array)
			{
				string name = assembly.GetName().Name;
				if (!dictionary.ContainsKey(name))
				{
					dictionary.Add(name, assembly);
				}
			}
			HashSet<Assembly> hashSet = new HashSet<Assembly>(assemblies);
			string[] eventSystemAotAssemblyNames = EventSystemAotAssemblyNames;
			foreach (string text in eventSystemAotAssemblyNames)
			{
				if (!dictionary.TryGetValue(text, out var value))
				{
					Log.LogError(ZString.Format("AOT assembly not loaded: {0}", text));
				}
				else if (hashSet.Add(value))
				{
					assemblies.Add(value);
				}
			}
		}

		public static Assembly GetHotUpdateDll(string assemblyName)
		{
			if (WrappersManagerImpl.IsPatched(57))
			{
				return WrappersManagerImpl.GetPatch(57).__Gen_Wrap_11(assemblyName);
			}
			if (hotUpdateDllDict.ContainsKey(assemblyName))
			{
				return hotUpdateDllDict[assemblyName];
			}
			return null;
		}

		private static void AddLaunchErrorCode(string errorCode)
		{
			if (WrappersManagerImpl.IsPatched(30))
			{
				WrappersManagerImpl.GetPatch(30).__Gen_Wrap_0(errorCode);
			}
			else
			{
				launchErrorCodeSet.Add(errorCode);
			}
		}

		private string GetLaunchErrorInfo()
		{
			if (WrappersManagerImpl.IsPatched(52))
			{
				return WrappersManagerImpl.GetPatch(52).__Gen_Wrap_16(this);
			}
			List<string> list = new List<string>();
			foreach (string item in launchErrorCodeSet)
			{
				if (LaunchErrorDefine.LaunchErrorMessagesDict.ContainsKey(item))
				{
					list.Add(LaunchErrorDefine.LaunchErrorMessagesDict[item]);
				}
			}
			List<string> values = launchErrorCodeSet.ToList();
			return ZString.Concat("错误码: ", string.Join("、", values), "\n\n", "详细信息: ", string.Join("、", list));
		}

		private void ShowLaunchErrorPopup()
		{
			if (WrappersManagerImpl.IsPatched(51))
			{
				WrappersManagerImpl.GetPatch(51).__Gen_Wrap_0(this);
				return;
			}
			string launchErrorInfo = GetLaunchErrorInfo();
			try
			{
				AsyncOperationHandle<GameObject> handler = Addressables.LoadAssetAsync<GameObject>("Patch/LaunchErrorPopup.prefab");
				handler.WaitForCompletion();
				UnityEngine.Object.Instantiate(handler.Result).GetComponent<LaunchErrorPopup>().ShowPopup("游戏启动失败", launchErrorInfo, "退出", () =>
				{
					Addressables.Release(handler);
					AppHelper.Quit();
				});
			}
			catch (Exception ex)
			{
				Log.LogError(ZString.Format("ShowLaunchErrorPopup display failed, changed to print message: exception: {0}, errorInfo: {1}", ex.Message, launchErrorInfo));
			}
		}

		private static void LoadMetadataForAOTAssemblies()
		{
			if (WrappersManagerImpl.IsPatched(21))
			{
				WrappersManagerImpl.GetPatch(21).__Gen_Wrap_1();
			}
		}

		private static Assembly getAssembly(string name)
		{
			if (WrappersManagerImpl.IsPatched(31))
			{
				return WrappersManagerImpl.GetPatch(31).__Gen_Wrap_11(name);
			}
			string name2 = name;
			Assembly assembly = null;
			if (!PatchSettings.isHybridCLR)
			{
				assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == name2);
			}
			else if (DifferentialHybridAssemblyNames.Contains(name2))
			{
				assembly = LoadDifferentialHybridAssembly(name2);
			}
			else
			{
				byte[] array = ReadDllBytes(ZString.Concat(name2, ".dll.bytes"));
				if (array != null && array.Length != 0)
				{
					try
					{
						assembly = Assembly.Load(array);
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
						return null;
					}
				}
			}
			if (assembly == null)
			{
				Log.LogWarning(ZString.Format("getAssembly is null, name: {0},Patch.PatchSettings.isHybridCLR: {1}", name2, PatchSettings.isHybridCLR));
			}
			return assembly;
		}

		private static Assembly LoadDifferentialHybridAssembly(string name)
		{
			if (WrappersManagerImpl.IsPatched(34))
			{
				return WrappersManagerImpl.GetPatch(34).__Gen_Wrap_11(name);
			}
			string name2 = name;
			byte[] array = ReadDllBytes(ZString.Concat(name2, ".dll.bytes"));
			byte[] array2 = ReadDllBytes(ZString.Concat(name2, ".mv.bytes"), decrypt: false);
			byte[] array3 = ReadDllBytes(ZString.Concat("OriginalMetaVersions/", name2, ".mv.bytes"), decrypt: false);
			bool flag = ProductionOptionalAssemblies.Contains(name2);
			LoadImageErrorCode loadImageErrorCode;
			try
			{
				if (array != null && array.Length != 0 && array2 != null && array3 != null)
				{
					loadImageErrorCode = RuntimeApi.LoadDifferentialHybridAssemblyWithMetaVersion(array, null, array3, array2);
					Log.LogInfo($"Load DHE Assembly with DHE, asm:{name2}, result:{loadImageErrorCode}");
				}
				else
				{
					if (!flag)
					{
						Log.LogError($"[DHE] Necessary assembly load failed: {name2}, dllBytes:{array != null && array.Length != 0}, currentMeta:{array2 != null}, originalMeta:{array3 != null}");
						AddLaunchErrorCode("E_1001");
						return null;
					}
					Log.LogInfo($"[DHE] Optional assembly skipped: {name2}, dllBytes:{array != null && array.Length != 0}, currentMeta:{array2 != null}, originalMeta:{array3 != null}");
					loadImageErrorCode = RuntimeApi.LoadOriginalDifferentialHybridAssembly(name2);
					Log.LogInfo($"Load DHE Assembly with Origin, asm:{name2}, result:{loadImageErrorCode}");
				}
			}
			catch (Exception ex)
			{
				if (flag)
				{
					Log.LogInfo("[DHE] Optional assembly load skipped: " + name2 + ", exception:" + ex.Message);
					return null;
				}
				throw;
			}
			if (loadImageErrorCode != LoadImageErrorCode.OK)
			{
				if (flag)
				{
					Log.LogWarning($"[DHE] Optional assembly load failed and skipped: {name2}, err:{loadImageErrorCode}");
				}
				return null;
			}
			return AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == name2);
		}

		public static string GetHotUpdateDllPath()
		{
			if (WrappersManagerImpl.IsPatched(23))
			{
				return WrappersManagerImpl.GetPatch(23).__Gen_Wrap_5();
			}
			if (!GameOptions.EnableAALoadDll)
			{
				return Path.Combine(Application.persistentDataPath, "ResUpdate", platformDir, "ae4c7e11acc1d072a82a20d9a181bd7f");
			}
			return "HotUpdateDlls";
		}

		public static byte[] ReadDllBytes(string path, bool decrypt = true)
		{
			if (WrappersManagerImpl.IsPatched(22))
			{
				return WrappersManagerImpl.GetPatch(22).__Gen_Wrap_8(path, decrypt);
			}
			string text = Path.Combine(GetHotUpdateDllPath(), path);
			if (!GameOptions.EnableAALoadDll)
			{
				text = (File.Exists(text) ? ZString.Concat("file:///", text) : Path.Combine(Application.streamingAssetsPath, "ae4c7e11acc1d072a82a20d9a181bd7f", path));
				if (!HasHotUpdateLooseDll(path))
				{
					byte[] array = ReadFromDllPack(path, decrypt);
					if (array != null)
					{
						return array;
					}
				}
			}
			else
			{
				text = "HotUpdateDlls/" + path;
			}
			return ReadAndDecryption(text, decrypt);
		}

		private static bool HasHotUpdateLooseDll(string path)
		{
			if (WrappersManagerImpl.IsPatched(25))
			{
				return WrappersManagerImpl.GetPatch(25).__Gen_Wrap_6(path);
			}
			string path2 = Path.Combine("ae4c7e11acc1d072a82a20d9a181bd7f", path);
			if (!File.Exists(Path.Combine(PatchPathLayout.PufferPlatformRoot, path2)))
			{
				return File.Exists(Path.Combine(PatchPathLayout.HotUpdatePlatformRoot, path2));
			}
			return true;
		}

		private static byte[] ReadFromDllPack(string path, bool decrypt)
		{
			if (WrappersManagerImpl.IsPatched(26))
			{
				return WrappersManagerImpl.GetPatch(26).__Gen_Wrap_8(path, decrypt);
			}
			if (!DllPackLoader.Available)
			{
				return null;
			}
			byte[] array = DllPackLoader.Read(path);
			if (array == null)
			{
				return null;
			}
			if (!decrypt)
			{
				return array;
			}
			byte[] array2 = DecryptDllBytes(array);
			if (array2 == null)
			{
				UnityEngine.Debug.LogError("[ClientBridge] 容器内条目解密失败: " + path);
			}
			return array2;
		}

		private static byte[] DecryptDllBytes(byte[] input)
		{
			if (WrappersManagerImpl.IsPatched(27))
			{
				return WrappersManagerImpl.GetPatch(27).__Gen_Wrap_7(input);
			}
			if (input == null || input.Length < 64)
			{
				return null;
			}
			int num = input.Length;
			byte[] array = new byte[num - 8];
			Buffer.BlockCopy(input, 0, array, 0, num - 8);
			ulong num2 = 0uL;
			for (int i = 0; i < 8; i++)
			{
				num2 |= (ulong)input[num - 8 + i] << i * 8;
			}
			byte[] array2 = new byte[128];
			ulong num3 = 255uL;
			for (int j = 0; j < 4; j++)
			{
				ulong num4 = num3 << j * 8;
				ulong num5 = num2 & num4;
				ulong num6 = num2 & ~num4;
				for (int k = 0; k < 4; k++)
				{
					ulong num7 = num3 << (7 - k) * 8;
					ulong num8 = num2 & num7;
					ulong num9 = num6 & ~num7;
					int num10 = (7 - k - j) * 8;
					ulong num11 = num9 | (num8 >> num10) | (num5 << num10);
					for (int l = 0; l < 8; l++)
					{
						array2[(j * 4 + k) * 8 + l] = (byte)((num11 >> l * 8) & num3);
					}
				}
			}
			for (int m = 0; m < array.Length; m++)
			{
				array[m] ^= array2[m % 128];
			}
			return array;
		}

		private static void CheckDllLocation(string assemblyName)
		{
			if (WrappersManagerImpl.IsPatched(58))
			{
				WrappersManagerImpl.GetPatch(58).__Gen_Wrap_0(assemblyName);
				return;
			}
			string assemblyName2 = assemblyName;
			if (AppDomain.CurrentDomain.GetAssemblies().Any((Assembly a) => a.GetName().Name == assemblyName2))
			{
				UnityEngine.Debug.LogError("[ClientBridge] 程序集" + assemblyName2 + "已在底包中");
				return;
			}
			string text = ZString.Concat(assemblyName2, ".dll.bytes");
			if (File.Exists(Path.Combine(Application.persistentDataPath, "ResUpdate", platformDir, "ae4c7e11acc1d072a82a20d9a181bd7f", text)))
			{
				UnityEngine.Debug.LogError("[ClientBridge] ResUpdate中存在" + text);
				return;
			}
			string uri = Path.Combine(Application.streamingAssetsPath, "ae4c7e11acc1d072a82a20d9a181bd7f", text);
			bool flag = false;
			using (UnityWebRequest unityWebRequest = UnityWebRequest.Get(uri))
			{
				unityWebRequest.SendWebRequest();
				while (!unityWebRequest.isDone)
				{
				}
				if (unityWebRequest.result == UnityWebRequest.Result.Success && unityWebRequest.downloadedBytes != 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				UnityEngine.Debug.LogError("[ClientBridge] 程序集" + assemblyName2 + "在streamingAssetsPath中");
			}
			else
			{
				UnityEngine.Debug.LogError("[ClientBridge] 程序集" + assemblyName2 + "根本不存在");
			}
		}

		private static byte[] ReadAndDecryption(string fullPath, bool decrypt)
		{
			if (WrappersManagerImpl.IsPatched(28))
			{
				return WrappersManagerImpl.GetPatch(28).__Gen_Wrap_8(fullPath, decrypt);
			}
			try
			{
				MemoryStream memoryStream = ReadFileToMemoryStream(fullPath);
				if (memoryStream == null)
				{
					return null;
				}
				if (!decrypt)
				{
					return memoryStream.GetBuffer();
				}
				int num = (int)memoryStream.Length;
				if (num < 64)
				{
					return null;
				}
				byte[] array = new byte[num - 8];
				byte[] array2 = new byte[8];
				memoryStream.Read(array, 0, num - 8);
				memoryStream.Read(array2, 0, 8);
				ulong num2 = 0uL;
				for (int i = 0; i < array2.Length; i++)
				{
					num2 |= (ulong)array2[i] << i * 8;
				}
				byte[] array3 = new byte[128];
				ulong num3 = 255uL;
				for (int j = 0; j < 4; j++)
				{
					ulong num4 = num3 << j * 8;
					ulong num5 = num2 & num4;
					ulong num6 = num2 & ~num4;
					for (int k = 0; k < 4; k++)
					{
						ulong num7 = num3 << (7 - k) * 8;
						ulong num8 = num2 & num7;
						ulong num9 = num6 & ~num7;
						int num10 = (7 - k - j) * 8;
						ulong num11 = num9 | (num8 >> num10) | (num5 << num10);
						for (int l = 0; l < 8; l++)
						{
							array3[(j * 4 + k) * 8 + l] = (byte)((num11 >> l * 8) & num3);
						}
					}
				}
				for (int m = 0; m < array.Length; m++)
				{
					array[m] ^= array3[m % 128];
				}
				return array;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ReadAndDecryption " + fullPath + " error: " + ex.Message);
				return null;
			}
		}

		private static MemoryStream ReadFileToMemoryStream(string path, bool logError = false)
		{
			if (WrappersManagerImpl.IsPatched(29))
			{
				return WrappersManagerImpl.GetPatch(29).__Gen_Wrap_9(path, logError);
			}
			try
			{
				if (GameOptions.EnableAALoadDll)
				{
					TextAsset textAsset = Addressables.LoadAssetAsync<TextAsset>(path).WaitForCompletion();
					if (textAsset == null)
					{
						return null;
					}
					byte[] bytes = textAsset.bytes;
					return new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true);
				}
				string text = path;
				string text2 = path.Replace('\\', '/');
				string value = "/ae4c7e11acc1d072a82a20d9a181bd7f/";
				int num = text2.IndexOf(value, StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					text = text2.Substring(num + 1);
				}
				byte[] array = PatchPathLayout.ReadBytes(text);
				if (array == null || array.Length == 0)
				{
					if (logError)
					{
						Log.LogError(ZString.Format("Load Assembly Failed via PatchPathLayout: {0}", text));
					}
					return null;
				}
				return new MemoryStream(array, 0, array.Length, writable: true, publiclyVisible: true);
			}
			catch (Exception ex)
			{
				Log.LogError(ZString.Format("ReadFileToMemoryStream exception, path: {0}, error: {1}", path, ex.Message));
				return null;
			}
		}

		public void OnApplicationFocus(bool hasFocus)
		{
			if (WrappersManagerImpl.IsPatched(61))
			{
				WrappersManagerImpl.GetPatch(61).__Gen_Wrap_21(this, hasFocus);
			}
			else if (_inited)
			{
				typ.GetMethod("OnApplicationFocus").Invoke(null, new object[1] { hasFocus });
			}
		}

		public void OnApplicationPause(bool pauseStatus)
		{
			if (WrappersManagerImpl.IsPatched(62))
			{
				WrappersManagerImpl.GetPatch(62).__Gen_Wrap_21(this, pauseStatus);
			}
			else if (_inited)
			{
				typ.GetMethod("OnApplicationPause").Invoke(null, new object[1] { pauseStatus });
			}
		}

		public void OnApplicationQuit()
		{
			if (WrappersManagerImpl.IsPatched(63))
			{
				WrappersManagerImpl.GetPatch(63).__Gen_Wrap_0(this);
			}
			else if (_inited)
			{
				typ.GetMethod("OnApplicationQuit").Invoke(null, null);
				app.Destroy();
			}
		}
	}
}
