namespace VGame.Mono.Animation
{
	public class CharacterAnimator : AnimancerComponent, IAnimancerStateWatcher
	{
		private struct HeldPaths
		{
			public string First;

			public string Second;
		}

		public static readonly float DefaultFadeDuration = -950000248;

		private bool _inited;

		private AnimancerLayer _baseLayer;

		private readonly CharacterAnimFSM _stateMachine = new CharacterAnimFSM();

		private AnimancerLayer _interactionActionLayer;

		public Action<IState, IState> OnChangeState;

		private Dictionary<AnimationClip, int> _animationClipToIDMap = new Dictionary<AnimationClip, int>();

		private Dictionary<AnimancerState, HeldPaths> _held;

		private const int HeldRetryIntervalFrames = 60;

		private List<AnimancerState> _heldChecks;

		private List<AnimancerState> _heldRetries;

		private int _heldRetryFramesLeft;

		private bool _heldProcessing;

		private AssetScopeBinder _heldBinder;

		private static readonly Dictionary<string, int> s_heldCounts = new Dictionary<string, int>();

		private bool m_isBindAnimContext;

		private readonly string[] _meshNames;

		private static readonly HashSet<string> ExactExcludes;

		public CharacterAnimFSM StateMachine => _stateMachine;

		public CharacterAnimFSMState CurrentState
		{
			set
			{
				int num = 4;
				Action<IState, IState> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((StateMachine<CharacterAnimFSMState>)(_stateMachine)).TrySetState((CharacterAnimFSMState)(value)))
						{
							num = 3;
							break;
						}
						return;
					case 0:
						action(((StateMachine<CharacterAnimFSMState>)(_stateMachine)).PreviousState, ((StateMachine<CharacterAnimFSMState>)(_stateMachine)).CurrentState);
						return;
					case 2:
						return;
					default:
						if (((StateMachine<CharacterAnimFSMState>)(_stateMachine)).CurrentState != value)
						{
							num = 1;
							break;
						}
						return;
					case 3:
					{
						Action<IState, IState> onChangeState = OnChangeState;
						if (onChangeState == null)
						{
							action = onChangeState;
							num = 2;
						}
						else
						{
							action = onChangeState;
							num = 0;
						}
						break;
					}
					}
				}
			}
		}

		public AnimancerLayer InteractionActionLayer
		{
			get
			{
				((CharacterAnimator)(this)).InitLayer();
				return _interactionActionLayer;
			}
		}

		public AnimancerLayer BaseLayer
		{
			get
			{
				((CharacterAnimator)(this)).InitLayer();
				return _baseLayer;
			}
		}

		protected virtual void InitLayer()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_inited)
					{
						return;
					}
					break;
				case 0:
					_baseLayer = ((AnimancerLayerList)(((AnimancerComponent)(this)).Layers))[(0)];
					_interactionActionLayer = ((AnimancerLayerList)(((AnimancerComponent)(this)).Layers))[(1)];
					_inited = (byte)(1) != 0;
					((AnimancerNodeBase)(((AnimancerComponent)(this)).Graph)).ApplyAnimatorIK = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((AnimancerNodeBase)(((AnimancerComponent)(this)).Graph)).ApplyFootIK = (((byte)(1))) != 0;
					return;
				}
				num = 0;
			}
		}

		protected void Awake()
		{
			((CharacterAnimator)(this)).InitLayer();
		}

		private AnimancerState PlayOnBase(AnimationClip clip, float fadeDuration, FadeMode fadeMode, BlendConfig blendConfig)
		{
			AnimancerState animancerState = ((AnimancerLayer)(((CharacterAnimator)(this)).BaseLayer)).Play((AnimationClip)(clip), (fadeDuration), (FadeMode)((int)fadeMode), (BlendConfig)(blendConfig), (null), (null));
			((AnimancerState)(animancerState)).MoveTime((1913848805), (((byte)(0))) != 0);
			return animancerState;
		}

		public LinearMixerState PlayLinearMixer(LinearMixerState mixer, string key0, AnimationClip clip0, string key1, AnimationClip clip1, float fadeDuration, FadeMode fadeMode)
		{
			int num = 3;
			LinearMixerState result = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					if (((AnimancerNodeBase)(mixer)).ChildCount != 0)
					{
						goto IL_00c2;
					}
					goto IL_00eb;
				case 0:
					mixer = new LinearMixerState();
					((MixerState<float>)(mixer)).Add((AnimationClip)(clip0), (1913848805));
					((MixerState<float>)(mixer)).Add((AnimationClip)(clip1), (1908845755));
					goto IL_00c2;
				case 5:
				{
					AnimancerState animancerState = ((AnimancerLayer)(((CharacterAnimator)(this)).BaseLayer)).Play((AnimancerState)(mixer), (fadeDuration), (FadeMode)((int)fadeMode));
					((CharacterAnimator)(this)).HoldState((AnimancerState)(animancerState), (string)(key0), (string)(key1));
					obj = animancerState as LinearMixerState;
					if (obj == null)
					{
						result = (LinearMixerState)obj;
						num = 6;
						break;
					}
					goto IL_011e;
				}
				default:
					if (!(UnityEngine.Object)(clip0) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_008b;
				case 6:
					obj = mixer;
					goto IL_011e;
				case 4:
					if (!(UnityEngine.Object)(clip1) == (UnityEngine.Object)(null))
					{
						if (mixer != null)
						{
							num = 2;
							break;
						}
						goto IL_00eb;
					}
					goto IL_008b;
				case 1:
					{
						return result;
					}
					IL_00eb:
					num = 0;
					break;
					IL_008b:
					return null;
					IL_00c2:
					num = 5;
					break;
					IL_011e:
					result = (LinearMixerState)obj;
					num = 1;
					break;
				}
			}
		}

		public AnimancerState PlayInteraction(AnimationClip clip, float fadeDuration, FadeMode fadeMode, BlendConfig blendConfig)
		{
			AnimancerState animancerState = ((AnimancerLayer)(((CharacterAnimator)(this)).InteractionActionLayer)).Play((AnimationClip)(clip), (fadeDuration), (FadeMode)((int)fadeMode), (BlendConfig)(blendConfig), (null), (null));
			((AnimancerState)(animancerState)).MoveTime((1913848805), (((byte)(0))) != 0);
			return animancerState;
		}

		public void StopInteraction()
		{
			((AnimancerNode)(((CharacterAnimator)(this)).InteractionActionLayer)).Stop();
		}

		public bool ClipActive(AnimancerState state)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					if (((AnimancerState)(state)).IsPlaying)
					{
						num = 5;
						break;
					}
					goto IL_005a;
				default:
					if (((AnimancerState)(state)).IsLooping)
					{
						num = 2;
						break;
					}
					goto IL_005a;
				case 5:
					return (byte)(1) != 0;
				case 0:
					num = (((AnimancerNode)(state)).IsPlayingAndNotEnding() ? 1 : 3);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_005a:
					num = 0;
					break;
				}
			}
		}

		public unsafe bool ClipActive(AnimationClip clip, bool interaction = true)
		{
			int num = 1;
			AnimancerLayer animancerLayer2 = default;
			AnimancerState animancerState = default;
			while (true)
			{
				AnimancerLayer animancerLayer;
				switch (num)
				{
				case 3:
				{
					AnimancerLayer animancerLayer3 = animancerLayer2;
					object obj = ((AnimancerGraph)(((AnimancerNodeBase)(animancerLayer3)).Graph)).GetKey((AnimationClip)(clip));
					animancerState = ((AnimancerLayer)(animancerLayer3)).GetState(ref *(object*)((UIntPtr)(&obj)));
					num = ((animancerState != null) ? 5 : 0);
					break;
				}
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
					{
						num = 4;
					}
					else
					{
						num = (interaction ? 6 : 2);
					}
					break;
				case 6:
					animancerLayer = ((CharacterAnimator)(this)).InteractionActionLayer;
					goto IL_00e6;
				case 2:
					animancerLayer = ((CharacterAnimator)(this)).BaseLayer;
					goto IL_00e6;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						return ((CharacterAnimator)(this)).ClipActive((AnimancerState)(animancerState));
					}
					IL_00e6:
					animancerLayer2 = animancerLayer;
					num = 3;
					break;
				}
			}
		}

		public void LoadBlendConfig(string configFilePath)
		{
			BlendConfigList blendConfigList = default;
						goto __obf_state_472_default;
			__obf_state_472_2:
				((AnimancerGraph)(((AnimancerComponent)(this)).Graph)).BlendConfigMap = (BlendConfigMap)(new BlendConfigMap(blendConfigList));
				return;
			__obf_state_472_1:
				blendConfigList = JsonUtility.FromJson<BlendConfigList>((string)(File.ReadAllText(configFilePath)));
				if (blendConfigList.configs != null)
				{
					goto __obf_state_472_2;
				}
				return;
			__obf_state_472_default:
				if (File.Exists(configFilePath))
				{
					goto __obf_state_472_1;
				}
				return;


		}

		public override object GetKey(AnimationClip clip)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return value;
				case 0:
					return ((AnimancerComponent)(this)).GetKey((AnimationClip)(clip));
				}
				num = (_animationClipToIDMap.TryGetValue(clip, out value) ? 2 : 0);
			}
		}

		public void TrySetAnimationClipKey(AnimationClip clip, int id)
		{
			_animationClipToIDMap.TryAdd(clip, id);
		}

		private void HoldState(AnimancerState state, string path0, string path1 = null)
		{
			if (state == null)
			{
				return;
			}
			HeldPaths value = default;
			AssetScopeBinder assetScopeBinder = default;
						goto __obf_state_473_default;
			__obf_state_473_2:
				value.First = path0;
				goto IL_009f;
			__obf_state_473_5:
				if (string.IsNullOrEmpty(path0))
				{
					goto __obf_state_473_9;
				}
				goto IL_0057;
			__obf_state_473_9:
				if (string.IsNullOrEmpty(path1))
				{
					return;
				}
				goto IL_0057;
			__obf_state_473_11:
				if (_held == null)
				{
					goto __obf_state_473_1;
				}
				goto IL_00c7;
			__obf_state_473_1:
				_held = new Dictionary<AnimancerState, HeldPaths>();
				goto IL_00c7;
			__obf_state_473_4:
				if (_held.ContainsKey(state))
				{
					return;
				}
				goto IL_005f;
			__obf_state_473_6:
				value = default;
				if (CharacterAnimator.HoldPath((AssetScopeBinder)(assetScopeBinder), (string)(path0)))
				{
					goto __obf_state_473_2;
				}
				goto IL_009f;
			__obf_state_473_12:
				if (CharacterAnimator.HoldPath((AssetScopeBinder)(assetScopeBinder), (string)(path1)))
				{
					goto __obf_state_473_10;
				}
				goto IL_012b;
			__obf_state_473_default:
				if (_held != null)
				{
					goto __obf_state_473_4;
				}
				goto IL_005f;
			__obf_state_473_10:
				value.Second = path1;
				goto IL_012b;
			__obf_state_473_8:
				if (value.First == null)
				{
					goto __obf_state_473_3;
				}
				goto IL_0071;
			__obf_state_473_13:
				assetScopeBinder = ((CharacterAnimator)(this)).HoldBinder();
				if (!(UnityEngine.Object)(assetScopeBinder) == (UnityEngine.Object)(null))
				{
					goto __obf_state_473_6;
				}
				return;
			__obf_state_473_3:
				if (value.Second == null)
				{
					return;
				}
				goto IL_0071;
			__obf_state_473_7:
				{
					_held.Add(state, value);
					return;
				}
			IL_00c7:
				goto __obf_state_473_7;
			IL_0071:
				goto __obf_state_473_11;
			IL_009f:
				goto __obf_state_473_12;
			IL_012b:
				goto __obf_state_473_8;
			IL_0057:
				goto __obf_state_473_13;
			IL_005f:
				goto __obf_state_473_5;


		}

		private static bool HoldPath(AssetScopeBinder binder, string path)
		{
						goto __obf_state_474_default;
			__obf_state_474_2:
				if (((AssetScopeBinder)(binder)).Hold((string)(path)))
				{
					goto __obf_state_474_1;
				}
				goto IL_002e;
			__obf_state_474_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_474_2;
				}
				goto IL_002e;
			__obf_state_474_3:
				return (byte)(0) != 0;
			__obf_state_474_1:
				{
					s_heldCounts.TryGetValue(path, out var value);
					s_heldCounts[path] = ExprUtility.Add((value), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return (byte)(1) != 0;
				}
			IL_002e:
				goto __obf_state_474_3;


		}

		public void OnStateStopped(AnimancerState state)
		{
			int num = 5;
			List<AnimancerState> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_heldChecks == null)
					{
						num = 6;
						break;
					}
					goto IL_0070;
				case 4:
					if (_held == null)
					{
						return;
					}
					num = 0;
					break;
				case 8:
					num = 3;
					break;
				case 6:
					_heldChecks = new List<AnimancerState>();
					goto IL_0070;
				case 7:
					_heldChecks.Add(state);
					return;
				case 0:
					if (!_held.ContainsKey(state))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					if (!_heldChecks.Contains(state))
					{
						num = 7;
						break;
					}
					return;
				case 9:
					list.Remove(state);
					goto case 8;
				case 2:
				{
					List<AnimancerState> heldRetries = _heldRetries;
					if (heldRetries == null)
					{
						list = heldRetries;
						num = 8;
					}
					else
					{
						list = heldRetries;
						num = 9;
					}
					break;
				}
				default:
					{
						if (!_heldProcessing && state != null)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0070:
					num = 1;
					break;
				}
			}
		}

		private void LateUpdate()
		{
			AnimancerState animancerState = default;
			HeldPaths value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_heldChecks.AddRange(_heldRetries);
					_heldRetries.Clear();
					goto IL_00e8;
				case 5:
					if (_heldChecks.Count == 0)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					if (_heldRetries.Count > 0)
					{
						num = 2;
						break;
					}
					goto IL_00e8;
				case 2:
					if ((_heldRetryFramesLeft -= 1) == 0)
					{
						num = 3;
						break;
					}
					goto IL_00e8;
				default:
					if (_heldRetries != null)
					{
						num = 0;
						break;
					}
					goto IL_00e8;
				case 1:
					if (_heldChecks != null)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					{
						_heldProcessing = (byte)(1) != 0;
						try
						{
							num = 2;
														goto __obf_state_475_6;
							__obf_state_475_0:
								if (_held.TryGetValue(animancerState, out value))
								{
									goto __obf_state_475_3;
								}
								goto IL_017e;
							__obf_state_475_4:
								num2 = ExprUtility.Add((num2), (1));
								goto IL_01b5;
							__obf_state_475_6:
								if (num2 >= _heldChecks.Count)
								{
									return;
								}
								goto __obf_state_475_5;
							__obf_state_475_5:
								animancerState = _heldChecks[num2];
								if (animancerState != null)
								{
									goto __obf_state_475_1;
								}
								goto IL_017e;
							__obf_state_475_default:
								num2 = 0;
								goto IL_01b5;
							__obf_state_475_3:
								((CharacterAnimator)(this)).ReleaseIfIdle((AnimancerState)(animancerState), (value));
								goto IL_017e;
							__obf_state_475_1:
								{
									if (_held != null)
									{
										goto __obf_state_475_0;
									}
									goto IL_017e;
								}
							IL_01b5:
								goto __obf_state_475_6;
							IL_017e:
								goto __obf_state_475_4;


						}
						finally
						{
							switch (0)
							{
							default:
								_heldChecks.Clear();
								_heldProcessing = (byte)(0) != 0;
								break;
							}
						}
					}
					IL_00e8:
					num = 1;
					break;
				}
			}
		}

		private unsafe void ReleaseAllHeld()
		{
			int num = 0;
			List<AnimancerState> list = default;
			int num2 = default;
			HeldPaths value = default;
			AnimationClip animationClip = default;
			AnimancerState animancerState = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_held != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (_held.Count > 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					VGame.Core.Pool.PooledObject<List<AnimancerState>> pooledObject = VGame.Core.Pool.ListPool<AnimancerState>.Get(out *(List<AnimancerState>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							Dictionary<AnimancerState, HeldPaths>.Enumerator enumerator = _held.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00de:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00a0;
											}
											num = 0;
											continue;
										}
										KeyValuePair<AnimancerState, HeldPaths> current = enumerator.Current;
										list.Add(current.Key);
										goto IL_00de;
										continue;
										end_IL_00a0:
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
							num = 7;
							while (true)
							{
								switch (num)
								{
								case 1:
									num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_01c1;
								case 0:
									num = ((num2 >= list.Count) ? 5 : 3);
									continue;
								default:
									num2 = 0;
									goto IL_01c1;
								case 2:
									((CharacterAnimator)(this)).ReturnHeld((value));
									goto IL_0188;
								case 8:
									if (!((CharacterAnimator)(this)).ClipHeldOnThis((AnimationClip)(animationClip)))
									{
										num = 9;
										continue;
									}
									goto IL_01f9;
								case 6:
									if (_held.TryGetValue(animancerState, out value))
									{
										num = 4;
										continue;
									}
									goto IL_0188;
								case 4:
									animationClip = ((AnimancerState)(animancerState)).Clip;
									_held.Remove(animancerState);
									if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
									{
										num = 8;
										continue;
									}
									goto IL_01f9;
								case 9:
									_animationClipToIDMap.Remove(animationClip);
									goto IL_01f9;
								case 3:
									animancerState = list[num2];
									if (animancerState != null)
									{
										num = 6;
										continue;
									}
									goto IL_0188;
								case 5:
									{
										_held.Clear();
										break;
									}
									IL_01c1:
									num = 0;
									continue;
									IL_01f9:
									num = 2;
									continue;
									IL_0188:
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
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
			}
			num = 5;
			List<AnimancerState> list2 = default;
			List<AnimancerState> list3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					num = 3;
					break;
				case 3:
				{
					List<AnimancerState> heldRetries = _heldRetries;
					if (heldRetries == null)
					{
						list2 = heldRetries;
						num = 0;
					}
					else
					{
						list2 = heldRetries;
						num = 1;
					}
					break;
				}
				default:
				{
					List<AnimancerState> heldChecks = _heldChecks;
					if (heldChecks == null)
					{
						list3 = heldChecks;
						num = 2;
					}
					else
					{
						list3 = heldChecks;
						num = 4;
					}
					break;
				}
				case 4:
					list3.Clear();
					goto case 2;
				case 1:
					list2.Clear();
					return;
				}
			}
		}

		private void ReleaseIfIdle(AnimancerState state, HeldPaths paths)
		{
			int num = 10;
			AnimationClip animationClip = default;
			AnimancerLayer animancerLayer = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					num2 = ((((((AnimancerNodeBase)(state)).Playable).IsValid() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_02c4;
				case 16:
					if (((AnimancerNode)(state)).FadeGroup != null)
					{
						return;
					}
					num = 15;
					break;
				case 12:
					if (_heldRetries == null)
					{
						num = 8;
						break;
					}
					goto IL_0145;
				default:
					animationClip = ((AnimancerState)(state)).Clip;
					num = ((((AnimancerNodeBase)(state)).Graph != null) ? 6 : 13);
					break;
				case 15:
					animancerLayer = ((AnimancerNodeBase)(state)).Parent as AnimancerLayer;
					if (animancerLayer != null)
					{
						num = 18;
						break;
					}
					goto IL_005e;
				case 5:
					_heldRetryFramesLeft = 60;
					goto IL_0171;
				case 2:
					_held.Remove(state);
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_01b0;
				case 17:
					if (_heldRetries.Count == 0)
					{
						num = 5;
						break;
					}
					goto IL_0171;
				case 7:
					if (!(((AnimancerNode)(state)).Weight > 1913848805))
					{
						num = 14;
						break;
					}
					return;
				case 18:
					if (((AnimancerLayer)(animancerLayer)).CurrentState == state)
					{
						return;
					}
					goto IL_005e;
				case 3:
					_animationClipToIDMap.Remove(animationClip);
					goto IL_01b0;
				case 19:
					if (!((CharacterAnimator)(this)).ClipHeldOnThis((AnimationClip)(animationClip)))
					{
						num = 3;
						break;
					}
					goto IL_01b0;
				case 14:
					if (!(((AnimancerNode)(state)).TargetWeight > 1913848805))
					{
						num = 16;
						break;
					}
					return;
				case 8:
					_heldRetries = new List<AnimancerState>();
					goto IL_0145;
				case 0:
					flag = (byte)num3 != 0;
					if (!flag)
					{
						num = 7;
						break;
					}
					goto IL_01dd;
				case 13:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02c4;
				case 11:
					_heldRetries.Add(state);
					return;
				case 4:
					if (CharacterAnimator.OthersWant((paths)))
					{
						num = 12;
						break;
					}
					goto IL_01dd;
				case 1:
					((AnimancerState)(state)).Destroy();
					goto IL_01a5;
				case 9:
					{
						((CharacterAnimator)(this)).ReturnHeld((paths));
						return;
					}
					IL_0145:
					num = 17;
					break;
					IL_01dd:
					num = 2;
					break;
					IL_005e:
					num = 4;
					break;
					IL_02c4:
					num3 = num2;
					num = 0;
					break;
					IL_01b0:
					if (!flag)
					{
						num = 1;
						break;
					}
					goto IL_01a5;
					IL_01a5:
					num = 9;
					break;
					IL_0171:
					num = 11;
					break;
				}
			}
		}

		private static bool OthersWant(HeldPaths paths)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return CharacterAnimator.OthersWant((string)(paths.Second));
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = (CharacterAnimator.OthersWant((string)(paths.First)) ? 1 : 2);
			}
		}

		private static bool OthersWant(string path)
		{
			int num = 1;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(path)) ? 2 : 3);
					break;
				case 2:
				{
					ObjectInfo objectInfo = AssetCache.GetCacheObject((string)(path));
					if (objectInfo != null)
					{
						num4 = objectInfo.refCnt;
						goto IL_0087;
					}
					num = 4;
					break;
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num4 = 0;
					goto IL_0087;
				case 0:
					{
						int num2 = num3;
						s_heldCounts.TryGetValue(path, out var value);
						return num2 > value;
					}
					IL_0087:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private void ReturnHeld(HeldPaths paths)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!string.IsNullOrEmpty(paths.Second))
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!string.IsNullOrEmpty(paths.First))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((CharacterAnimator)(this)).ReturnHeld((string)(paths.First));
					break;
				case 2:
					((CharacterAnimator)(this)).ReturnHeld((string)(paths.Second));
					return;
				}
				num = 1;
			}
		}

		private void ReturnHeld(string path)
		{
			int num = 5;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					s_heldCounts.Remove(path);
					return;
				case 1:
					if (s_heldCounts.TryGetValue(path, out value))
					{
						num = 3;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(_heldBinder) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0054;
				case 2:
					((AssetScopeBinder)(_heldBinder)).Drop((string)(path));
					goto IL_0054;
				case 3:
					value -= 1;
					num = ((value > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 0);
					break;
				case 4:
					{
						s_heldCounts[path] = value;
						return;
					}
					IL_0054:
					num = 1;
					break;
				}
			}
		}

		private bool ClipHeldOnThis(AnimationClip clip)
		{
			int num = 1;
			AnimancerState key = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((_held != null) ? 0 : 2);
					break;
				case 0:
				{
					Dictionary<AnimancerState, HeldPaths>.Enumerator enumerator = _held.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0095:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									if ((UnityEngine.Object)(((AnimancerState)(key)).Clip) == (UnityEngine.Object)(clip))
									{
										num = 0;
										continue;
									}
									break;
								default:
									key = enumerator.Current.Key;
									if (key != null)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_0062;
								case 0:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								goto IL_0095;
								continue;
								end_IL_0062:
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		private AssetScopeBinder HoldBinder()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(_heldBinder) != (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 1:
					return _heldBinder;
				case 2:
					_heldBinder = AssetScopeBinder.Of((GameObject)(((UnityEngine.Component)(this)).gameObject));
					return _heldBinder;
				}
			}
		}

		public void BindAnimContext()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					m_isBindAnimContext = (byte)(1) != 0;
					return;
				case 1:
					if (!(UnityEngine.Object)(((AnimancerComponent)(this)).Animator) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				default:
					if (m_isBindAnimContext)
					{
						return;
					}
					num = ((!RuntimeSettings.UseAnimStream) ? 0 : 1);
					break;
				case 3:
				{
					IAnimationContext animationContext = ((AnimancerComponent)(this)).AnimationContext;
					((IAnimationContext)(animationContext)).RootHandle = (((Animator)(((AnimancerComponent)(this)).Animator)).BindStreamTransform((Transform)(((UnityEngine.Component)(this)).transform)));
					((CharacterAnimator)(this)).BindTransformHandle((IAnimationContext)(animationContext));
					((CharacterAnimator)(this)).BindCurveHandle((IAnimationContext)(animationContext));
					m_isBindAnimContext = (byte)(1) != 0;
					return;
				}
				}
			}
		}

		private unsafe void BindTransformHandle(IAnimationContext streamContext)
		{
			int num = 2;
			Transform[] array3 = default;
			NativeArray<TransformStreamHandle> nativeArray = default;
			string[] array = default;
			uint[] array2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Transform[] array4 = ((CharacterAnimator)(this)).GetBoneTransforms();
					array3 = ((CharacterAnimator)(this)).FilterValidTransforms((array4));
					nativeArray = new NativeArray<TransformStreamHandle>(array3.Length, (Allocator)(4), (NativeArrayOptions)ExprUtility.Multiply((-1691519837), (0)));
					array = new string[array3.Length];
					array2 = new uint[array3.Length];
					num2 = 0;
					goto IL_00a2;
				}
				case 1:
					num = ((num2 >= array3.Length) ? 3 : 0);
					break;
				case 0:
					(*(NativeArray<TransformStreamHandle>*)((nint)(&nativeArray)))[(num2)] = (((Animator)(((AnimancerComponent)(this)).Animator)).BindStreamTransform((Transform)(array3[num2])));
					array2[num2] = ((CharacterAnimator)(this)).ComputeHashCode((string)(array[num2] = ((UnityEngine.Object)(array3[num2])).name));
					num2 += 1;
					goto IL_00a2;
				case 3:
					{
						((IAnimationContext)(streamContext)).Handles = (nativeArray);
						((IAnimationContext)(streamContext)).HandleNames = (array);
						((IAnimationContext)(streamContext)).HandleHashCodes = (array2);
						return;
					}
					IL_00a2:
					num = 1;
					break;
				}
			}
		}

		private unsafe void BindCurveHandle(IAnimationContext streamContext)
		{
			int num = 6;
			int num8 = default;
			string[] meshNames = default;
			SkinnedMeshRenderer[] array3 = default;
			int num7 = default;
			string text3 = default;
			List<SkinnedMeshRenderer> list = default;
			SkinnedMeshRenderer current2 = default;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num8 < meshNames.Length) ? 10 : 7);
					break;
				case 4:
					if ((UnityEngine.Object)(array3[num7]) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_012f;
				case 9:
					if (((Mesh)(((SkinnedMeshRenderer)(array3[num7])).sharedMesh)).blendShapeCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_012f;
				case 0:
					if (num7 >= array3.Length)
					{
						goto IL_00aa;
					}
					num = 4;
					break;
				case 10:
					text3 = meshNames[num8];
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006e;
				case 3:
					num7 = ExprUtility.Add((num7), (1));
					goto IL_006e;
				case 5:
					if (((UnityEngine.Object)(array3[num7])).name == text3)
					{
						num = 9;
						break;
					}
					goto IL_012f;
				case 8:
					num8 += 1;
					goto IL_013b;
				default:
					list = new List<SkinnedMeshRenderer>();
					array3 = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					meshNames = _meshNames;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013b;
				case 2:
					list.Add(array3[num7]);
					goto IL_00aa;
				case 7:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						List<SkinnedMeshRenderer>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_023c:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0215;
									}
									SkinnedMeshRenderer current = enumerator.Current;
									num2 += ((Mesh)(((SkinnedMeshRenderer)(current)).sharedMesh)).blendShapeCount;
									goto IL_023c;
									continue;
									end_IL_0215:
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
						NativeArray<PropertyStreamHandle> nativeArray = new NativeArray<PropertyStreamHandle>(num2, (Allocator)(4), (NativeArrayOptions)(0));
						string[] array = new string[num2];
						uint[] array2 = new uint[num2];
						int num3 = 0;
						enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_044a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator.Current;
										num6 = ((Mesh)(((SkinnedMeshRenderer)(current2)).sharedMesh)).blendShapeCount;
										num4 = 0;
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_02ff;
									case 1:
										goto IL_0362;
									case 2:
									{
										string text = ((Mesh)(((SkinnedMeshRenderer)(current2)).sharedMesh)).GetBlendShapeName((num4));
										string text2 = ZString.Format((string)("blendShape.{0}"), (string)(text));
										(*(NativeArray<PropertyStreamHandle>*)((nint)(&nativeArray)))[(num3)] = (((Animator)(((AnimancerComponent)(this)).Animator)).BindStreamProperty((Transform)(((UnityEngine.Component)(current2)).transform), (Type)(typeof(SkinnedMeshRenderer)), (string)(text2)));
										uint num5 = ((CharacterAnimator)(this)).ComputeHashCode((string)(array[num3] = ZString.Format((string)("{0}.{1}"), (string)(((UnityEngine.Object)(current2)).name), (string)(text))));
										array2[num3] = num5;
										num3 = ExprUtility.Add((num3), (1));
										num4 += 1;
										break;
									}
									}
									num = 1;
									continue;
									IL_0362:
									if (num4 >= num6)
									{
										goto IL_044a;
									}
									num = 2;
									continue;
									end_IL_02ff:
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
						((IAnimationContext)(streamContext)).CurveHandles = (nativeArray);
						((IAnimationContext)(streamContext)).CurveHandleNames = (array);
						((IAnimationContext)(streamContext)).CurveHandleHashCodes = (array2);
						return;
					}
					IL_012f:
					num = 3;
					break;
					IL_013b:
					num = 1;
					break;
					IL_006e:
					num = 0;
					break;
					IL_00aa:
					num = 8;
					break;
				}
			}
		}

		private uint ComputeHashCode(string s)
		{
			int num = 2;
			int num3 = default;
			uint num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 < s.Length)
					{
						num = 1;
						continue;
					}
					return num2;
				default:
					num2 = (uint)-2128831035;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					num2 ^= s[num3];
					num2 *= (uint)ExprUtility.Multiply((-1569236307), (-897411777));
					num3 += 1;
					break;
				}
				num = 0;
			}
		}

		private Transform[] GetBoneTransforms()
		{
			int num = 2;
			Transform transform = default;
			int num3 = default;
			List<Transform> list = default;
			Transform[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).GetChild((num3));
					num = ((!(((UnityEngine.Object)(transform)).name == "Root")) ? 1 : 7);
					break;
				case 0:
					if (num3 >= ((Transform)(((UnityEngine.Component)(this)).transform)).childCount)
					{
						goto IL_0077;
					}
					num = 6;
					break;
				case 7:
					list.Add(transform);
					array = ((UnityEngine.Component)(transform)).GetComponentsInChildren<Transform>();
					num2 = 1;
					goto IL_00ff;
				case 1:
					num3 += 1;
					goto IL_0065;
				case 4:
					if (num2 >= array.Length)
					{
						goto IL_0077;
					}
					num = 5;
					break;
				default:
					list = new List<Transform>();
					num3 = 0;
					goto IL_0065;
				case 5:
					list.Add(array[num2]);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ff;
				case 3:
					{
						return list.ToArray();
					}
					IL_0065:
					num = 0;
					break;
					IL_00ff:
					num = 4;
					break;
					IL_0077:
					num = 3;
					break;
				}
			}
		}

		private unsafe Transform[] FilterValidTransforms(Transform[] allTransforms)
		{
			int num = 0;
			List<Transform> list = default;
			int num2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<Transform>();
					num2 = 0;
					goto IL_0151;
				case 1:
					{
						transform = allTransforms[num2];
						bool flag = (byte)(0) != 0;
						HashSet<string>.Enumerator enumerator = ExactExcludes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00a0:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										flag = (byte)(1) != 0;
										goto end_IL_0066;
									case 1:
										if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0066;
									}
									string value = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
									if (((UnityEngine.Object)(transform)).name.StartsWith(value))
									{
										num = 0;
										continue;
									}
									goto IL_00a0;
									continue;
									end_IL_0066:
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
						if (!flag)
						{
							num = 2;
							goto IL_0116;
						}
						goto IL_0173;
					}
					IL_0138:
					num2 += 1;
					goto IL_0151;
					IL_0173:
					num = 0;
					goto IL_0116;
					IL_0151:
					num = 1;
					goto IL_0116;
					IL_0116:
					while (true)
					{
						switch (num)
						{
						case 0:
							goto IL_0138;
						case 1:
							goto IL_0163;
						case 3:
							return list.ToArray();
						}
						break;
						IL_0163:
						if (num2 >= allTransforms.Length)
						{
							num = 3;
							continue;
						}
						goto IL_0038;
					}
					list.Add(transform);
					goto IL_0173;
					IL_0038:
					num = 1;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			((CharacterAnimator)(this)).ReleaseAllHeld();
			((AnimancerComponent)(this)).ClearContext();
			((AnimancerComponent)(this)).OnDestroy();
		}

		public AnimancerState PlayBase(string clipKey, AnimationClip clip, float fadeDuration, FadeMode fadeMode, BlendConfig blendConfig, byte[] animBytes = null, byte[] curveBytes = null)
		{
			int num = 4;
			AnimancerState animancerState = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					animancerState = ((CharacterAnimator)(this)).PlayOnBase((AnimationClip)(clip), (fadeDuration), (FadeMode)((int)fadeMode), (BlendConfig)(blendConfig));
					goto IL_0034;
				case 3:
					Log.Info((string)("PlayBase: not bind anim context"));
					return null;
				case 1:
					animancerState = ((CharacterAnimator)(this)).PlayOnBase((AnimationClip)(clip), (fadeDuration), (FadeMode)((int)fadeMode), (BlendConfig)(blendConfig));
					goto IL_0034;
				case 2:
					{
						((CharacterAnimator)(this)).HoldState((AnimancerState)(animancerState), (string)(clipKey), (string)(null));
						return animancerState;
					}
					IL_0034:
					num = 2;
					continue;
				}
				if (m_isBindAnimContext)
				{
					num = ((animBytes == null || !RuntimeSettings.UseAnimStream) ? 1 : 0);
				}
				else
				{
					num = 3;
				}
			}
		}

		public AnimancerState Play(string key, float fadeDuration = 0f)
		{
			AnimationClipInfo animationClipInfo = default;
						goto __obf_state_476_default;
			__obf_state_476_0:
				Log.LogInfo((string)("Play: AnimationClip not found for key=" + key));
				return null;
			__obf_state_476_default:
				animationClipInfo = ((AnimStreamDummyCache)(AnimStreamDummyCache.Instance)).GetAnimationClip((string)(key));
				if (animationClipInfo != null)
				{
					goto __obf_state_476_3;
				}
				goto IL_0068;
			__obf_state_476_3:
				if (!(UnityEngine.Object)(animationClipInfo.clip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_476_2;
				}
				goto IL_0068;
			__obf_state_476_2:
				{
					byte[] array = ((AnimStreamDummyCache)(AnimStreamDummyCache.Instance)).GetBoneBytes((string)(key));
					byte[] array2 = ((AnimStreamDummyCache)(AnimStreamDummyCache.Instance)).GetCurveBytes((string)(key));
					AnimancerState animancerState = ((CharacterAnimator)(this)).PlayBase((string)(null), (AnimationClip)(animationClipInfo.clip), (fadeDuration), (FadeMode)(2), (BlendConfig)(null), (array), (array2));
					_ = animancerState is ClipState;
					return animancerState;
				}
			IL_0068:
				goto __obf_state_476_0;


		}

		public unsafe void SyncExternalTransform()
		{
			if (!RuntimeSettings.UseAnimStream)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CharacterAnimator)(this)).BaseLayer != null)
					{
						break;
					}
					return;
				case 0:
				{
					FastEnumerator<AnimancerState> enumerator = ((CharacterAnimator)(this)).BaseLayer.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((FastEnumerator<AnimancerState>*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							((FastEnumerator<AnimancerState>*)((nint)(&enumerator)))->Current;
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

		public CharacterAnimator()
		{
			string[] array = new string[3];
			array[0] = "Mesh_Hair";
			array[1] = "Mesh_Face";
			array[2] = "Mesh_Weapon_Face";
			_meshNames = array;
			base..ctor();
		}

		static CharacterAnimator()
		{
			HashSet<string> hashSet = new HashSet<string>();
			((HashSet<string>)(hashSet)).Add((string)("Bn_Face_Root"));
			ExactExcludes = hashSet;
		}
	}
}
