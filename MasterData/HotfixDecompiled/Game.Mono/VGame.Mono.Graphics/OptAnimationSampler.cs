namespace VGame.Mono.Graphics
{
	public class OptAnimationSampler
	{
		private static OptAnimationSampler _instance;

		private readonly Dictionary<int, PlayableGraph> animatorGraphs = new Dictionary<int, PlayableGraph>();

		private readonly Dictionary<int, AnimationPlayableOutput> animatorOutputs = new Dictionary<int, AnimationPlayableOutput>();

		private readonly Dictionary<int, Dictionary<int, AnimationClipPlayable>> animatorClipPlayables = new Dictionary<int, Dictionary<int, AnimationClipPlayable>>();

		private readonly Dictionary<Animator, int> animatorIds = new Dictionary<Animator, int>();

		private readonly Dictionary<int, Animator> animatorsById = new Dictionary<int, Animator>();

		private readonly Dictionary<AnimationClip, int> clipIds = new Dictionary<AnimationClip, int>();

		private readonly Dictionary<int, AnimationClip> clipsById = new Dictionary<int, AnimationClip>();

		private int nextAnimatorId = 1;

		private int nextClipId = 1000000;

		private Dictionary<int, AnimationMixerPlayable> AnimatorMixerDict = new Dictionary<int, AnimationMixerPlayable>();

		public static OptAnimationSampler Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new OptAnimationSampler();
				}
				return _instance;
			}
		}

		public int GetAnimatorId(Animator targetAnimator)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
				{
					if (!animatorIds.TryGetValue(targetAnimator, out var num3))
					{
						num = 1;
						break;
					}
					return num3;
				}
				default:
					num = ((!(UnityEngine.Object)(targetAnimator) == (UnityEngine.Object)(null)) ? 2 : 3);
					break;
				case 1:
				{
					int num2 = nextAnimatorId;
					nextAnimatorId = num2 + (1);
					int num3 = num2;
					animatorIds[targetAnimator] = num3;
					animatorsById[num3] = targetAnimator;
					return num3;
				}
				}
			}
		}

		public int GetClipId(AnimationClip clip)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (clipIds.TryGetValue(clip, out var num3))
					{
						return num3;
					}
					num = 1;
					break;
				}
				case 3:
					return 0;
				default:
					num = ((!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null)) ? 0 : 3);
					break;
				case 1:
				{
					int num2 = nextClipId;
					nextClipId = num2 + (1);
					int num3 = num2;
					clipIds[clip] = num3;
					clipsById[num3] = clip;
					return num3;
				}
				}
			}
		}

		public void InitializeForAnimator(Animator targetAnimator)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(targetAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((OptAnimationSampler)(this)).InitializeForAnimator((((OptAnimationSampler)(this)).GetAnimatorId((Animator)(targetAnimator))));
					return;
				}
				num = 0;
			}
		}

		public unsafe void InitializeForAnimator(int animatorId)
		{
			Animator animator = default;
						goto __obf_state_274_default;
			__obf_state_274_4:
				if (!((OptAnimationSampler)(this)).TryGetAnimator((animatorId), out *(Animator*)((UIntPtr)(&animator))))
				{
					return;
				}
				goto __obf_state_274_1;
			__obf_state_274_3:
				{
					PlayableGraph playableGraph = PlayableGraph.Create((string)("SamplerGraph_" + ((UnityEngine.Object)(animator)).name));
					AnimationPlayableOutput value = AnimationPlayableOutput.Create((playableGraph), (string)("AnimationOutput"), (Animator)(animator));
					((PlayableGraph*)((nint)(&playableGraph)))->SetTimeUpdateMode((DirectorUpdateMode)(3));
					((PlayableGraph*)((nint)(&playableGraph)))->Play();
					animatorGraphs[animatorId] = playableGraph;
					animatorOutputs[animatorId] = value;
					return;
				}
			__obf_state_274_1:
				if (animatorGraphs.ContainsKey(animatorId))
				{
					goto __obf_state_274_2;
				}
				goto IL_00ad;
			__obf_state_274_2:
				{
					PlayableGraph playableGraph2 = animatorGraphs[animatorId];
					if (!((PlayableGraph*)((nint)(&playableGraph2)))->IsValid())
					{
						goto IL_00ad;
					}
					return;
				}
			__obf_state_274_default:
				{
					if (animatorId > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_274_4;
					}
					return;
				}
			IL_00ad:
				goto __obf_state_274_3;


		}

		public AnimationClipPlayable GetOrCreatePlayable(AnimationClip clip, Animator animator)
		{
						goto __obf_state_275_default;
			__obf_state_275_default:
				if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_275_1;
				}
				goto IL_0060;
			__obf_state_275_1:
				if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_275_2;
				}
				goto IL_0060;
			__obf_state_275_0:
				return default;
			__obf_state_275_2:
				{
					return ((OptAnimationSampler)(this)).GetOrCreatePlayable((((OptAnimationSampler)(this)).GetClipId((AnimationClip)(clip))), (((OptAnimationSampler)(this)).GetAnimatorId((Animator)(animator))));
				}
			IL_0060:
				goto __obf_state_275_0;


		}

		public unsafe AnimationClipPlayable GetOrCreatePlayable(int clipId, int animatorId)
		{
			int num = 4;
			PlayableGraph value2 = default;
			Dictionary<int, AnimationClipPlayable> value = default;
			AnimationClip animationClip = default;
			AnimationClipPlayable value3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (clipId > 0)
					{
						num = 1;
						break;
					}
					goto IL_01e2;
				case 3:
					if (animatorGraphs.TryGetValue(animatorId, out value2))
					{
						num = 7;
						break;
					}
					goto IL_01be;
				case 0:
					return default;
				case 2:
					value = new Dictionary<int, AnimationClipPlayable>();
					animatorClipPlayables[animatorId] = value;
					goto IL_0107;
				case 1:
					if (animatorId <= 0)
					{
						goto IL_01e2;
					}
					num = 9;
					break;
				case 9:
					num = (((OptAnimationSampler)(this)).TryGetClip((clipId), out *(AnimationClip*)((UIntPtr)(&animationClip))) ? 6 : 13);
					break;
				case 11:
				{
					PlayableGraph playableGraph = animatorGraphs[animatorId];
					if (((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
					{
						goto IL_00ef;
					}
					goto IL_0193;
				}
				case 12:
					return default;
				case 8:
					if (!animatorClipPlayables.TryGetValue(animatorId, out value))
					{
						num = 2;
						break;
					}
					goto IL_0107;
				case 14:
					((OptAnimationSampler)(this)).InitializeForAnimator((animatorId));
					goto IL_00ef;
				case 5:
					if (value.TryGetValue(clipId, out value3))
					{
						num = 10;
						break;
					}
					goto IL_0148;
				case 7:
					if (((PlayableGraph*)((nint)(&value2)))->IsValid())
					{
						num = 8;
						break;
					}
					goto IL_01be;
				case 6:
					if (animatorGraphs.ContainsKey(animatorId))
					{
						num = 11;
						break;
					}
					goto IL_0193;
				case 13:
					return default;
				case 10:
					if ((value3).IsValid())
					{
						return value3;
					}
					goto IL_0148;
				case 15:
					{
						return value[clipId] = AnimationClipPlayable.Create((value2), (AnimationClip)(animationClip));
					}
					IL_0107:
					num = 5;
					break;
					IL_0148:
					num = 15;
					break;
					IL_0193:
					num = 14;
					break;
					IL_00ef:
					num = 3;
					break;
					IL_01e2:
					num = 0;
					break;
					IL_01be:
					num = 12;
					break;
				}
			}
		}

		public void SampleAnimationClip(Animator animator, AnimationClip clip, float normalizedTime, float weight = 1f)
		{
						goto __obf_state_276_default;
			__obf_state_276_default:
				if ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_276_1;
			__obf_state_276_1:
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_276_2;
			__obf_state_276_2:
				((OptAnimationSampler)(this)).SampleAnimationClip((((OptAnimationSampler)(this)).GetAnimatorId((Animator)(animator))), (((OptAnimationSampler)(this)).GetClipId((AnimationClip)(clip))), (normalizedTime), (weight));
				return;


		}

		public unsafe void SampleAnimationClip(int animatorId, int clipId, float normalizedTime, float weight = 1f)
		{
			AnimationMixerPlayable value = default;
			PlayableGraph value3 = default;
			AnimationClipPlayable animationClipPlayable = default;
			AnimationClip animationClip = default;
			AnimationPlayableOutput value2 = default;
						goto __obf_state_277_default;
			__obf_state_277_4:
				value = AnimationMixerPlayable.Create((value3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				AnimatorMixerDict.Add(animatorId, value);
				goto IL_011d;
			__obf_state_277_6:
				(animationClipPlayable).SetTime((((AnimationClip)(animationClip)).length * Mathf.Clamp01((normalizedTime))));
				(animationClipPlayable).SetSpeed((1124146265));
				if (!AnimatorMixerDict.TryGetValue(animatorId, out value))
				{
					goto __obf_state_277_4;
				}
				goto IL_011d;
			__obf_state_277_2:
				if (!animatorGraphs.TryGetValue(animatorId, out value3))
				{
					return;
				}
				goto __obf_state_277_5;
			__obf_state_277_0:
				animationClipPlayable = ((OptAnimationSampler)(this)).GetOrCreatePlayable((clipId), (animatorId));
				if (!(animationClipPlayable).IsValid())
				{
					return;
				}
				goto __obf_state_277_2;
			__obf_state_277_default:
				if (!((OptAnimationSampler)(this)).TryGetClip((clipId), out *(AnimationClip*)((UIntPtr)(&animationClip))))
				{
					return;
				}
				goto __obf_state_277_0;
			__obf_state_277_5:
				if (animatorOutputs.TryGetValue(animatorId, out value2))
				{
					goto __obf_state_277_6;
				}
				return;
			__obf_state_277_1:
				{
					(value).DisconnectInput((0));
					(value).ConnectInput((0), (animationClipPlayable), (ExprUtility.Multiply((-1691519837), (0))), (weight));
					(value).SetInputWeight((0), (weight));
					(value2).SetSourcePlayable((value));
					((PlayableGraph*)((nint)(&value3)))->Evaluate((1913848805));
					(value2).SetSourcePlayable((Playable.Null));
					return;
				}
			IL_011d:
				goto __obf_state_277_1;


		}

		public unsafe void SampleMultipleClips(Animator animator, List<(AnimationClip clip, float time, float weight)> clipInfos)
		{
			int num = 11;
			int num2 = default;
			AnimationClipPlayable animationClipPlayable = default;
			AnimationClip animationClip = default;
			float num4 = default;
			AnimationMixerPlayable animationMixerPlayable = default;
			float num5 = default;
			int num3 = default;
			PlayableGraph value2 = default;
			AnimationPlayableOutput value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null) && clipInfos != null)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					num = ((num2 < clipInfos.Count) ? 4 : 7);
					break;
				case 1:
					if (clipInfos.Count == 0)
					{
						return;
					}
					num = 12;
					break;
				case 0:
					(animationClipPlayable).SetTime((ExprUtility.Multiply((((AnimationClip)(animationClip)).length), (Mathf.Clamp01((num4))))));
					(animationClipPlayable).SetSpeed((1124146265));
					(animationMixerPlayable).ConnectInput((num2), (animationClipPlayable), (ExprUtility.Multiply((-1691519837), (0))), (num5));
					(animationMixerPlayable).SetInputWeight((num2), (num5));
					goto IL_01d8;
				case 3:
					animationClipPlayable = ((OptAnimationSampler)(this)).GetOrCreatePlayable((((OptAnimationSampler)(this)).GetClipId((AnimationClip)(animationClip))), (num3));
					if ((animationClipPlayable).IsValid())
					{
						num = 0;
						break;
					}
					goto IL_01d8;
				case 6:
				{
					PlayableGraph playableGraph = animatorGraphs[num3];
					if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
					{
						goto IL_0051;
					}
					goto IL_00aa;
				}
				case 13:
					num2 += 1;
					goto IL_0048;
				case 9:
					((OptAnimationSampler)(this)).InitializeForAnimator((num3));
					goto IL_00aa;
				case 10:
					if (animatorGraphs.TryGetValue(num3, out value2))
					{
						num = 8;
						break;
					}
					return;
				case 4:
					(animationClip, num4, num5) = clipInfos[num2];
					if (!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01d8;
				case 12:
					num3 = ((OptAnimationSampler)(this)).GetAnimatorId((Animator)(animator));
					if (animatorGraphs.ContainsKey(num3))
					{
						num = 6;
						break;
					}
					goto IL_0051;
				case 8:
					if (animatorOutputs.TryGetValue(num3, out value))
					{
						num = 2;
						break;
					}
					return;
				case 2:
					animationMixerPlayable = AnimationMixerPlayable.Create((value2), (clipInfos.Count));
					num2 = 0;
					goto IL_0048;
				case 7:
					{
						(value).SetSourcePlayable((animationMixerPlayable));
						((PlayableGraph*)((nint)(&value2)))->Evaluate((1913848805));
						(value).SetSourcePlayable((Playable.Null));
						return;
					}
					IL_01d8:
					num = 13;
					break;
					IL_0048:
					num = 5;
					break;
					IL_0051:
					num = 9;
					break;
					IL_00aa:
					num = 10;
					break;
				}
			}
		}

		public unsafe void SampleMultipleClips(int animatorId, List<(int clipId, float time, float weight)> clipInfos)
		{
			if (clipInfos == null)
			{
				return;
			}
			int num = 11;
			int num2 = default;
			AnimationClipPlayable animationClipPlayable = default;
			AnimationClip animationClip = default;
			float num4 = default;
			AnimationMixerPlayable animationMixerPlayable = default;
			float num5 = default;
			int num3 = default;
			PlayableGraph value2 = default;
			AnimationPlayableOutput value = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (animatorGraphs.ContainsKey(animatorId))
					{
						num = 5;
						break;
					}
					goto IL_01e3;
				case 3:
					((OptAnimationSampler)(this)).InitializeForAnimator((animatorId));
					goto IL_01d7;
				case 5:
				{
					PlayableGraph playableGraph = animatorGraphs[animatorId];
					if (((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
					{
						goto IL_01d7;
					}
					goto IL_01e3;
				}
				case 1:
					num2 += 1;
					goto IL_0154;
				case 2:
					(animationClipPlayable).SetTime((ExprUtility.Multiply((((AnimationClip)(animationClip)).length), (Mathf.Clamp01((num4))))));
					(animationClipPlayable).SetSpeed((1124146265));
					(animationMixerPlayable).ConnectInput((num2), (animationClipPlayable), (0), (num5));
					(animationMixerPlayable).SetInputWeight((num2), (num5));
					goto IL_0207;
				case 12:
					animationClipPlayable = ((OptAnimationSampler)(this)).GetOrCreatePlayable((num3), (animatorId));
					if ((animationClipPlayable).IsValid())
					{
						num = 2;
						break;
					}
					goto IL_0207;
				case 7:
					num = ((num2 < clipInfos.Count) ? 9 : 6);
					break;
				case 4:
					animationMixerPlayable = AnimationMixerPlayable.Create((value2), (clipInfos.Count));
					num2 = 0;
					goto IL_0154;
				default:
					if (clipInfos.Count == 0)
					{
						return;
					}
					num = 10;
					break;
				case 0:
					if (!animatorOutputs.TryGetValue(animatorId, out value))
					{
						return;
					}
					num = 4;
					break;
				case 8:
					if (!animatorGraphs.TryGetValue(animatorId, out value2))
					{
						return;
					}
					num = 0;
					break;
				case 9:
					(num3, num4, num5) = clipInfos[num2];
					if (((OptAnimationSampler)(this)).TryGetClip((num3), out *(AnimationClip*)((UIntPtr)(&animationClip))))
					{
						num = 12;
						break;
					}
					goto IL_0207;
				case 6:
					{
						(value).SetSourcePlayable((animationMixerPlayable));
						((PlayableGraph*)((nint)(&value2)))->Evaluate((1913848805));
						(value).SetSourcePlayable((Playable.Null));
						return;
					}
					IL_0154:
					num = 7;
					break;
					IL_01d7:
					num = 8;
					break;
					IL_01e3:
					num = 3;
					break;
					IL_0207:
					num = 1;
					break;
				}
			}
		}

		public void SampleWithBlending(Animator animator, AnimationClip clipA, float timeA, float weightA, AnimationClip clipB, float timeB, float weightB)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((OptAnimationSampler)(this)).SampleWithBlending((((OptAnimationSampler)(this)).GetAnimatorId((Animator)(animator))), (((OptAnimationSampler)(this)).GetClipId((AnimationClip)(clipA))), (timeA), (weightA), (((OptAnimationSampler)(this)).GetClipId((AnimationClip)(clipB))), (timeB), (weightB));
					return;
				}
				num = 0;
			}
		}

		public unsafe void SampleWithBlending(int animatorId, int clipAId, float timeA, float weightA, int clipBId, float timeB, float weightB)
		{
			AnimationClipPlayable animationClipPlayable2 = default;
			AnimationClip animationClip = default;
			AnimationMixerPlayable animationMixerPlayable = default;
			AnimationClipPlayable animationClipPlayable = default;
			AnimationClip animationClip2 = default;
			PlayableGraph value2 = default;
			AnimationPlayableOutput value = default;
						goto __obf_state_278_default;
			__obf_state_278_0:
				(animationClipPlayable2).SetTime((((AnimationClip)(animationClip)).length * Mathf.Clamp01((timeA))));
				(animationClipPlayable2).SetSpeed((1124146265));
				(animationMixerPlayable).ConnectInput((ExprUtility.Multiply((-1691519837), (0))), (animationClipPlayable2), (0), (weightA));
				(animationMixerPlayable).SetInputWeight((ExprUtility.Multiply((-1691519837), (0))), (weightA));
				goto IL_02e4;
			__obf_state_278_3:
				if (weightB > 269102542)
				{
					goto __obf_state_278_2;
				}
				goto IL_022d;
			__obf_state_278_9:
				{
					PlayableGraph playableGraph = animatorGraphs[animatorId];
					if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
					{
						goto IL_00f9;
					}
					goto IL_0111;
				}
			__obf_state_278_default:
				if (animatorGraphs.ContainsKey(animatorId))
				{
					goto __obf_state_278_9;
				}
				goto IL_00f9;
			__obf_state_278_5:
				((OptAnimationSampler)(this)).InitializeForAnimator((animatorId));
				goto IL_0111;
			__obf_state_278_12:
				(animationClipPlayable).SetTime((((AnimationClip)(animationClip2)).length * Mathf.Clamp01((timeB))));
				(animationClipPlayable).SetSpeed((1124146265));
				(animationMixerPlayable).ConnectInput((ExprUtility.Xor((-2097817526), (-2097817525))), (animationClipPlayable), (ExprUtility.Multiply((-1691519837), (0))), (weightB));
				(animationMixerPlayable).SetInputWeight((1), (weightB));
				goto IL_022d;
			__obf_state_278_13:
				if (animatorGraphs.TryGetValue(animatorId, out value2))
				{
					goto __obf_state_278_7;
				}
				return;
			__obf_state_278_7:
				if (!animatorOutputs.TryGetValue(animatorId, out value))
				{
					return;
				}
				goto __obf_state_278_10;
			__obf_state_278_1:
				animationClipPlayable2 = ((OptAnimationSampler)(this)).GetOrCreatePlayable((clipAId), (animatorId));
				if ((animationClipPlayable2).IsValid())
				{
					goto __obf_state_278_0;
				}
				goto IL_02e4;
			__obf_state_278_14:
				if (clipBId > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_278_3;
				}
				goto IL_022d;
			__obf_state_278_11:
				if (((OptAnimationSampler)(this)).TryGetClip((clipAId), out *(AnimationClip*)((UIntPtr)(&animationClip))))
				{
					goto __obf_state_278_1;
				}
				goto IL_02e4;
			__obf_state_278_2:
				if (((OptAnimationSampler)(this)).TryGetClip((clipBId), out *(AnimationClip*)((UIntPtr)(&animationClip2))))
				{
					goto __obf_state_278_6;
				}
				goto IL_022d;
			__obf_state_278_10:
				animationMixerPlayable = AnimationMixerPlayable.Create((value2), (2));
				if (clipAId > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_278_4;
				}
				goto IL_02e4;
			__obf_state_278_4:
				if (weightA > 269102542)
				{
					goto __obf_state_278_11;
				}
				goto IL_02e4;
			__obf_state_278_6:
				animationClipPlayable = ((OptAnimationSampler)(this)).GetOrCreatePlayable((clipBId), (animatorId));
				if ((animationClipPlayable).IsValid())
				{
					goto __obf_state_278_12;
				}
				goto IL_022d;
			__obf_state_278_15:
				{
					(value).SetSourcePlayable((animationMixerPlayable));
					((PlayableGraph*)((nint)(&value2)))->Evaluate((1913848805));
					(value).SetSourcePlayable((Playable.Null));
					return;
				}
			IL_00f9:
				goto __obf_state_278_5;
			IL_0111:
				goto __obf_state_278_13;
			IL_02e4:
				goto __obf_state_278_14;
			IL_022d:
				goto __obf_state_278_15;


		}

		public void PrewarmClip(AnimationClip clip, Animator animator)
		{
						goto __obf_state_279_default;
			__obf_state_279_default:
				if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_279_0;
				}
				return;
			__obf_state_279_2:
				((OptAnimationSampler)(this)).GetOrCreatePlayable((((OptAnimationSampler)(this)).GetClipId((AnimationClip)(clip))), (((OptAnimationSampler)(this)).GetAnimatorId((Animator)(animator))));
				return;
			__obf_state_279_0:
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_279_2;
				}
				return;


		}

		public void PrewarmClip(int animatorId, int clipId)
		{
						goto __obf_state_280_default;
			__obf_state_280_default:
				if (clipId > 0)
				{
					goto __obf_state_280_2;
				}
				return;
			__obf_state_280_2:
				if (animatorId <= 0)
				{
					return;
				}
				goto __obf_state_280_0;
			__obf_state_280_0:
				((OptAnimationSampler)(this)).GetOrCreatePlayable((clipId), (animatorId));
				return;


		}

		public void DisposeForAnimator(Animator animator)
		{
			int value = default;
						goto __obf_state_281_default;
			__obf_state_281_0:
				if (animatorIds.TryGetValue(animator, out value))
				{
					goto __obf_state_281_2;
				}
				return;
			__obf_state_281_2:
				((OptAnimationSampler)(this)).DisposeForAnimator((value));
				return;
			__obf_state_281_default:
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_281_0;


		}

		public unsafe void DisposeForAnimator(int animatorId)
		{
			int num = 4;
			Animator value2 = default;
			PlayableGraph value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (animatorId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 6;
					continue;
				case 5:
					animatorsById.Remove(animatorId);
					if ((UnityEngine.Object)(value2) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					animatorIds.Remove(value2);
					return;
				case 1:
					animatorOutputs.Remove(animatorId);
					animatorClipPlayables.Remove(animatorId);
					if (animatorsById.TryGetValue(animatorId, out value2))
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					if (((PlayableGraph*)((nint)(&value)))->IsValid())
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					if (animatorGraphs.TryGetValue(animatorId, out value))
					{
						num = 3;
						continue;
					}
					goto IL_010e;
				case 2:
					((PlayableGraph*)((nint)(&value)))->Destroy();
					break;
				case 7:
					{
						animatorGraphs.Remove(animatorId);
						goto IL_010e;
					}
					IL_010e:
					num = 1;
					continue;
				}
				num = 7;
			}
		}

		public unsafe void DisposeAll()
		{
			switch (0)
			{
			}
			Dictionary<int, PlayableGraph>.ValueCollection.Enumerator enumerator = animatorGraphs.Values.GetEnumerator();
			try
			{
				PlayableGraph current = default;
				while (true)
				{
					IL_007a:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0033;
							}
							num = 2;
							continue;
						default:
							current = enumerator.Current;
							if (((PlayableGraph*)((nint)(&current)))->IsValid())
							{
								num = 0;
								continue;
							}
							break;
						case 0:
							((PlayableGraph*)((nint)(&current)))->Destroy();
							break;
						}
						goto IL_007a;
						continue;
						end_IL_0033:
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
			animatorGraphs.Clear();
			animatorOutputs.Clear();
			animatorClipPlayables.Clear();
			animatorIds.Clear();
			animatorsById.Clear();
			clipIds.Clear();
			clipsById.Clear();
		}

		public void DisposeForClip(AnimationClip clip)
		{
			int value = default;
						goto __obf_state_282_default;
			__obf_state_282_0:
				if (clipIds.TryGetValue(clip, out value))
				{
					goto __obf_state_282_1;
				}
				return;
			__obf_state_282_default:
				if ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_282_0;
			__obf_state_282_1:
				((OptAnimationSampler)(this)).DisposeForClip((value));
				return;


		}

		public void DisposeForClip(int clipId)
		{
			AnimationClipPlayable value2 = default;
			Dictionary<int, AnimationClipPlayable> value = default;
			AnimationClip value3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (clipId <= 0)
					{
						return;
					}
					break;
				case 0:
				{
					Dictionary<int, Dictionary<int, AnimationClipPlayable>>.Enumerator enumerator = animatorClipPlayables.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0088:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 5:
									(value2).Destroy();
									goto IL_00d1;
								default:
									value = enumerator.Current.Value;
									if (value != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (value.TryGetValue(clipId, out value2))
									{
										num = 3;
										continue;
									}
									goto IL_00d1;
								case 2:
									value.Remove(clipId);
									break;
								case 3:
									if ((value2).IsValid())
									{
										num = 5;
										continue;
									}
									goto IL_00d1;
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0050;
									}
									IL_00d1:
									num = 2;
									continue;
								}
								goto IL_0088;
								continue;
								end_IL_0050:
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
					num = 0;
										goto __obf_state_283_1;
					__obf_state_283_default:
						if (clipsById.TryGetValue(clipId, out value3))
						{
							goto __obf_state_283_1;
						}
						return;
					__obf_state_283_1:
						clipsById.Remove(clipId);
						if ((UnityEngine.Object)(value3) != (UnityEngine.Object)(null))
						{
							goto __obf_state_283_2;
						}
						return;
					__obf_state_283_2:
						clipIds.Remove(value3);
						return;


				}
				}
				num = 0;
			}
		}

		private void OnDestroy()
		{
			((OptAnimationSampler)(this)).DisposeAll();
		}

		public float GetClipLength(AnimationClip clip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 1:
					return ((AnimationClip)(clip)).length;
				}
				num = 1;
			}
		}

		public bool IsClipLooping(AnimationClip clip)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private bool TryGetAnimator(int animatorId, out Animator animator)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				default:
					num = ((!animatorsById.TryGetValue(animatorId, out animator)) ? 3 : 4);
					break;
				case 2:
					animatorsById.Remove(animatorId);
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private bool TryGetClip(int clipId, out AnimationClip clip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					clipsById.Remove(clipId);
					return (byte)(0) != 0;
				case 3:
					num = ((!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null)) ? 2 : 4);
					break;
				default:
					num = ((!clipsById.TryGetValue(clipId, out clip)) ? 1 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}
	}
}
