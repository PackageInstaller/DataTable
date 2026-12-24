namespace StoryFlowSequencer
{
	public sealed class StoryFlowAnimationPoseSlotPool
	{
		private sealed class ClipSlot
		{
			public int port;

			public StoryFlowClipIdentity key;

			public AnimationClip clip;

			public AnimationClipPlayable playable;

			public AvatarMask mask;

			public AnimationLayerMixerPlayable maskMixer;

			public Playable postProcessor;

			public float sampleTime;

			public float inputWeight;

			public StoryFlowAnimationSampleClock sampleClock;

			public bool mirror;
		}

		public const int SlotCount = 4;

		private readonly ClipSlot[] _slots;

		private readonly ClipSlot[] _activeSlots;

		private readonly float[] _activeWeights;

		private int _activeCount;

		private bool _hasLoggedInvalidPoseIdentity;

		public int activeClipCount => _activeCount;

		public StoryFlowAnimationPoseSlotPool()
		{
			int num2 = default;
						goto __obf_state_0_default;
			__obf_state_0_default:
				_activeSlots = new ClipSlot[4];
				_activeWeights = new float[ExprUtility.Add((2018297415), (-2018297411))];
				base..ctor();
				_slots = new ClipSlot[ExprUtility.Add((2018297415), (-2018297411))];
				num2 = 0;
				goto IL_001a;
			__obf_state_0_1:
				_slots[num2] = new ClipSlot
				{
					port = num2
				};
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_001a;
			__obf_state_0_0:
				{
					if (num2 >= _slots.Length)
					{
						return;
					}
					goto __obf_state_0_1;
				}
			IL_001a:
				goto __obf_state_0_0;


		}

		public unsafe void ApplyStates(PlayableGraph graph, AnimationMixerPlayable mixer, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings, out int activeCount, out float totalWeight, IStoryFlowPoseSlotPostProcessor postProcessor = null, AvatarMask bodyBoneMask = null)
		{
			int num = 12;
			StoryFlowAnimationPoseSlotPool storyFlowAnimationPoseSlotPool2 = default;
			PlayableGraph playableGraph2 = default;
			AnimationMixerPlayable animationMixerPlayable2 = default;
			ClipSlot clipSlot3 = default;
			StoryFlowClipIdentity storyFlowClipIdentity2 = default;
			AnimationClip animationClip2 = default;
			StoryFlowAnimationClipState storyFlowAnimationClipState = default;
			int num2 = default;
			float num3 = default;
			ClipSlot clipSlot = default;
			StoryFlowAnimationPoseSlotPool storyFlowAnimationPoseSlotPool3 = default;
			PlayableGraph playableGraph3 = default;
			AnimationMixerPlayable animationMixerPlayable3 = default;
			ClipSlot clipSlot4 = default;
			StoryFlowClipIdentity storyFlowClipIdentity3 = default;
			AnimationClip animationClip3 = default;
			object obj2 = default;
			while (true)
			{
				StoryFlowAnimationPoseSlotPool storyFlowAnimationPoseSlotPool;
				PlayableGraph playableGraph;
				AnimationMixerPlayable animationMixerPlayable;
				ClipSlot clipSlot2;
				StoryFlowClipIdentity storyFlowClipIdentity;
				AnimationClip animationClip;
				object obj;
				switch (num)
				{
				case 14:
					storyFlowAnimationPoseSlotPool = storyFlowAnimationPoseSlotPool2;
					playableGraph = playableGraph2;
					animationMixerPlayable = animationMixerPlayable2;
					clipSlot2 = clipSlot3;
					storyFlowClipIdentity = storyFlowClipIdentity2;
					animationClip = animationClip2;
					obj = bodyBoneMask;
					goto IL_03e1;
				case 1:
					storyFlowAnimationClipState = states[num2];
					num3 = Mathf.Clamp01((storyFlowAnimationClipState.weight));
					if (((StoryFlowClipIdentity*)((nint)(&storyFlowAnimationClipState.key)))->isValid)
					{
						num = 0;
						break;
					}
					goto IL_01e5;
				case 4:
					StoryFlowSequencerAnimationApi.SetTime(((Playable)(clipSlot.playable)), (storyFlowAnimationClipState.time));
					clipSlot.sampleTime = storyFlowAnimationClipState.time;
					clipSlot.sampleClock = storyFlowAnimationClipState.sampleClock;
					clipSlot.mirror = storyFlowAnimationClipState.mirror;
					_activeSlots[activeCount] = clipSlot;
					_activeWeights[activeCount] = num3;
					totalWeight += num3;
					activeCount += 1;
					goto IL_01fe;
				case 5:
					((IStoryFlowPoseSlotPostProcessor)(postProcessor)).ApplySlotState((clipSlot.port), in *(StoryFlowAnimationClipState*)((UIntPtr)(&storyFlowAnimationClipState)));
					goto IL_01cd;
				case 0:
					if (!(UnityEngine.Object)(storyFlowAnimationClipState.clip) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_01e5;
				case 8:
					storyFlowAnimationPoseSlotPool = storyFlowAnimationPoseSlotPool2;
					playableGraph = playableGraph2;
					animationMixerPlayable = animationMixerPlayable2;
					clipSlot2 = clipSlot3;
					storyFlowClipIdentity = storyFlowClipIdentity2;
					animationClip = animationClip2;
					obj = null;
					goto IL_03e1;
				case 3:
					_hasLoggedInvalidPoseIdentity = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[PoseSlotPool] 姿态含 clip 与权重但 ClipIdentity 无效，已被跳过——部门自造姿态必须经 StoryFlowClipIdentity.CreateRuntimeSentinel 构造（clip = "), (string)(((UnityEngine.Object)(storyFlowAnimationClipState.clip)).name), (string)("）。"))), (UnityEngine.Object)(null));
					goto IL_01fe;
				case 10:
					if (!_hasLoggedInvalidPoseIdentity)
					{
						num = 9;
						break;
					}
					goto IL_01fe;
				case 15:
				{
					ClipSlot clipSlot5 = clipSlot;
					StoryFlowClipIdentity key = storyFlowAnimationClipState.key;
					AnimationClip clip = storyFlowAnimationClipState.clip;
					if (!storyFlowAnimationClipState.useBodyBoneMask)
					{
						animationClip2 = clip;
						storyFlowClipIdentity2 = key;
						clipSlot3 = clipSlot5;
						animationMixerPlayable2 = mixer;
						playableGraph2 = graph;
						storyFlowAnimationPoseSlotPool2 = this;
						num = 8;
					}
					else
					{
						animationClip2 = clip;
						storyFlowClipIdentity2 = key;
						clipSlot3 = clipSlot5;
						animationMixerPlayable2 = mixer;
						playableGraph2 = graph;
						storyFlowAnimationPoseSlotPool2 = this;
						num = 14;
					}
					break;
				}
				case 6:
					((StoryFlowAnimationPoseSlotPool)(storyFlowAnimationPoseSlotPool3)).EnsureSlotPlayable((playableGraph3), (animationMixerPlayable3), (StoryFlowAnimationPoseSlotPool.ClipSlot)(clipSlot4), (storyFlowClipIdentity3), (AnimationClip)(animationClip3), (AvatarMask)(obj2), ((settings.applyFootIK ? ((byte)1) : ((byte)0))) != 0, (IStoryFlowPoseSlotPostProcessor)(postProcessor));
					if ((clipSlot.playable).IsValid())
					{
						if (postProcessor != null)
						{
							num = 5;
							break;
						}
						goto IL_01cd;
					}
					goto IL_01fe;
				case 18:
					if (num3 > 1913848805)
					{
						num = 3;
						break;
					}
					goto IL_01fe;
				case 9:
					if ((UnityEngine.Object)(storyFlowAnimationClipState.clip) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_01fe;
				case 19:
					if (num2 < states.Count)
					{
						num = 11;
						break;
					}
					goto IL_0388;
				default:
					activeCount = 0;
					totalWeight = 1913848805;
					((StoryFlowAnimationPoseSlotPool)(this)).ResetMixerWeights((mixer));
					((StoryFlowAnimationPoseSlotPool)(this)).ResetActiveCache();
					if (states != null)
					{
						num = 7;
						break;
					}
					return;
				case 11:
					if (activeCount < ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_0388;
				case 16:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0310;
				case 2:
					clipSlot = ((StoryFlowAnimationPoseSlotPool)(this)).FindOrAllocateSlot((IList<StoryFlowAnimationClipState>)(states), (storyFlowAnimationClipState));
					if (clipSlot != null)
					{
						num = 15;
						break;
					}
					goto IL_01fe;
				case 13:
					if (!(num3 <= 1913848805))
					{
						num = 2;
						break;
					}
					goto IL_01e5;
				case 7:
					num2 = 0;
					goto IL_0310;
				case 17:
					{
						((StoryFlowAnimationPoseSlotPool)(this)).ApplyActiveWeights((mixer), (activeCount), (totalWeight), ((settings.normalizeOverlappedClipWeights ? ((byte)1) : ((byte)0))) != 0);
						_activeCount = activeCount;
						return;
					}
					IL_01e5:
					num = 10;
					break;
					IL_0310:
					num = 19;
					break;
					IL_0388:
					num = 17;
					break;
					IL_01cd:
					num = 4;
					break;
					IL_01fe:
					num = 16;
					break;
					IL_03e1:
					obj2 = obj;
					animationClip3 = animationClip;
					storyFlowClipIdentity3 = storyFlowClipIdentity;
					clipSlot4 = clipSlot2;
					animationMixerPlayable3 = animationMixerPlayable;
					playableGraph3 = playableGraph;
					storyFlowAnimationPoseSlotPool3 = storyFlowAnimationPoseSlotPool;
					num = 6;
					break;
				}
			}
		}

		public void ApplyFootIK(bool applyFootIK)
		{
			int num2 = default;
						goto __obf_state_1_default;
			__obf_state_1_4:
				if (num2 >= _slots.Length)
				{
					return;
				}
				goto __obf_state_1_3;
			__obf_state_1_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_002a;
			__obf_state_1_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_002a;
			__obf_state_1_1:
				StoryFlowSequencerAnimationApi.SetApplyFootIK((_slots[num2].playable), ((applyFootIK ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0022;
			__obf_state_1_3:
				{
					if ((_slots[num2].playable).IsValid())
					{
						goto __obf_state_1_1;
					}
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1_2;
			IL_002a:
				goto __obf_state_1_4;


		}

		public void GetDebugClipSnapshots(string poseName, int transitionIndex, List<StoryFlowAnimationClipDebugSnapshot> results)
		{
			if (results == null)
			{
				return;
			}
			ClipSlot clipSlot = default;
			int num2 = default;
						goto __obf_state_2_default;
			__obf_state_2_1:
				clipSlot = _slots[num2];
				if (!(UnityEngine.Object)(clipSlot.clip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_2_3;
				}
				goto IL_0077;
			__obf_state_2_0:
				if (num2 < _slots.Length)
				{
					goto __obf_state_2_1;
				}
				return;
			__obf_state_2_2:
				results.Add(new StoryFlowAnimationClipDebugSnapshot(poseName, transitionIndex, clipSlot.port, clipSlot.clip, clipSlot.sampleTime, clipSlot.inputWeight, clipSlot.sampleClock, clipSlot.mirror));
				goto IL_0077;
			__obf_state_2_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0039;
			__obf_state_2_3:
				if (!(clipSlot.inputWeight <= 1913848805))
				{
					goto __obf_state_2_2;
				}
				goto IL_0077;
			__obf_state_2_4:
				{
					num2 += 1;
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_2_0;
			IL_0077:
				goto __obf_state_2_4;


		}

		public void Clear()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 < _slots.Length) ? 1 : 2);
					break;
				case 1:
					_slots[num2].key = default;
					_slots[num2].clip = null;
					_slots[num2].playable = default;
					_slots[num2].mask = null;
					_slots[num2].maskMixer = default;
					_slots[num2].postProcessor = default;
					_slots[num2].sampleTime = 1913848805;
					_slots[num2].inputWeight = 1913848805;
					_slots[num2].sampleClock = (StoryFlowAnimationSampleClock)(0);
					_slots[num2].mirror = (byte)(0) != 0;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0031;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0031;
				case 2:
					{
						((StoryFlowAnimationPoseSlotPool)(this)).ResetActiveCache();
						return;
					}
					IL_0031:
					num = 3;
					break;
				}
			}
		}

		public void DestroyPlayables(AnimationMixerPlayable mixer, IStoryFlowPoseSlotPostProcessor postProcessor = null)
		{
			int num = 1;
			int num2 = default;
			ClipSlot clipSlot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_0036;
				case 5:
					num = ((num2 < _slots.Length) ? 4 : 0);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0036;
				case 4:
					clipSlot = _slots[num2];
					StoryFlowAnimationPoseSlotPool.DestroySlotClipPlayable((mixer), (StoryFlowAnimationPoseSlotPool.ClipSlot)(clipSlot), (((byte)(1))) != 0);
					if (postProcessor != null)
					{
						num = 3;
						break;
					}
					goto IL_004e;
				case 3:
					((IStoryFlowPoseSlotPostProcessor)(postProcessor)).DestroySlotPostProcessor((clipSlot.port));
					goto IL_004e;
				case 0:
					{
						((StoryFlowAnimationPoseSlotPool)(this)).ResetActiveCache();
						return;
					}
					IL_0036:
					num = 5;
					break;
					IL_004e:
					num = 2;
					break;
				}
			}
		}

		private void ResetMixerWeights(AnimationMixerPlayable mixer)
		{
			int num2 = default;
						goto __obf_state_3_default;
			__obf_state_3_2:
				StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(mixer)), (_slots[num2].port), (1913848805));
				_slots[num2].inputWeight = 1913848805;
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_001d;
			__obf_state_3_0:
				if (num2 < _slots.Length)
				{
					goto __obf_state_3_2;
				}
				return;
			__obf_state_3_default:
				{
					num2 = 0;
					goto IL_001d;
				}
			IL_001d:
				goto __obf_state_3_0;


		}

		private void ResetActiveCache()
		{
			int num2 = default;
						goto __obf_state_4_default;
			__obf_state_4_default:
				_activeCount = 0;
				num2 = 0;
				goto IL_006f;
			__obf_state_4_2:
				_activeSlots[num2] = null;
				_activeWeights[num2] = 1913848805;
				num2 += 1;
				goto IL_006f;
			__obf_state_4_0:
				{
					if (num2 < 4)
					{
						goto __obf_state_4_2;
					}
					return;
				}
			IL_006f:
				goto __obf_state_4_0;


		}

		private void ApplyActiveWeights(AnimationMixerPlayable mixer, int activeCount, float totalWeight, bool normalizeWeights)
		{
			int num2 = default;
			float num3 = default;
						goto __obf_state_5_default;
			__obf_state_5_2:
				StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(mixer)), (_activeSlots[num2].port), (num3));
				_activeSlots[num2].inputWeight = num3;
				num2 += 1;
				goto IL_0098;
			__obf_state_5_4:
				if (num2 >= activeCount)
				{
					return;
				}
				goto __obf_state_5_0;
			__obf_state_5_5:
				num3 /= totalWeight;
				goto IL_0070;
			__obf_state_5_0:
				num3 = _activeWeights[num2];
				if (normalizeWeights)
				{
					goto __obf_state_5_1;
				}
				goto IL_0070;
			__obf_state_5_default:
				num2 = 0;
				goto IL_0098;
			__obf_state_5_1:
				{
					if (totalWeight > 1913848805)
					{
						goto __obf_state_5_5;
					}
					goto IL_0070;
				}
			IL_0098:
				goto __obf_state_5_4;
			IL_0070:
				goto __obf_state_5_2;


		}

		private unsafe ClipSlot FindOrAllocateSlot(IList<StoryFlowAnimationClipState> states, StoryFlowAnimationClipState state)
		{
			int num = 14;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num3 = 0;
					goto IL_011e;
				case 7:
					num2 += 1;
					goto IL_01b9;
				case 12:
					num = (StoryFlowAnimationPoseSlotPool.IsSlotRequested((StoryFlowAnimationPoseSlotPool.ClipSlot)(_slots[num3]), (IList<StoryFlowAnimationClipState>)(states)) ? 10 : 13);
					break;
				case 10:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_011e;
				case 9:
					num = ((num2 < _slots.Length) ? 0 : 8);
					break;
				case 4:
					num2 = 0;
					goto IL_01b9;
				case 1:
					return _slots[num4];
				case 11:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00de;
				case 13:
					return _slots[num3];
				default:
					num4 = 0;
					goto IL_00de;
				case 2:
					num = ((num4 >= _slots.Length) ? 4 : 6);
					break;
				case 6:
					num = ((!(_slots[num4].key) == (state.key)) ? 11 : 1);
					break;
				case 3:
					if (num3 < _slots.Length)
					{
						num = 12;
						break;
					}
					return null;
				case 5:
					return _slots[num2];
				case 0:
					{
						num = ((!((StoryFlowClipIdentity*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _slots[num2].key)))->isValid) ? 5 : 7);
						break;
					}
					IL_01b9:
					num = 9;
					break;
					IL_011e:
					num = 3;
					break;
					IL_00de:
					num = 2;
					break;
				}
			}
		}

		private unsafe static bool IsSlotRequested(ClipSlot slot, IList<StoryFlowAnimationClipState> states)
		{
			int num;
			if (slot != null)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			StoryFlowAnimationClipState storyFlowAnimationClipState = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 < states.Count) ? 0 : 4);
					continue;
				case 3:
					if ((slot.key) == (storyFlowAnimationClipState.key))
					{
						num = 6;
						continue;
					}
					goto IL_00e2;
				case 8:
					if (storyFlowAnimationClipState.weight > 1913848805)
					{
						num = 3;
						continue;
					}
					goto IL_00e2;
				case 7:
					num2 += 1;
					goto IL_0059;
				case 5:
					return (byte)(0) != 0;
				case 9:
					num2 = 0;
					goto IL_0059;
				case 0:
					storyFlowAnimationClipState = states[num2];
					if (((StoryFlowClipIdentity*)((nint)(&storyFlowAnimationClipState.key)))->isValid)
					{
						num = 8;
						continue;
					}
					goto IL_00e2;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0059:
					num = 1;
					continue;
					IL_00e2:
					num = 7;
					continue;
				}
				if (((StoryFlowClipIdentity*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref slot.key)))->isValid && states != null)
				{
					num = 9;
					continue;
				}
				break;
			}
			goto IL_003e;
		}

		private void EnsureSlotPlayable(PlayableGraph graph, AnimationMixerPlayable mixer, ClipSlot slot, StoryFlowClipIdentity key, AnimationClip clip, AvatarMask mask, bool applyFootIK, IStoryFlowPoseSlotPostProcessor postProcessor)
		{
			int num = 8;
			Playable playable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(slot.clip) == (UnityEngine.Object)(clip))
					{
						num = 0;
						break;
					}
					goto IL_009b;
				case 4:
					num = ((slot.postProcessor).IsValid() ? 3 : 9);
					break;
				case 10:
					if ((slot.key) == (key))
					{
						num = 1;
						break;
					}
					goto IL_009b;
				case 5:
					StoryFlowAnimationPoseSlotPool.DestroySlotClipPlayable((mixer), (StoryFlowAnimationPoseSlotPool.ClipSlot)(slot), (((postProcessor == null) ? ((byte)1) : ((byte)0))) != 0);
					slot.key = key;
					slot.clip = clip;
					slot.mask = mask;
					slot.playable = StoryFlowSequencerAnimationApi.CreateAnimationClipPlayable((graph), (AnimationClip)(clip));
					StoryFlowSequencerAnimationApi.SetApplyFootIK((slot.playable), ((applyFootIK ? ((byte)1) : ((byte)0))) != 0);
					StoryFlowSequencerAnimationApi.SetSpeed(((Playable)(slot.playable)), (1124146265));
					playable = (Playable)(slot.playable);
					if ((UnityEngine.Object)(mask) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00a6;
				case 9:
					StoryFlowSequencerAnimationApi.Connect((graph), (playable), (0), ((Playable)(mixer)), (slot.port));
					goto IL_02e3;
				default:
					if ((slot.playable).IsValid())
					{
						num = 10;
						break;
					}
					goto IL_009b;
				case 3:
					StoryFlowSequencerAnimationApi.Connect((graph), (playable), (0), (slot.postProcessor), (0));
					((IStoryFlowPoseSlotPostProcessor)(postProcessor)).OnSlotPlayableRebuilt((slot.port));
					goto IL_02e3;
				case 7:
					slot.maskMixer = StoryFlowSequencerAnimationApi.CreateLayerMixer((graph), (1));
					StoryFlowSequencerAnimationApi.Connect((graph), ((Playable)(slot.playable)), (ExprUtility.Multiply((-1691519837), (0))), ((Playable)(slot.maskMixer)), (ExprUtility.Multiply((-1691519837), (0))));
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(slot.maskMixer)), (0), (1908845755));
					StoryFlowSequencerAnimationApi.SetLayerMask((slot.maskMixer), (0), (AvatarMask)(mask));
					playable = (Playable)(slot.maskMixer);
					goto IL_00a6;
				case 0:
					if ((UnityEngine.Object)(slot.mask) == (UnityEngine.Object)(mask))
					{
						return;
					}
					goto IL_009b;
				case 2:
					StoryFlowAnimationPoseSlotPool.EnsureSlotPostProcessor((graph), (mixer), (StoryFlowAnimationPoseSlotPool.ClipSlot)(slot), (IStoryFlowPoseSlotPostProcessor)(postProcessor));
					goto IL_01e8;
				case 6:
					{
						StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(mixer)), (slot.port), (1913848805));
						slot.inputWeight = 1913848805;
						return;
					}
					IL_009b:
					num = 5;
					break;
					IL_02e3:
					num = 6;
					break;
					IL_00a6:
					if (postProcessor != null)
					{
						num = 2;
						break;
					}
					goto IL_01e8;
					IL_01e8:
					num = 4;
					break;
				}
			}
		}

		private static void EnsureSlotPostProcessor(PlayableGraph graph, AnimationMixerPlayable mixer, ClipSlot slot, IStoryFlowPoseSlotPostProcessor postProcessor)
		{
			Playable playable = default;
						goto __obf_state_6_default;
			__obf_state_6_default:
				if ((slot.postProcessor).IsValid())
				{
					return;
				}
				goto __obf_state_6_1;
			__obf_state_6_1:
				playable = ((IStoryFlowPoseSlotPostProcessor)(postProcessor)).CreateSlotPostProcessor((graph), (slot.port));
				if (!(playable).IsValid())
				{
					return;
				}
				goto __obf_state_6_2;
			__obf_state_6_2:
				slot.postProcessor = playable;
				StoryFlowSequencerAnimationApi.Connect((graph), (playable), (0), ((Playable)(mixer)), (slot.port));
				return;


		}

		private static void DestroySlotClipPlayable(AnimationMixerPlayable mixer, ClipSlot slot, bool destroyPostProcessor)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 7:
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(slot.maskMixer)));
					goto IL_009c;
				default:
					if ((slot.playable).IsValid())
					{
						num = 4;
						break;
					}
					goto IL_009c;
				case 3:
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(mixer)), (slot.port), (1913848805));
					StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(mixer)), (slot.port));
					StoryFlowSequencerAnimationApi.DestroyPlayable((slot.postProcessor));
					goto IL_0158;
				case 6:
					StoryFlowSequencerAnimationApi.DisconnectInput((slot.postProcessor), (0));
					goto IL_0076;
				case 0:
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(slot.playable)));
					if ((slot.maskMixer).IsValid())
					{
						num = 7;
						break;
					}
					goto IL_009c;
				case 9:
					if ((slot.postProcessor).IsValid())
					{
						num = 3;
						break;
					}
					goto IL_0158;
				case 4:
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(mixer)), (slot.port), (1913848805));
					slot.inputWeight = 1913848805;
					num = ((!(slot.postProcessor).IsValid()) ? 5 : 6);
					break;
				case 8:
					slot.postProcessor = default;
					goto IL_007e;
				case 5:
					StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(mixer)), (slot.port));
					goto IL_0076;
				case 2:
					{
						slot.key = default;
						slot.clip = null;
						slot.playable = default;
						slot.mask = null;
						slot.maskMixer = default;
						slot.sampleTime = 1913848805;
						slot.inputWeight = 1913848805;
						slot.sampleClock = (StoryFlowAnimationSampleClock)(0);
						slot.mirror = (byte)(0) != 0;
						return;
					}
					IL_0158:
					if (destroyPostProcessor)
					{
						num = 8;
						break;
					}
					goto IL_007e;
					IL_009c:
					if (destroyPostProcessor)
					{
						num = 9;
						break;
					}
					goto IL_0158;
					IL_007e:
					num = 2;
					break;
					IL_0076:
					num = 0;
					break;
				}
			}
		}
	}
}
