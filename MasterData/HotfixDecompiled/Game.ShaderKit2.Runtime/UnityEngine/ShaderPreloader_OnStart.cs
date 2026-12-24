namespace UnityEngine
{
	public class ShaderPreloader_OnStart : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass40_0
		{
			public bool done;

			public ShaderPreloader_OnStart <>4__this;

			internal void <WarmupUnits>b__0(ShaderWarmup w)
			{
				<>4__this._shaderWarmupList.Remove(w);
				done = true;
			}
		}

		[CompilerGenerated]
		private sealed class <WarmupUnits>d__40 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public ShaderPreloader_OnStart <>4__this;

			private <>c__DisplayClass40_0 <>8__1;

			private bool <mobile>5__2;

			private int <maxDrawPerFrame>5__3;

			private int <warmed>5__4;

			private int <missing>5__5;

			private float <startTime>5__6;

			private int <i>5__7;

			private string <address>5__8;

			private float <resumeTime>5__9;

			private ShaderWarmup <warmup>5__10;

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
			public <WarmupUnits>d__40(int <>1__state)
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
				ShaderPreloader_OnStart shaderPreloader_OnStart = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					shaderPreloader_OnStart._unitsRunning = true;
					SetFlag("ShaderWarmupStartupUnitsRunning", on: true);
					<mobile>5__2 = Application.isMobilePlatform;
					<maxDrawPerFrame>5__3 = ResolveMaxDrawPerFrame();
					<warmed>5__4 = 0;
					<missing>5__5 = 0;
					<startTime>5__6 = Time.realtimeSinceStartup;
					Log.Info(ZString.Format("{0} 开始：{1} 个单位，分级 L{2}", "[ShaderPreloader_OnStart][战斗单位]", shaderPreloader_OnStart._unitQueue.Count, shaderPreloader_OnStart._unitLevel));
					<i>5__7 = 0;
					goto IL_0381;
				case 2:
					<>1__state = -1;
					goto IL_0136;
				case 3:
				{
					<>1__state = -1;
					AsyncOperationHandle<GameObject> loadingUnit = shaderPreloader_OnStart._loadingUnit;
					shaderPreloader_OnStart._loadingUnit = default;
					if (shaderPreloader_OnStart._unitsStopped)
					{
						ReleaseUnitHandle(loadingUnit);
						break;
					}
					if (loadingUnit.Status != AsyncOperationStatus.Succeeded || loadingUnit.Result == null)
					{
						if (loadingUnit.IsValid())
						{
							Addressables.Release(loadingUnit);
						}
						<missing>5__5++;
					}
					else
					{
						<warmup>5__10 = loadingUnit.Result.GetComponent<ShaderWarmup>();
						List<string> list = ((<warmup>5__10 != null) ? SelectUnitGroups(<warmup>5__10, shaderPreloader_OnStart._unitLevel, <mobile>5__2) : null);
						if (list != null && list.Count != 0)
						{
							<>8__1.done = false;
							<warmup>5__10._warmupType = ShaderWarmUpType.SinglePrefab;
							<warmup>5__10._prefabNameList = list;
							<warmup>5__10._enableCheckTimeOut = false;
							<warmup>5__10._maxDrawPerFrame = <maxDrawPerFrame>5__3;
							<warmup>5__10._logTag = ZString.Concat("[ShaderPreloader_OnStart][战斗单位]", "[", Path.GetFileNameWithoutExtension(<address>5__8), "]");
							<warmup>5__10.SetCompleteCallback((ShaderWarmup w) =>
							{
								<>8__1.<>4__this._shaderWarmupList.Remove(w);
								<>8__1.done = true;
							});
							shaderPreloader_OnStart._shaderWarmupList.Add(<warmup>5__10);
							shaderPreloader_OnStart._currentUnit = <warmup>5__10;
							<warmup>5__10.transform.SetParent(null, worldPositionStays: false);
							goto IL_0311;
						}
						Addressables.ReleaseInstance(loadingUnit.Result);
					}
					goto IL_036f;
				}
				case 4:
					{
						<>1__state = -1;
						goto IL_0311;
					}
					IL_0311:
					if (!<>8__1.done && !shaderPreloader_OnStart._destroyed && <warmup>5__10 != null)
					{
						<>2__current = null;
						<>1__state = 4;
						return true;
					}
					shaderPreloader_OnStart._currentUnit = null;
					if (<>8__1.done)
					{
						<warmed>5__4++;
					}
					<>8__1 = null;
					<address>5__8 = null;
					<warmup>5__10 = null;
					goto IL_036f;
					IL_036f:
					<i>5__7++;
					goto IL_0381;
					IL_0136:
					if (!shaderPreloader_OnStart._destroyed && Time.realtimeSinceStartup < <resumeTime>5__9)
					{
						<>2__current = null;
						<>1__state = 2;
						return true;
					}
					shaderPreloader_OnStart._loadingUnit = Addressables.InstantiateAsync(<address>5__8, shaderPreloader_OnStart.GetStagingRoot());
					<>2__current = shaderPreloader_OnStart._loadingUnit;
					<>1__state = 3;
					return true;
					IL_0381:
					if (<i>5__7 >= shaderPreloader_OnStart._unitQueue.Count || shaderPreloader_OnStart._destroyed || shaderPreloader_OnStart._unitsStopped)
					{
						break;
					}
					<>8__1 = new <>c__DisplayClass40_0();
					<>8__1.<>4__this = shaderPreloader_OnStart;
					<address>5__8 = shaderPreloader_OnStart._unitQueue[<i>5__7];
					if (!AssetExists(<address>5__8))
					{
						<missing>5__5++;
						goto IL_036f;
					}
					<resumeTime>5__9 = Time.realtimeSinceStartup + UnitGapSeconds;
					goto IL_0136;
				}
				if (shaderPreloader_OnStart._destroyed)
				{
					return false;
				}
				shaderPreloader_OnStart.ReleaseShaderHold();
				shaderPreloader_OnStart._unitsRunning = false;
				EndRun("ShaderWarmupStartupUnitsRunning", "ShaderWarmupStartupUnitsUnfinished");
				Log.Info(ZString.Format("{0} {1}：预热 {2} 个单位，找不到 {3} 个，耗时 {4:F1}s", "[ShaderPreloader_OnStart][战斗单位]", shaderPreloader_OnStart._unitsStopped ? "内存告警中止" : "完成", <warmed>5__4, <missing>5__5, Time.realtimeSinceStartup - <startTime>5__6));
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

		public List<ShaderWarmup> _shaderWarmupList = new List<ShaderWarmup>();

		private bool _isWarmupCompleted;

		private float _lastReportedProgress;

		private float _lastProgressUpdateTime;

		private const float PROGRESS_UPDATE_INTERVAL = 1f;

		private bool isWarming;

		private const string UnitLogTag = "[ShaderPreloader_OnStart][战斗单位]";

		private const string UnitRunningPrefsKey = "ShaderWarmupStartupUnitsRunning";

		private const string UnitUnfinishedPrefsKey = "ShaderWarmupStartupUnitsUnfinished";

		private const string CategoryRunningPrefsKey = "ShaderWarmupStartupCategoryRunning";

		private const string CategoryUnfinishedPrefsKey = "ShaderWarmupStartupCategoryUnfinished";

		private const int MaxUnfinishedRuns = 2;

		private const int DefaultUnitLevel = 3;

		private readonly List<string> _unitQueue = new List<string>();

		private int _unitLevel = 3;

		private bool _unitsStarted;

		private bool _unitsRunning;

		private bool _categoryRunning;

		private bool _destroyed;

		private bool _released;

		private bool _unitsStopped;

		private const float LowMemorySuspendSeconds = 30f;

		private ShaderWarmup _currentUnit;

		private const string MainWarmupAddress = "ShaderCollection/ShaderVariantsPrefab.prefab";

		private AsyncOperationHandle<GameObject> _shaderHold;

		private Transform _stagingRoot;

		private AsyncOperationHandle<GameObject> _loadingUnit;

		public static float UnitGapSeconds = 0.2f;

		public static int MobileMaxDrawPerFrame = 25;

		private static ShaderPreloader_OnStart _instance = null;

		public static ShaderPreloader_OnStart Instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(11))
				{
					return WrappersManagerImpl.GetPatch(11).__Gen_Wrap_7();
				}
				if (_instance == null)
				{
					_instance = (ShaderPreloader_OnStart)Object.FindObjectOfType(typeof(ShaderPreloader_OnStart));
					if (_instance == null)
					{
						GameObject gameObject = new GameObject();
						_instance = gameObject.AddComponent<ShaderPreloader_OnStart>();
						gameObject.name = typeof(ShaderPreloader_OnStart).ToString();
					}
				}
				return _instance;
			}
		}

		public static ShaderPreloader_OnStart GetInstance()
		{
			if (WrappersManagerImpl.IsPatched(12))
			{
				return WrappersManagerImpl.GetPatch(12).__Gen_Wrap_7();
			}
			return _instance;
		}

		public void DoDestroy()
		{
			if (WrappersManagerImpl.IsPatched(13))
			{
				WrappersManagerImpl.GetPatch(13).__Gen_Wrap_2(this);
				return;
			}
			Log.Info("[ShaderPreloader_OnStart] 下载热更完毕了，底包还预热完, 超时, 进行销毁，避免影响游戏进程， 后面交给正式的 ShderPreloader 组件！");
			ReleaseAll(waitLoadingUnit: true);
			Object.DestroyImmediate(gameObject);
			_instance = null;
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(29))
			{
				WrappersManagerImpl.GetPatch(29).__Gen_Wrap_2(this);
				return;
			}
			ReleaseAll(waitLoadingUnit: false);
			if (_instance == this)
			{
				_instance = null;
			}
		}

		private void ReleaseAll(bool waitLoadingUnit)
		{
			if (WrappersManagerImpl.IsPatched(14))
			{
				WrappersManagerImpl.GetPatch(14).__Gen_Wrap_9(this, waitLoadingUnit);
				return;
			}
			bool waitLoadingUnit2 = waitLoadingUnit;
			if (!_released)
			{
				_released = true;
				_destroyed = true;
				Application.lowMemory -= OnLowMemory;
				TryRun(() =>
				{
					ReleaseLoadingUnit(waitLoadingUnit2);
				}, "释放加载中的单位");
				TryRun(ReleaseShaderHold, "释放 shader 持有");
				TryRun(ReleaseWarmupInstances, "释放预热实例");
				TryRun(ClearRunningFlags, "清除运行标记");
			}
		}

		public void PreloadCommonShader(GameObject shaderVariantsGo)
		{
			if (WrappersManagerImpl.IsPatched(30))
			{
				WrappersManagerImpl.GetPatch(30).__Gen_Wrap_11(this, shaderVariantsGo);
			}
			else
			{
				if (isWarming)
				{
					return;
				}
				isWarming = true;
				if (ShouldSkipUnfinished("ShaderWarmupStartupCategoryRunning", "ShaderWarmupStartupCategoryUnfinished"))
				{
					Log.Warning("[ShaderPreloader_OnStart] 跳过：底包预热连续没有正常结束（闪退或被杀进程）");
					if (shaderVariantsGo != null)
					{
						Addressables.ReleaseInstance(shaderVariantsGo);
					}
					return;
				}
				Log.Info("[ShaderPreloader_OnStart] PreloadCommonShader 开始");
				SetFlag("ShaderWarmupStartupCategoryRunning", on: true);
				_categoryRunning = true;
				Application.lowMemory += OnLowMemory;
				ApplyRecordedQuality();
				PrepareUnitQueue((shaderVariantsGo != null) ? shaderVariantsGo.GetComponent<ShaderWarmup>() : null);
				if (_unitQueue.Count > 0)
				{
					_shaderHold = Addressables.LoadAssetAsync<GameObject>("ShaderCollection/ShaderVariantsPrefab.prefab");
				}
				PreloadShader(shaderVariantsGo, ShaderWarmUpType.Character | ShaderWarmUpType.Effect | ShaderWarmUpType.Scene | ShaderWarmUpType.UI | ShaderWarmUpType.Common | ShaderWarmUpType.CustomSVC_XUZHANG | ShaderWarmUpType.CharacterCapture);
			}
		}

		private static void ApplyRecordedQuality()
		{
			if (WrappersManagerImpl.IsPatched(33))
			{
				WrappersManagerImpl.GetPatch(33).__Gen_Wrap_12();
				return;
			}
			int num = PlayerPrefs.GetInt("ShaderWarmupQuality", 0);
			if (num > 0)
			{
				ShaderWarmup.SetWarmupQuality(num);
				Log.Info(ZString.Format("[ShaderPreloader_OnStart] 按记录的档位 {0} 预热", (EGraphicQuality)num));
			}
		}

		private void PrepareUnitQueue(ShaderWarmup main)
		{
			if (WrappersManagerImpl.IsPatched(35))
			{
				WrappersManagerImpl.GetPatch(35).__Gen_Wrap_11(this, main);
				return;
			}
			_unitQueue.Clear();
			if (PlayerPrefs.GetInt("ShaderWarmupStartupUnits", 1) == 0)
			{
				Log.Info(ZString.Concat("[ShaderPreloader_OnStart][战斗单位]", " 跳过：热更侧关闭了启动预热战斗单位"));
				return;
			}
			if (ShouldSkipUnfinished("ShaderWarmupStartupUnitsRunning", "ShaderWarmupStartupUnitsUnfinished"))
			{
				Log.Warning(ZString.Concat("[ShaderPreloader_OnStart][战斗单位]", " 跳过：单位预热连续没有正常结束（闪退或被杀进程）"));
				return;
			}
			string[] array = PlayerPrefs.GetString("ShaderWarmupRecentUnits", string.Empty).Split(';');
			foreach (string address in array)
			{
				AddUnit(address);
			}
			if (main != null && main.startupWarmupUnits != null)
			{
				foreach (string startupWarmupUnit in main.startupWarmupUnits)
				{
					AddUnit(startupWarmupUnit);
				}
			}
			_unitLevel = Mathf.Clamp(PlayerPrefs.GetInt("ShaderWarmupBattleLevel", 3), 1, 4);
		}

		private void AddUnit(string address)
		{
			if (WrappersManagerImpl.IsPatched(36))
			{
				WrappersManagerImpl.GetPatch(36).__Gen_Wrap_11(this, address);
			}
			else if (!string.IsNullOrEmpty(address) && !_unitQueue.Contains(address))
			{
				_unitQueue.Add(address);
			}
		}

		[IteratorStateMachine(typeof(<WarmupUnits>d__40))]
		private IEnumerator WarmupUnits()
		{
			if (WrappersManagerImpl.IsPatched(41))
			{
				return WrappersManagerImpl.GetPatch(41).__Gen_Wrap_21(this);
			}
			return new <WarmupUnits>d__40(0)
			{
				<>4__this = this
			};
		}

		private static List<string> SelectUnitGroups(ShaderWarmup unit, int level, bool mobile)
		{
			if (WrappersManagerImpl.IsPatched(49))
			{
				return WrappersManagerImpl.GetPatch(49).__Gen_Wrap_19(unit, level, mobile);
			}
			List<string> list = new List<string>();
			foreach (SerializeShaderVariantList item in unit.prefabShaderVariantsListNew)
			{
				string flagName = item.flagName;
				if (!string.IsNullOrEmpty(flagName) && item.shaderVariants != null && item.shaderVariants.Count != 0 && (!mobile || !flagName.Contains("|pc")))
				{
					list.Add(flagName);
				}
			}
			return list;
		}

		private static bool AssetExists(string address)
		{
			if (WrappersManagerImpl.IsPatched(47))
			{
				return WrappersManagerImpl.GetPatch(47).__Gen_Wrap_17(address);
			}
			if (string.IsNullOrEmpty(address))
			{
				return false;
			}
			foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
			{
				if (resourceLocator.Locate(address, typeof(GameObject), out var _))
				{
					return true;
				}
			}
			return false;
		}

		private static int ResolveMaxDrawPerFrame()
		{
			if (WrappersManagerImpl.IsPatched(39))
			{
				return WrappersManagerImpl.GetPatch(39).__Gen_Wrap_16();
			}
			if (!Application.isMobilePlatform)
			{
				return -1;
			}
			return PlayerPrefs.GetInt("ShaderWarmupStartupMaxDrawPerFrame", MobileMaxDrawPerFrame);
		}

		private Transform GetStagingRoot()
		{
			if (WrappersManagerImpl.IsPatched(48))
			{
				return WrappersManagerImpl.GetPatch(48).__Gen_Wrap_18(this);
			}
			if (_stagingRoot == null)
			{
				GameObject gameObject = new GameObject("UnitStaging");
				gameObject.SetActive(value: false);
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				_stagingRoot = gameObject.transform;
			}
			return _stagingRoot;
		}

		private void ReleaseShaderHold()
		{
			if (WrappersManagerImpl.IsPatched(23))
			{
				WrappersManagerImpl.GetPatch(23).__Gen_Wrap_2(this);
				return;
			}
			if (_shaderHold.IsValid())
			{
				Addressables.Release(_shaderHold);
			}
			_shaderHold = default;
		}

		private void ReleaseLoadingUnit(bool wait)
		{
			if (WrappersManagerImpl.IsPatched(17))
			{
				WrappersManagerImpl.GetPatch(17).__Gen_Wrap_9(this, wait);
			}
			else if (_loadingUnit.IsValid())
			{
				AsyncOperationHandle<GameObject> loadingUnit = _loadingUnit;
				_loadingUnit = default;
				if (!loadingUnit.IsDone && !wait)
				{
					loadingUnit.Completed += ReleaseUnitHandle;
					return;
				}
				loadingUnit.WaitForCompletion();
				ReleaseUnitHandle(loadingUnit);
			}
		}

		private static void ReleaseUnitHandle(AsyncOperationHandle<GameObject> handle)
		{
			if (WrappersManagerImpl.IsPatched(18))
			{
				WrappersManagerImpl.GetPatch(18).__Gen_Wrap_8(handle);
			}
			else if (handle.Result != null)
			{
				Addressables.ReleaseInstance(handle.Result);
			}
			else if (handle.IsValid())
			{
				Addressables.Release(handle);
			}
		}

		private void ReleaseWarmupInstances()
		{
			if (WrappersManagerImpl.IsPatched(24))
			{
				WrappersManagerImpl.GetPatch(24).__Gen_Wrap_2(this);
				return;
			}
			foreach (ShaderWarmup shaderWarmup in _shaderWarmupList)
			{
				if (shaderWarmup != null)
				{
					TryRun(() =>
					{
						Addressables.ReleaseInstance(shaderWarmup.gameObject);
					}, "释放预热实例");
				}
			}
			_shaderWarmupList.Clear();
			_currentUnit = null;
		}

		private void ReleaseCurrentUnit()
		{
			if (WrappersManagerImpl.IsPatched(21))
			{
				WrappersManagerImpl.GetPatch(21).__Gen_Wrap_2(this);
			}
			else if (!(_currentUnit == null))
			{
				_shaderWarmupList.Remove(_currentUnit);
				Addressables.ReleaseInstance(_currentUnit.gameObject);
				_currentUnit = null;
			}
		}

		private void ClearRunningFlags()
		{
			if (WrappersManagerImpl.IsPatched(27))
			{
				WrappersManagerImpl.GetPatch(27).__Gen_Wrap_2(this);
				return;
			}
			if (_categoryRunning)
			{
				EndRun("ShaderWarmupStartupCategoryRunning", "ShaderWarmupStartupCategoryUnfinished");
			}
			if (_unitsRunning)
			{
				EndRun("ShaderWarmupStartupUnitsRunning", "ShaderWarmupStartupUnitsUnfinished");
			}
			_categoryRunning = false;
			_unitsRunning = false;
		}

		private void OnApplicationPause(bool paused)
		{
			if (WrappersManagerImpl.IsPatched(55))
			{
				WrappersManagerImpl.GetPatch(55).__Gen_Wrap_9(this, paused);
			}
			else if (!_released)
			{
				if (_categoryRunning)
				{
					SetFlag("ShaderWarmupStartupCategoryRunning", !paused);
				}
				if (_unitsRunning)
				{
					SetFlag("ShaderWarmupStartupUnitsRunning", !paused);
				}
			}
		}

		private static bool ShouldSkipUnfinished(string runningKey, string unfinishedKey)
		{
			if (WrappersManagerImpl.IsPatched(31))
			{
				return WrappersManagerImpl.GetPatch(31).__Gen_Wrap_13(runningKey, unfinishedKey);
			}
			int num = PlayerPrefs.GetInt(unfinishedKey, 0);
			if (PlayerPrefs.GetInt(runningKey, 0) == 1)
			{
				num++;
			}
			bool flag = num >= 2;
			PlayerPrefs.SetInt(runningKey, 0);
			PlayerPrefs.SetInt(unfinishedKey, flag ? 1 : num);
			PlayerPrefs.Save();
			return flag;
		}

		private static void EndRun(string runningKey, string unfinishedKey)
		{
			if (WrappersManagerImpl.IsPatched(28))
			{
				WrappersManagerImpl.GetPatch(28).__Gen_Wrap_11(runningKey, unfinishedKey);
				return;
			}
			PlayerPrefs.SetInt(runningKey, 0);
			PlayerPrefs.SetInt(unfinishedKey, 0);
			PlayerPrefs.Save();
		}

		private void OnLowMemory()
		{
			if (WrappersManagerImpl.IsPatched(19))
			{
				WrappersManagerImpl.GetPatch(19).__Gen_Wrap_2(this);
			}
			else if (!_destroyed)
			{
				Log.Warning("[ShaderPreloader_OnStart] 内存告警：停止单位预热，分类预热暂停");
				ShaderWarmup.SuspendForLowMemory(30f);
				_unitsStopped = true;
				TryRun(ReleaseCurrentUnit, "释放当前单位");
				TryRun(ReleaseShaderHold, "释放 shader 持有");
			}
		}

		private static void TryRun(Action action, string step)
		{
			if (WrappersManagerImpl.IsPatched(22))
			{
				WrappersManagerImpl.GetPatch(22).__Gen_Wrap_11(action, step);
				return;
			}
			try
			{
				action();
			}
			catch (Exception ex)
			{
				Log.LogError(ZString.Concat("[ShaderPreloader_OnStart] ", step, "失败：", ex.ToString()));
			}
		}

		private static void SetFlag(string key, bool on)
		{
			if (WrappersManagerImpl.IsPatched(32))
			{
				WrappersManagerImpl.GetPatch(32).__Gen_Wrap_9(key, on);
				return;
			}
			PlayerPrefs.SetInt(key, on ? 1 : 0);
			PlayerPrefs.Save();
		}

		public void PreloadShader(GameObject shaderVariantsGo, ShaderWarmUpType warmUpType, ETTask task = null, List<string> prefabNameList = null)
		{
			if (WrappersManagerImpl.IsPatched(37))
			{
				WrappersManagerImpl.GetPatch(37).__Gen_Wrap_23(this, shaderVariantsGo, warmUpType, task, prefabNameList);
				return;
			}
			_isWarmupCompleted = false;
			ShaderWarmup shaderWarmup = GetShaderWarmup(warmUpType);
			if (shaderWarmup == null)
			{
				if (shaderVariantsGo != null)
				{
					shaderWarmup = shaderVariantsGo.GetComponent<ShaderWarmup>();
					if (shaderWarmup == null)
					{
						Log.LogError("[ShaderPreloader_OnStart] ShaderWarmup 未能实例化，跳过底包预热");
						Addressables.ReleaseInstance(shaderVariantsGo);
						task?.SetResult();
						return;
					}
					shaderWarmup._warmupType = warmUpType;
					shaderWarmup._prefabNameList = prefabNameList;
					shaderWarmup._warmupTask = task;
					shaderWarmup._enableCheckTimeOut = false;
					shaderWarmup._maxDrawPerFrame = ResolveMaxDrawPerFrame();
					shaderWarmup.SetCompleteCallback(OnWarmupComplete);
					_shaderWarmupList.Add(shaderWarmup);
					Log.Info("[ShaderPreloader_OnStart] ShaderVariantsPrefab Load Success!");
					ShaderWarmup.SetWarmupEnable(enable: true);
				}
				else
				{
					task?.SetResult();
					Log.LogError("[ShaderPreloader_OnStart] ShaderVariantsPrefab Load Failed!");
				}
			}
			else
			{
				Log.LogError("ShaderPreLoaderTest. ???");
			}
		}

		public void PauseShaderWarmup()
		{
			if (WrappersManagerImpl.IsPatched(56))
			{
				WrappersManagerImpl.GetPatch(56).__Gen_Wrap_2(this);
			}
			else
			{
				ShaderWarmup.SetWarmupEnable(enable: false);
			}
		}

		private void OnWarmupComplete(ShaderWarmup shaderWarmup)
		{
			if (WrappersManagerImpl.IsPatched(40))
			{
				WrappersManagerImpl.GetPatch(40).__Gen_Wrap_11(this, shaderWarmup);
			}
			else if (_shaderWarmupList != null && _shaderWarmupList.Count != 0)
			{
				_shaderWarmupList.Remove(shaderWarmup);
				_isWarmupCompleted = _shaderWarmupList.Count == 0;
				if (_isWarmupCompleted && _categoryRunning)
				{
					_categoryRunning = false;
					EndRun("ShaderWarmupStartupCategoryRunning", "ShaderWarmupStartupCategoryUnfinished");
				}
				if (_isWarmupCompleted && !_unitsStarted && !_destroyed && !_unitsStopped && _unitQueue.Count > 0)
				{
					_unitsStarted = true;
					StartCoroutine(WarmupUnits());
				}
			}
		}

		private ShaderWarmup GetShaderWarmup(ShaderWarmUpType warmUpType)
		{
			if (WrappersManagerImpl.IsPatched(38))
			{
				return WrappersManagerImpl.GetPatch(38).__Gen_Wrap_15(this, warmUpType);
			}
			if (_shaderWarmupList == null || _shaderWarmupList.Count == 0)
			{
				return null;
			}
			foreach (ShaderWarmup shaderWarmup in _shaderWarmupList)
			{
				if (shaderWarmup._warmupType == warmUpType)
				{
					return shaderWarmup;
				}
			}
			return null;
		}
	}
}
