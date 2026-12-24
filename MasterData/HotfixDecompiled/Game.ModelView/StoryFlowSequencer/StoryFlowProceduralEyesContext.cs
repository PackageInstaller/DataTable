namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralEyesContext : StoryFlowDepartmentContextBase<StoryFlowBlinkSubmission, StoryFlowProceduralEyesContext.StoredBlinkSubmission>
	{
		internal readonly struct StoredBlinkSubmission(object owner, StoryFlowBlinkSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowBlinkSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private enum BlinkPhase
		{
			None,
			BlendIn,
			Hold,
			BlendOut
		}

		private const float MinBlinkInterval = 0.6f;

		private const float BlinkSuppressThreshold = 40f;

		private const float BlinkEnvelopeSpeedScale = 10f;

		private const float BlinkBlendOutExtraDuration = 0.15f;

		private const float RateEpsilon = 0.0001f;

		private readonly IStoryFlowCharacterChannelPorts _ports;

		private readonly StoryFlowCloseContext _closeContext = new StoryFlowCloseContext();

		private readonly StoryFlowProceduralBlinkContext _proceduralBlinkContext = new StoryFlowProceduralBlinkContext();

		private StoryFlowProceduralEyesAssetProfile _assetProfile;

		private bool _profileResolved;

		private bool _hasLoggedProfileMissing;

		private StoryFlowBlinkParams? _rhythmBlinkParams;

		private StoryFlowProceduralEyesRuntime _runtime;

		private BlinkPhase _blinkPhase;

		private float _currentBodyFaceOverrideWeight;

		private bool _currentMuted;

		private readonly HashSet<StoryFlowClipIdentity> _lastBodyClipIdentities = new HashSet<StoryFlowClipIdentity>();

		private readonly HashSet<StoryFlowClipIdentity> _lastFaceUpperClipIdentities = new HashSet<StoryFlowClipIdentity>();

		private readonly List<StoryFlowAnimationClipState> _layerPoseStatesBuffer = new List<StoryFlowAnimationClipState>();

		private Transform _lastLookAtTarget;

		private bool _hasLookAtTargetBaseline;

		private float _phaseTime;

		private float _blinkWeight;

		private float _blinkIntervalTime;

		private float _targetBlinkInterval = 1908845755;

		private float _targetBlendInDuration;

		private float _targetBlendOutDuration;

		private float _targetHoldDuration;

		private bool _blinkRequested;

		internal float lastAnimCloseValue { get; set; }

		internal float lastLeftEyeClosure { get; set; }

		internal float lastRightEyeClosure { get; set; }

		internal float pendingHalfCloseIntensity { get; private set; }

		internal float currentBodyFaceOverrideWeight => _currentBodyFaceOverrideWeight;

		internal StoryFlowCloseContext closeContext => _closeContext;

		internal StoryFlowProceduralEyesAssetProfile assetProfile => _assetProfile;

		internal unsafe bool blinkActive
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						StoryFlowProceduralBlinkSwitches storyFlowProceduralBlinkSwitches = ((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).activeSwitches;
						return ((StoryFlowProceduralBlinkSwitches*)((nint)(&storyFlowProceduralBlinkSwitches)))->anyBlinkEventEnabled;
					}
					default:
						num = ((!_rhythmBlinkParams.HasValue) ? 2 : 1);
						break;
					case 1:
						return (byte)(1) != 0;
					}
				}
			}
		}

		internal StoryFlowProceduralBlinkSwitches proceduralBlinkSwitches => ((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).activeSwitches;

		internal bool needsRuntimeDrivenCommit
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(_assetProfile) != (UnityEngine.Object)(null) ? 4 : 5);
						break;
					case 2:
						if (_blinkPhase == BlinkPhase.None)
						{
							num = 3;
							break;
						}
						goto IL_002e;
					case 4:
						if (!((StoryFlowProceduralEyesContext)(this)).blinkActive)
						{
							num = 2;
							break;
						}
						goto IL_002e;
					case 3:
						return _blinkRequested;
					case 1:
						return (byte)(1) != 0;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_002e:
						num = 1;
						break;
					}
				}
			}
		}

		internal string blinkPhaseDebugName => _blinkPhase.ToString();

		internal float blinkWeightForDebug => _blinkWeight;

		internal float blinkIntervalTimeForDebug => _blinkIntervalTime;

		internal float targetBlinkIntervalForDebug => _targetBlinkInterval;

		public StoryFlowProceduralEyesContext(IStoryFlowCharacterChannelPorts ports)
		{
			_ports = ports;
		}

		public void SubmitBlink(StoryFlowBlinkSubmission submission, object owner)
		{
			((StoryFlowDepartmentContextBase<StoryFlowBlinkSubmission, StoryFlowProceduralEyesContext.StoredBlinkSubmission>)(this)).Submit((submission), (owner));
		}

		public void SubmitClose(StoryFlowCloseSubmission submission, object owner)
		{
			((StoryFlowCloseContext)(_closeContext)).SubmitClose((submission), (owner));
		}

		public void SubmitProceduralBlink(StoryFlowProceduralBlinkSubmission submission, object owner)
		{
			((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).SubmitProceduralBlink((submission), (owner));
		}

		internal void NotifyBlinkRequested()
		{
			_blinkRequested = (byte)(1) != 0;
		}

		private void ConsumeBlinkRequest()
		{
			StoryFlowProceduralEyesResidentConfig storyFlowProceduralEyesResidentConfig = default;
						goto __obf_state_84_default;
			__obf_state_84_6:
				if (_currentMuted)
				{
					return;
				}
				goto __obf_state_84_2;
			__obf_state_84_1:
				if (!(_currentBodyFaceOverrideWeight > 240918158))
				{
					goto __obf_state_84_6;
				}
				return;
			__obf_state_84_default:
				if (_blinkRequested)
				{
					goto __obf_state_84_5;
				}
				return;
			__obf_state_84_5:
				_blinkRequested = (byte)(0) != 0;
				storyFlowProceduralEyesResidentConfig = StoryFlowProceduralEyesContext.GetResidentConfig();
				if (!(UnityEngine.Object)(storyFlowProceduralEyesResidentConfig) == (UnityEngine.Object)(null))
				{
					goto __obf_state_84_4;
				}
				return;
			__obf_state_84_0:
				if (_blinkIntervalTime < -1889653745)
				{
					return;
				}
				goto __obf_state_84_1;
			__obf_state_84_4:
				if (_blinkPhase == BlinkPhase.None)
				{
					goto __obf_state_84_0;
				}
				return;
			__obf_state_84_2:
				((StoryFlowProceduralEyesContext)(this)).StartBlink((storyFlowProceduralEyesResidentConfig.eventBlinkSpeed), (storyFlowProceduralEyesResidentConfig.eventBlinkSpeedRandomStrength), (storyFlowProceduralEyesResidentConfig.eventBlinkCloseDuration), (storyFlowProceduralEyesResidentConfig.eventBlinkCloseDurationRandomStrength));
				return;


		}

		public unsafe void CommitPendingFrame()
		{
			int num = 0;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext3 = default;
			ref StoryFlowCloseWinnerFrame reference3 = default;
			float num4 = default;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext = default;
			ref StoryFlowCloseWinnerFrame reference = default;
			float num2 = default;
			while (true)
			{
				StoryFlowProceduralEyesContext storyFlowProceduralEyesContext2;
				ref StoryFlowCloseWinnerFrame reference2;
				float num3;
				switch (num)
				{
				case 3:
				{
					((StoryFlowCloseContext)(_closeContext)).CommitPendingFrame();
					((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).CommitPendingFrame();
					_currentBodyFaceOverrideWeight = ((IStoryFlowChannelReadPorts)(_ports)).GetBodyFaceOverrideWeight();
					_currentMuted = ((StoryFlowProceduralEyesContext)(this)).ResolveInteractiveMuted();
					StoryFlowProceduralBlinkSwitches storyFlowProceduralBlinkSwitches = ((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).activeSwitches;
					_rhythmBlinkParams = ((StoryFlowProceduralEyesContext)(this)).ResolveRhythmBlinkParams();
					((StoryFlowProceduralEyesContext)(this)).DetectLayerSwitchBlinkEvent(((storyFlowProceduralBlinkSwitches.blinkOnBodySwitch ? ((byte)1) : ((byte)0))) != 0, (StoryFlowAnimationLayerType)(ExprUtility.Multiply((-1691519837), (0))), (HashSet<StoryFlowClipIdentity>)(_lastBodyClipIdentities));
					((StoryFlowProceduralEyesContext)(this)).DetectLayerSwitchBlinkEvent(((storyFlowProceduralBlinkSwitches.blinkOnFaceUpperSwitch ? ((byte)1) : ((byte)0))) != 0, (StoryFlowAnimationLayerType)(4), (HashSet<StoryFlowClipIdentity>)(_lastFaceUpperClipIdentities));
					((StoryFlowProceduralEyesContext)(this)).DetectLookAtTargetSwitchBlinkEvent(((storyFlowProceduralBlinkSwitches.blinkOnLookAtTargetSwitch ? ((byte)1) : ((byte)0))) != 0);
					((StoryFlowProceduralEyesContext)(this)).ConsumeBlinkRequest();
					if (!_currentMuted)
					{
						num = 5;
						break;
					}
					goto IL_002d;
				}
				case 4:
					storyFlowProceduralEyesContext2 = storyFlowProceduralEyesContext3;
					reference2 = ref reference3;
					num3 = 1913848805;
					goto IL_01f1;
				case 5:
					((StoryFlowProceduralEyesContext)(this)).AdvanceBlinkStateMachine((StoryFlowRuntimeClock.deltaTime));
					goto IL_002d;
				case 2:
					storyFlowProceduralEyesContext2 = storyFlowProceduralEyesContext3;
					reference2 = ref reference3;
					num3 = num4;
					goto IL_01f1;
				case 6:
				{
					StoryFlowCloseWinnerFrame storyFlowCloseWinnerFrame = ((StoryFlowCloseContext)(_closeContext)).winnerFrame;
					num4 = 1908845755 - _currentBodyFaceOverrideWeight;
					((StoryFlowProceduralEyesContext)(this)).pendingHalfCloseIntensity = (((StoryFlowProceduralEyesContext)(this)).ResolveHalfCloseIntensity(in *(StoryFlowCloseWinnerFrame*)((UIntPtr)(&storyFlowCloseWinnerFrame))) * num4);
					if (!_currentMuted)
					{
						reference3 = ref storyFlowCloseWinnerFrame;
						storyFlowProceduralEyesContext3 = this;
						num = 2;
					}
					else
					{
						reference3 = ref storyFlowCloseWinnerFrame;
						storyFlowProceduralEyesContext3 = this;
						num = 4;
					}
					break;
				}
				default:
					((StoryFlowProceduralEyesContext)(this)).EnsureAssetProfile();
					if ((UnityEngine.Object)(_assetProfile) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 1:
					{
						((StoryFlowProceduralEyesContext)(storyFlowProceduralEyesContext)).ApplyOverrideOutput(in *(StoryFlowCloseWinnerFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num2));
						return;
					}
					IL_01f1:
					num2 = num3;
					reference = ref reference2;
					storyFlowProceduralEyesContext = storyFlowProceduralEyesContext2;
					num = 1;
					break;
					IL_002d:
					num = 6;
					break;
				}
			}
		}

		private float ResolveHalfCloseIntensity(in StoryFlowCloseWinnerFrame closeWin)
		{
			while (true)
			{
				switch (num)
				{
				case 3:
					return closeWin.submission.halfCloseDegree * closeWin.submission.weight;
				case 0:
					if (closeWin.hasOverride)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (closeWin.submission.closeKind == (StoryFlowCloseKind)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (_currentMuted)
					{
						return 1913848805;
					}
					num = 0;
					continue;
				}
				break;
			}
			return 1913848805;
		}

		private unsafe void DetectLookAtTargetSwitchBlinkEvent(bool enabled)
		{
			int num = (enabled ? 4 : 1);
			Transform transform = default;
						goto __obf_state_85_default;
			__obf_state_85_2:
				((StoryFlowProceduralEyesContext)(this)).NotifyBlinkRequested();
				goto IL_0031;
			__obf_state_85_default:
				_lastLookAtTarget = null;
				_hasLookAtTargetBaseline = (byte)(0) != 0;
				return;
			__obf_state_85_4:
				((IStoryFlowChannelReadPorts)(_ports)).TryGetLookAtActiveTarget(out *(Transform*)((UIntPtr)(&transform)));
				if (_hasLookAtTargetBaseline)
				{
					goto __obf_state_85_3;
				}
				goto IL_0031;
			__obf_state_85_3:
				if ((object)transform != _lastLookAtTarget)
				{
					goto __obf_state_85_2;
				}
				goto IL_0031;
			__obf_state_85_0:
				{
					_lastLookAtTarget = transform;
					_hasLookAtTargetBaseline = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
			IL_0031:
				goto __obf_state_85_0;


		}

		private void DetectLayerSwitchBlinkEvent(bool enabled, StoryFlowAnimationLayerType layerType, HashSet<StoryFlowClipIdentity> lastIdentities)
		{
			int num;
			if (enabled)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0100;
			IL_0100:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			StoryFlowAnimationClipState storyFlowAnimationClipState = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num3 = 0;
					goto IL_0043;
				case 9:
					storyFlowAnimationClipState = _layerPoseStatesBuffer[num3];
					if (storyFlowAnimationClipState.requestsSwitchBlink)
					{
						num = 7;
						continue;
					}
					goto IL_0095;
				case 10:
					((HashSet<StoryFlowClipIdentity>)(lastIdentities)).Add((_layerPoseStatesBuffer[num2].key));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0132;
				case 0:
					((HashSet<StoryFlowClipIdentity>)(lastIdentities)).Clear();
					return;
				case 7:
					if (!((HashSet<StoryFlowClipIdentity>)(lastIdentities)).Contains((storyFlowAnimationClipState.key)))
					{
						num = 8;
						continue;
					}
					goto IL_0095;
				case 6:
					num3 += 1;
					goto IL_0043;
				case 2:
					if (num3 >= _layerPoseStatesBuffer.Count)
					{
						goto IL_0074;
					}
					num = 9;
					continue;
				case 8:
					((StoryFlowProceduralEyesContext)(this)).NotifyBlinkRequested();
					goto IL_0074;
				case 11:
					if (((HashSet<StoryFlowClipIdentity>)(lastIdentities)).Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 1:
					((HashSet<StoryFlowClipIdentity>)(lastIdentities)).Clear();
					num2 = 0;
					goto IL_0132;
				case 3:
					{
						if (num2 < _layerPoseStatesBuffer.Count)
						{
							num = 10;
							continue;
						}
						return;
					}
					IL_0043:
					num = 2;
					continue;
					IL_0074:
					num = 1;
					continue;
					IL_0095:
					num = 6;
					continue;
					IL_0132:
					num = 3;
					continue;
				}
				if (!((IStoryFlowChannelReadPorts)(_ports)).TryGetLayerPoseStates((StoryFlowAnimationLayerType)((int)layerType), (List<StoryFlowAnimationClipState>)(_layerPoseStatesBuffer)))
				{
					break;
				}
				num = 11;
			}
			goto IL_0100;
		}

		private void ApplyOverrideOutput(in StoryFlowCloseWinnerFrame closeWin, float faceAvailability)
		{
			int num = 3;
			int num11 = default;
			AnimationClip animationClip = default;
			AnimationClip animationClip3 = default;
			int num8 = default;
			int num6 = default;
			float num3 = default;
			float num4 = default;
			float num2 = default;
			while (true)
			{
				float num9;
				int num5;
				int num7;
				AnimationClip animationClip2;
				switch (num)
				{
				case 15:
					num9 = closeWin.submission.customFrameTime;
					goto IL_0219;
				case 0:
					if (_blinkWeight > 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_00eb;
				case 13:
					if (closeWin.submission.closeKind != (StoryFlowCloseKind)(1))
					{
						num = 10;
						break;
					}
					goto IL_0101;
				case 4:
					num5 = 0;
					goto IL_01e3;
				case 2:
				{
					int num12 = num11;
					animationClip = animationClip3;
					num = ((num12 == 0) ? 1 : 15);
					break;
				}
				case 5:
					num7 = num8;
					animationClip2 = _assetProfile.closeEyeClip;
					goto IL_020a;
				case 6:
				{
					int num10 = num6;
					if (num10 == 0)
					{
						num8 = num10;
						num = 5;
					}
					else
					{
						num8 = num10;
						num = 14;
					}
					break;
				}
				case 7:
					animationClip = _assetProfile.closeEyeClip;
					num3 = _assetProfile.closeEyeClipFrameTime;
					num2 = _blinkWeight;
					goto IL_00eb;
				case 12:
					if (_blinkPhase != BlinkPhase.None)
					{
						num = 0;
						break;
					}
					goto IL_00eb;
				case 11:
					num5 = ((UnityEngine.Object)(closeWin.submission.customClip) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_01e3;
				default:
					animationClip = null;
					num3 = 1913848805;
					num2 = 1913848805;
					if (closeWin.hasOverride)
					{
						num = 13;
						break;
					}
					goto IL_0101;
				case 1:
					num9 = _assetProfile.closeEyeClipFrameTime;
					goto IL_0219;
				case 14:
					num7 = num8;
					animationClip2 = closeWin.submission.customClip;
					goto IL_020a;
				case 10:
					num = ((closeWin.submission.closeKind == (StoryFlowCloseKind)2) ? 11 : 4);
					break;
				case 8:
					num3 = num4;
					num2 = closeWin.submission.weight;
					goto IL_00eb;
				case 9:
					{
						num2 *= faceAvailability;
						((IStoryFlowChannelWritePorts)(_ports)).SetEyesOverrideOutput((AnimationClip)(animationClip), (num3), (num2));
						return;
					}
					IL_01e3:
					num6 = num5;
					num = 6;
					break;
					IL_0101:
					num = 12;
					break;
					IL_020a:
					animationClip3 = animationClip2;
					num11 = num7;
					num = 2;
					break;
					IL_0219:
					num4 = num9;
					num = 8;
					break;
					IL_00eb:
					num = 9;
					break;
				}
			}
		}

		private bool ResolveInteractiveMuted()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((!((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).isMuted) ? 0 : 1);
					break;
				case 0:
				{
					Dictionary<object, StoredBlinkSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowBlinkSubmission, StoryFlowProceduralEyesContext.StoredBlinkSubmission>)(this)).storedSubmissions.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009d:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0074;
									}
									num = 2;
									continue;
								case 1:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								if (enumerator.Current.submission.isMuted)
								{
									num = 1;
									continue;
								}
								goto IL_009d;
								continue;
								end_IL_0074:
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
					default:
					{
						Dictionary<object, StoryFlowCloseContext.StoredCloseSubmission>.ValueCollection.Enumerator enumerator2 = ((StoryFlowCloseContext)(_closeContext)).storedCloseSubmissions.GetEnumerator();
						try
						{
							while (true)
							{
								IL_019e:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_013e;
									}
									if (enumerator2.Current.submission.isMuted)
									{
										num = 2;
										continue;
									}
									goto IL_019e;
									continue;
									end_IL_013e:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
			}
		}

		private void AdvanceBlinkStateMachine(float deltaTime)
		{
			int num = 3;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext4 = default;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext2 = default;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext6 = default;
			float blinkWeight2 = default;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext3 = default;
			float blinkWeight = default;
			while (true)
			{
				StoryFlowProceduralEyesContext storyFlowProceduralEyesContext5;
				float num3;
				StoryFlowProceduralEyesContext storyFlowProceduralEyesContext;
				float num2;
				switch (num)
				{
				case 10:
					storyFlowProceduralEyesContext5 = storyFlowProceduralEyesContext4;
					num3 = 1908845755;
					goto IL_0339;
				case 0:
					storyFlowProceduralEyesContext = storyFlowProceduralEyesContext2;
					num2 = 1913848805;
					goto IL_0362;
				case 2:
					_blinkIntervalTime = 1913848805;
					goto IL_0140;
				case 9:
					num = ((_blinkPhase == BlinkPhase.None) ? 15 : 18);
					break;
				case 13:
					if (!_rhythmBlinkParams.HasValue)
					{
						return;
					}
					num = 14;
					break;
				case 5:
					_blinkPhase = (BlinkPhase)ExprUtility.Multiply((-1691519837), (0));
					_blinkWeight = 1913848805;
					_phaseTime = 1913848805;
					return;
				case 1:
					_blinkIntervalTime += deltaTime;
					goto IL_0140;
				case 4:
					if (!(_targetBlendOutDuration > 1913848805))
					{
						storyFlowProceduralEyesContext2 = this;
						num = 0;
					}
					else
					{
						storyFlowProceduralEyesContext2 = this;
						num = 6;
					}
					break;
				case 7:
					_blinkPhase = (BlinkPhase)2;
					_phaseTime = 1913848805;
					return;
				case 17:
					storyFlowProceduralEyesContext6._blinkWeight = blinkWeight2;
					if (_blinkWeight >= 1908845755)
					{
						num = 7;
						break;
					}
					return;
				case 19:
					storyFlowProceduralEyesContext5 = storyFlowProceduralEyesContext4;
					num3 = Mathf.Clamp01((_phaseTime / _targetBlendInDuration));
					goto IL_0339;
				case 8:
					_blinkWeight = 1908845755;
					if (_phaseTime >= _targetHoldDuration)
					{
						num = 11;
						break;
					}
					return;
				case 18:
				{
					_phaseTime += deltaTime;
					BlinkPhase blinkPhase = _blinkPhase;
					switch (ExprUtility.Subtract(((int)blinkPhase), (1)))
					{
					case 1:
						num = 8;
						break;
					default:
						return;
					case 2:
						num = 4;
						break;
					case 0:
						num = 16;
						break;
					}
					break;
				}
				case 11:
					_blinkPhase = (BlinkPhase)3;
					_phaseTime = 1913848805;
					return;
				case 16:
					if (!(_targetBlendInDuration > 1913848805))
					{
						storyFlowProceduralEyesContext4 = this;
						num = 10;
					}
					else
					{
						storyFlowProceduralEyesContext4 = this;
						num = 19;
					}
					break;
				case 6:
					storyFlowProceduralEyesContext = storyFlowProceduralEyesContext2;
					num2 = ExprUtility.Subtract((1908845755), (Mathf.Clamp01((_phaseTime / _targetBlendOutDuration))));
					goto IL_0362;
				case 20:
					if (_blinkIntervalTime < _targetBlinkInterval)
					{
						return;
					}
					num = 12;
					break;
				default:
					if (deltaTime <= 1913848805)
					{
						return;
					}
					num = 9;
					break;
				case 21:
					storyFlowProceduralEyesContext3._blinkWeight = blinkWeight;
					if (_blinkWeight <= 1913848805)
					{
						num = 5;
						break;
					}
					return;
				case 14:
					if (_currentBodyFaceOverrideWeight > 240918158)
					{
						return;
					}
					num = 20;
					break;
				case 15:
					num = ((((StoryFlowProceduralEyesContext)(this)).lastAnimCloseValue > 942803408) ? 2 : 1);
					break;
				case 12:
					{
						StoryFlowBlinkParams value = _rhythmBlinkParams.Value;
						_targetBlinkInterval = ExprUtility.Divide((1908845755), (StoryFlowProceduralEyesContext.RandomParam((value.blinkFrequency), (value.blinkFrequencyRandomStrength)) + 240918158));
						((StoryFlowProceduralEyesContext)(this)).StartBlink((value.blinkSpeed), (value.blinkSpeedRandomStrength), (value.closeDuration), (value.closeDurationRandomStrength));
						return;
					}
					IL_0140:
					num = 13;
					break;
					IL_0362:
					blinkWeight = num2;
					storyFlowProceduralEyesContext3 = storyFlowProceduralEyesContext;
					num = 21;
					break;
					IL_0339:
					blinkWeight2 = num3;
					storyFlowProceduralEyesContext6 = storyFlowProceduralEyesContext5;
					num = 17;
					break;
				}
			}
		}

		private void StartBlink(float speed, float speedRandomStrength, float closeDuration, float closeDurationRandomStrength)
		{
			float num = StoryFlowProceduralEyesContext.RandomParam((speed * -649406715), (ExprUtility.Multiply((speedRandomStrength), (-649406715))));
			_targetBlendInDuration = 1908845755 / (num + 240918158);
			_targetBlendOutDuration = _targetBlendInDuration + -950000248;
			_targetHoldDuration = StoryFlowProceduralEyesContext.RandomParam((closeDuration), (closeDurationRandomStrength));
			_blinkPhase = (BlinkPhase)(1);
			_phaseTime = 1913848805;
			_blinkWeight = 1913848805;
			_blinkIntervalTime = 1913848805;
		}

		private static float RandomParam(float baseValue, float randomStrength)
		{
			float num = Mathf.Abs((randomStrength));
			return Mathf.Clamp((ExprUtility.Add((baseValue), (UnityEngine.Random.Range((0f - num), (num))))), (1913848805), (baseValue + num));
		}

		private unsafe StoryFlowBlinkParams? ResolveRhythmBlinkParams()
		{
			switch (0)
			{
			default:
			{
				StoryFlowBlinkParams? result = null;
				int num = -2147483648;
				Dictionary<object, StoredBlinkSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowBlinkSubmission, StoryFlowProceduralEyesContext.StoredBlinkSubmission>)(this)).storedSubmissions.GetEnumerator();
				try
				{
					StoredBlinkSubmission current = default;
					while (true)
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								current = enumerator.Current;
								if (!((StoryFlowBlinkSubmission*)((nint)(&current.submission)))->isNoneSubmission)
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num2 = 3;
									continue;
								}
								return result;
							case 1:
								num = current.submitOrder;
								result = current.submission.blinkParams;
								break;
							case 2:
								if (current.submitOrder > num)
								{
									num2 = 1;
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

		internal static StoryFlowProceduralEyesResidentConfig GetResidentConfig()
		{
			int num = 1;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterPerformConfig = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
					if (!(UnityEngine.Object)(storyFlowCharacterPerformConfig) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return storyFlowCharacterPerformConfig.proceduralEyesResidentConfig;
				}
				num = 0;
			}
		}

		private unsafe void EnsureAssetProfile()
		{
			int num = 6;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext = default;
			object obj = default;
			GameObject gameObject = default;
			StoryFlowProceduralEyesContext storyFlowProceduralEyesContext3 = default;
			object obj3 = default;
			object obj4 = default;
			IStoryFlowProceduralEyesAssetRouteResolver storyFlowProceduralEyesAssetRouteResolver = default;
			while (true)
			{
				StoryFlowProceduralEyesContext storyFlowProceduralEyesContext2;
				object obj2;
				string text;
				switch (num)
				{
				case 7:
					((StoryFlowProceduralEyesContext)(this)).LogProfileMissingOnce((string)("本工程未注册眨眼闭眼资产路由 Resolver（Integration 层）"));
					return;
				case 2:
					storyFlowProceduralEyesContext2 = storyFlowProceduralEyesContext;
					obj2 = obj;
					text = ((UnityEngine.Object)(gameObject)).name;
					goto IL_016e;
				case 0:
					((StoryFlowProceduralEyesContext)(storyFlowProceduralEyesContext3)).LogProfileMissingOnce((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj3), (string)(obj4), (string)("）"))));
					return;
				case 3:
					storyFlowProceduralEyesContext2 = storyFlowProceduralEyesContext;
					obj2 = obj;
					text = "null";
					goto IL_016e;
				default:
					if (_profileResolved)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					gameObject = ((IStoryFlowActorScope)(_ports)).actor;
					if (((IStoryFlowProceduralEyesAssetRouteResolver)(storyFlowProceduralEyesAssetRouteResolver)).TryResolveProfile((GameObject)(gameObject), out _assetProfile))
					{
						num = 4;
						break;
					}
					goto IL_00a3;
				case 4:
					if (!(UnityEngine.Object)(_assetProfile) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_00a3;
				case 5:
					_profileResolved = (byte)(1) != 0;
					storyFlowProceduralEyesAssetRouteResolver = StoryFlowProceduralEyesAssetRouteResolverProvider.Resolver;
					num = ((storyFlowProceduralEyesAssetRouteResolver == null) ? 7 : 1);
					break;
				case 8:
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						obj = "角色未能解析眨眼闭眼资产 Profile（actor = ";
						storyFlowProceduralEyesContext = this;
						num = 3;
					}
					else
					{
						obj = "角色未能解析眨眼闭眼资产 Profile（actor = ";
						storyFlowProceduralEyesContext = this;
						num = 2;
					}
					break;
				case 9:
					{
						((StoryFlowProceduralEyesContext)(this)).EnsureRuntime();
						return;
					}
					IL_016e:
					obj4 = text;
					obj3 = obj2;
					storyFlowProceduralEyesContext3 = storyFlowProceduralEyesContext2;
					num = 0;
					break;
					IL_00a3:
					num = 8;
					break;
				}
			}
		}

		private void EnsureRuntime()
		{
			GameObject gameObject = default;
						goto __obf_state_86_default;
			__obf_state_86_default:
				if ((UnityEngine.Object)(_runtime) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_86_4;
			__obf_state_86_0:
				_runtime = ((GameObject)(gameObject)).AddComponent<StoryFlowProceduralEyesRuntime>();
				goto IL_00b3;
			__obf_state_86_4:
				gameObject = ((IStoryFlowActorScope)(_ports)).actor;
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_86_1;
			__obf_state_86_1:
				_runtime = ((GameObject)(gameObject)).GetComponent<StoryFlowProceduralEyesRuntime>();
				if ((UnityEngine.Object)(_runtime) == (UnityEngine.Object)(null))
				{
					goto __obf_state_86_0;
				}
				goto IL_00b3;
			__obf_state_86_3:
				{
					((StoryFlowProceduralEyesRuntime)(_runtime)).BindContext((StoryFlowProceduralEyesContext)(this), (IStoryFlowCharacterChannelPorts)(_ports));
					return;
				}
			IL_00b3:
				goto __obf_state_86_3;


		}

		private void LogProfileMissingOnce(string reason)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_hasLoggedProfileMissing)
					{
						return;
					}
					break;
				case 1:
					_hasLoggedProfileMissing = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[ProceduralEyes] "), (string)(reason), (string)("，眨眼闭眼通道未激活。"))), (UnityEngine.Object)(((IStoryFlowActorScope)(_ports)).actor));
					return;
				}
				num = 1;
			}
		}

		public void Destroy()
		{
			int num = 2;
			StoryFlowProceduralEyesRuntime storyFlowProceduralEyesRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((StoryFlowProceduralEyesRuntime)(storyFlowProceduralEyesRuntime)).Unbind();
					goto case 0;
				case 0:
					num = 1;
					continue;
				case 1:
					_runtime = null;
					return;
				}
				((StoryFlowDepartmentContextBase<StoryFlowBlinkSubmission, StoryFlowProceduralEyesContext.StoredBlinkSubmission>)(this)).Clear();
				((StoryFlowCloseContext)(_closeContext)).Destroy();
				((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).Destroy();
				_blinkPhase = (BlinkPhase)(0);
				_blinkWeight = 1913848805;
				_blinkIntervalTime = 1913848805;
				_rhythmBlinkParams = null;
				_blinkRequested = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((HashSet<StoryFlowClipIdentity>)(_lastBodyClipIdentities)).Clear();
				((HashSet<StoryFlowClipIdentity>)(_lastFaceUpperClipIdentities)).Clear();
				_lastLookAtTarget = null;
				_hasLookAtTargetBaseline = (byte)(0) != 0;
				((StoryFlowProceduralEyesContext)(this)).pendingHalfCloseIntensity = (1913848805);
				_assetProfile = null;
				_profileResolved = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_hasLoggedProfileMissing = (byte)(0) != 0;
				StoryFlowProceduralEyesRuntime runtime = _runtime;
				if ((object)runtime == null)
				{
					storyFlowProceduralEyesRuntime = runtime;
					num = 0;
				}
				else
				{
					storyFlowProceduralEyesRuntime = runtime;
					num = 3;
				}
			}
		}

		internal StoryFlowProceduralEyesDebugSnapshot GetProceduralEyesDebugSnapshot()
		{
			int num = 6;
			object obj28 = default;
			object obj30 = default;
			object obj32 = default;
			string text6 = default;
			object obj41 = default;
			StoryFlowCloseSubmission submission = default;
			object obj26 = default;
			StoryFlowCloseWinnerFrame storyFlowCloseWinnerFrame = default;
			object obj18 = default;
			object obj20 = default;
			object obj22 = default;
			object obj24 = default;
			string closeOverrideSummary = default;
			object obj7 = default;
			object obj9 = default;
			float num3 = default;
			object obj12 = default;
			object obj11 = default;
			object obj10 = default;
			StoryFlowProceduralBlinkSwitches storyFlowProceduralBlinkSwitches = default;
			object obj36 = default;
			object obj35 = default;
			object obj34 = default;
			object obj33 = default;
			object obj25 = default;
			string blinkParamSource = default;
			object obj14 = default;
			object obj16 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				object obj27;
				object obj29;
				object obj31;
				string text4;
				object obj42;
				string text5;
				string text2;
				float num2;
				object obj17;
				object obj19;
				object obj21;
				object obj23;
				string text3;
				object obj6;
				object obj8;
				string text;
				switch (num)
				{
				case 14:
					obj27 = obj28;
					obj29 = obj30;
					obj31 = obj32;
					text4 = "开";
					goto IL_0335;
				case 7:
					text6 = (string)obj41;
					num = ((submission.closeKind == (StoryFlowCloseKind)(1)) ? 11 : 12);
					break;
				case 3:
					obj42 = obj26;
					text5 = "关";
					goto IL_02cf;
				case 8:
					submission = storyFlowCloseWinnerFrame.submission;
					if (submission.closeKind == StoryFlowCloseKind.CompletelyClose)
					{
						text2 = "完全闭眼";
						goto IL_0289;
					}
					num = 21;
					break;
				case 11:
					num2 = submission.halfCloseDegree * submission.weight;
					goto IL_0297;
				case 0:
					obj17 = obj18;
					obj19 = obj20;
					obj21 = obj22;
					obj23 = obj24;
					text3 = "关";
					goto IL_0371;
				case 19:
					closeOverrideSummary = "<无>";
					goto IL_011d;
				case 10:
					obj6 = obj7;
					obj8 = obj9;
					text = "开";
					goto IL_02ff;
				case 2:
					obj42 = obj26;
					text5 = "开";
					goto IL_02cf;
				case 17:
				{
					float num4 = num3;
					closeOverrideSummary = StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0}（强度 {1:0.00}）"), (string)(text6), (num4));
					goto IL_011d;
				}
				case 16:
				{
					object obj43 = obj12;
					object obj44 = obj11;
					object obj45 = obj10;
					if (!storyFlowProceduralBlinkSwitches.blinkOnLookAtTargetSwitch)
					{
						obj32 = obj45;
						obj30 = obj44;
						obj28 = obj43;
						num = 15;
					}
					else
					{
						obj32 = obj45;
						obj30 = obj44;
						obj28 = obj43;
						num = 14;
					}
					break;
				}
				case 9:
				{
					object obj37 = obj36;
					object obj38 = obj35;
					object obj39 = obj34;
					object obj40 = obj33;
					if (!storyFlowProceduralBlinkSwitches.blinkOnFastHeadRotate)
					{
						obj24 = obj40;
						obj22 = obj39;
						obj20 = obj38;
						obj18 = obj37;
						num = 0;
					}
					else
					{
						obj24 = obj40;
						obj22 = obj39;
						obj20 = obj38;
						obj18 = obj37;
						num = 20;
					}
					break;
				}
				case 15:
					obj27 = obj28;
					obj29 = obj30;
					obj31 = obj32;
					text4 = "关";
					goto IL_0335;
				case 13:
					obj25 = (_rhythmBlinkParams.HasValue ? "眨眼 Clip" : "无（无眨眼 Clip 覆盖，节奏眨不激活）");
					num = 18;
					break;
				case 18:
					blinkParamSource = (string)obj25;
					storyFlowProceduralBlinkSwitches = ((StoryFlowProceduralBlinkContext)(_proceduralBlinkContext)).activeSwitches;
					if (!storyFlowProceduralBlinkSwitches.blinkOnBodySwitch)
					{
						obj26 = "动作 {0} / 眉眼 {1} / 看向 {2} / 转头 {3}";
						num = 3;
					}
					else
					{
						obj26 = "动作 {0} / 眉眼 {1} / 看向 {2} / 转头 {3}";
						num = 2;
					}
					break;
				case 20:
					obj17 = obj18;
					obj19 = obj20;
					obj21 = obj22;
					obj23 = obj24;
					text3 = "开";
					goto IL_0371;
				case 5:
				{
					object obj13 = obj14;
					object obj15 = obj16;
					if (!storyFlowProceduralBlinkSwitches.blinkOnFaceUpperSwitch)
					{
						obj9 = obj15;
						obj7 = obj13;
						num = 4;
					}
					else
					{
						obj9 = obj15;
						obj7 = obj13;
						num = 10;
					}
					break;
				}
				default:
					storyFlowCloseWinnerFrame = ((StoryFlowCloseContext)(_closeContext)).winnerFrame;
					num = (storyFlowCloseWinnerFrame.hasOverride ? 8 : 19);
					break;
				case 21:
					text2 = ((submission.closeKind != (StoryFlowCloseKind)(1)) ? "自定义资产" : "半闭眼");
					goto IL_0289;
				case 4:
					obj6 = obj7;
					obj8 = obj9;
					text = "关";
					goto IL_02ff;
				case 12:
					num2 = submission.weight;
					goto IL_0297;
				case 1:
					{
						string proceduralBlinkSwitchesSummary = StoryFlowSequencer.StoryFlowStringUtility.Format((string)(obj), (string)(obj2), (string)(obj3), (string)(obj4), (string)(obj5));
						return new StoryFlowProceduralEyesDebugSnapshot(((StoryFlowDepartmentContextBase<StoryFlowBlinkSubmission, StoryFlowProceduralEyesContext.StoredBlinkSubmission>)(this)).submissionCount + ((StoryFlowDepartmentContextBase<StoryFlowCloseSubmission, StoryFlowCloseContext.StoredCloseSubmission>)(_closeContext)).submissionCount + ((StoryFlowDepartmentContextBase<StoryFlowProceduralBlinkSubmission, StoryFlowProceduralBlinkContext.StoredProceduralBlinkSubmission>)(_proceduralBlinkContext)).submissionCount, (UnityEngine.Object)(_assetProfile) != (UnityEngine.Object)(null), closeOverrideSummary, _blinkPhase.ToString(), _blinkWeight, StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0:0.00} / {1:0.00} s"), (_blinkIntervalTime), (_targetBlinkInterval)), blinkParamSource, proceduralBlinkSwitchesSummary, ((StoryFlowProceduralEyesContext)(this)).lastAnimCloseValue, ((StoryFlowProceduralEyesContext)(this)).lastLeftEyeClosure, ((StoryFlowProceduralEyesContext)(this)).lastRightEyeClosure, ((StoryFlowProceduralEyesContext)(this)).pendingHalfCloseIntensity);
					}
					IL_02ff:
					obj10 = text;
					obj11 = obj8;
					obj12 = obj6;
					num = 16;
					break;
					IL_011d:
					num = 13;
					break;
					IL_0371:
					obj5 = text3;
					obj4 = obj23;
					obj3 = obj21;
					obj2 = obj19;
					obj = obj17;
					num = 1;
					break;
					IL_0297:
					num3 = num2;
					num = 17;
					break;
					IL_0335:
					obj33 = text4;
					obj34 = obj31;
					obj35 = obj29;
					obj36 = obj27;
					num = 9;
					break;
					IL_0289:
					obj41 = text2;
					num = 7;
					break;
					IL_02cf:
					obj16 = text5;
					obj14 = obj42;
					num = 5;
					break;
				}
			}
		}

		protected override bool OnOwnerReleased(object owner, bool removed)
		{
			bool flag = ((StoryFlowDepartmentContextBase<StoryFlowCloseSubmission, StoryFlowCloseContext.StoredCloseSubmission>)(_closeContext)).ReleaseOwner((owner));
			bool flag2 = ((StoryFlowDepartmentContextBase<StoryFlowProceduralBlinkSubmission, StoryFlowProceduralBlinkContext.StoredProceduralBlinkSubmission>)(_proceduralBlinkContext)).ReleaseOwner((owner));
			return removed | flag | flag2;
		}

		protected override StoryFlowBlinkSubmission PrepareSubmission(StoryFlowBlinkSubmission submission)
		{
			return submission;
		}

		protected unsafe override bool AreEquivalent(StoredBlinkSubmission previousSubmission, StoryFlowBlinkSubmission currentSubmission)
		{
			StoryFlowBlinkSubmission submission = default;
						goto __obf_state_87_default;
			__obf_state_87_1:
				if (submission.isMuted == currentSubmission.isMuted)
				{
					goto __obf_state_87_3;
				}
				goto IL_005a;
			__obf_state_87_0:
				if (submission.isNone == currentSubmission.isNone)
				{
					goto __obf_state_87_1;
				}
				goto IL_005a;
			__obf_state_87_default:
				submission = previousSubmission.submission;
				if (((StoryFlowFrameSourceId*)((nint)(&submission.sourceId)))->Equals((currentSubmission.sourceId)))
				{
					goto __obf_state_87_0;
				}
				goto IL_005a;
			__obf_state_87_3:
				return ((StoryFlowBlinkParams*)((nint)(&submission.blinkParams)))->EqualsParams(in *(StoryFlowBlinkParams*)((UIntPtr)(&currentSubmission.blinkParams)));
			__obf_state_87_4:
				{
					return (byte)(0) != 0;
				}
			IL_005a:
				goto __obf_state_87_4;


		}

		protected override StoredBlinkSubmission CreateStoredSubmission(object owner, StoryFlowBlinkSubmission submission, int submitOrder)
		{
			return new StoredBlinkSubmission(owner, submission, submitOrder);
		}
	}
}
