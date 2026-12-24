namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class EffectController : MonoBehaviour, IEffectController, IController
	{
		public enum EffectLODLevel
		{
			Low,
			Medium,
			High,
			VeryHigh,
			Ultra
		}

		[Serializable]
		public class EffectLodConfig
		{
			[SerializeField]
			public GameObject Obj;

			[SerializeField]
			public EffectLODLevel Level;

			public UnityAction<GameObject, EffectLODLevel> OnLevelChangeAction;

			private void OnLevelChange(EffectLODLevel newLevel)
			{
			}

			public void SetActive(EffectLODLevel graphicsLevel)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(Obj) == (UnityEngine.Object)(null))
						{
							return;
						}
						break;
					case 0:
						((GameObject)(Obj)).SetActive((((((Level > graphicsLevel) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					num = 0;
				}
			}
		}

		public int id;

		public List<ParticleSystem> _particleSystems = new List<ParticleSystem>();

		[SerializeField]
		public Animator animator;

		[SerializeField]
		public AnimationClip animationClip;

		[SerializeField]
		public PlayableDirector timeline;

		public float timelineTime;

		[HideInInspector]
		public float initTime;

		public bool isCustomEffectTime;

		public float customEffectTime;

		private bool isNeedDoPlay;

		private GameObject _firstEffectRoot;

		private string prefabAssetPath;

		private bool hasInit;

		public bool isAutoDestroy;

		public bool alwayLookAtCamera;

		public bool isAllowInterrupt;

		public bool isLightEffect;

		public float isRandomRotateRangeOnZ;

		public bool isFollow;

		public bool lockYPos;

		public bool lockRot;

		public bool isDynamicAngleCorrection;

		public bool isSyncUnitLayer;

		[Layer]
		public int expectLayer;

		private List<Animator> animatorList;

		private VolumeControllerEffect volumeController;

		private bool volumeControllerCached;

		[HideInInspector]
		public Action<PlayableDirector> timelineOverCallBack;

		internal CharMaterialController playingMaterial;

		internal string playingEffectPath;

		internal Action playingUserCallback;

		internal Action<PlayableDirector> effectTimelineStopped;

		public EffectUpdateMode _updateMode = (EffectUpdateMode)ExprUtility.Xor((-2097817526), (-2097817525));

		private float _updateTimer;

		private float _lastUpdateTime;

		private bool isPlaying;

		[SerializeField]
		private List<EffectLodConfig> _AllEffectLodConfig = new List<EffectLodConfig>();

		public static bool SkipTimelineControlledPartices = (byte)(1) != 0;

		[NonSerialized]
		private HashSet<ParticleSystem> _timelineControlledParticles = new HashSet<ParticleSystem>();

		[NonSerialized]
		private bool _timelineControlledParticlesInited;

		private static readonly List<ParticleSystem> s_TmpTimelineParticles = new List<ParticleSystem>(64);

		public bool AlwayLookAtCamera => alwayLookAtCamera;

		public bool IsAllowInterrupt => isAllowInterrupt;

		public bool IsLightEffect => isLightEffect;

		public float IsRandomRotateRangeOnZ => isRandomRotateRangeOnZ;

		public bool IsFollow => isFollow;

		public bool IsDynamicAngleCorrection => isDynamicAngleCorrection;

		public bool IsSyncUnitLayer => isSyncUnitLayer;

		public int ExpectLayer => expectLayer;

		public List<Animator> AnimatorList
		{
			get
			{
								goto __obf_state_182_default;
				__obf_state_182_0:
					animatorList.Add(animator);
					goto IL_0050;
				__obf_state_182_5:
					if (animatorList.Count == 0)
					{
						goto __obf_state_182_1;
					}
					goto IL_0050;
				__obf_state_182_default:
					if (animatorList == null)
					{
						goto __obf_state_182_4;
					}
					goto IL_0048;
				__obf_state_182_1:
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_182_0;
					}
					goto IL_0050;
				__obf_state_182_4:
					animatorList = new List<Animator>();
					goto IL_0048;
				__obf_state_182_3:
					{
						return animatorList;
					}
				IL_0050:
					goto __obf_state_182_3;
				IL_0048:
					goto __obf_state_182_5;


			}
			set
			{
				animatorList = value;
			}
		}

		public float InitTime
		{
			get
			{
				return initTime;
			}
			set
			{
				initTime = value;
			}
		}

		public Action<GameObject, GameObject> OnCreate { get; set; }

		public VolumeControllerEffect VolumeController
		{
			get
			{
								goto __obf_state_183_default;
				__obf_state_183_default:
					if (!volumeControllerCached)
					{
						goto __obf_state_183_1;
					}
					goto IL_0050;
				__obf_state_183_1:
					volumeController = ((UnityEngine.Component)(this)).GetComponentInChildren<VolumeControllerEffect>();
					volumeControllerCached = (byte)(1) != 0;
					goto IL_0050;
				__obf_state_183_2:
					{
						return volumeController;
					}
				IL_0050:
					goto __obf_state_183_2;


			}
		}

		public EffectUpdateMode updateMode
		{
			get
			{
				return _updateMode;
			}
			set
			{
								goto __obf_state_184_default;
				__obf_state_184_default:
					if (value != _updateMode)
					{
						goto __obf_state_184_0;
					}
					goto IL_001a;
				__obf_state_184_0:
					((EffectController)(this)).OnUpdateModeChange((EffectUpdateMode)((int)_updateMode), (EffectUpdateMode)((int)value));
					goto IL_001a;
				__obf_state_184_2:
					{
						_updateMode = value;
						return;
					}
				IL_001a:
					goto __obf_state_184_2;


			}
		}

		public void Reset()
		{
			switch (0)
			{
			default:
			{
				_lastUpdateTime = 1913848805;
				isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
				int num;
				try
				{
					ParticleSystem current = default;
					while (true)
					{
						IL_00e6:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								((EffectController)(this)).Simulate((ParticleSystem)(current), (1913848805), (((byte)(1))) != 0);
								((ParticleSystem)(current)).Pause((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							case 2:
								if (!((EffectController)(this)).IsTimelineControlled((ParticleSystem)(current)))
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0053;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_00e6;
							continue;
							end_IL_0053:
							break;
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
				num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 0:
						((PlayableDirector)(timeline)).Stop();
						return;
					}
					num = 0;
				}
			}
			}
		}

		private void Awake()
		{
			((EffectController)(this)).DoAwake();
		}

		private void OnEnable()
		{
			((EffectController)(this)).DoEnable();
			((EffectController)(this)).DoLODEnable();
		}

		private void OnDisable()
		{
						goto __obf_state_185_default;
			__obf_state_185_default:
				((EffectController)(this)).DoDisable();
				if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
				{
					goto __obf_state_185_2;
				}
				goto IL_002e;
			__obf_state_185_1:
				((PlayableDirector)(timeline)).stopped -= (Action<PlayableDirector>)(timelineOverCallBack);
				goto IL_002e;
			__obf_state_185_2:
				if (timelineOverCallBack != null)
				{
					goto __obf_state_185_1;
				}
				goto IL_002e;
			__obf_state_185_0:
				{
					((EffectController)(this)).OnEffectDisable();
					((EffectController)(this)).OnLODDisable();
					hasInit = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_002e:
				goto __obf_state_185_0;


		}

		private void OnEffectDisable()
		{
			int num = 1;
			CharMaterialController charMaterialController = default;
			while (true)
			{
				switch (num)
				{
				default:
					charMaterialController = playingMaterial;
					if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					string text = playingEffectPath;
					playingMaterial = null;
					playingEffectPath = null;
					playingUserCallback = null;
					((CharMaterialController)(charMaterialController)).OnEffectTimelinePlayFinish((string)(text));
					return;
				}
				}
				num = 0;
			}
		}

		internal void EnsureEffectTimelineStopped()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (effectTimelineStopped == null)
					{
						break;
					}
					return;
				case 1:
					effectTimelineStopped = OnEffectTimelineStopped;
					return;
				}
				num = 1;
			}
		}

		private void OnEffectTimelineStopped(PlayableDirector playableDirector)
		{
			Action action = default;
			string text = default;
			CharMaterialController charMaterialController = default;
						goto __obf_state_186_default;
			__obf_state_186_3:
				if (playingUserCallback == action)
				{
					goto __obf_state_186_2;
				}
				return;
			__obf_state_186_4:
				text = playingEffectPath;
				action = playingUserCallback;
				charMaterialController = playingMaterial;
				playingMaterial = null;
				playingEffectPath = null;
				if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_186_1;
				}
				goto IL_0036;
			__obf_state_186_2:
				playingUserCallback = null;
				return;
			__obf_state_186_default:
				if (!((Behaviour)(playableDirector)).enabled)
				{
					return;
				}
				goto __obf_state_186_4;
			__obf_state_186_1:
				{
					((CharMaterialController)(charMaterialController)).OnEffectTimelinePlayFinish((string)(text));
					goto IL_0036;
				}
			IL_0036:
				action?.Invoke();
				goto __obf_state_186_3;


		}

		private void OnDestroy()
		{
			((EffectController)(this)).DoDestroy();
		}

		private void Update()
		{
						goto __obf_state_187_default;
			__obf_state_187_0:
				if ((UnityEngine.Object)(((EffectController)(this)).GetFirstEffectRoot()) != (UnityEngine.Object)(null))
				{
					goto __obf_state_187_2;
				}
				goto IL_0057;
			__obf_state_187_2:
				((Transform)(((GameObject)(((EffectController)(this)).GetFirstEffectRoot())).transform)).LookAt((Transform)(((UnityEngine.Component)(Camera.main)).transform));
				goto IL_0057;
			__obf_state_187_4:
				if ((UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
				{
					goto __obf_state_187_0;
				}
				goto IL_0057;
			__obf_state_187_default:
				if (alwayLookAtCamera)
				{
					goto __obf_state_187_4;
				}
				goto IL_0057;
			__obf_state_187_1:
				{
					((EffectController)(this)).CheckDestroy();
					return;
				}
			IL_0057:
				goto __obf_state_187_1;


		}

		private void LateUpdate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EffectController)(this)).Play();
					isNeedDoPlay = (byte)(0) != 0;
					return;
				}
				if (isNeedDoPlay)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void DoAwake()
		{
						goto __obf_state_188_default;
			__obf_state_188_default:
				if (hasInit)
				{
					return;
				}
				goto __obf_state_188_1;
			__obf_state_188_1:
				hasInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				if (isLightEffect)
				{
					goto __obf_state_188_0;
				}
				goto IL_0064;
			__obf_state_188_0:
				isAllowInterrupt = (byte)(1) != 0;
				goto IL_0064;
			__obf_state_188_3:
				{
					((EffectController)(this)).InitParticleSystems((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					_updateTimer = initTime;
					return;
				}
			IL_0064:
				goto __obf_state_188_3;


		}

		public void DoEnable()
		{
						goto __obf_state_189_default;
			__obf_state_189_3:
				((EffectController)(this)).InitParticleSystems((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_00ca;
			__obf_state_189_default:
				if (_particleSystems.Count == 0)
				{
					goto __obf_state_189_3;
				}
				goto IL_00ca;
			__obf_state_189_1:
				isNeedDoPlay = (byte)(1) != 0;
				return;
			__obf_state_189_2:
				{
					((EffectController)(this)).InitAnimation();
					((EffectController)(this)).InitTimeline();
					((EffectController)(this)).InitTimeOnFirst();
					((EffectCounter)(SingletonBase<EffectCounter>.Instance)).AddEffect((EffectController)(this));
					_updateTimer = initTime;
					if (((EffectController)(this)).CheckIsAutoPlay())
					{
						goto __obf_state_189_1;
					}
					return;
				}
			IL_00ca:
				goto __obf_state_189_2;


		}

		public void DoDisable()
		{
			((EffectCounter)(SingletonBase<EffectCounter>.Instance)).RemoveEffect((EffectController)(this));
			_updateTimer = initTime;
			isNeedDoPlay = (byte)(0) != 0;
			isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void DoDestroy()
		{
			_updateTimer = initTime;
			_particleSystems.Clear();
			_particleSystems = null;
			((EffectController)(this)).ClearTimelineControlledParticles();
		}

		public void DoUpdate(float deltaTime)
		{
			switch (0)
			{
			}
			List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
			try
			{
				ParticleSystem current = default;
				while (true)
				{
					IL_0084:
					int num = 6;
					while (true)
					{
						switch (num)
						{
						case 0:
							((EffectController)(this)).Simulate((ParticleSystem)(current), (_updateTimer - _lastUpdateTime), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							break;
						case 5:
							num = ((!(_lastUpdateTime > _updateTimer)) ? 2 : 3);
							continue;
						default:
							current = enumerator.Current;
							if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							break;
						case 6:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_0031;
						case 3:
							((EffectController)(this)).Simulate((ParticleSystem)(current), (_updateTimer), (((byte)(1))) != 0);
							break;
						case 2:
							if (_lastUpdateTime < _updateTimer)
							{
								num = 0;
								continue;
							}
							break;
						case 4:
							if (!((EffectController)(this)).IsTimelineControlled((ParticleSystem)(current)))
							{
								num = 5;
								continue;
							}
							break;
						}
						goto IL_0084;
						continue;
						end_IL_0031:
						break;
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
			_lastUpdateTime = _updateTimer;
			_updateTimer += deltaTime;
		}

		public void MoveTime(float time)
		{
			int num4 = default;
			int num2 = default;
			ParticleSystem current = default;
			ParticleSystem current2 = default;
			while (true)
			{
				List<ParticleSystem>.Enumerator enumerator;
				switch (num)
				{
				case 0:
					_updateTimer = time;
					num4 = Mathf.FloorToInt((ExprUtility.Divide((_lastUpdateTime), (-406687305))));
					num2 = Mathf.FloorToInt((_updateTimer / -406687305));
					if (_lastUpdateTime < _updateTimer)
					{
						num = 1;
						continue;
					}
					goto IL_028f;
				default:
					if (!((EffectController)(this)).CheckIsAutoPlay())
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					if (num2 - num4 >= 2)
					{
						num = 2;
						continue;
					}
					goto IL_028f;
				case 2:
					{
						_updateTimer = (float)num2 * -406687305;
						float num3 = (float)(num2 - (1)) * -406687305;
						enumerator = _particleSystems.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01e3:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 5:
										((EffectController)(this)).Simulate((ParticleSystem)(current), (ExprUtility.Subtract((num3), (_lastUpdateTime))), (((byte)(0))) != 0);
										((EffectController)(this)).Simulate((ParticleSystem)(current), (-406687305), (((byte)(0))) != 0);
										((ParticleSystem)(current)).Pause((((byte)(0))) != 0);
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00f2;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 4:
										if (((GameObject)(((UnityEngine.Component)(current)).gameObject)).activeInHierarchy)
										{
											num = 6;
											continue;
										}
										goto IL_0202;
									case 6:
										if (((ParticleSystem)(current)).isPaused)
										{
											num = 3;
											continue;
										}
										goto IL_0202;
									case 2:
										if (!((EffectController)(this)).IsTimelineControlled((ParticleSystem)(current)))
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										{
											((ParticleSystem)(current)).Play((((byte)(0))) != 0);
											goto IL_0202;
										}
										IL_0202:
										num = 5;
										continue;
									}
									goto IL_01e3;
									continue;
									end_IL_00f2:
									break;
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
						break;
					}
					IL_028f:
					switch (0)
					{
					}
					enumerator = _particleSystems.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0311:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 0:
									((EffectController)(this)).Simulate((ParticleSystem)(current2), (_updateTimer), (((byte)(1))) != 0);
									goto IL_0411;
								case 6:
									num = ((!(_lastUpdateTime > _updateTimer)) ? 4 : 0);
									continue;
								default:
									current2 = enumerator.Current;
									if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
									{
										num = 9;
										continue;
									}
									break;
								case 4:
									if (_lastUpdateTime < _updateTimer)
									{
										num = 1;
										continue;
									}
									goto IL_0411;
								case 3:
									if (((GameObject)(((UnityEngine.Component)(current2)).gameObject)).activeInHierarchy)
									{
										num = 2;
										continue;
									}
									goto IL_03f9;
								case 9:
									if (!((EffectController)(this)).IsTimelineControlled((ParticleSystem)(current2)))
									{
										num = 3;
										continue;
									}
									break;
								case 8:
									((ParticleSystem)(current2)).Pause((((byte)(0))) != 0);
									break;
								case 7:
									((ParticleSystem)(current2)).Play((((byte)(0))) != 0);
									goto IL_03f9;
								case 2:
									if (((ParticleSystem)(current2)).isPaused)
									{
										num = 7;
										continue;
									}
									goto IL_03f9;
								case 1:
									((EffectController)(this)).Simulate((ParticleSystem)(current2), (_updateTimer - _lastUpdateTime), (((byte)(0))) != 0);
									goto IL_0411;
								case 5:
									{
										if (enumerator.MoveNext())
										{
											num = 10;
											continue;
										}
										goto end_IL_02b0;
									}
									IL_0411:
									num = 8;
									continue;
									IL_03f9:
									num = 6;
									continue;
								}
								goto IL_0311;
								continue;
								end_IL_02b0:
								break;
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
					break;
				}
				break;
			}
			num = 1;
						goto __obf_state_190_default;
			__obf_state_190_default:
				if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
				{
					goto __obf_state_190_2;
				}
				goto IL_04c5;
			__obf_state_190_2:
				((PlayableDirector)(timeline)).time = (time);
				((PlayableDirector)(timeline)).Evaluate();
				goto IL_04c5;
			__obf_state_190_0:
				{
					_lastUpdateTime = _updateTimer;
					return;
				}
			IL_04c5:
				goto __obf_state_190_0;


		}

		public void InitParticleSystems(bool isForceRefresh = false)
		{
			int num;
			if (isForceRefresh)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0096;
			IL_0096:
			num = 3;
			goto IL_0008;
			IL_0008:
			ParticleSystem current = default;
			ParticleSystem particleSystem3 = default;
			ParticleSystem particleSystem = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_particleSystems.Clear();
					_particleSystems = ((IEnumerable<ParticleSystem>)(((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentsInChildren<ParticleSystem>((((byte)(1))) != 0))).ToList();
					goto IL_0062;
				case 3:
					if ((_particleSystems.Count == 0) | isForceRefresh)
					{
						num = 2;
						continue;
					}
					goto IL_0062;
				case 1:
					{
						List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
						try
						{
							while (true)
							{
								num = 5;
								while (true)
								{
									ParticleSystem particleSystem2;
									int num3;
									switch (num)
									{
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 4;
											continue;
										}
										break;
									case 4:
									{
										ParticleSystem particleSystem4 = current;
										if (!((EffectController)(this)).CheckIsAutoPlay())
										{
											particleSystem3 = particleSystem4;
											num = 0;
										}
										else
										{
											particleSystem3 = particleSystem4;
											num = 2;
										}
										continue;
									}
									case 0:
										particleSystem2 = particleSystem3;
										num3 = 0;
										goto IL_01c7;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									case 2:
										particleSystem2 = particleSystem3;
										num3 = ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_01c7;
									case 3:
										{
											((ParticleSystem)(particleSystem)).playOnAwake = (((byte)num2)) != 0;
											((ParticleSystem)(current)).Pause((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											break;
										}
										IL_01c7:
										num2 = num3;
										particleSystem = particleSystem2;
										num = 3;
										continue;
									}
									break;
								}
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
					}
					IL_0062:
					num = 1;
					continue;
				}
				break;
			}
			_timelineControlledParticlesInited = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			goto IL_0096;
		}

		private void InitAnimation()
		{
						goto __obf_state_191_default;
			__obf_state_191_4:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto IL_005d;
			__obf_state_191_default:
				if (((Transform)(((UnityEngine.Component)(this)).transform)).childCount == 0)
				{
					return;
				}
				goto __obf_state_191_3;
			__obf_state_191_3:
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_191_4;
				}
				goto IL_005d;
			__obf_state_191_2:
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_191_1;
				}
				goto IL_00e0;
			__obf_state_191_1:
				animator = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((0)))).GetComponent<Animator>();
				goto IL_00e0;
			__obf_state_191_5:
				{
					((EffectController)(this)).TryReadAnimationClip();
					return;
				}
			IL_005d:
				goto __obf_state_191_2;
			IL_00e0:
				goto __obf_state_191_5;


		}

		private unsafe void TryReadAnimationClip()
		{
			AnimatorClipInfo[] array = default;
						goto __obf_state_192_default;
			__obf_state_192_0:
				if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_192_1;
			__obf_state_192_4:
				animationClip = ((AnimatorClipInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[0])))->clip;
				return;
			__obf_state_192_5:
				if (!((Behaviour)(animator)).isActiveAndEnabled)
				{
					return;
				}
				goto __obf_state_192_0;
			__obf_state_192_3:
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_192_5;
			__obf_state_192_6:
				array = ((Animator)(animator)).GetCurrentAnimatorClipInfo((0));
				if (array.Length != 0)
				{
					goto __obf_state_192_4;
				}
				return;
			__obf_state_192_default:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_192_3;
			__obf_state_192_1:
				if (((Animator)(animator)).layerCount == 0)
				{
					return;
				}
				goto __obf_state_192_6;


		}

		private void InitTimeline()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					timeline = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInChildren<PlayableDirector>();
					return;
				}
				if ((UnityEngine.Object)(timeline) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void InitTimeOnFirst()
		{
			int num = 2;
			PlayableDirector playableDirector3 = default;
			PlayableDirector playableDirector = default;
			int num2 = default;
			while (true)
			{
				PlayableDirector playableDirector2;
				int num3;
				switch (num)
				{
				case 6:
					playableDirector2 = playableDirector3;
					num3 = 0;
					goto IL_011f;
				case 0:
				{
					PlayableDirector playableDirector4 = timeline;
					if (!((EffectController)(this)).CheckIsAutoPlay())
					{
						playableDirector3 = playableDirector4;
						num = 6;
					}
					else
					{
						playableDirector3 = playableDirector4;
						num = 3;
					}
					break;
				}
				case 4:
					((PlayableDirector)(timeline)).time = (1124146265);
					((PlayableDirector)(timeline)).extrapolationMode = (DirectorWrapMode)(0);
					if (!((EffectController)(this)).CheckIsAutoPlay())
					{
						num = 0;
						break;
					}
					goto IL_00c3;
				case 3:
					playableDirector2 = playableDirector3;
					num3 = 1;
					goto IL_011f;
				default:
					if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00c3;
				case 5:
					((PlayableDirector)(playableDirector)).playOnAwake = (((byte)num2)) != 0;
					((PlayableDirector)(timeline)).timeUpdateMode = (DirectorUpdateMode)(3);
					goto IL_00c3;
				case 1:
					{
						((EffectController)(this)).CollectTimelineControlledParticles();
						return;
					}
					IL_011f:
					num2 = num3;
					playableDirector = playableDirector2;
					num = 5;
					break;
					IL_00c3:
					num = 1;
					break;
				}
			}
		}

		protected void OnUpdateModeChange(EffectUpdateMode oldMode, EffectUpdateMode newMode)
		{
			int num = 0;
			ParticleSystem current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (newMode == (EffectUpdateMode)(1))
					{
						break;
					}
					return;
				case 1:
				{
					List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									((ParticleSystem)(current)).playOnAwake = (((byte)(0))) != 0;
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								}
								break;
							}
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
				}
				}
				num = 1;
			}
		}

		public void Play()
		{
			int num = 0;
			ParticleSystem current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((PlayableDirector)(timeline)).playOnAwake = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_002e;
				default:
					if (!isPlaying)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_002e;
				case 5:
					if (_particleSystems.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (_particleSystems != null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					{
						List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
						try
						{
							while (true)
							{
								IL_016c:
								num = 5;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										((ParticleSystem)(current)).Simulate((initTime), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										goto IL_0153;
									case 4:
										if (initTime >= 1913848805)
										{
											num = 0;
											continue;
										}
										goto IL_0153;
									case 5:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00ec;
									case 3:
										if (!((EffectController)(this)).IsTimelineControlled((ParticleSystem)(current)))
										{
											num = 4;
											continue;
										}
										break;
									case 2:
										{
											((ParticleSystem)(current)).Play((((byte)(0))) != 0);
											break;
										}
										IL_0153:
										num = 2;
										continue;
									}
									goto IL_016c;
									continue;
									end_IL_00ec:
									break;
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
						break;
					}
					IL_002e:
					num = 3;
					continue;
				}
				break;
			}
			num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PlayableDirector)(timeline)).initialTime = (initTime);
					((PlayableDirector)(timeline)).time = (initTime);
					((PlayableDirector)(timeline)).Evaluate();
					goto IL_0292;
				case 3:
					if (initTime >= 1913848805)
					{
						num = 0;
						continue;
					}
					goto IL_0292;
				case 1:
					{
						((PlayableDirector)(timeline)).Play();
						return;
					}
					IL_0292:
					num = 1;
					continue;
				}
				isPlaying = (byte)(1) != 0;
				if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public void Pause()
		{
			int num = 1;
			ParticleSystem current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_particleSystems != null)
					{
						break;
					}
					return;
				case 0:
				{
					List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!((EffectController)(this)).IsTimelineControlled((ParticleSystem)(current)))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									((ParticleSystem)(current)).Pause((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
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
				}
				}
				num = 0;
			}
		}

		public void Stop()
		{
			int num = 2;
			ParticleSystem current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (isPlaying)
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (_particleSystems != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
				{
					List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00dd:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									((ParticleSystem)(current)).Simulate((1913848805));
									((ParticleSystem)(current)).Stop((((byte)(0))) != 0);
									break;
								case 3:
									if (!((EffectController)(this)).IsTimelineControlled((ParticleSystem)(current)))
									{
										num = 2;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0060;
									}
									num = 0;
									continue;
								}
								goto IL_00dd;
								continue;
								end_IL_0060:
								break;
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
					break;
				}
				}
				break;
			}
			switch (0)
			{
			}
			isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public unsafe float GetEffectTime()
		{
			int num = 1;
			float num4 = default;
			ParticleSystem.EmissionModule emissionModule = default;
			ParticleSystem.MainModule mainModule = default;
			ParticleSystem current = default;
			float num5 = default;
			ParticleSystem.Burst burst = default;
			float num13 = default;
			int num15 = default;
			int num12 = default;
			float num14 = default;
			float num6 = default;
			float num7 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num4 = 1913848805;
					if (_particleSystems != null)
					{
						goto IL_002b;
					}
					break;
				case 0:
				{
					List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0212:
							num = 8;
							while (true)
							{
								ParticleSystem.MinMaxCurve minMaxCurve;
								float num11;
								float num10;
								float num8;
								switch (num)
								{
								case 21:
									minMaxCurve = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->rateOverTime;
									if (((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constantMax > 1913848805)
									{
										num = 9;
										continue;
									}
									num11 = 1913848805;
									goto IL_04fa;
								case 16:
									num10 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
									goto IL_04ec;
								case 5:
									num8 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->simulationSpeed;
									goto IL_0508;
								case 15:
									minMaxCurve = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->rateOverDistance;
									num = ((((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->mode == ParticleSystemCurveMode.Constant) ? 0 : 20);
									continue;
								case 0:
									minMaxCurve = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->rateOverDistance;
									if (((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constant > 1913848805)
									{
										num = 2;
										continue;
									}
									goto IL_0424;
								case 22:
									mainModule = ((ParticleSystem)(current)).main;
									emissionModule = ((ParticleSystem)(current)).emission;
									num5 = 1913848805;
									if (((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->enabled)
									{
										num = 1;
										continue;
									}
									goto IL_02e3;
								case 11:
								{
									float num9 = ((ParticleSystem.Burst*)((nint)(&burst)))->time + (float)ExprUtility.Subtract((((ParticleSystem.Burst*)((nint)(&burst)))->cycleCount), (1)) * ((ParticleSystem.Burst*)((nint)(&burst)))->repeatInterval;
									if (num9 > num5)
									{
										num5 = num9;
									}
									num = 19;
									continue;
								}
								case 23:
									num5 = num13;
									goto IL_02ce;
								case 20:
									num5 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
									goto IL_0424;
								case 13:
									num5 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
									goto IL_02ce;
								case 6:
									num15 = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->burstCount;
									num12 = 0;
									goto IL_00ce;
								case 7:
									if (num12 < num15)
									{
										num = 24;
										continue;
									}
									goto IL_02e3;
								case 8:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0055;
									}
									num = 4;
									continue;
								case 24:
									burst = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->GetBurst((num12));
									num = ((((ParticleSystem.Burst*)((nint)(&burst)))->cycleCount == 0) ? 12 : 11);
									continue;
								case 3:
									num5 = num14;
									goto IL_02ce;
								case 1:
									minMaxCurve = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->rateOverTime;
									num = ((((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->mode != ParticleSystemCurveMode.Constant) ? 17 : 14);
									continue;
								case 19:
									num12 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_00ce;
								case 2:
									num5 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
									goto IL_0424;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 22;
										continue;
									}
									break;
								case 9:
									num11 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
									goto IL_04fa;
								case 12:
									num5 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
									goto IL_02e3;
								case 17:
									minMaxCurve = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->rateOverTime;
									num = ((((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->mode != (ParticleSystemCurveMode)3) ? 13 : 21);
									continue;
								case 14:
									minMaxCurve = ((ParticleSystem.EmissionModule*)((nint)(&emissionModule)))->rateOverTime;
									if (((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constant > 1913848805)
									{
										num = 16;
										continue;
									}
									num10 = 1913848805;
									goto IL_04ec;
								case 10:
									minMaxCurve = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->startDelay;
									num6 = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constant;
									minMaxCurve = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->startLifetime;
									num7 = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constant;
									if (((ParticleSystem.MainModule*)((nint)(&mainModule)))->simulationSpeed > 1913848805)
									{
										num = 5;
										continue;
									}
									num8 = 1908845755;
									goto IL_0508;
								case 18:
									{
										float num2 = num3;
										num4 = Math.Max(num4, ExprUtility.Add((num5 + num6), (num7)) / num2);
										break;
									}
									IL_02ce:
									num = 15;
									continue;
									IL_0508:
									num3 = num8;
									num = 18;
									continue;
									IL_02e3:
									num = 10;
									continue;
									IL_04ec:
									num13 = num10;
									num = 23;
									continue;
									IL_0424:
									num = 6;
									continue;
									IL_04fa:
									num14 = num11;
									num = 3;
									continue;
									IL_00ce:
									num = 7;
									continue;
								}
								goto IL_0212;
								continue;
								end_IL_0055:
								break;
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
					break;
				}
				}
				break;
				IL_002b:
				num = 0;
			}
			return num4;
		}

		public float GetAnimationTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					float result = 1913848805;
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						break;
					}
					return result;
				}
				case 1:
					return ((AnimationClip)(animationClip)).length;
				}
				num = 1;
			}
		}

		public float GetTimelineTime()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
					{
						break;
					}
					return 1913848805;
				case 0:
					return (float)((PlayableDirector)(timeline)).duration;
				}
				num = 0;
			}
		}

		public float GetEffectMaxTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (isCustomEffectTime ? 2 : 1);
					break;
				case 2:
					return customEffectTime;
				case 1:
				{
					float num2 = ((EffectController)(this)).GetAnimationTime();
					float num3 = ((EffectController)(this)).GetEffectTime();
					return Mathf.Max((((EffectController)(this)).GetTimelineTime()), (Mathf.Max((num2), (num3))));
				}
				}
			}
		}

		public void ClearTimelineBinds()
		{
			TimelineAsset timelineAsset = default;
						goto __obf_state_193_default;
			__obf_state_193_default:
				if ((UnityEngine.Object)(timeline) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_193_0;
			__obf_state_193_2:
				if (((TimelineAsset)(timelineAsset)).outputTrackCount > 0)
				{
					goto __obf_state_193_3;
				}
				return;
			__obf_state_193_3:
				((PlayableDirector)(timeline)).SetGenericBinding((UnityEngine.Object)(((TimelineAsset)(timelineAsset)).GetOutputTrack((0))), (UnityEngine.Object)(null));
				return;
			__obf_state_193_0:
				timelineAsset = ((PlayableDirector)(timeline)).playableAsset as TimelineAsset;
				if (!(UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null))
				{
					goto __obf_state_193_2;
				}
				return;


		}

		public GameObject GetFirstEffectRoot()
		{
						goto __obf_state_194_default;
			__obf_state_194_3:
				if (((Transform)(((UnityEngine.Component)(this)).transform)).childCount > 0)
				{
					goto __obf_state_194_0;
				}
				goto IL_00a4;
			__obf_state_194_0:
				_firstEffectRoot = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((0)))).gameObject;
				goto IL_00a4;
			__obf_state_194_default:
				if ((UnityEngine.Object)(_firstEffectRoot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_194_3;
				}
				goto IL_00a4;
			__obf_state_194_2:
				{
					return _firstEffectRoot;
				}
			IL_00a4:
				goto __obf_state_194_2;


		}

		public void SampleAnimation(float time)
		{
						goto __obf_state_195_default;
			__obf_state_195_default:
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_195_0;
				}
				goto IL_009a;
			__obf_state_195_2:
				((PlayableDirector)(timeline)).time = (time);
				((PlayableDirector)(timeline)).Evaluate();
				if (!Application.isPlaying)
				{
					goto __obf_state_195_4;
				}
				return;
			__obf_state_195_3:
				if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
				{
					goto __obf_state_195_2;
				}
				return;
			__obf_state_195_0:
				((AnimationClip)(animationClip)).SampleAnimation((GameObject)(((EffectController)(this)).GetFirstEffectRoot()), (time));
				goto IL_009a;
			__obf_state_195_4:
				{
					((PlayableDirector)(timeline)).Pause();
					return;
				}
			IL_009a:
				goto __obf_state_195_3;


		}

		private void Simulate(ParticleSystem particleSystem, float time, bool restart)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ParticleSystem)(particleSystem)).Simulate((1913848805), (((byte)(0))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0113;
				case 1:
					if (time > 1913848805)
					{
						num = 4;
						break;
					}
					return;
				default:
					num2 = Time.maximumDeltaTime;
					if (restart)
					{
						num = 3;
						break;
					}
					goto IL_0113;
				case 4:
					((ParticleSystem)(particleSystem)).Simulate((time), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 5:
					((ParticleSystem)(particleSystem)).Simulate((num2), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0);
					time -= num2;
					goto IL_0113;
				case 2:
					{
						num = ((time > num2) ? 5 : 1);
						break;
					}
					IL_0113:
					num = 2;
					break;
				}
			}
		}

		private void CheckDestroy()
		{
			_ = isAutoDestroy;
		}

		public bool CheckIsAllowFreeze()
		{
			return _updateMode == (EffectUpdateMode)(1);
		}

		public bool CheckIsAutoPlay()
		{
			return _updateMode == (EffectUpdateMode)2;
		}

		public void PrintEffectTime()
		{
			switch (0)
			{
			default:
			{
				UnityEngine.Debug.LogError(("GetEffectMaxTime: " + ((EffectController)(this)).GetEffectMaxTime()));
				List<ParticleSystem>.Enumerator enumerator = _particleSystems.GetEnumerator();
				try
				{
					ParticleSystem current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
							{
								object[] array = new object[3];
								array[0] = ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name;
								array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((UnityEngine.Object)(current)).name;
								array[2] = ((ParticleSystem)(current)).lifetimeByEmitterSpeed;
								UnityEngine.Debug.LogErrorFormat((string)("{0}  : {1}   <Color=red>{2}</Color>"), (array));
								break;
							}
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								break;
							}
							break;
						}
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
			}
			}
		}

		public void InitEffectLODConfig(EffectLODLevel graphicsLevel)
		{
			switch (0)
			{
			default:
			{
				List<EffectLodConfig>.Enumerator enumerator = _AllEffectLodConfig.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((EffectController.EffectLodConfig)(enumerator.Current)).SetActive((EffectController.EffectLODLevel)((int)graphicsLevel));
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
			}
			}
		}

		private void DoLODEnable()
		{
		}

		private void OnLODDisable()
		{
		}

		private unsafe void CollectTimelineControlledParticles()
		{
			int num = 7;
			TimelineAsset timelineAsset = default;
			ControlTrack controlTrack = default;
			ControlPlayableAsset controlPlayableAsset = default;
			ParticleSystem particleSystem = default;
			int num2 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_timelineControlledParticles = new HashSet<ParticleSystem>();
					goto IL_00d9;
				case 1:
					_timelineControlledParticlesInited = (byte)(1) != 0;
					return;
				case 10:
					if (((HashSet<ParticleSystem>)(_timelineControlledParticles)).Count > 0)
					{
						num = 0;
						break;
					}
					goto IL_0103;
				case 5:
					if (_timelineControlledParticlesInited)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					_timelineControlledParticlesInited = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 6:
					_timelineControlledParticlesInited = (byte)(1) != 0;
					return;
				default:
					if (_timelineControlledParticles == null)
					{
						num = 3;
						break;
					}
					goto IL_00d9;
				case 2:
					((HashSet<ParticleSystem>)(_timelineControlledParticles)).Clear();
					num = ((!(UnityEngine.Object)(timeline) == (UnityEngine.Object)(null)) ? 8 : 1);
					break;
				case 8:
					timelineAsset = ((PlayableDirector)(timeline)).playableAsset as TimelineAsset;
					num = ((!(UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null)) ? 9 : 4);
					break;
				case 0:
					((HashSet<ParticleSystem>)(_timelineControlledParticles)).Clear();
					goto IL_0103;
				case 9:
					{
						using (IEnumerator<TrackAsset> enumerator = ((TimelineAsset)(timelineAsset)).GetOutputTracks().GetEnumerator())
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											controlTrack = enumerator.Current as ControlTrack;
											if (!(UnityEngine.Object)(controlTrack) == (UnityEngine.Object)(null))
											{
												goto IL_01e8;
											}
											break;
										case 1:
										{
											using (IEnumerator<TimelineClip> enumerator2 = ((TrackAsset)(controlTrack)).GetClips().GetEnumerator())
											{
												while (true)
												{
													IL_025a:
													num = 8;
													while (true)
													{
														switch (num)
														{
														case 7:
															if (controlPlayableAsset.updateParticle)
															{
																num = 4;
																continue;
															}
															break;
														default:
															controlPlayableAsset = ((TimelineClip)(enumerator2.Current)).asset as ControlPlayableAsset;
															if (!(UnityEngine.Object)(controlPlayableAsset) == (UnityEngine.Object)(null))
															{
																num = 7;
																continue;
															}
															break;
														case 3:
															((HashSet<ParticleSystem>)(_timelineControlledParticles)).Add((ParticleSystem)(particleSystem));
															goto IL_028c;
														case 8:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_022d;
															}
															num = 2;
															continue;
														case 5:
															num2 = ExprUtility.Add((num2), (1));
															goto IL_02d4;
														case 1:
															s_TmpTimelineParticles.Clear();
															((GameObject)(gameObject)).GetComponentsInChildren((((byte)(1))) != 0, (List<ParticleSystem>)(s_TmpTimelineParticles));
															num2 = 0;
															goto IL_02d4;
														case 6:
															particleSystem = s_TmpTimelineParticles[num2];
															if ((UnityEngine.Object)(particleSystem) != (UnityEngine.Object)(null))
															{
																num = 3;
																continue;
															}
															goto IL_028c;
														case 0:
															if (num2 < s_TmpTimelineParticles.Count)
															{
																num = 6;
																continue;
															}
															s_TmpTimelineParticles.Clear();
															break;
														case 4:
															{
																gameObject = ((ExposedReference<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref controlPlayableAsset.sourceGameObject)))->Resolve((IExposedPropertyTable)(timeline));
																if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
																{
																	num = 1;
																	continue;
																}
																break;
															}
															IL_028c:
															num = 5;
															continue;
															IL_02d4:
															num = 0;
															continue;
														}
														goto IL_025a;
														continue;
														end_IL_022d:
														break;
													}
													break;
												}
											}
											break;
										}
										}
										break;
										IL_01e8:
										num = 1;
									}
									continue;
								}
								break;
							}
						}
						switch (0)
						{
						}
						_timelineControlledParticlesInited = (byte)(1) != 0;
						return;
					}
					IL_00d9:
					num = (SkipTimelineControlledPartices ? 5 : 10);
					break;
					IL_0103:
					num = 6;
					break;
				}
			}
		}

		private bool IsTimelineControlled(ParticleSystem particle)
		{
			int num;
			if (SkipTimelineControlledPartices)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0072;
			IL_0072:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((HashSet<ParticleSystem>)(_timelineControlledParticles)).Count > 0)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					return ((HashSet<ParticleSystem>)(_timelineControlledParticles)).Contains((ParticleSystem)(particle));
				default:
					if (_timelineControlledParticles != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_0072;
		}

		private void ClearTimelineControlledParticles()
		{
						goto __obf_state_196_default;
			__obf_state_196_default:
				if (_timelineControlledParticles != null)
				{
					goto __obf_state_196_0;
				}
				goto IL_002a;
			__obf_state_196_0:
				((HashSet<ParticleSystem>)(_timelineControlledParticles)).Clear();
				goto IL_002a;
			__obf_state_196_1:
				{
					_timelineControlledParticlesInited = (byte)(0) != 0;
					return;
				}
			IL_002a:
				goto __obf_state_196_1;


		}
	}
}
