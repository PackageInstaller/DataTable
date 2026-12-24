namespace UnityEngine
{
	public class ShaderWarmup : MonoBehaviour
	{
		private enum CandidateResult
		{
			Added,
			Invalid,
			Quality,
			Duplicate,
			Warmed
		}

		[Serializable]
		private class ExternalShader
		{
			public string ShaderName;

			public string[] Keywords;
		}

		public enum EngineWarmupPreset
		{
			Off,
			Async,
			AsyncDriverThreads,
			AsyncSharedContexts
		}

		public const string CaptureFlagSuffix = "|capture";

		public const string RenderedFlagSuffix = "|rendered";

		public const string MirrorFlagSuffix = "|mirror";

		public const string PcOnlyFlagSuffix = "|pc";

		public const string WarmupQualityPrefsKey = "ShaderWarmupQuality";

		public const string BattleWarmupLevelPrefsKey = "ShaderWarmupBattleLevel";

		public const string RecentWarmupUnitsPrefsKey = "ShaderWarmupRecentUnits";

		public const string StartupUnitWarmupPrefsKey = "ShaderWarmupStartupUnits";

		public const string StartupMaxDrawPerFramePrefsKey = "ShaderWarmupStartupMaxDrawPerFrame";

		private static readonly string[] CharacterGroupNames = new string[3] { "采集", "渲染补充", "静态" };

		private static readonly ShaderWarmUpType[] CategoryOrder = new ShaderWarmUpType[8]
		{
			ShaderWarmUpType.Character,
			ShaderWarmUpType.Scene,
			ShaderWarmUpType.Effect,
			ShaderWarmUpType.UI,
			ShaderWarmUpType.DynamicMat,
			ShaderWarmUpType.Common,
			ShaderWarmUpType.CustomSVC_XUZHANG,
			ShaderWarmUpType.Other
		};

		private static readonly HashSet<string> s_warmedVariantKeys = new HashSet<string>(StringComparer.Ordinal);

		[SerializeField]
		public List<SerializeShaderVariant> UIShaderVariants;

		[SerializeField]
		public List<SerializeShaderVariant> SceneShaderVariants;

		[SerializeField]
		public List<SerializeShaderVariant> CharacterShaderVariants;

		[SerializeField]
		public List<SerializeShaderVariant> EffectShaderVariants;

		[SerializeField]
		public List<SerializeShaderVariant> DynamicMatShaderVariants;

		[SerializeField]
		public List<SerializeShaderVariant> CommonShaderVariants;

		[SerializeField]
		public List<SerializeShaderVariant> OtherShaderVariants;

		[SerializeField]
		public List<SerializeShaderVariant> CustomXuzhangShaderVariants;

		[SerializeField]
		public List<CharacterCaptureVariantGroup> CharacterCaptureVariantGroups;

		[SerializeField]
		public List<SerializeShaderVariantList> prefabShaderVariantsListNew = new List<SerializeShaderVariantList>();

		[SerializeField]
		public List<string> startupWarmupUnits = new List<string>();

		private List<SerializeShaderVariant> _currentShaderVariants;

		[Space]
		[Space]
		[Space]
		[Space]
		[SerializeField]
		private List<string> _allKeywords = new List<string>();

		[SerializeField]
		private List<Shader> _allShaders = new List<Shader>();

		[SerializeField]
		private List<string> _allPassNames = new List<string>();

		[SerializeField]
		private List<ExternalShader> _externalShaders = new List<ExternalShader>();

		private Dictionary<int, string[]> _keywordArrayTemp = new Dictionary<int, string[]>();

		private int _warmupVariantsCount;

		private ShaderVariantCollection _svc;

		private ShaderVariantCollection.ShaderVariant _sv;

		public static float WarmupTimePerFrame = 2f;

		public static int _warmupFrameInterval = -1;

		private int _frameCounter;

		private float _totalTime;

		private static EGraphicQuality _warmupQuality;

		private static EGraphicQuality _deviceQuality;

		private static string _warmupQualitySource = "未设置";

		private float _process;

		private static bool _pause = false;

		public static float WARMUP_TIMEOUT_SECONDS = 300f;

		private float _warmupStartTime;

		private float _firstVariantTime = -1f;

		private bool _isTimeout;

		private RenderTexture _dummyRT;

		public ShaderWarmUpType _warmupType;

		[HideInInspector]
		public List<string> _prefabNameList;

		private bool _isWarmupCompleted;

		public ETTask _warmupTask;

		public bool _enableCheckTimeOut = true;

		[HideInInspector]
		public bool _deferTimeout;

		[HideInInspector]
		public bool _ignoreGlobalControl;

		[HideInInspector]
		public float _timePerFrameMs = -1f;

		[HideInInspector]
		public float _frameBudgetRatio = -1f;

		[NonSerialized]
		public int _maxDrawPerFrame = -1;

		[HideInInspector]
		public string _logTag = string.Empty;

		[NonSerialized]
		public bool _exactQualityOnly;

		public static bool LogEachVariant = false;

		public Action<float> _progressCallback;

		private readonly List<string> _currentVariantKeys = new List<string>();

		private readonly List<string> _currentVariantSources = new List<string>();

		private float _timeoutStartTime = -1f;

		private float _timeoutSeconds;

		private int _renderedFrames;

		private float _warmupCallMs;

		private float _logMs;

		private float _frameLogMs;

		private float _lastLoopStart = -1f;

		private float _maxFrameGapMs;

		private float _minBudgetMs = float.MaxValue;

		private float _maxBudgetMs;

		private StringBuilder _frameLog;

		private int _frameFirstIndex;

		private bool _breakdownLogged;

		public static bool WarmupSkipDisabledPasses = true;

		private static readonly HashSet<string> NonSrpLightModes = new HashSet<string>(StringComparer.Ordinal)
		{
			"", "ShadowCaster", "Meta", "SRPDefaultUnlit", "Always", "ForwardBase", "ForwardAdd", "Deferred", "PrepassBase", "PrepassFinal",
			"Vertex", "VertexLMRGBM", "VertexLM", "MotionVectors"
		};

		private static ShaderTagId s_lightModeTag;

		private static bool s_lightModeTagReady;

		private static Mesh s_drawMesh;

		private readonly Dictionary<Shader, Material> _drawMaterials = new Dictionary<Shader, Material>();

		private readonly Dictionary<Shader, string[]> _passLightModes = new Dictionary<Shader, string[]>();

		private readonly Dictionary<Shader, GlobalKeyword[]> _overridableKeywords = new Dictionary<Shader, GlobalKeyword[]>();

		private readonly List<GlobalKeyword> _restoreKeywords = new List<GlobalKeyword>();

		private readonly HashSet<string> _batchDisabledKeywords = new HashSet<string>(StringComparer.Ordinal);

		private readonly Dictionary<Shader, LocalKeyword[]> _localKeywords = new Dictionary<Shader, LocalKeyword[]>();

		private readonly List<string> _skippedPassNames = new List<string>();

		private const int MaxDrawBatch = 64;

		private int _drawPending;

		private float _drawCostEstimateMs = -1f;

		private Dictionary<string, int> _passNameIndex;

		private CommandBuffer _drawCmd;

		private RenderTexture _syncRT;

		private Texture2D _syncTex;

		private int _drawWarmedVariants;

		private int _skippedPassCount;

		private Action<ShaderWarmup> _completeCallback;

		private const int MaxDeviceLogChars = 3000;

		private static float s_lowMemorySuspendUntil = -1f;

		public static bool UseEngineAsyncWarmup = false;

		private static bool? s_battleUseEngineAsyncWarmup;

		public static bool SilentUseEngineAsyncWarmup = true;

		public static int SilentAsyncCompilesPerFrame = 1;

		private static int s_savedAsyncCompilesMaxPerFrame = -1;

		public static int EngineAsyncBatchSize = 8;

		public static int EngineAsyncMaxPending = 32;

		[NonSerialized]
		public bool _useEngineAsyncWarmup;

		private bool _engineAsyncWarmup;

		private int _engineAsyncBatches;

		private static bool? s_engineAsyncWarmupBackground;

		private static ShaderTagId LightModeTag
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(57))
				{
					return WrappersManagerImpl.GetPatch(57).__Gen_Wrap_24();
				}
				if (!s_lightModeTagReady)
				{
					s_lightModeTag = new ShaderTagId("LightMode");
					s_lightModeTagReady = true;
				}
				return s_lightModeTag;
			}
		}

		public static bool BattleUseEngineAsyncWarmup
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(74))
				{
					return WrappersManagerImpl.GetPatch(74).__Gen_Wrap_33();
				}
				bool valueOrDefault = s_battleUseEngineAsyncWarmup == true;
				if (!s_battleUseEngineAsyncWarmup.HasValue)
				{
					valueOrDefault = IsEngineAsyncWarmupBackground();
					s_battleUseEngineAsyncWarmup = valueOrDefault;
					return valueOrDefault;
				}
				return valueOrDefault;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(114))
				{
					WrappersManagerImpl.GetPatch(114).__Gen_Wrap_22(value);
				}
				else
				{
					s_battleUseEngineAsyncWarmup = value;
				}
			}
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(58))
			{
				WrappersManagerImpl.GetPatch(58).__Gen_Wrap_2(this);
				return;
			}
			_svc = new ShaderVariantCollection();
			_sv = default;
			Log.Info("ShaderWarmup Start");
			PrepareShaderVariants();
			InitEngineWarmup();
			_warmupStartTime = Time.realtimeSinceStartup;
			_firstVariantTime = -1f;
			_warmupCallMs = 0f;
			_logMs = 0f;
			_lastLoopStart = -1f;
			_maxFrameGapMs = 0f;
			_minBudgetMs = float.MaxValue;
			_maxBudgetMs = 0f;
			_drawWarmedVariants = 0;
			_skippedPassCount = 0;
			_drawPending = 0;
			_drawCostEstimateMs = -1f;
			_isTimeout = false;
			if (_enableCheckTimeOut && !_deferTimeout)
			{
				StartTimeout(WARMUP_TIMEOUT_SECONDS);
			}
			_dummyRT = new RenderTexture(64, 64, 32, SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float) ? RenderTextureFormat.RGB111110Float : RenderTextureFormat.ARGB32);
			RenderPipelineManager.beginFrameRendering += UpdateInsideRenderLoop;
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(105))
			{
				WrappersManagerImpl.GetPatch(105).__Gen_Wrap_2(this);
				return;
			}
			RenderPipelineManager.beginFrameRendering -= UpdateInsideRenderLoop;
			ReleaseDrawResources();
			if (_svc != null)
			{
				_svc.Clear();
				Object.Destroy(_svc);
				_svc = null;
			}
			if (_dummyRT != null)
			{
				if (RenderTexture.active == _dummyRT)
				{
					RenderTexture.active = null;
				}
				_dummyRT.Release();
				_dummyRT = null;
			}
			if (_keywordArrayTemp != null)
			{
				_keywordArrayTemp.Clear();
			}
			if (_warmupTask != null && !_warmupTask.IsCompleted)
			{
				_warmupTask.SetResult();
			}
			Log.Info("ShaderWarmup OnDestroy");
		}

		public void StartTimeout(float seconds)
		{
			if (WrappersManagerImpl.IsPatched(76))
			{
				WrappersManagerImpl.GetPatch(76).__Gen_Wrap_35(this, seconds);
				return;
			}
			_enableCheckTimeOut = true;
			_timeoutSeconds = seconds;
			_timeoutStartTime = Time.realtimeSinceStartup;
			if (!string.IsNullOrEmpty(_logTag))
			{
				Log.Info(ZString.Format("{0} 开始计超时，已预热 {1}/{2}，最多再等 {3:F0}s", _logTag, _warmupVariantsCount, _currentShaderVariants?.Count ?? 0, seconds));
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(107))
			{
				WrappersManagerImpl.GetPatch(107).__Gen_Wrap_2(this);
			}
			else if (!_isWarmupCompleted && !_isTimeout && _enableCheckTimeOut && !(_timeoutStartTime < 0f) && !(Time.realtimeSinceStartup - _timeoutStartTime <= _timeoutSeconds))
			{
				_isTimeout = true;
				if (_ignoreGlobalControl)
				{
					CompleteWarmUp();
					return;
				}
				_pause = true;
				Log.LogError("Shader预热超时（{0}秒），强制暂停预热！", _timeoutSeconds);
				CompleteWarmUp(isRelease: false);
			}
		}

		private void PrepareShaderVariants()
		{
			if (WrappersManagerImpl.IsPatched(59))
			{
				WrappersManagerImpl.GetPatch(59).__Gen_Wrap_2(this);
				return;
			}
			_currentShaderVariants = new List<SerializeShaderVariant>();
			_currentVariantKeys.Clear();
			_currentVariantSources.Clear();
			ResolveWarmupQuality();
			if (_warmupType.HasFlag(ShaderWarmUpType.CharacterPrefab))
			{
				PrepareCharacterPrefabs();
				return;
			}
			HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
			int total = 0;
			int skippedQuality = 0;
			int skippedDuplicate = 0;
			int skippedWarmed = 0;
			if (_warmupType.HasFlag(ShaderWarmUpType.SinglePrefab) && _prefabNameList != null)
			{
				foreach (string prefabName in _prefabNameList)
				{
					List<SerializeShaderVariant> list = FindPrefabVariants(prefabName);
					if (list == null)
					{
						Log.LogError("[ShaderWarmup] PrepareShaderVariants 未找到对应的prefab shader变体信息: {0}", prefabName);
					}
					else
					{
						AddCandidates(list, prefabName, seen, ref total, ref skippedQuality, ref skippedDuplicate, ref skippedWarmed);
					}
				}
			}
			ShaderWarmUpType[] categoryOrder = CategoryOrder;
			for (int i = 0; i < categoryOrder.Length; i++)
			{
				ShaderWarmUpType shaderWarmUpType = categoryOrder[i];
				if (_warmupType.HasFlag(shaderWarmUpType))
				{
					AddCandidates(GetVariantsByType(shaderWarmUpType), shaderWarmUpType.ToString(), seen, ref total, ref skippedQuality, ref skippedDuplicate, ref skippedWarmed);
				}
			}
			if (!_warmupType.HasFlag(ShaderWarmUpType.CharacterCapture) || CharacterCaptureVariantGroups == null)
			{
				return;
			}
			foreach (CharacterCaptureVariantGroup characterCaptureVariantGroup in CharacterCaptureVariantGroups)
			{
				AddCandidates(characterCaptureVariantGroup.shaderVariants, ZString.Format("CharacterCapture {0} {1}", characterCaptureVariantGroup.characterId, characterCaptureVariantGroup.prefab), seen, ref total, ref skippedQuality, ref skippedDuplicate, ref skippedWarmed);
			}
		}

		private void PrepareCharacterPrefabs()
		{
			if (WrappersManagerImpl.IsPatched(61))
			{
				WrappersManagerImpl.GetPatch(61).__Gen_Wrap_2(this);
				return;
			}
			HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
			int total = 0;
			int skippedQuality = 0;
			int skippedDuplicate = 0;
			int skippedWarmed = 0;
			using Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
			using Utf16ValueStringBuilder utf16ValueStringBuilder2 = ZString.CreateStringBuilder();
			int[] array = new int[CharacterGroupNames.Length];
			if (_prefabNameList == null)
			{
				return;
			}
			foreach (string prefabName in _prefabNameList)
			{
				bool flag = false;
				for (int i = 0; i < CharacterGroupNames.Length; i++)
				{
					List<SerializeShaderVariant> list = FindPrefabVariants(i switch
					{
						1 => ZString.Concat(prefabName, "|rendered"), 
						0 => ZString.Concat(prefabName, "|capture"), 
						_ => prefabName, 
					});
					array[i] = list?.Count ?? 0;
					if (list != null)
					{
						flag = true;
						AddCandidates(list, ZString.Concat(prefabName, " [", CharacterGroupNames[i], "]"), seen, ref total, ref skippedQuality, ref skippedDuplicate, ref skippedWarmed);
					}
				}
				if (flag)
				{
					utf16ValueStringBuilder2.Append(ZString.Format("\n  {0}：采集 {1} / 渲染补充 {2} / 静态 {3}", prefabName, array[0], array[1], array[2]));
				}
				else
				{
					utf16ValueStringBuilder.Append(ZString.Concat(prefabName, " "));
				}
			}
		}

		private void AddCandidates(List<SerializeShaderVariant> variants, string source, HashSet<string> seen, ref int total, ref int skippedQuality, ref int skippedDuplicate, ref int skippedWarmed)
		{
			if (WrappersManagerImpl.IsPatched(63))
			{
				WrappersManagerImpl.GetPatch(63).__Gen_Wrap_31(this, variants, source, seen, ref total, ref skippedQuality, ref skippedDuplicate, ref skippedWarmed);
			}
			else
			{
				if (variants == null)
				{
					return;
				}
				foreach (SerializeShaderVariant variant in variants)
				{
					total++;
					switch (AddCandidate(variant, source, seen))
					{
					case CandidateResult.Quality:
						skippedQuality++;
						break;
					case CandidateResult.Duplicate:
						skippedDuplicate++;
						break;
					case CandidateResult.Warmed:
						skippedWarmed++;
						break;
					}
				}
			}
		}

		private CandidateResult AddCandidate(SerializeShaderVariant variant, string source, HashSet<string> seen)
		{
			if (WrappersManagerImpl.IsPatched(64))
			{
				return WrappersManagerImpl.GetPatch(64).__Gen_Wrap_30(this, variant, source, seen);
			}
			if (!IsQualityMatch(variant))
			{
				return CandidateResult.Quality;
			}
			if (variant.ShaderIndex >= _allShaders.Count || _allShaders[variant.ShaderIndex] == null)
			{
				return CandidateResult.Invalid;
			}
			string item = ZString.Concat(_allShaders[variant.ShaderIndex].GetInstanceID(), "|", (int)variant.PassType, "|", BuildKeywordString(GetShaderKeywords(variant)));
			if (!seen.Add(item))
			{
				return CandidateResult.Duplicate;
			}
			if (s_warmedVariantKeys.Contains(item))
			{
				return CandidateResult.Warmed;
			}
			_currentShaderVariants.Add(variant);
			_currentVariantKeys.Add(item);
			_currentVariantSources.Add(source ?? string.Empty);
			return CandidateResult.Added;
		}

		private bool IsQualityMatch(SerializeShaderVariant variant)
		{
			if (WrappersManagerImpl.IsPatched(65))
			{
				return WrappersManagerImpl.GetPatch(65).__Gen_Wrap_26(this, variant);
			}
			if (variant.Quality == EGraphicQuality.QUALITY_NONE || _warmupQuality == EGraphicQuality.QUALITY_NONE)
			{
				return true;
			}
			if (!_exactQualityOnly)
			{
				return variant.Quality <= _warmupQuality;
			}
			return variant.Quality == _warmupQuality;
		}

		private List<SerializeShaderVariant> FindPrefabVariants(string flagName)
		{
			if (WrappersManagerImpl.IsPatched(62))
			{
				return WrappersManagerImpl.GetPatch(62).__Gen_Wrap_25(this, flagName);
			}
			foreach (SerializeShaderVariantList item in prefabShaderVariantsListNew)
			{
				if (item.flagName == flagName)
				{
					return item.shaderVariants;
				}
			}
			return null;
		}

		private List<SerializeShaderVariant> GetVariantsByType(ShaderWarmUpType type)
		{
			if (WrappersManagerImpl.IsPatched(69))
			{
				return WrappersManagerImpl.GetPatch(69).__Gen_Wrap_32(this, type);
			}
			return type switch
			{
				ShaderWarmUpType.Character => CharacterShaderVariants, 
				ShaderWarmUpType.Scene => SceneShaderVariants, 
				ShaderWarmUpType.Effect => EffectShaderVariants, 
				ShaderWarmUpType.UI => UIShaderVariants, 
				ShaderWarmUpType.DynamicMat => DynamicMatShaderVariants, 
				ShaderWarmUpType.Common => CommonShaderVariants, 
				ShaderWarmUpType.CustomSVC_XUZHANG => CustomXuzhangShaderVariants, 
				ShaderWarmUpType.Other => OtherShaderVariants, 
				_ => null, 
			};
		}

		private void UpdateInsideRenderLoop(ScriptableRenderContext ctx, Camera[] cams)
		{
			if (WrappersManagerImpl.IsPatched(77))
			{
				WrappersManagerImpl.GetPatch(77).__Gen_Wrap_48(this, ctx, cams);
			}
			else
			{
				if (_isWarmupCompleted || (!_ignoreGlobalControl && Time.realtimeSinceStartup < s_lowMemorySuspendUntil))
				{
					return;
				}
				if (_pause && !_ignoreGlobalControl)
				{
					CompleteWarmUp(isRelease: false);
				}
				else
				{
					if (IsWaitingEngineCompile())
					{
						return;
					}
					if (_currentShaderVariants == null || _warmupVariantsCount >= _currentShaderVariants.Count)
					{
						CompleteWarmUp();
						return;
					}
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					if (_lastLoopStart > 0f)
					{
						_maxFrameGapMs = Mathf.Max(_maxFrameGapMs, (realtimeSinceStartup - _lastLoopStart) * 1000f);
					}
					_lastLoopStart = realtimeSinceStartup;
					_frameCounter++;
					bool flag = _warmupFrameInterval == -1 || _ignoreGlobalControl;
					bool flag2 = !flag && UseSilentEngineAsync();
					if (!flag && (flag2 ? IsSilentEngineAsyncBusy() : (_frameCounter % _warmupFrameInterval != 0)))
					{
						return;
					}
					Graphics.SetRenderTarget(_dummyRT);
					GL.Clear(clearDepth: true, clearColor: true, Color.clear);
					_frameLogMs = 0f;
					_frameFirstIndex = _warmupVariantsCount;
					if (flag)
					{
						if (_engineAsyncWarmup)
						{
							WarmupEngineAsyncFrame(realtimeSinceStartup);
						}
						else
						{
							float frameBudgetMs = GetFrameBudgetMs();
							_minBudgetMs = Mathf.Min(_minBudgetMs, frameBudgetMs);
							_maxBudgetMs = Mathf.Max(_maxBudgetMs, frameBudgetMs);
							do
							{
								WarmupNextVariant();
							}
							while ((Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f < frameBudgetMs && (_maxDrawPerFrame <= 0 || _drawPending < _maxDrawPerFrame) && _warmupVariantsCount < _currentShaderVariants.Count);
							FlushDrawBatch();
						}
					}
					else if (flag2)
					{
						WarmupSilentEngineAsync();
					}
					else
					{
						WarmupNextVariant();
						FlushDrawBatch();
					}
					_renderedFrames++;
					_totalTime += Time.realtimeSinceStartup - realtimeSinceStartup;
					_progressCallback?.Invoke(GetWarmupProgress());
					if (_warmupVariantsCount >= _currentShaderVariants.Count && !IsWaitingEngineCompile())
					{
						CompleteWarmUp();
					}
				}
			}
		}

		private void WarmupNextVariant()
		{
			if (WrappersManagerImpl.IsPatched(95))
			{
				WrappersManagerImpl.GetPatch(95).__Gen_Wrap_2(this);
				return;
			}
			int warmupVariantsCount = _warmupVariantsCount;
			SerializeShaderVariant serializeShaderVariant = _currentShaderVariants[warmupVariantsCount];
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (_firstVariantTime < 0f)
			{
				_firstVariantTime = realtimeSinceStartup;
			}
			_sv.shader = _allShaders[serializeShaderVariant.ShaderIndex];
			_sv.passType = serializeShaderVariant.PassType;
			_sv.keywords = GetShaderKeywords(serializeShaderVariant);
			string[] enginePassFilter = GetEnginePassFilter(serializeShaderVariant, _sv.shader, asyncBatch: false);
			if (enginePassFilter != null || !AppendDrawVariant(serializeShaderVariant, _sv.shader, _sv.keywords))
			{
				_svc.Clear();
				_svc.Add(_sv);
				ApplyWarmupPassFilter(enginePassFilter, 1);
				_svc.WarmUp();
			}
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			float num = (realtimeSinceStartup2 - realtimeSinceStartup) * 1000f;
			_warmupCallMs += num;
			_warmupVariantsCount++;
			s_warmedVariantKeys.Add(_currentVariantKeys[warmupVariantsCount]);
			if (LogEachVariant)
			{
				float num2 = (Time.realtimeSinceStartup - realtimeSinceStartup2) * 1000f;
				_frameLogMs += num2;
				_logMs += num2;
			}
		}

		private void FlushFrameLog()
		{
			if (WrappersManagerImpl.IsPatched(81))
			{
				WrappersManagerImpl.GetPatch(81).__Gen_Wrap_2(this);
			}
			else if (_frameLog != null && _frameLog.Length != 0)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				string arg = (string.IsNullOrEmpty(_logTag) ? string.Empty : ZString.Concat(_logTag, " "));
				string header = ZString.Format("{0}warm up 第 {1} 帧：{2}-{3}/{4}，本帧 {5} 个", arg, _renderedFrames + 1, _frameFirstIndex + 1, _warmupVariantsCount, _currentShaderVariants?.Count ?? 0, _warmupVariantsCount - _frameFirstIndex);
				string body = _frameLog.ToString();
				_frameLog.Clear();
				LogInChunks(header, body);
				_logMs += (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			}
		}

		private static void LogInChunks(string header, string body)
		{
			if (WrappersManagerImpl.IsPatched(82))
			{
				WrappersManagerImpl.GetPatch(82).__Gen_Wrap_11(header, body);
				return;
			}
			if (header.Length + body.Length < 3000)
			{
				Log.Info(ZString.Concat(header, "\n", body));
				return;
			}
			int num = Math.Max(256, 3000 - header.Length - 16);
			int num2 = 1;
			int num3 = 0;
			while (num3 < body.Length)
			{
				int num4 = Math.Min(body.Length, num3 + num);
				if (num4 < body.Length)
				{
					int num5 = body.LastIndexOf('\n', num4 - 1, num4 - num3);
					if (num5 > num3)
					{
						num4 = num5 + 1;
					}
				}
				Log.Info(ZString.Format("{0}（{1}）\n{2}", header, num2++, body.Substring(num3, num4 - num3)));
				num3 = num4;
			}
		}

		private bool AppendDrawVariant(SerializeShaderVariant variant, Shader shader, string[] keywords)
		{
			if (WrappersManagerImpl.IsPatched(96))
			{
				return WrappersManagerImpl.GetPatch(96).__Gen_Wrap_47(this, variant, shader, keywords);
			}
			_skippedPassNames.Clear();
			if (!WarmupSkipDisabledPasses || variant.PassType != PassType.ScriptableRenderPipeline || shader == null || _dummyRT == null)
			{
				return false;
			}
			string[] passLightModes = GetPassLightModes(shader);
			foreach (string text in passLightModes)
			{
				if (!NonSrpLightModes.Contains(text) && IsPassDisabled(text, variant) && !_skippedPassNames.Contains(text))
				{
					_skippedPassNames.Add(text);
				}
			}
			if (_skippedPassNames.Count == 0)
			{
				return false;
			}
			if (_drawCmd == null)
			{
				_drawCmd = new CommandBuffer
				{
					name = "ShaderWarmup Draw"
				};
			}
			if (_drawPending == 0)
			{
				_drawCmd.Clear();
				_drawCmd.SetRenderTarget(_dummyRT);
				_restoreKeywords.Clear();
				_batchDisabledKeywords.Clear();
			}
			GlobalKeyword[] overridableKeywords = GetOverridableKeywords(shader);
			for (int j = 0; j < overridableKeywords.Length; j++)
			{
				GlobalKeyword keyword = overridableKeywords[j];
				if (!_batchDisabledKeywords.Contains(keyword.name) && Shader.IsKeywordEnabled(in keyword))
				{
					_drawCmd.DisableKeyword(in keyword);
					_restoreKeywords.Add(keyword);
					_batchDisabledKeywords.Add(keyword.name);
				}
			}
			Material drawMaterial = GetDrawMaterial(shader);
			LocalKeyword[] localKeywords = GetLocalKeywords(shader);
			for (int j = 0; j < localKeywords.Length; j++)
			{
				LocalKeyword keyword2 = localKeywords[j];
				_drawCmd.SetKeyword(drawMaterial, in keyword2, Array.IndexOf(keywords, keyword2.name) >= 0);
			}
			Mesh drawMesh = GetDrawMesh();
			for (int k = 0; k < passLightModes.Length; k++)
			{
				if (!NonSrpLightModes.Contains(passLightModes[k]) && !_skippedPassNames.Contains(passLightModes[k]))
				{
					_drawCmd.DrawMesh(drawMesh, Matrix4x4.identity, drawMaterial, 0, k);
				}
			}
			_drawPending++;
			_drawWarmedVariants++;
			_skippedPassCount += _skippedPassNames.Count;
			if (_drawPending >= 64)
			{
				FlushDrawBatch();
			}
			return true;
		}

		private void FlushDrawBatch()
		{
			if (WrappersManagerImpl.IsPatched(79))
			{
				WrappersManagerImpl.GetPatch(79).__Gen_Wrap_2(this);
			}
			else
			{
				if (_drawPending == 0)
				{
					return;
				}
				foreach (GlobalKeyword restoreKeyword in _restoreKeywords)
				{
					GlobalKeyword keyword = restoreKeyword;
					_drawCmd.EnableKeyword(in keyword);
				}
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				Graphics.ExecuteCommandBuffer(_drawCmd);
				WaitForRenderThread();
				float num = (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
				_warmupCallMs += num;
				float num2 = num / (float)_drawPending;
				_drawCostEstimateMs = ((_drawCostEstimateMs < 0f) ? num2 : Mathf.Lerp(_drawCostEstimateMs, num2, 0.5f));
				_drawPending = 0;
				_drawCmd.Clear();
				_restoreKeywords.Clear();
				_batchDisabledKeywords.Clear();
			}
		}

		private float GetPendingDrawEstimateMs(float budget)
		{
			if (WrappersManagerImpl.IsPatched(108))
			{
				return WrappersManagerImpl.GetPatch(108).__Gen_Wrap_49(this, budget);
			}
			return (float)_drawPending * ((_drawCostEstimateMs < 0f) ? budget : _drawCostEstimateMs);
		}

		private LocalKeyword[] GetLocalKeywords(Shader shader)
		{
			if (WrappersManagerImpl.IsPatched(101))
			{
				return WrappersManagerImpl.GetPatch(101).__Gen_Wrap_45(this, shader);
			}
			if (!_localKeywords.TryGetValue(shader, out var value))
			{
				value = shader.keywordSpace.keywords;
				_localKeywords[shader] = value;
			}
			return value;
		}

		private bool IsPassDisabled(string lightMode, SerializeShaderVariant variant)
		{
			if (WrappersManagerImpl.IsPatched(98))
			{
				return WrappersManagerImpl.GetPatch(98).__Gen_Wrap_42(this, lightMode, variant);
			}
			if (variant.DisabledPassIndex == null || variant.DisabledPassIndex.Length == 0)
			{
				return false;
			}
			if (_passNameIndex == null)
			{
				_passNameIndex = new Dictionary<string, int>(StringComparer.Ordinal);
				for (int i = 0; i < _allPassNames.Count; i++)
				{
					_passNameIndex[_allPassNames[i]] = i;
				}
			}
			if (_passNameIndex.TryGetValue(lightMode, out var value))
			{
				return Array.IndexOf(variant.DisabledPassIndex, (byte)value) >= 0;
			}
			return false;
		}

		private string[] GetPassLightModes(Shader shader)
		{
			if (WrappersManagerImpl.IsPatched(97))
			{
				return WrappersManagerImpl.GetPatch(97).__Gen_Wrap_41(this, shader);
			}
			if (!_passLightModes.TryGetValue(shader, out var value))
			{
				value = new string[shader.passCount];
				for (int i = 0; i < value.Length; i++)
				{
					value[i] = shader.FindPassTagValue(i, LightModeTag).name ?? string.Empty;
				}
				_passLightModes[shader] = value;
			}
			return value;
		}

		private GlobalKeyword[] GetOverridableKeywords(Shader shader)
		{
			if (WrappersManagerImpl.IsPatched(99))
			{
				return WrappersManagerImpl.GetPatch(99).__Gen_Wrap_43(this, shader);
			}
			if (!_overridableKeywords.TryGetValue(shader, out var value))
			{
				List<GlobalKeyword> list = new List<GlobalKeyword>();
				LocalKeyword[] keywords = shader.keywordSpace.keywords;
				for (int i = 0; i < keywords.Length; i++)
				{
					LocalKeyword localKeyword = keywords[i];
					if (localKeyword.isOverridable)
					{
						list.Add(GlobalKeyword.Create(localKeyword.name));
					}
				}
				value = list.ToArray();
				_overridableKeywords[shader] = value;
			}
			return value;
		}

		private Material GetDrawMaterial(Shader shader)
		{
			if (WrappersManagerImpl.IsPatched(100))
			{
				return WrappersManagerImpl.GetPatch(100).__Gen_Wrap_44(this, shader);
			}
			if (!_drawMaterials.TryGetValue(shader, out var value) || value == null)
			{
				value = new Material(shader)
				{
					name = ZString.Concat("ShaderWarmup_", shader.name),
					hideFlags = HideFlags.HideAndDontSave
				};
				_drawMaterials[shader] = value;
			}
			return value;
		}

		private static Mesh GetDrawMesh()
		{
			if (WrappersManagerImpl.IsPatched(102))
			{
				return WrappersManagerImpl.GetPatch(102).__Gen_Wrap_46();
			}
			if (s_drawMesh != null)
			{
				return s_drawMesh;
			}
			Vector2[] array = new Vector2[3]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 0f)
			};
			s_drawMesh = new Mesh
			{
				name = "ShaderWarmupTriangle",
				hideFlags = HideFlags.HideAndDontSave
			};
			s_drawMesh.vertices = new Vector3[3]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, 0.01f, 0f),
				new Vector3(0.01f, 0f, 0f)
			};
			s_drawMesh.normals = new Vector3[3]
			{
				Vector3.back,
				Vector3.back,
				Vector3.back
			};
			s_drawMesh.tangents = new Vector4[3]
			{
				new Vector4(1f, 0f, 0f, 1f),
				new Vector4(1f, 0f, 0f, 1f),
				new Vector4(1f, 0f, 0f, 1f)
			};
			s_drawMesh.colors = new Color[3]
			{
				Color.white,
				Color.white,
				Color.white
			};
			s_drawMesh.uv = array;
			s_drawMesh.uv2 = array;
			s_drawMesh.uv3 = array;
			s_drawMesh.uv4 = array;
			s_drawMesh.triangles = new int[3] { 0, 1, 2 };
			s_drawMesh.UploadMeshData(markNoLongerReadable: false);
			return s_drawMesh;
		}

		private void WaitForRenderThread()
		{
			if (WrappersManagerImpl.IsPatched(80))
			{
				WrappersManagerImpl.GetPatch(80).__Gen_Wrap_2(this);
				return;
			}
			if (_syncRT == null)
			{
				_syncRT = new RenderTexture(1, 1, 0, RenderTextureFormat.ARGB32)
				{
					name = "ShaderWarmupSync"
				};
				_syncTex = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false)
				{
					name = "ShaderWarmupSync"
				};
			}
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = _syncRT;
			_syncTex.ReadPixels(new Rect(0f, 0f, 1f, 1f), 0, 0, recalculateMipMaps: false);
			RenderTexture.active = active;
		}

		private void ReleaseDrawResources()
		{
			if (WrappersManagerImpl.IsPatched(106))
			{
				WrappersManagerImpl.GetPatch(106).__Gen_Wrap_2(this);
				return;
			}
			foreach (Material value in _drawMaterials.Values)
			{
				if (value != null)
				{
					Object.DestroyImmediate(value);
				}
			}
			_drawMaterials.Clear();
			_drawCmd?.Release();
			_drawCmd = null;
			if (_syncRT != null)
			{
				_syncRT.Release();
				Object.DestroyImmediate(_syncRT);
				_syncRT = null;
			}
			if (_syncTex != null)
			{
				Object.DestroyImmediate(_syncTex);
				_syncTex = null;
			}
		}

		private float GetFrameBudgetMs()
		{
			if (WrappersManagerImpl.IsPatched(89))
			{
				return WrappersManagerImpl.GetPatch(89).__Gen_Wrap_36(this);
			}
			float num = ((_timePerFrameMs > 0f) ? _timePerFrameMs : WarmupTimePerFrame);
			if (_frameBudgetRatio > 0f)
			{
				num = Mathf.Max(num, GetTargetFrameMs() * _frameBudgetRatio);
			}
			return num;
		}

		private static float GetTargetFrameMs()
		{
			if (WrappersManagerImpl.IsPatched(90))
			{
				return WrappersManagerImpl.GetPatch(90).__Gen_Wrap_37();
			}
			float num = Application.targetFrameRate;
			if (!Application.isMobilePlatform && QualitySettings.vSyncCount > 0)
			{
				num = (float)Screen.currentResolution.refreshRateRatio.value / (float)QualitySettings.vSyncCount;
			}
			return 1000f / ((num > 0f) ? num : 60f);
		}

		private void LogTimeBreakdown()
		{
			if (WrappersManagerImpl.IsPatched(83))
			{
				WrappersManagerImpl.GetPatch(83).__Gen_Wrap_2(this);
			}
		}

		private static string BuildKeywordString(string[] keywords)
		{
			if (WrappersManagerImpl.IsPatched(68))
			{
				return WrappersManagerImpl.GetPatch(68).__Gen_Wrap_29(keywords);
			}
			if (keywords == null || keywords.Length == 0)
			{
				return string.Empty;
			}
			return ZString.Join(' ', keywords);
		}

		private void CompleteWarmUp(bool isRelease = true)
		{
			if (WrappersManagerImpl.IsPatched(78))
			{
				WrappersManagerImpl.GetPatch(78).__Gen_Wrap_9(this, isRelease);
				return;
			}
			FlushDrawBatch();
			FlushFrameLog();
			if ((_isTimeout || _currentShaderVariants == null || _warmupVariantsCount >= _currentShaderVariants.Count) && !_breakdownLogged)
			{
				_breakdownLogged = true;
				LogTimeBreakdown();
			}
			if (!_isWarmupCompleted && !string.IsNullOrEmpty(_logTag))
			{
				Log.Info(ZString.Format("{0} {1} {2}/{3} 个变体，从首个变体到结束 {4:F2}s，{5} 帧（从启动算 {6:F2}s，含等待场景加载）", _logTag, _isTimeout ? "超时结束，已预热" : "完成", _warmupVariantsCount, _currentShaderVariants?.Count ?? 0, GetWarmupWallSeconds(), _renderedFrames, Time.realtimeSinceStartup - _warmupStartTime));
			}
			if (!_isWarmupCompleted)
			{
				_progressCallback?.Invoke(1f);
			}
			if (_completeCallback != null)
			{
				_completeCallback(this);
				_isWarmupCompleted = true;
				if (_warmupTask != null && !_warmupTask.IsCompleted)
				{
					_warmupTask.SetResult();
				}
			}
			if (isRelease)
			{
				Log.Info(ZString.Concat("warm up : ", _totalTime));
				Addressables.ReleaseInstance(gameObject);
				Object.DestroyImmediate(gameObject);
			}
		}

		public void AddExternalShaderVaraint(string shaderName, string[] keywords)
		{
			if (WrappersManagerImpl.IsPatched(109))
			{
				WrappersManagerImpl.GetPatch(109).__Gen_Wrap_50(this, shaderName, keywords);
				return;
			}
			ExternalShader externalShader = new ExternalShader();
			externalShader.ShaderName = shaderName;
			externalShader.Keywords = keywords;
			_externalShaders.Add(externalShader);
		}

		public void SetCompleteCallback(Action<ShaderWarmup> callback)
		{
			if (WrappersManagerImpl.IsPatched(50))
			{
				WrappersManagerImpl.GetPatch(50).__Gen_Wrap_11(this, callback);
			}
			else
			{
				_completeCallback = callback;
			}
		}

		public float GetWarmupWallSeconds()
		{
			if (WrappersManagerImpl.IsPatched(84))
			{
				return WrappersManagerImpl.GetPatch(84).__Gen_Wrap_36(this);
			}
			if (!(_firstVariantTime < 0f))
			{
				return Time.realtimeSinceStartup - _firstVariantTime;
			}
			return 0f;
		}

		public float GetWarmupProgress()
		{
			if (WrappersManagerImpl.IsPatched(104))
			{
				return WrappersManagerImpl.GetPatch(104).__Gen_Wrap_36(this);
			}
			if (_currentShaderVariants == null || _currentShaderVariants.Count == 0)
			{
				if (!_isWarmupCompleted)
				{
					return 0f;
				}
				return 1f;
			}
			return (float)_warmupVariantsCount * 1f / (float)_currentShaderVariants.Count;
		}

		public static void SetWarmupEnable(bool enable)
		{
			if (WrappersManagerImpl.IsPatched(54))
			{
				WrappersManagerImpl.GetPatch(54).__Gen_Wrap_22(enable);
				return;
			}
			if (enable)
			{
				Log.LogInfo("<Color=green>开始预热</Color> _warmupFrameInterval : {0}", _warmupFrameInterval);
			}
			else
			{
				Log.LogInfo("<Color=red>暂停预热</Color> _warmupFrameInterval: {0}", _warmupFrameInterval);
			}
			_pause = !enable;
		}

		public static void SuspendForLowMemory(float seconds)
		{
			if (WrappersManagerImpl.IsPatched(20))
			{
				WrappersManagerImpl.GetPatch(20).__Gen_Wrap_10(seconds);
				return;
			}
			s_lowMemorySuspendUntil = Mathf.Max(s_lowMemorySuspendUntil, Time.realtimeSinceStartup + seconds);
			Log.LogInfo("<Color=red>内存告警，暂停预热</Color> {0:F0}s", seconds);
		}

		public static void SetWarmupQuality(int quality)
		{
			if (WrappersManagerImpl.IsPatched(34))
			{
				WrappersManagerImpl.GetPatch(34).__Gen_Wrap_14(quality);
			}
			else
			{
				_deviceQuality = (EGraphicQuality)quality;
			}
		}

		private static void ResolveWarmupQuality()
		{
			if (WrappersManagerImpl.IsPatched(60))
			{
				WrappersManagerImpl.GetPatch(60).__Gen_Wrap_12();
			}
			else if (Shader.IsKeywordEnabled("QUALITY_HIGH"))
			{
				_warmupQuality = EGraphicQuality.QUALITY_HIGH;
				_warmupQualitySource = "全局关键字";
			}
			else if (Shader.IsKeywordEnabled("QUALITY_MEDIUM"))
			{
				_warmupQuality = EGraphicQuality.QUALITY_MIDDLE;
				_warmupQualitySource = "全局关键字";
			}
			else if (Shader.IsKeywordEnabled("QUALITY_LOW"))
			{
				_warmupQuality = EGraphicQuality.QUALITY_LOW;
				_warmupQualitySource = "全局关键字";
			}
			else
			{
				_warmupQuality = _deviceQuality;
				_warmupQualitySource = ((_deviceQuality == EGraphicQuality.QUALITY_NONE) ? "未确定，三档都预热" : "设备档位");
			}
		}

		public static bool CheckHasFullShaderCache()
		{
			if (WrappersManagerImpl.IsPatched(110))
			{
				return WrappersManagerImpl.GetPatch(110).__Gen_Wrap_33();
			}
			return PlayerPrefs.GetInt("HasFullShaderCache", 0) == 1;
		}

		public static void SetHasFullShaderCache(bool hasFullShaderCache = true)
		{
			if (WrappersManagerImpl.IsPatched(111))
			{
				WrappersManagerImpl.GetPatch(111).__Gen_Wrap_22(hasFullShaderCache);
			}
			else if (hasFullShaderCache)
			{
				PlayerPrefs.SetInt("HasFullShaderCache", 1);
				Log.Info("[ShaderPreloader] SetHasFullShaderCache <Color=green> True - 添加标记 </Color>");
			}
			else
			{
				PlayerPrefs.SetInt("HasFullShaderCache", 0);
				Log.Info("[ShaderPreloader] SetHasFullShaderCache <Color=red> False - 移除标记 </Color>");
			}
		}

		[IDTag(1)]
		private string[] GetShaderKeywords(SerializeShaderVariant sv)
		{
			if (WrappersManagerImpl.IsPatched(66))
			{
				return WrappersManagerImpl.GetPatch(66).__Gen_Wrap_28(this, sv);
			}
			return GetShaderKeywords(sv, exclusive: false);
		}

		[IDTag(0)]
		private string[] GetShaderKeywords(SerializeShaderVariant sv, bool exclusive)
		{
			if (WrappersManagerImpl.IsPatched(67))
			{
				return WrappersManagerImpl.GetPatch(67).__Gen_Wrap_27(this, sv, exclusive);
			}
			int num = sv.KeywordsIndex.Length;
			string[] value;
			if (exclusive)
			{
				value = new string[num];
			}
			else if (!_keywordArrayTemp.TryGetValue(num, out value))
			{
				value = new string[num];
				_keywordArrayTemp.Add(num, value);
			}
			for (int i = 0; i < num; i++)
			{
				value[i] = _allKeywords[sv.KeywordsIndex[i]];
			}
			return value;
		}

		private int GetShaderIndex(Shader shader)
		{
			if (WrappersManagerImpl.IsPatched(112))
			{
				return WrappersManagerImpl.GetPatch(112).__Gen_Wrap_51(this, shader);
			}
			int num = _allShaders.IndexOf(shader);
			if (num == -1)
			{
				num = _allShaders.Count;
				_allShaders.Add(shader);
			}
			return num;
		}

		private byte[] GetKeywordIndexArray(string[] keywords)
		{
			if (WrappersManagerImpl.IsPatched(113))
			{
				return WrappersManagerImpl.GetPatch(113).__Gen_Wrap_52(this, keywords);
			}
			List<byte> list = new List<byte>();
			for (int i = 0; i < keywords.Length; i++)
			{
				int num = _allKeywords.IndexOf(keywords[i]);
				if (num == -1)
				{
					num = _allKeywords.Count;
					_allKeywords.Add(keywords[i]);
				}
				list.Add((byte)num);
			}
			return list.ToArray();
		}

		public static void ApplyEngineWarmupPreset(EngineWarmupPreset preset)
		{
			if (WrappersManagerImpl.IsPatched(115))
			{
				WrappersManagerImpl.GetPatch(115).__Gen_Wrap_53(preset);
				return;
			}
			UseEngineAsyncWarmup = preset != EngineWarmupPreset.Off;
			if (preset == EngineWarmupPreset.Off)
			{
				BattleUseEngineAsyncWarmup = false;
				SilentUseEngineAsyncWarmup = false;
				RestoreAsyncCompilesMaxPerFrame();
			}
			if (preset == EngineWarmupPreset.AsyncDriverThreads || preset == EngineWarmupPreset.AsyncSharedContexts)
			{
				Log.Warning(ZString.Format("[ShaderWarmup] 引擎预热预设 {0} 需要 VEngine 2022.1.5（当前 {1}），按 Async 处理", preset, Application.vengineVersion));
			}
			Log.Info(ZString.Format("[ShaderWarmup] 引擎预热预设 {0}：{1}", preset, GetEngineWarmupStatus()));
		}

		public static bool IsEngineAsyncWarmupBackground()
		{
			if (WrappersManagerImpl.IsPatched(72))
			{
				return WrappersManagerImpl.GetPatch(72).__Gen_Wrap_33();
			}
			bool valueOrDefault = s_engineAsyncWarmupBackground == true;
			if (!s_engineAsyncWarmupBackground.HasValue)
			{
				valueOrDefault = Application.isMobilePlatform && SystemInfo.renderingThreadingMode == RenderingThreadingMode.MultiThreaded && (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan);
				s_engineAsyncWarmupBackground = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}

		private static void RestoreAsyncCompilesMaxPerFrame()
		{
			if (WrappersManagerImpl.IsPatched(88))
			{
				WrappersManagerImpl.GetPatch(88).__Gen_Wrap_12();
			}
			else if (s_savedAsyncCompilesMaxPerFrame >= 0)
			{
				ShaderVariantCollection.asyncCompilesMaxPerFrame = s_savedAsyncCompilesMaxPerFrame;
				s_savedAsyncCompilesMaxPerFrame = -1;
			}
		}

		public static string GetEngineWarmupStatus()
		{
			if (WrappersManagerImpl.IsPatched(73))
			{
				return WrappersManagerImpl.GetPatch(73).__Gen_Wrap_34();
			}
			return ZString.Format("异步批量 {0}，战斗 loading {1}，静默 {5}（每批 {2}，排队上限 {3}）；并行编译和引擎 pass 过滤需要 VEngine 2022.1.5（当前 {4}）", UseEngineAsyncWarmup ? "开" : "关", BattleUseEngineAsyncWarmup ? "开" : "关", EngineAsyncBatchSize, EngineAsyncMaxPending, Application.vengineVersion, SilentStatus());
		}

		private static string SilentStatus()
		{
			if (WrappersManagerImpl.IsPatched(75))
			{
				return WrappersManagerImpl.GetPatch(75).__Gen_Wrap_34();
			}
			if (!SilentUseEngineAsyncWarmup)
			{
				return "关";
			}
			if (!IsEngineAsyncWarmupBackground())
			{
				return "开（当前设备不支持后台编译，按帧间隔同步）";
			}
			return "开";
		}

		private void InitEngineWarmup()
		{
			if (WrappersManagerImpl.IsPatched(70))
			{
				WrappersManagerImpl.GetPatch(70).__Gen_Wrap_2(this);
				return;
			}
			_engineAsyncWarmup = UseEngineAsyncWarmup || _useEngineAsyncWarmup;
			_engineAsyncBatches = 0;
			if (_engineAsyncWarmup || UseSilentEngineAsync())
			{
				string[] array = new string[2] { "Hidden/Internal-Loading", "Hidden/InternalErrorShader" };
				string[] keywords = new string[0];
				for (int i = 0; i < array.Length; i++)
				{
					Shader shader = Shader.Find(array[i]);
					if (shader == null)
					{
						Log.Warning("[ShaderWarmup] 找不到引擎占位 shader " + array[i] + "，异步预热期间仍会上报 async compiling 错误");
						continue;
					}
					string item = ZString.Concat(shader.GetInstanceID(), "|", 0, "|", BuildKeywordString(keywords));
					if (!s_warmedVariantKeys.Contains(item))
					{
						_svc.Clear();
						_sv.shader = shader;
						_sv.passType = PassType.Normal;
						_sv.keywords = keywords;
						_svc.Add(_sv);
						_svc.WarmUp();
						s_warmedVariantKeys.Add(item);
						Log.Info("[ShaderWarmup] 已同步预热引擎占位 shader：" + array[i]);
					}
				}
				_svc.Clear();
			}
			if (_engineAsyncWarmup)
			{
				Log.Info(ZString.Format("{0}引擎预热：{1}", string.IsNullOrEmpty(_logTag) ? "[ShaderWarmup] " : ZString.Concat(_logTag, " "), GetEngineWarmupStatus()));
			}
		}

		private bool IsWaitingEngineCompile()
		{
			if (WrappersManagerImpl.IsPatched(85))
			{
				return WrappersManagerImpl.GetPatch(85).__Gen_Wrap_17(this);
			}
			if (_engineAsyncWarmup && _currentShaderVariants != null && _warmupVariantsCount >= _currentShaderVariants.Count)
			{
				return ShaderVariantCollection.HasVariantCompiling();
			}
			return false;
		}

		private void WarmupEngineAsyncFrame(float frameStart)
		{
			if (WrappersManagerImpl.IsPatched(87))
			{
				WrappersManagerImpl.GetPatch(87).__Gen_Wrap_35(this, frameStart);
				return;
			}
			RestoreAsyncCompilesMaxPerFrame();
			float frameBudgetMs = GetFrameBudgetMs();
			_minBudgetMs = Mathf.Min(_minBudgetMs, frameBudgetMs);
			_maxBudgetMs = Mathf.Max(_maxBudgetMs, frameBudgetMs);
			while (_warmupVariantsCount < _currentShaderVariants.Count && ShaderVariantCollection.variantCompilingCount < EngineAsyncMaxPending)
			{
				DispatchEngineAsyncBatch(EngineAsyncBatchSize);
				if ((Time.realtimeSinceStartup - frameStart) * 1000f - _frameLogMs >= frameBudgetMs)
				{
					break;
				}
			}
		}

		private bool UseSilentEngineAsync()
		{
			if (WrappersManagerImpl.IsPatched(71))
			{
				return WrappersManagerImpl.GetPatch(71).__Gen_Wrap_17(this);
			}
			if (SilentUseEngineAsyncWarmup)
			{
				return IsEngineAsyncWarmupBackground();
			}
			return false;
		}

		private static bool IsSilentEngineAsyncBusy()
		{
			if (WrappersManagerImpl.IsPatched(86))
			{
				return WrappersManagerImpl.GetPatch(86).__Gen_Wrap_33();
			}
			return ShaderVariantCollection.variantCompilingCount > 0;
		}

		private void WarmupSilentEngineAsync()
		{
			if (WrappersManagerImpl.IsPatched(103))
			{
				WrappersManagerImpl.GetPatch(103).__Gen_Wrap_2(this);
				return;
			}
			if (s_savedAsyncCompilesMaxPerFrame < 0)
			{
				s_savedAsyncCompilesMaxPerFrame = ShaderVariantCollection.asyncCompilesMaxPerFrame;
				ShaderVariantCollection.asyncCompilesMaxPerFrame = SilentAsyncCompilesPerFrame;
			}
			DispatchEngineAsyncBatch(1);
		}

		private void DispatchEngineAsyncBatch(int batchSize)
		{
			if (WrappersManagerImpl.IsPatched(91))
			{
				WrappersManagerImpl.GetPatch(91).__Gen_Wrap_40(this, batchSize);
				return;
			}
			int warmupVariantsCount = _warmupVariantsCount;
			int num = Mathf.Min(_currentShaderVariants.Count, warmupVariantsCount + Mathf.Max(1, batchSize));
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (_firstVariantTime < 0f)
			{
				_firstVariantTime = realtimeSinceStartup;
			}
			SerializeShaderVariant variant = _currentShaderVariants[warmupVariantsCount];
			string[] enginePassFilter = GetEnginePassFilter(variant, _allShaders[variant.ShaderIndex], asyncBatch: true);
			_svc.Clear();
			int num2 = 0;
			for (int i = warmupVariantsCount; i < num; i++)
			{
				SerializeShaderVariant serializeShaderVariant = _currentShaderVariants[i];
				Shader shader = _allShaders[serializeShaderVariant.ShaderIndex];
				if (i > warmupVariantsCount && !SameStrings(GetEnginePassFilter(serializeShaderVariant, shader, asyncBatch: true), enginePassFilter))
				{
					break;
				}
				_sv.shader = shader;
				_sv.passType = serializeShaderVariant.PassType;
				_sv.keywords = GetShaderKeywords(serializeShaderVariant);
				_svc.Add(_sv);
				num2++;
			}
			ApplyWarmupPassFilter(enginePassFilter, num2);
			_svc.WarmUpAsync();
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			float num3 = (realtimeSinceStartup2 - realtimeSinceStartup) * 1000f;
			_warmupCallMs += num3;
			_engineAsyncBatches++;
			for (int j = warmupVariantsCount; j < warmupVariantsCount + num2; j++)
			{
				s_warmedVariantKeys.Add(_currentVariantKeys[j]);
			}
			_warmupVariantsCount += num2;
			if (LogEachVariant)
			{
				if (_frameLog == null)
				{
					_frameLog = new StringBuilder(4096);
				}
				_frameLog.Append(ZString.Format("  异步提交第 {0} 批 {1}-{2}/{3}，{4:F2} ms，后台编译中 {5}{6}", _engineAsyncBatches, warmupVariantsCount + 1, warmupVariantsCount + num2, _currentShaderVariants.Count, num3, ShaderVariantCollection.variantCompilingCount, (enginePassFilter != null) ? ZString.Concat("，引擎过滤 pass：", string.Join(",", enginePassFilter)) : string.Empty));
				_frameLog.Append('\n');
				for (int k = warmupVariantsCount; k < warmupVariantsCount + num2; k++)
				{
					SerializeShaderVariant sv = _currentShaderVariants[k];
					_frameLog.Append(ZString.Format("    {0}: shader={1} | {2} | <Color=yellow>{3}</Color>", _currentVariantSources[k], _allShaders[sv.ShaderIndex].name, sv.PassType, BuildKeywordString(GetShaderKeywords(sv))));
					_frameLog.Append('\n');
				}
				float num4 = (Time.realtimeSinceStartup - realtimeSinceStartup2) * 1000f;
				_frameLogMs += num4;
				_logMs += num4;
			}
		}

		private string[] GetEnginePassFilter(SerializeShaderVariant variant, Shader shader, bool asyncBatch)
		{
			if (WrappersManagerImpl.IsPatched(92))
			{
				return WrappersManagerImpl.GetPatch(92).__Gen_Wrap_38(this, variant, shader, asyncBatch);
			}
			return null;
		}

		private void ApplyWarmupPassFilter(string[] passes, int variantCount)
		{
			if (WrappersManagerImpl.IsPatched(94))
			{
				WrappersManagerImpl.GetPatch(94).__Gen_Wrap_39(this, passes, variantCount);
			}
		}

		private void LogEngineWarmupBreakdown(string prefix)
		{
			if (WrappersManagerImpl.IsPatched(116))
			{
				WrappersManagerImpl.GetPatch(116).__Gen_Wrap_11(this, prefix);
			}
			else if (_engineAsyncWarmup || _engineAsyncBatches != 0)
			{
				Log.Info(ZString.Format("{0}引擎预热：{1}，提交 {2} 批", prefix, EngineWarmupModeName(), _engineAsyncBatches));
			}
		}

		private string EngineWarmupModeName()
		{
			if (WrappersManagerImpl.IsPatched(117))
			{
				return WrappersManagerImpl.GetPatch(117).__Gen_Wrap_29(this);
			}
			if (!_engineAsyncWarmup)
			{
				if (_engineAsyncBatches <= 0)
				{
					return "逐个同步";
				}
				return "静默异步";
			}
			return "异步批量";
		}

		private static bool SameStrings(string[] a, string[] b)
		{
			if (WrappersManagerImpl.IsPatched(93))
			{
				return WrappersManagerImpl.GetPatch(93).__Gen_Wrap_13(a, b);
			}
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null || a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (!string.Equals(a[i], b[i], StringComparison.Ordinal))
				{
					return false;
				}
			}
			return true;
		}
	}
}
