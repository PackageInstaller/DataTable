namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 根运动层轨道")]
	[Description("StoryFlow RootMotion 角色空间控制轨道，采样 RootMotion 数据并提交为高优先级 Transform 意图。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/位移")]
	public sealed class StoryFlowRootMotionTrack : StoryFlowTransitionDrivenTrackBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryFlowRootMotionClip, bool> <>9__38_0;

			internal bool <GetOrderedRootMotionClips>b__38_0(StoryFlowRootMotionClip clip)
			{
				return (UnityEngine.Object)(((StoryFlowRootMotionClip)(clip)).rootMotionAsset) != (UnityEngine.Object)(null);
			}
		}

		private readonly List<StoryFlowRootMotionClip> _activeClips = new List<StoryFlowRootMotionClip>();

		private readonly List<StoryFlowRootMotionClip> _orderedRootMotionClips = new List<StoryFlowRootMotionClip>();

		private readonly Dictionary<StoryFlowRootMotionClip, StoryFlowRootMotionRuntimeState> _clipRuntimeStates = new Dictionary<StoryFlowRootMotionClip, StoryFlowRootMotionRuntimeState>();

		private readonly List<StoryFlowRootMotionClip> _runtimeStateRemovalBuffer = new List<StoryFlowRootMotionClip>();

		private readonly StoryFlowTransformRunIdentity _runIdentity = StoryFlowMotionWarpKeyFactory.CreateTransformRunIdentity();

		private StoryFlowRootMotionDeltaProvider _rootMotionDeltaProviderSnapshot;

		private bool _hasLoggedMirrorTableMissing;

		private bool _hasTimelineOriginState;

		private StoryFlowTransformState _timelineOriginState;

		private bool _hasStableTimelineOriginState;

		private StoryFlowTransformState _stableTimelineOriginState;

		private float _lastEvaluatedRootTime = -1957450635;

		private StoryFlowRootMotionTrackDebugSnapshot _debugSnapshot;

		public override string info
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num = 0;
					int num2 = 0;
					List<ActionClip>.Enumerator enumerator = ((CutsceneTrack)(this)).clips.GetEnumerator();
					int num3;
					try
					{
						StoryFlowRootMotionClip storyFlowRootMotionClip = default;
						while (true)
						{
							IL_006f:
							num3 = 0;
							while (true)
							{
								switch (num3)
								{
								case 2:
									if ((UnityEngine.Object)(((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).rootMotionAsset) != (UnityEngine.Object)(null))
									{
										num3 = 4;
										continue;
									}
									break;
								default:
									storyFlowRootMotionClip = enumerator.Current as StoryFlowRootMotionClip;
									if ((UnityEngine.Object)(storyFlowRootMotionClip) != (UnityEngine.Object)(null))
									{
										num3 = 2;
										continue;
									}
									break;
								case 3:
									num2 = ExprUtility.Add((num2), (1));
									break;
								case 4:
									num += 1;
									if (((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).mirror)
									{
										num3 = 3;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num3 = 1;
										continue;
									}
									goto end_IL_0052;
								}
								goto IL_006f;
								continue;
								end_IL_0052:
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
					num3 = 1;
					while (true)
					{
						switch (num3)
						{
						case 0:
							return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("根运动层 Clip: "), (num));
						case 2:
							return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("根运动层 Clip: "), (num), (string)("（镜像 "), (num2), (string)("）"));
						}
						num3 = ((num2 <= 0) ? 0 : 2);
					}
				}
				}
			}
		}

		public override string trackDisplayName => "StoryFlow 根运动层轨道";

		protected override bool releaseOwnerFullyOnExit => (byte)(0) != 0;

		public StoryFlowRootMotionTrackDebugSnapshot GetDebugSnapshot()
		{
			return _debugSnapshot;
		}

		private StoryFlowTransformSourceInfo CreateRootMotionSourceInfo()
		{
			return new StoryFlowTransformSourceInfo((StoryFlowTransformSourceCategory)3, ((CutsceneTrack)(this)).name, this, default, _runIdentity);
		}

		protected override bool OnInitializeTrack()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(((CutsceneTrack)(this)).actor) == (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 0:
					StoryFlowSequencerDebug.LogError((string)("StoryFlow 根运动层轨道需要挂在有效 ActorGroup 下。"), (UnityEngine.Object)(this));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					((StoryFlowCharacterManager)(StoryFlowCharacterManager.EnsureInstance())).RegisterActor((GameObject)(((CutsceneTrack)(this)).actor), (0), (0), (null));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		private StoryFlowRootMotionTrackDebugSnapshot CreateDebugSnapshot(float rootTime, float previousEvaluatedRootTime, float evaluationDeltaTime, bool detectedTimelineRewind, StoryFlowRootMotionClip clip, float localTime, float weight, StoryFlowRootMotionSample sample, StoryFlowTransformState sampledState, StoryFlowTransformState targetState, bool submittedTransform)
		{
			int num = 46;
			ref StoryFlowRootMotionTrackDebugSnapshot reference7 = default;
			bool flag = default;
			int num4 = default;
			StoryFlowRootMotionAsset storyFlowRootMotionAsset = default;
			Vector3 relativeDeltaPosition = default;
			Vector3 vector10 = default;
			StoryFlowRootMotionRuntimeState value = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference36 = default;
			object clipName = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference16 = default;
			StoryFlowRootMotionTrackDebugSnapshot result = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference13 = default;
			float num3 = default;
			float num22 = default;
			float num19 = default;
			Vector3 vector3 = default;
			Vector3 vector11 = default;
			float num6 = default;
			float num21 = default;
			float num23 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference21 = default;
			float clipStartTime = default;
			float num18 = default;
			float clipProgress = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference25 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference32 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference23 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference34 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference11 = default;
			Quaternion relativeDeltaRotation = default;
			Quaternion quaternion4 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference20 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference12 = default;
			int clipMirror = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference37 = default;
			Quaternion originRotation = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference39 = default;
			Vector3 originPosition = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference3 = default;
			float num12 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference9 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference29 = default;
			Vector3 actorPositionAtEvaluate = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference5 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference38 = default;
			float sampleTime = default;
			Quaternion quaternion7 = default;
			Quaternion quaternion10 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference18 = default;
			Quaternion quaternion8 = default;
			Quaternion quaternion9 = default;
			Vector3 vector4 = default;
			Vector3 vector9 = default;
			float sourceEndTime = default;
			float num20 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference35 = default;
			Vector3 targetPosition = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference30 = default;
			int hasAnchorSample = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference27 = default;
			float anchorSampleTime = default;
			object obj3 = default;
			float num9 = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference10 = default;
			Quaternion targetRotation = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference8 = default;
			float sampleTimeError = default;
			ref StoryFlowRootMotionTrackDebugSnapshot reference = default;
			Quaternion actorRotationAtEvaluate = default;
			while (true)
			{
				object obj;
				ref StoryFlowRootMotionTrackDebugSnapshot reference6;
				Vector3 vector;
				float num5;
				float num11;
				ref StoryFlowRootMotionTrackDebugSnapshot reference14;
				float num7;
				Quaternion quaternion11;
				float num10;
				Quaternion quaternion6;
				ref StoryFlowRootMotionTrackDebugSnapshot reference31;
				ref StoryFlowRootMotionTrackDebugSnapshot reference22;
				Quaternion quaternion5;
				ref StoryFlowRootMotionTrackDebugSnapshot reference33;
				float num16;
				ref StoryFlowRootMotionTrackDebugSnapshot reference28;
				Vector3 vector6;
				float num17;
				int num13;
				ref StoryFlowRootMotionTrackDebugSnapshot reference40;
				float num24;
				ref StoryFlowRootMotionTrackDebugSnapshot reference26;
				int num15;
				Vector3 vector2;
				Vector3 vector8;
				ref StoryFlowRootMotionTrackDebugSnapshot reference17;
				Vector3 vector5;
				ref StoryFlowRootMotionTrackDebugSnapshot reference24;
				float num14;
				ref StoryFlowRootMotionTrackDebugSnapshot reference2;
				Quaternion quaternion;
				ref StoryFlowRootMotionTrackDebugSnapshot reference19;
				object obj2;
				Quaternion quaternion3;
				Vector3 vector7;
				float num2;
				ref StoryFlowRootMotionTrackDebugSnapshot reference15;
				int num8;
				ref StoryFlowRootMotionTrackDebugSnapshot reference4;
				Quaternion quaternion2;
				switch (num)
				{
				case 15:
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						num = 72;
						break;
					}
					obj = null;
					goto IL_0a5b;
				case 62:
					reference6 = ref reference7;
					vector = targetState.position;
					goto IL_0cd5;
				case 38:
					flag = (byte)num4 != 0;
					if (!(UnityEngine.Object)(storyFlowRootMotionAsset) != (UnityEngine.Object)(null))
					{
						num5 = 1913848805;
						goto IL_0a77;
					}
					num = 32;
					break;
				case 7:
					relativeDeltaPosition = vector10;
					if (flag && value != null)
					{
						num = 19;
						break;
					}
					goto IL_0670;
				case 52:
					reference36.clipName = (string)clipName;
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						reference16 = ref result;
						num = 60;
					}
					else
					{
						reference16 = ref result;
						num = 1;
					}
					break;
				case 40:
					num11 = ((Slate.ActionClip)(clip)).length;
					goto IL_0aa1;
				case 54:
					reference14 = ref reference13;
					num7 = ((Slate.ActionClip)(clip)).startTime;
					goto IL_0b93;
				case 47:
					num3 = num22;
					num19 = ((!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null)) ? 1913848805 : clip.sourceStartTime);
					num = 45;
					break;
				case 14:
					_clipRuntimeStates.TryGetValue(clip, out value);
					goto IL_07b7;
				case 75:
					vector3 = vector11;
					if (!flag)
					{
						num = 22;
						break;
					}
					quaternion11 = sample.deltaRotation;
					goto IL_0af5;
				case 5:
					num10 = num6 + Mathf.Max((1913848805), (localTime));
					goto IL_0abd;
				case 51:
					num21 = num23;
					if (value != null)
					{
						num = 56;
						break;
					}
					goto IL_0688;
				case 4:
					quaternion6 = ((StoryFlowRootMotionRuntimeState)(value)).anchorSample.deltaRotation;
					goto IL_0ad9;
				case 0:
					reference21.clipStartTime = clipStartTime;
					result.clipLength = num18;
					result.localTime = localTime;
					result.weight = weight;
					result.clipProgress = clipProgress;
					if (!flag)
					{
						reference25 = ref result;
						num = 17;
					}
					else
					{
						reference25 = ref result;
						num = 24;
					}
					break;
				case 39:
					reference31 = ref reference32;
					if (!((StoryFlowRootMotionRuntimeState)(value)).hasAnchorSample)
					{
						goto IL_0c35;
					}
					reference32 = ref reference31;
					num = 8;
					break;
				case 78:
					reference22 = ref reference23;
					quaternion5 = targetState.rotation;
					goto IL_0d01;
				case 43:
					reference33 = ref reference34;
					num16 = 1913848805;
					goto IL_0beb;
				case 12:
					reference28 = ref reference11;
					vector6 = default;
					goto IL_0d2d;
				case 9:
					relativeDeltaRotation = quaternion4;
					result = new StoryFlowRootMotionTrackDebugSnapshot
					{
						track = this,
						actor = ((CutsceneTrack)(this)).actor,
						rootTime = rootTime,
						previousEvaluatedRootTime = previousEvaluatedRootTime,
						lastEvaluatedRootTime = _lastEvaluatedRootTime,
						evaluationDeltaTime = evaluationDeltaTime,
						detectedTimelineRewind = detectedTimelineRewind,
						activeClipCount = _activeClips.Count,
						runtimeStateCount = _clipRuntimeStates.Count,
						hasLastSample = flag
					};
					if (!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						reference20 = ref result;
						num = 23;
					}
					else
					{
						reference20 = ref result;
						num = 30;
					}
					break;
				case 33:
					reference12.clipMirror = (byte)clipMirror != 0;
					if (!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						reference13 = ref result;
						num = 73;
					}
					else
					{
						reference13 = ref result;
						num = 54;
					}
					break;
				case 19:
					if (!((StoryFlowRootMotionRuntimeState)(value)).hasAnchorSample)
					{
						goto IL_0670;
					}
					num = 6;
					break;
				case 3:
					reference37.originRotation = originRotation;
					result.hasTargetState = targetState.isValid;
					if (!targetState.hasPosition)
					{
						reference7 = ref result;
						num = 28;
					}
					else
					{
						reference7 = ref result;
						num = 62;
					}
					break;
				case 67:
					reference39.originPosition = originPosition;
					if (value == null)
					{
						reference3 = ref result;
						num = 66;
					}
					else
					{
						reference3 = ref result;
						num = 49;
					}
					break;
				case 58:
					num18 = num12;
					if (num18 > 240918158)
					{
						num = 53;
						break;
					}
					num17 = 1913848805;
					goto IL_0aaf;
				case 56:
					if (!((StoryFlowRootMotionRuntimeState)(value)).hasAnchorSample)
					{
						goto IL_0688;
					}
					num = 21;
					break;
				case 70:
					num13 = ((UnityEngine.Object)(storyFlowRootMotionAsset) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0a69;
				case 8:
					reference40 = ref reference32;
					num24 = ((StoryFlowRootMotionRuntimeState)(value)).anchorSample.sampleTime;
					goto IL_0c51;
				case 41:
					reference40 = ref reference32;
					num24 = 1913848805;
					goto IL_0c51;
				default:
					value = null;
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_07b7;
				case 57:
					reference26 = ref reference9;
					num15 = 0;
					goto IL_0c17;
				case 32:
					num5 = ((StoryFlowRootMotionAsset)(storyFlowRootMotionAsset)).curveDuration;
					goto IL_0a77;
				case 36:
					vector2 = default;
					goto IL_0b03;
				case 22:
					quaternion11 = Quaternion.identity;
					goto IL_0af5;
				case 42:
					reference29.actorPositionAtEvaluate = actorPositionAtEvaluate;
					if (!(UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null))
					{
						reference5 = ref result;
						num = 10;
					}
					else
					{
						reference5 = ref result;
						num = 31;
					}
					break;
				case 76:
					reference38.sampleTime = sampleTime;
					result.expectedSampleTime = num21;
					if (!flag)
					{
						reference34 = ref result;
						num = 43;
					}
					else
					{
						reference34 = ref result;
						num = 69;
					}
					break;
				case 71:
					quaternion7 = quaternion10;
					if (flag)
					{
						vector8 = sample.deltaPosition;
						goto IL_0ae7;
					}
					num = 50;
					break;
				case 2:
					reference17 = ref reference18;
					vector5 = default;
					goto IL_0c7d;
				case 24:
					reference24 = ref reference25;
					num14 = sample.sampleTime;
					goto IL_0bbf;
				case 65:
					if (((StoryFlowRootMotionRuntimeState)(value)).hasAnchorSample)
					{
						num = 4;
						break;
					}
					goto IL_0269;
				case 11:
					quaternion8 = quaternion9;
					if (flag && value != null)
					{
						num = 64;
						break;
					}
					goto IL_04be;
				case 61:
					vector4 = vector9;
					if (value != null)
					{
						num = 65;
						break;
					}
					goto IL_0269;
				case 72:
					obj = ((StoryFlowRootMotionClip)(clip)).rootMotionAsset;
					goto IL_0a5b;
				case 64:
					if (!((StoryFlowRootMotionRuntimeState)(value)).hasAnchorSample)
					{
						goto IL_04be;
					}
					num = 44;
					break;
				case 49:
					reference2 = ref reference3;
					quaternion = value.originRotation;
					goto IL_0ca9;
				case 30:
					reference19 = ref reference20;
					obj2 = ((UnityEngine.Object)(clip)).name;
					goto IL_0b3b;
				case 69:
					reference33 = ref reference34;
					num16 = ExprUtility.Subtract((sample.sampleTime), (num21));
					goto IL_0beb;
				case 6:
					quaternion3 = (Quaternion.Inverse((quaternion7))) * (quaternion8);
					goto IL_0b11;
				case 37:
					sourceEndTime = num20;
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						num = 40;
						break;
					}
					num11 = 1913848805;
					goto IL_0aa1;
				case 16:
					reference28 = ref reference11;
					vector6 = ((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).position;
					goto IL_0d2d;
				case 21:
					vector7 = ((StoryFlowRootMotionRuntimeState)(value)).anchorSample.deltaPosition;
					goto IL_0acb;
				case 45:
					num6 = num19;
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						num = 77;
						break;
					}
					num2 = 1913848805;
					goto IL_0a93;
				case 48:
					reference35.targetPosition = targetPosition;
					if (!targetState.hasRotation)
					{
						reference23 = ref result;
						num = 63;
					}
					else
					{
						reference23 = ref result;
						num = 78;
					}
					break;
				case 50:
					vector8 = default;
					goto IL_0ae7;
				case 53:
					num17 = Mathf.Clamp01((localTime / num18));
					goto IL_0aaf;
				case 25:
					vector7 = default;
					goto IL_0acb;
				case 35:
					reference30.hasAnchorSample = (byte)hasAnchorSample != 0;
					reference31 = ref result;
					if (value != null)
					{
						reference32 = ref reference31;
						num = 39;
						break;
					}
					goto IL_0c35;
				case 59:
					reference27.anchorSampleTime = anchorSampleTime;
					result.anchorDeltaPosition = vector4;
					result.anchorDeltaRotation = quaternion7;
					result.sampleDeltaPosition = vector3;
					result.sampleDeltaRotation = quaternion8;
					result.relativeDeltaPosition = relativeDeltaPosition;
					result.relativeDeltaRotation = relativeDeltaRotation;
					if (value == null)
					{
						reference18 = ref result;
						num = 2;
					}
					else
					{
						reference18 = ref result;
						num = 26;
					}
					break;
				case 29:
					reference26 = ref reference9;
					num15 = (((StoryFlowRootMotionRuntimeState)(value)).hasAnchorSample ? 1 : 0);
					goto IL_0c17;
				case 27:
					quaternion6 = Quaternion.identity;
					goto IL_0ad9;
				case 60:
					reference15 = ref reference16;
					num8 = (((StoryFlowRootMotionClip)(clip)).mirror ? 1 : 0);
					goto IL_0b67;
				case 17:
					reference24 = ref reference25;
					num14 = 1913848805;
					goto IL_0bbf;
				case 10:
					reference4 = ref reference5;
					quaternion2 = default;
					goto IL_0d59;
				case 13:
					num13 = 0;
					goto IL_0a69;
				case 74:
					storyFlowRootMotionAsset = (StoryFlowRootMotionAsset)obj3;
					num = ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null) ? 70 : 13);
					break;
				case 63:
					reference22 = ref reference23;
					quaternion5 = default;
					goto IL_0d01;
				case 68:
					clipProgress = num9;
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					num10 = 1913848805;
					goto IL_0abd;
				case 23:
					reference19 = ref reference20;
					obj2 = null;
					goto IL_0b3b;
				case 26:
					reference17 = ref reference18;
					vector5 = value.originPosition;
					goto IL_0c7d;
				case 44:
					vector2 = (vector3) - (vector4);
					goto IL_0b03;
				case 73:
					reference14 = ref reference13;
					num7 = 1913848805;
					goto IL_0b93;
				case 1:
					reference15 = ref reference16;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0b67;
				case 55:
					reference10.targetRotation = targetRotation;
					if (!(UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null))
					{
						reference11 = ref result;
						num = 12;
					}
					else
					{
						reference11 = ref result;
						num = 16;
					}
					break;
				case 20:
					reference8.sampleTimeError = sampleTimeError;
					result.assetCurveDuration = num3;
					result.sourceStartTime = num6;
					result.sourceEndTime = sourceEndTime;
					if (value != null)
					{
						reference9 = ref result;
						num = 29;
					}
					else
					{
						reference9 = ref result;
						num = 57;
					}
					break;
				case 28:
					reference6 = ref reference7;
					vector = default;
					goto IL_0cd5;
				case 18:
					quaternion3 = default;
					goto IL_0b11;
				case 31:
					reference4 = ref reference5;
					quaternion2 = ((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).rotation;
					goto IL_0d59;
				case 66:
					reference2 = ref reference3;
					quaternion = default;
					goto IL_0ca9;
				case 77:
					num2 = ((clip.sourceEndTime > 1913848805) ? clip.sourceEndTime : num3);
					goto IL_0a93;
				case 34:
					{
						reference.actorRotationAtEvaluate = actorRotationAtEvaluate;
						result.submittedTransform = submittedTransform;
						return result;
					}
					IL_0670:
					num = 18;
					break;
					IL_0b93:
					clipStartTime = num7;
					reference21 = ref reference14;
					num = 0;
					break;
					IL_0aa1:
					num12 = num11;
					num = 58;
					break;
					IL_0d59:
					actorRotationAtEvaluate = quaternion2;
					reference = ref reference4;
					num = 34;
					break;
					IL_0b67:
					clipMirror = num8;
					reference12 = ref reference15;
					num = 33;
					break;
					IL_0d2d:
					actorPositionAtEvaluate = vector6;
					reference29 = ref reference28;
					num = 42;
					break;
					IL_0beb:
					sampleTimeError = num16;
					reference8 = ref reference33;
					num = 20;
					break;
					IL_0d01:
					targetRotation = quaternion5;
					reference10 = ref reference22;
					num = 55;
					break;
					IL_0a93:
					num20 = num2;
					num = 37;
					break;
					IL_0acb:
					vector9 = vector7;
					num = 61;
					break;
					IL_0c35:
					reference32 = ref reference31;
					num = 41;
					break;
					IL_0b11:
					quaternion4 = quaternion3;
					num = 9;
					break;
					IL_0b3b:
					clipName = obj2;
					reference36 = ref reference19;
					num = 52;
					break;
					IL_0ca9:
					originRotation = quaternion;
					reference37 = ref reference2;
					num = 3;
					break;
					IL_0a77:
					num22 = num5;
					num = 47;
					break;
					IL_0a5b:
					obj3 = obj;
					num = 74;
					break;
					IL_04be:
					num = 36;
					break;
					IL_0269:
					num = 27;
					break;
					IL_0ad9:
					quaternion10 = quaternion6;
					num = 71;
					break;
					IL_0bbf:
					sampleTime = num14;
					reference38 = ref reference24;
					num = 76;
					break;
					IL_0c7d:
					originPosition = vector5;
					reference39 = ref reference17;
					num = 67;
					break;
					IL_0ae7:
					vector11 = vector8;
					num = 75;
					break;
					IL_0688:
					num = 25;
					break;
					IL_0abd:
					num23 = num10;
					num = 51;
					break;
					IL_0b03:
					vector10 = vector2;
					num = 7;
					break;
					IL_0c17:
					hasAnchorSample = num15;
					reference30 = ref reference26;
					num = 35;
					break;
					IL_0c51:
					anchorSampleTime = num24;
					reference27 = ref reference40;
					num = 59;
					break;
					IL_0a69:
					num4 = num13;
					num = 38;
					break;
					IL_0cd5:
					targetPosition = vector;
					reference35 = ref reference6;
					num = 48;
					break;
					IL_0af5:
					quaternion9 = quaternion11;
					num = 11;
					break;
					IL_0aaf:
					num9 = num17;
					num = 68;
					break;
					IL_07b7:
					num = 15;
					break;
				}
			}
		}

		protected override string GetIconResourceName()
		{
			return "PlayIcon";
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowRootMotionTrack)(this)).ReleaseRootMotionOwner(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		public void RefreshRootMotionForClipLifecycle()
		{
			((StoryFlowSequencerTrackBase)(this)).RequestTrackEvaluation((((Slate.IDirector)(((CutsceneTrack)(this)).root)).currentTime), (((Slate.IDirector)(((CutsceneTrack)(this)).root)).previousTime));
		}

		protected override bool TryBeginTrackEvaluation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null);
				case 2:
					return (byte)(0) != 0;
				}
				num = ((((CutsceneTrack)(this)).root == null) ? 2 : 1);
			}
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			StoryFlowTransitionResolution storyFlowTransitionResolution = ((StoryFlowRootMotionTrack)(this)).EvaluateRootMotion((rootTime), (previousTime));
			((StoryFlowRootMotionTrack)(this)).SubmitRootMotionStartPlacement((rootTime), (previousTime), (storyFlowTransitionResolution));
		}

		private unsafe StoryFlowTransitionResolution EvaluateRootMotion(float rootTime, float previousTime)
		{
			int num = 9;
			StoryFlowRootMotionBoundaryResult storyFlowRootMotionBoundaryResult = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack6 = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack8 = default;
			float num19 = default;
			float num21 = default;
			float num23 = default;
			int num25 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip5 = default;
			float num27 = default;
			float num29 = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = default;
			bool flag = default;
			float num34 = default;
			StoryFlowTransitionResolution storyFlowTransitionResolution = default;
			StoryFlowRootMotionRuntimeState storyFlowRootMotionRuntimeState = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip3 = default;
			ref StoryFlowRootMotionWeightedBlend reference7 = default;
			int num53 = default;
			int num54 = default;
			StoryFlowTransformState storyFlowTransformState3 = default;
			float num33 = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample2 = default;
			ref StoryFlowRootMotionWeightedBlend reference6 = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack3 = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack4 = default;
			float num11 = default;
			float num12 = default;
			float num13 = default;
			int num14 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip2 = default;
			float num15 = default;
			float num16 = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample3 = default;
			StoryFlowTransformState storyFlowTransformState = default;
			StoryFlowTransformState storyFlowTransformState2 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip9 = default;
			float num50 = default;
			float num17 = default;
			float num52 = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample5 = default;
			bool flag3 = default;
			StoryFlowRootMotionWeightedBlend storyFlowRootMotionWeightedBlend = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample6 = default;
			int num32 = default;
			float num47 = default;
			float num45 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip7 = default;
			int num43 = default;
			float num41 = default;
			float num39 = default;
			float num37 = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack12 = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack10 = default;
			ref StoryFlowRootMotionWeightedBlend reference3 = default;
			int num10 = default;
			ref StoryFlowRootMotionWeightedBlend reference2 = default;
			int num9 = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack2 = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			int num5 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			float num6 = default;
			float num7 = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			while (true)
			{
				StoryFlowRootMotionTrack storyFlowRootMotionTrack5;
				StoryFlowRootMotionTrack storyFlowRootMotionTrack7;
				float num18;
				float num20;
				float num22;
				int num24;
				StoryFlowRootMotionClip storyFlowRootMotionClip4;
				float num26;
				float num28;
				StoryFlowRootMotionSample storyFlowRootMotionSample4;
				ref StoryFlowRootMotionWeightedBlend reference5;
				int num35;
				ref StoryFlowRootMotionWeightedBlend reference4;
				int num30;
				int num31;
				StoryFlowRootMotionTrack storyFlowRootMotionTrack9;
				StoryFlowRootMotionTrack storyFlowRootMotionTrack11;
				float num36;
				float num38;
				float num40;
				int num42;
				StoryFlowRootMotionClip storyFlowRootMotionClip6;
				float num44;
				float num46;
				StoryFlowRootMotionSample storyFlowRootMotionSample7;
				switch (num)
				{
				case 20:
					num = ((!StoryFlowRootMotionBoundaryPolicy.TryResolveTarget((IReadOnlyList<StoryFlowRootMotionClip>)(((StoryFlowRootMotionTrack)(this)).GetOrderedRootMotionClips()), (rootTime), (Func<StoryFlowRootMotionClip, StoryFlowRootMotionRuntimeState>)(new Func<StoryFlowRootMotionClip, StoryFlowRootMotionRuntimeState>(GetOrCreateClipRuntimeState)), out *(StoryFlowRootMotionBoundaryResult*)((UIntPtr)(&storyFlowRootMotionBoundaryResult)))) ? 10 : 17);
					break;
				case 19:
					storyFlowRootMotionTrack5 = storyFlowRootMotionTrack6;
					storyFlowRootMotionTrack7 = storyFlowRootMotionTrack8;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					storyFlowRootMotionClip4 = storyFlowRootMotionClip5;
					num26 = num27;
					num28 = num29;
					storyFlowRootMotionSample4 = default;
					goto IL_080b;
				default:
					((StoryFlowRootMotionTrack)(this)).EnsureTimelineOriginState();
					storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
					flag = rootTime < ExprUtility.Subtract((storyFlowTrackEvaluationSignals.effectivePreviousTime), (240918158));
					num34 = rootTime - storyFlowTrackEvaluationSignals.effectivePreviousTime;
					storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (!((StoryFlowTransitionMode)((int)storyFlowTransitionResolution.mode)).IsContinuous())
					{
						num = 15;
						break;
					}
					goto IL_052d;
				case 18:
					storyFlowRootMotionRuntimeState = ((StoryFlowRootMotionTrack)(this)).GetOrCreateClipRuntimeState((StoryFlowRootMotionClip)(storyFlowRootMotionClip3));
					if (!((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).hasAnchorSample)
					{
						num = 21;
						break;
					}
					goto IL_04b8;
				case 2:
					((StoryFlowRootMotionWeightedBlend*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference7)))->Accumulate((((byte)num53)) != 0, (((byte)num54)) != 0, (storyFlowTransformState3), (num33));
					((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).CommitSample((storyFlowRootMotionSample2), (storyFlowTransformState3));
					goto IL_018a;
				case 14:
					if (!(UnityEngine.Object)(((StoryFlowRootMotionClip)(storyFlowRootMotionClip3)).rootMotionAsset) == (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					goto IL_018a;
				case 10:
					_debugSnapshot = ((StoryFlowRootMotionTrack)(this)).CreateDebugSnapshot((rootTime), (storyFlowTrackEvaluationSignals.effectivePreviousTime), (num34), ((flag ? ((byte)1) : ((byte)0))) != 0, (StoryFlowRootMotionClip)(null), (1913848805), (1913848805), (default), (default), (StoryFlowTransformState.Invalid), (((byte)(0))) != 0);
					((StoryFlowRootMotionTrack)(this)).ReleaseRootMotionOwner((((byte)(1))) != 0);
					return storyFlowTransitionResolution;
				case 16:
					reference5 = ref reference6;
					num35 = (storyFlowTransformState3.hasPosition ? 1 : 0);
					goto IL_0731;
				case 6:
					storyFlowRootMotionTrack3._debugSnapshot = ((StoryFlowRootMotionTrack)(storyFlowRootMotionTrack4)).CreateDebugSnapshot((num11), (num12), (num13), (((byte)num14)) != 0, (StoryFlowRootMotionClip)(storyFlowRootMotionClip2), (num15), (num16), (storyFlowRootMotionSample3), (storyFlowTransformState), (storyFlowTransformState2), (((byte)(0))) != 0);
					num = ((!storyFlowTransformState2.isValid) ? 23 : 12);
					break;
				case 23:
					((StoryFlowRootMotionTrack)(this)).ReleaseRootMotionOwner((((byte)(1))) != 0);
					return storyFlowTransitionResolution;
				case 7:
					storyFlowTransformState3 = ((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).ResolveSample((storyFlowRootMotionSample2));
					storyFlowRootMotionClip9 = storyFlowRootMotionClip3;
					num50 = num17;
					num52 = num33;
					storyFlowRootMotionSample5 = storyFlowRootMotionSample2;
					storyFlowTransformState = storyFlowTransformState3;
					flag3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (storyFlowRootMotionSample2.hasPosition)
					{
						reference6 = ref storyFlowRootMotionWeightedBlend;
						num = 16;
					}
					else
					{
						reference6 = ref storyFlowRootMotionWeightedBlend;
						num = 27;
					}
					break;
				case 21:
					if (((StoryFlowRootMotionClip)(storyFlowRootMotionClip3)).TrySampleRootMotionAnchor(out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample6))))
					{
						num = 8;
						break;
					}
					goto IL_04b8;
				case 29:
					storyFlowRootMotionWeightedBlend = StoryFlowRootMotionWeightedBlend.Create();
					storyFlowRootMotionClip9 = null;
					num50 = 1913848805;
					num52 = 1913848805;
					storyFlowRootMotionSample5 = default;
					storyFlowTransformState = StoryFlowTransformState.Invalid;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num32 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04c4;
				case 5:
				{
					((StoryFlowRootMotionTrack)(this)).ReleaseStaleRuntimeStates();
					storyFlowTransformState2 = ((StoryFlowRootMotionWeightedBlend*)((nint)(&storyFlowRootMotionWeightedBlend)))->Resolve();
					float effectivePreviousTime2 = storyFlowTrackEvaluationSignals.effectivePreviousTime;
					float num55 = num34;
					bool flag4 = flag;
					StoryFlowRootMotionClip storyFlowRootMotionClip10 = storyFlowRootMotionClip9;
					float num56 = num50;
					float num57 = num52;
					if (!flag3)
					{
						num47 = num57;
						num45 = num56;
						storyFlowRootMotionClip7 = storyFlowRootMotionClip10;
						num43 = (flag4 ? 1 : 0);
						num41 = num55;
						num39 = effectivePreviousTime2;
						num37 = rootTime;
						storyFlowRootMotionTrack12 = this;
						storyFlowRootMotionTrack10 = this;
						num = 26;
					}
					else
					{
						num47 = num57;
						num45 = num56;
						storyFlowRootMotionClip7 = storyFlowRootMotionClip10;
						num43 = (flag4 ? 1 : 0);
						num41 = num55;
						num39 = effectivePreviousTime2;
						num37 = rootTime;
						storyFlowRootMotionTrack12 = this;
						storyFlowRootMotionTrack10 = this;
						num = 0;
					}
					break;
				}
				case 1:
					reference4 = ref reference3;
					num30 = num10;
					num31 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0761;
				case 15:
					((StoryFlowRootMotionTrack)(this)).RebuildRuntimeStatesForTimelineSeek((rootTime));
					goto IL_052d;
				case 3:
					_lastEvaluatedRootTime = rootTime;
					((StoryFlowRootMotionTrack)(this)).CollectActiveClips((rootTime), (List<StoryFlowRootMotionClip>)(_activeClips));
					num = ((_activeClips.Count <= 0) ? 20 : 29);
					break;
				case 12:
				{
					((StoryFlowRootMotionTrack)(this)).SubmitRootMotionState((rootTime), (storyFlowTrackEvaluationSignals.effectivePreviousTime), (storyFlowTransitionResolution), (storyFlowTransformState2));
					float effectivePreviousTime = storyFlowTrackEvaluationSignals.effectivePreviousTime;
					float num48 = num34;
					bool flag2 = flag;
					StoryFlowRootMotionClip storyFlowRootMotionClip8 = storyFlowRootMotionClip9;
					float num49 = num50;
					float num51 = num52;
					if (!flag3)
					{
						num29 = num51;
						num27 = num49;
						storyFlowRootMotionClip5 = storyFlowRootMotionClip8;
						num25 = (flag2 ? 1 : 0);
						num23 = num48;
						num21 = effectivePreviousTime;
						num19 = rootTime;
						storyFlowRootMotionTrack8 = this;
						storyFlowRootMotionTrack6 = this;
						num = 19;
					}
					else
					{
						num29 = num51;
						num27 = num49;
						storyFlowRootMotionClip5 = storyFlowRootMotionClip8;
						num25 = (flag2 ? 1 : 0);
						num23 = num48;
						num21 = effectivePreviousTime;
						num19 = rootTime;
						storyFlowRootMotionTrack8 = this;
						storyFlowRootMotionTrack6 = this;
						num = 25;
					}
					break;
				}
				case 4:
					num = ((num32 < _activeClips.Count) ? 11 : 5);
					break;
				case 26:
					storyFlowRootMotionTrack9 = storyFlowRootMotionTrack10;
					storyFlowRootMotionTrack11 = storyFlowRootMotionTrack12;
					num36 = num37;
					num38 = num39;
					num40 = num41;
					num42 = num43;
					storyFlowRootMotionClip6 = storyFlowRootMotionClip7;
					num44 = num45;
					num46 = num47;
					storyFlowRootMotionSample7 = default;
					goto IL_07af;
				case 0:
					storyFlowRootMotionTrack9 = storyFlowRootMotionTrack10;
					storyFlowRootMotionTrack11 = storyFlowRootMotionTrack12;
					num36 = num37;
					num38 = num39;
					num40 = num41;
					num42 = num43;
					storyFlowRootMotionClip6 = storyFlowRootMotionClip7;
					num44 = num45;
					num46 = num47;
					storyFlowRootMotionSample7 = storyFlowRootMotionSample5;
					goto IL_07af;
				case 8:
					((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).SetAnchorSample((storyFlowRootMotionSample6));
					goto IL_04b8;
				case 27:
					reference5 = ref reference6;
					num35 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0731;
				case 17:
					_debugSnapshot = ((StoryFlowRootMotionTrack)(this)).CreateDebugSnapshot((rootTime), (storyFlowTrackEvaluationSignals.effectivePreviousTime), (num34), ((flag ? ((byte)1) : ((byte)0))) != 0, (StoryFlowRootMotionClip)(storyFlowRootMotionBoundaryResult.clip), (storyFlowRootMotionBoundaryResult.localTime), (1908845755), (storyFlowRootMotionBoundaryResult.sample), (storyFlowRootMotionBoundaryResult.sampledState), (storyFlowRootMotionBoundaryResult.sampledState), (((byte)(0))) != 0);
					((StoryFlowRootMotionTrack)(this)).SubmitRootMotionState((rootTime), (storyFlowTrackEvaluationSignals.effectivePreviousTime), (storyFlowTransitionResolution), (storyFlowRootMotionBoundaryResult.sampledState));
					_debugSnapshot = ((StoryFlowRootMotionTrack)(this)).CreateDebugSnapshot((rootTime), (storyFlowTrackEvaluationSignals.effectivePreviousTime), (num34), ((flag ? ((byte)1) : ((byte)0))) != 0, (StoryFlowRootMotionClip)(storyFlowRootMotionBoundaryResult.clip), (storyFlowRootMotionBoundaryResult.localTime), (1908845755), (storyFlowRootMotionBoundaryResult.sample), (storyFlowRootMotionBoundaryResult.sampledState), (storyFlowRootMotionBoundaryResult.sampledState), (((byte)(1))) != 0);
					return storyFlowTransitionResolution;
				case 11:
					storyFlowRootMotionClip3 = _activeClips[num32];
					num17 = Mathf.Clamp((ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(storyFlowRootMotionClip3)).startTime))), (1913848805), (((Slate.ActionClip)(storyFlowRootMotionClip3)).length));
					num33 = ((StoryFlowActorActionClipBase)(storyFlowRootMotionClip3)).EvaluateFadeWeight((num17));
					if (!(num33 <= 1913848805))
					{
						num = 14;
						break;
					}
					goto IL_018a;
				case 30:
					num32 = ExprUtility.Add((num32), (1));
					goto IL_04c4;
				case 24:
					reference4 = ref reference3;
					num30 = num10;
					num31 = (storyFlowTransformState3.hasRotation ? 1 : 0);
					goto IL_0761;
				case 25:
					storyFlowRootMotionTrack5 = storyFlowRootMotionTrack6;
					storyFlowRootMotionTrack7 = storyFlowRootMotionTrack8;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = num25;
					storyFlowRootMotionClip4 = storyFlowRootMotionClip5;
					num26 = num27;
					num28 = num29;
					storyFlowRootMotionSample4 = storyFlowRootMotionSample5;
					goto IL_080b;
				case 28:
					if (((StoryFlowRootMotionClip)(storyFlowRootMotionClip3)).TrySampleRootMotion((num17), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample2))))
					{
						num = 18;
						break;
					}
					goto IL_018a;
				case 13:
				{
					ref StoryFlowRootMotionWeightedBlend reference = ref reference2;
					int num8 = num9;
					if (storyFlowRootMotionSample2.hasRotation)
					{
						num10 = num8;
						reference3 = ref reference;
						num = 24;
					}
					else
					{
						num10 = num8;
						reference3 = ref reference;
						num = 1;
					}
					break;
				}
				case 22:
					{
						storyFlowRootMotionTrack._debugSnapshot = ((StoryFlowRootMotionTrack)(storyFlowRootMotionTrack2)).CreateDebugSnapshot((num2), (num3), (num4), (((byte)num5)) != 0, (StoryFlowRootMotionClip)(storyFlowRootMotionClip), (num6), (num7), (storyFlowRootMotionSample), (storyFlowTransformState), (storyFlowTransformState2), (((byte)(1))) != 0);
						return storyFlowTransitionResolution;
					}
					IL_052d:
					num = 3;
					break;
					IL_07af:
					storyFlowRootMotionSample3 = storyFlowRootMotionSample7;
					num16 = num46;
					num15 = num44;
					storyFlowRootMotionClip2 = storyFlowRootMotionClip6;
					num14 = num42;
					num13 = num40;
					num12 = num38;
					num11 = num36;
					storyFlowRootMotionTrack4 = storyFlowRootMotionTrack11;
					storyFlowRootMotionTrack3 = storyFlowRootMotionTrack9;
					num = 6;
					break;
					IL_0731:
					num9 = num35;
					reference2 = ref reference5;
					num = 13;
					break;
					IL_0761:
					num54 = num31;
					num53 = num30;
					reference7 = ref reference4;
					num = 2;
					break;
					IL_018a:
					num = 30;
					break;
					IL_04c4:
					num = 4;
					break;
					IL_080b:
					storyFlowRootMotionSample = storyFlowRootMotionSample4;
					num7 = num28;
					num6 = num26;
					storyFlowRootMotionClip = storyFlowRootMotionClip4;
					num5 = num24;
					num4 = num22;
					num3 = num20;
					num2 = num18;
					storyFlowRootMotionTrack2 = storyFlowRootMotionTrack7;
					storyFlowRootMotionTrack = storyFlowRootMotionTrack5;
					num = 22;
					break;
					IL_04b8:
					num = 7;
					break;
				}
			}
		}

		private unsafe void SubmitRootMotionStartPlacement(float rootTime, float previousTime, StoryFlowTransitionResolution transition)
		{
			int num = 1;
			StoryFlowRootMotionAsset storyFlowRootMotionAsset = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((StoryFlowRootMotionTrack)(this)).TryResolveStartPlacementClaim((rootTime), out *(StoryFlowRootMotionAsset*)((UIntPtr)(&storyFlowRootMotionAsset)), out *(StoryFlowRootMotionClip*)((UIntPtr)(&storyFlowRootMotionClip))) ? 2 : 3);
					break;
				case 3:
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).ClearRootMotionStartPlacement((this));
					return;
				default:
					storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 2:
				{
					StoryFlowTransformState anchorState = StoryFlowTransformState.PositionRotation((storyFlowRootMotionAsset.startPosition), (storyFlowRootMotionAsset.startRotation));
					StoryFlowFrameSourceId sourceId = ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0));
					StoryFlowPlacementBranchKey branchKey = StoryFlowMotionWarpKeyFactory.CreatePlacementBranchKey((0), (StoryFlowSequencer.StoryFlowPlacementPreset)(null), (sourceId.producerId), (ExprUtility.Multiply((-1691519837), (0))));
					StoryFlowTransformSourceKey sourceKey = StoryFlowMotionWarpKeyFactory.CreateTransformSourceKey((StoryFlowTransformSourceCategory)(2), (0), (sourceId.producerId));
					StoryFlowTransformSourceInfo sourceInfo = new StoryFlowTransformSourceInfo((StoryFlowTransformSourceCategory)2, ((CutsceneTrack)(this)).name, this, sourceKey);
					StoryFlowPlacementBranchAnchor anchor = new StoryFlowPlacementBranchAnchor(branchKey, anchorState, rootTime, rootTime - ((Slate.ActionClip)(storyFlowRootMotionClip)).startTime, 1908845755, 1913848805, sourceInfo);
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitRootMotionStartPlacement((new StoryFlowRootMotionStartPlacement(anchor, sourceId, sourceInfo, transition.mode, transition.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve, (StoryFlowTransformLifecyclePolicy)ExprUtility.Multiply((-1691519837), (0)), rootTime, previousTime)), (this));
					return;
				}
				}
			}
		}

		private bool TryResolveStartPlacementClaim(float rootTime, out StoryFlowRootMotionAsset startAsset, out StoryFlowRootMotionClip sourceClip)
		{
			int num = 1;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			int num2 = default;
			List<StoryFlowRootMotionClip> list = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					startAsset = ((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).rootMotionAsset;
					sourceClip = storyFlowRootMotionClip;
					return (byte)(1) != 0;
				case 2:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0187;
				case 8:
					storyFlowRootMotionClip = list[num2];
					if (!(UnityEngine.Object)(storyFlowRootMotionClip) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0192;
				case 0:
					if (!(rootTime < ((Slate.ActionClip)(storyFlowRootMotionClip)).startTime))
					{
						num = 4;
						break;
					}
					goto IL_0192;
				case 11:
					if (!(UnityEngine.Object)(((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).rootMotionAsset) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0192;
				case 4:
					if (!(rootTime > ((Slate.ActionClip)(storyFlowRootMotionClip)).endTime))
					{
						num = 9;
						break;
					}
					goto IL_0192;
				case 7:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 6 : 8);
					break;
				case 3:
					return (byte)(0) != 0;
				case 10:
					num2 = list.Count - (1);
					goto IL_0187;
				case 5:
					if (((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).useStartTransform)
					{
						num = 0;
						break;
					}
					goto IL_0192;
				default:
					startAsset = null;
					sourceClip = null;
					list = ((StoryFlowRootMotionTrack)(this)).GetOrderedRootMotionClips();
					num = ((list == null) ? 3 : 10);
					break;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_0187:
					num = 7;
					break;
					IL_0192:
					num = 2;
					break;
				}
			}
		}

		private void SubmitRootMotionState(float rootTime, float previousRootTime, StoryFlowTransitionResolution transition, StoryFlowTransformState targetState)
		{
			int num = 3;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowTransformState storyFlowTransformState = default;
			while (true)
			{
				StoryFlowTransformState storyFlowTransformState2;
				switch (num)
				{
				case 2:
					if (!targetState.isValid)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (!_hasTimelineOriginState)
					{
						num = 4;
						break;
					}
					storyFlowTransformState2 = _timelineOriginState;
					goto IL_0088;
				case 4:
					storyFlowTransformState2 = StoryFlowTransformState.Invalid;
					goto IL_0088;
				default:
					storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					{
						StoryFlowTransformState originState = storyFlowTransformState;
						StoryFlowMotionSubmission storyFlowMotionSubmission = new StoryFlowMotionSubmission(StoryFlowCharacterManager.GetRegisteredCharacterId((GameObject)(((CutsceneTrack)(this)).actor)), ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((ExprUtility.Multiply((-1691519837), (0)))), rootTime, previousRootTime, transition.mode, targetState, originState, ((StoryFlowRootMotionTrack)(this)).GetOrCreateRootMotionDeltaProviderSnapshot(), (StoryFlowTransformLifecyclePolicy)ExprUtility.Multiply((-1691519837), (0)), ((StoryFlowRootMotionTrack)(this)).CreateRootMotionSourceInfo(), transition.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve);
						((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitMotion((storyFlowMotionSubmission), (this));
						return;
					}
					IL_0088:
					storyFlowTransformState = storyFlowTransformState2;
					num = 1;
					break;
				}
			}
		}

		private void ReleaseRootMotionOwner(bool clearOrigins)
		{
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
						goto __obf_state_398_default;
			__obf_state_398_0:
				_hasStableTimelineOriginState = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_stableTimelineOriginState = StoryFlowTransformState.Invalid;
				goto IL_00c8;
			__obf_state_398_1:
				_lastEvaluatedRootTime = -1957450635;
				_rootMotionDeltaProviderSnapshot = null;
				goto IL_00fa;
			__obf_state_398_5:
				{
					bool flag = StoryFlowTimelinePlaybackPolicy.IsScrubbing((StoryFlowTimelineGuiInteractionKind)((int)StoryFlowTransitionIntentCenter.ResolveGuiInteractionKind()));
					_clipRuntimeStates.Clear();
					((StoryFlowTrackSamplingState)(_samplingState)).Reset();
					_hasTimelineOriginState = (byte)(0) != 0;
					_timelineOriginState = StoryFlowTransformState.Invalid;
					if (!flag)
					{
						goto __obf_state_398_0;
					}
					goto IL_00c8;
				}
			__obf_state_398_3:
				storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
				if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_398_2;
				}
				return;
			__obf_state_398_2:
				((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).ReleaseOwner((this));
				return;
			__obf_state_398_default:
				{
					((StoryFlowSequencerTrackBase)(this)).UnsubscribePreviewInput();
					if (clearOrigins)
					{
						goto __obf_state_398_5;
					}
					goto IL_00fa;
				}
			IL_00fa:
				goto __obf_state_398_3;
			IL_00c8:
				goto __obf_state_398_1;


		}

		private void CollectActiveClips(float rootTime, List<StoryFlowRootMotionClip> results)
		{
			int num2 = default;
			List<StoryFlowRootMotionClip> list = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
						goto __obf_state_399_default;
			__obf_state_399_3:
				if (num2 >= list.Count)
				{
					return;
				}
				goto __obf_state_399_4;
			__obf_state_399_default:
				results.Clear();
				list = ((StoryFlowRootMotionTrack)(this)).GetOrderedRootMotionClips();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c1;
			__obf_state_399_5:
				num2 += 1;
				goto IL_00c1;
			__obf_state_399_4:
				storyFlowRootMotionClip = list[num2];
				if (rootTime >= ((Slate.ActionClip)(storyFlowRootMotionClip)).startTime)
				{
					goto __obf_state_399_2;
				}
				goto IL_007d;
			__obf_state_399_1:
				results.Add(storyFlowRootMotionClip);
				goto IL_007d;
			__obf_state_399_2:
				{
					if (rootTime < ((Slate.ActionClip)(storyFlowRootMotionClip)).endTime)
					{
						goto __obf_state_399_1;
					}
					goto IL_007d;
				}
			IL_00c1:
				goto __obf_state_399_3;
			IL_007d:
				goto __obf_state_399_5;


		}

		private StoryFlowRootMotionDeltaProvider GetOrCreateRootMotionDeltaProviderSnapshot()
		{
			int num = 0;
			List<StoryFlowRootMotionClip> list = default;
			StoryFlowMirrorFlipAxis storyFlowMirrorFlipAxis = default;
			int num2 = default;
			StoryFlowRootMotionClipSnapshot[] array = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = ((StoryFlowRootMotionTrack)(this)).GetOrderedRootMotionClips();
					storyFlowMirrorFlipAxis = ((StoryFlowRootMotionTrack)(this)).ResolveRootMotionMirrorFlipAxis((IReadOnlyList<StoryFlowRootMotionClip>)(list));
					num = ((!StoryFlowRootMotionTrack.SnapshotMatchesClips((StoryFlowRootMotionDeltaProvider)(_rootMotionDeltaProviderSnapshot), (IReadOnlyList<StoryFlowRootMotionClip>)(list), (StoryFlowMirrorFlipAxis)((int)storyFlowMirrorFlipAxis))) ? 4 : 2);
					break;
				case 3:
				{
					StoryFlowRootMotionClip storyFlowRootMotionClip = list[num2];
					array[num2] = new StoryFlowRootMotionClipSnapshot(((Slate.ActionClip)(storyFlowRootMotionClip)).startTime, ((Slate.ActionClip)(storyFlowRootMotionClip)).length, storyFlowRootMotionClip.sourceStartTime, ((Slate.ActionClip)(storyFlowRootMotionClip)).blendIn, ((Slate.ActionClip)(storyFlowRootMotionClip)).blendOut, ((StoryFlowActorActionClipBase)(storyFlowRootMotionClip)).blendInCurve, ((StoryFlowActorActionClipBase)(storyFlowRootMotionClip)).blendOutCurve, ((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).rootMotionAsset, ((StoryFlowSourceSampledActorActionClip)(storyFlowRootMotionClip)).sourcePlaybackMode, ((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).mirror, storyFlowMirrorFlipAxis);
					num2 += 1;
					goto IL_0112;
				}
				case 2:
					return _rootMotionDeltaProviderSnapshot;
				case 4:
					array = new StoryFlowRootMotionClipSnapshot[list.Count];
					num2 = 0;
					goto IL_0112;
				case 1:
					num = ((num2 < list.Count) ? 3 : 5);
					break;
				case 5:
					{
						_rootMotionDeltaProviderSnapshot = new StoryFlowRootMotionDeltaProvider(array, ((StoryFlowRootMotionTrack)(this)).CreateRootMotionSourceInfo());
						return _rootMotionDeltaProviderSnapshot;
					}
					IL_0112:
					num = 1;
					break;
				}
			}
		}

		private StoryFlowMirrorFlipAxis ResolveRootMotionMirrorFlipAxis(IReadOnlyList<StoryFlowRootMotionClip> orderedClips)
		{
			int num = 14;
			int num2 = default;
			StoryFlowMirrorTable storyFlowMirrorTable = default;
			object obj2 = default;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			bool flag = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (!_hasLoggedMirrorTableMissing)
					{
						num = 13;
						break;
					}
					goto IL_01be;
				case 11:
					num2 += 1;
					goto IL_006d;
				case 10:
					if (num2 >= orderedClips.Count)
					{
						goto IL_01a3;
					}
					num = 8;
					break;
				case 9:
					storyFlowMirrorTable = (StoryFlowMirrorTable)obj2;
					num = ((!(UnityEngine.Object)(storyFlowMirrorTable) == (UnityEngine.Object)(null)) ? 7 : 3);
					break;
				case 8:
					if ((UnityEngine.Object)(orderedClips[num2]) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_020f;
				case 6:
				{
					StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig2 = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
					if ((object)storyFlowCharacterPerformConfig2 == null)
					{
						storyFlowCharacterPerformConfig = storyFlowCharacterPerformConfig2;
						num = 12;
					}
					else
					{
						storyFlowCharacterPerformConfig = storyFlowCharacterPerformConfig2;
						num = 0;
					}
					break;
				}
				case 13:
					_hasLoggedMirrorTableMissing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlowRootMotionTrack] "), (string)(((CutsceneTrack)(this)).name), (string)(" 有 Clip 勾选了镜像，但角色表现总配置或其动画镜像表缺失，镜像轴取默认 "), (StoryFlowMirrorFlipAxis)(0), (string)("。"))), (UnityEngine.Object)(null));
					goto IL_01be;
				default:
					flag = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006d;
				case 12:
					obj = null;
					goto IL_0234;
				case 5:
					return (StoryFlowMirrorFlipAxis)(0);
				case 0:
					obj = storyFlowCharacterPerformConfig.mirrorTable;
					goto IL_0234;
				case 1:
					return (StoryFlowMirrorFlipAxis)(0);
				case 2:
					if (((StoryFlowRootMotionClip)(orderedClips[num2])).mirror)
					{
						num = 4;
						break;
					}
					goto IL_020f;
				case 4:
					flag = (byte)(1) != 0;
					goto IL_01a3;
				case 7:
					{
						return storyFlowMirrorTable.rootMotionFlipAxis;
					}
					IL_0234:
					obj2 = obj;
					num = 9;
					break;
					IL_01a3:
					num = ((!flag) ? 5 : 6);
					break;
					IL_01be:
					num = 1;
					break;
					IL_020f:
					num = 11;
					break;
					IL_006d:
					num = 10;
					break;
				}
			}
		}

		private unsafe static bool SnapshotMatchesClips(StoryFlowRootMotionDeltaProvider snapshot, IReadOnlyList<StoryFlowRootMotionClip> orderedClips, StoryFlowMirrorFlipAxis mirrorFlipAxis)
		{
			int num;
			if (snapshot != null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_003f;
			IL_003f:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004f;
				case 3:
					storyFlowRootMotionClip = orderedClips[num2];
					if (!(UnityEngine.Object)(storyFlowRootMotionClip) == (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_019f;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004f;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if (((StoryFlowRootMotionClipSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((StoryFlowRootMotionDeltaProvider)(snapshot)).GetClip((num2)))))->MatchesConfiguration((((Slate.ActionClip)(storyFlowRootMotionClip)).startTime), (((Slate.ActionClip)(storyFlowRootMotionClip)).length), (storyFlowRootMotionClip.sourceStartTime), (((Slate.ActionClip)(storyFlowRootMotionClip)).blendIn), (((Slate.ActionClip)(storyFlowRootMotionClip)).blendOut), (AnimationCurve)(((StoryFlowActorActionClipBase)(storyFlowRootMotionClip)).blendInCurve), (AnimationCurve)(((StoryFlowActorActionClipBase)(storyFlowRootMotionClip)).blendOutCurve), (StoryFlowRootMotionAsset)(((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).rootMotionAsset), (StoryFlowSourcePlaybackMode)((int)((StoryFlowSourceSampledActorActionClip)(storyFlowRootMotionClip)).sourcePlaybackMode), ((((StoryFlowRootMotionClip)(storyFlowRootMotionClip)).mirror ? ((byte)1) : ((byte)0))) != 0, (StoryFlowMirrorFlipAxis)((int)mirrorFlipAxis)))
					{
						num = 1;
						continue;
					}
					goto IL_019f;
				case 0:
					num = ((num2 >= orderedClips.Count) ? 7 : 3);
					continue;
				case 7:
					{
						return (byte)(1) != 0;
					}
					IL_019f:
					num = 8;
					continue;
					IL_004f:
					num = 0;
					continue;
				}
				if (((StoryFlowRootMotionDeltaProvider)(snapshot)).clipCount == orderedClips.Count)
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_003f;
		}

		private StoryFlowRootMotionRuntimeState GetOrCreateClipRuntimeState(StoryFlowRootMotionClip clip)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (_clipRuntimeStates.TryGetValue(clip, out var storyFlowRootMotionRuntimeState))
					{
						return storyFlowRootMotionRuntimeState;
					}
					break;
				}
				case 1:
				{
					((StoryFlowRootMotionTrack)(this)).EnsureTimelineOriginState();
					StoryFlowRootMotionRuntimeState storyFlowRootMotionRuntimeState = ((StoryFlowRootMotionTrack)(this)).CreateClipRuntimeState((StoryFlowRootMotionClip)(clip), (((StoryFlowRootMotionTrack)(this)).ResolveTimelineTargetFromCurrentStates((((Slate.ActionClip)(clip)).startTime), (IReadOnlyList<StoryFlowRootMotionClip>)(((StoryFlowRootMotionTrack)(this)).GetOrderedRootMotionClips()))));
					_clipRuntimeStates[clip] = storyFlowRootMotionRuntimeState;
					return storyFlowRootMotionRuntimeState;
				}
				}
				num = 1;
			}
		}

		private List<StoryFlowRootMotionClip> GetOrderedRootMotionClips()
		{
			int num = 1;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack = default;
			List<StoryFlowRootMotionClip> list = default;
			Func<StoryFlowRootMotionClip, bool> func = default;
			while (true)
			{
				StoryFlowRootMotionTrack storyFlowRootMotionTrack2;
				List<StoryFlowRootMotionClip> list2;
				Func<StoryFlowRootMotionClip, bool> func2;
				switch (num)
				{
				case 0:
					storyFlowRootMotionTrack2 = storyFlowRootMotionTrack;
					list2 = list;
					func2 = (<>c.<>9__38_0 = (StoryFlowRootMotionClip clip) => (UnityEngine.Object)(((StoryFlowRootMotionClip)(clip)).rootMotionAsset) != (UnityEngine.Object)(null));
					goto IL_005a;
				default:
					storyFlowRootMotionTrack2 = this;
					list2 = _orderedRootMotionClips;
					func2 = <>c.<>9__38_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						storyFlowRootMotionTrack = storyFlowRootMotionTrack2;
						num = 0;
						break;
					}
					goto IL_005a;
				case 2:
					{
						((StoryFlowSequencerTrackBase)(storyFlowRootMotionTrack)).CollectBlendedClips<StoryFlowRootMotionClip>((List<StoryFlowRootMotionClip>)(list), (Func<StoryFlowRootMotionClip, bool>)(func));
						return _orderedRootMotionClips;
					}
					IL_005a:
					func = func2;
					list = list2;
					storyFlowRootMotionTrack = storyFlowRootMotionTrack2;
					num = 2;
					break;
				}
			}
		}

		private void EnsureTimelineOriginState()
		{
			int num = 2;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack3 = default;
			StoryFlowRootMotionTrack storyFlowRootMotionTrack = default;
			StoryFlowTransformState timelineOriginState = default;
			while (true)
			{
				StoryFlowRootMotionTrack storyFlowRootMotionTrack2;
				StoryFlowTransformState storyFlowTransformState;
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(((CutsceneTrack)(this)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 4:
					storyFlowRootMotionTrack2 = storyFlowRootMotionTrack3;
					storyFlowTransformState = ((StoryFlowRootMotionTrack)(this)).ResolveCurrentStateAnchor();
					goto IL_0138;
				case 5:
					if (!_hasStableTimelineOriginState)
					{
						storyFlowRootMotionTrack3 = this;
						num = 4;
					}
					else
					{
						storyFlowRootMotionTrack3 = this;
						num = 3;
					}
					break;
				case 3:
					storyFlowRootMotionTrack2 = storyFlowRootMotionTrack3;
					storyFlowTransformState = _stableTimelineOriginState;
					goto IL_0138;
				case 6:
					storyFlowRootMotionTrack._timelineOriginState = timelineOriginState;
					_hasTimelineOriginState = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (!_hasStableTimelineOriginState)
					{
						num = 7;
						break;
					}
					return;
				default:
					if (_hasTimelineOriginState)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					_stableTimelineOriginState = _timelineOriginState;
					_hasStableTimelineOriginState = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 7:
					{
						if (_timelineOriginState.isValid)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_0138:
					timelineOriginState = storyFlowTransformState;
					storyFlowRootMotionTrack = storyFlowRootMotionTrack2;
					num = 6;
					break;
				}
			}
		}

		private unsafe StoryFlowTransformState ResolveCurrentStateAnchor()
		{
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowTransformContinuationState storyFlowTransformContinuationState = default;
			StoryFlowTransformState result = default;
			StoryFlowTransformState result2 = default;
						goto __obf_state_400_default;
			__obf_state_400_default:
				storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
				if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_400_4;
				}
				goto IL_0046;
			__obf_state_400_4:
				if (((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).TryGetTransformContinuationState(out *(StoryFlowTransformContinuationState*)((UIntPtr)(&storyFlowTransformContinuationState))))
				{
					goto __obf_state_400_5;
				}
				goto IL_0097;
			__obf_state_400_2:
				if (result.isValid)
				{
					return result;
				}
				goto IL_0046;
			__obf_state_400_5:
				if (((StoryFlowRootMotionTrack)(this)).TryResolveOwnContinuationOrigin((storyFlowTransformContinuationState), out *(StoryFlowTransformState*)((UIntPtr)(&result2))))
				{
					return result2;
				}
				goto IL_0097;
			__obf_state_400_0:
				if (((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).TryGetCurrentTransformState(out *(StoryFlowTransformState*)((UIntPtr)(&result))))
				{
					goto __obf_state_400_2;
				}
				goto IL_0046;
			__obf_state_400_3:
				{
					return StoryFlowTransformState.PositionRotation((((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).position), (((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).rotation));
				}
			IL_0046:
				goto __obf_state_400_3;
			IL_0097:
				goto __obf_state_400_0;


		}

		private unsafe bool TryResolveOwnContinuationOrigin(StoryFlowTransformContinuationState continuationState, out StoryFlowTransformState originState)
		{
			int num = 6;
			StoryFlowTransformRunIdentity runIdentity = default;
			Vector3 vector = default;
			bool hasRotation = default;
			StoryFlowTransformState finalState = default;
			Quaternion rotation = default;
			bool hasPosition = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((StoryFlowTransformRunIdentity*)((nint)(&runIdentity)))->isValid)
					{
						num = 10;
						break;
					}
					goto IL_00fb;
				default:
					originState = StoryFlowTransformState.Invalid;
					runIdentity = continuationState.sourceInfo.runIdentity;
					if (continuationState.isValid)
					{
						num = 11;
						break;
					}
					goto IL_00fb;
				case 9:
					num = ((!continuationState.sourceOriginState.isValid) ? 3 : 12);
					break;
				case 1:
					return (byte)(0) != 0;
				case 8:
					if (continuationState.hasAccumulatedRotationDelta)
					{
						num = 5;
						break;
					}
					goto IL_0182;
				case 4:
					vector = (vector) - (continuationState.accumulatedPositionDelta);
					goto IL_013a;
				case 7:
					hasRotation = finalState.hasRotation;
					rotation = finalState.rotation;
					if (hasRotation)
					{
						num = 8;
						break;
					}
					goto IL_0182;
				case 3:
					finalState = continuationState.finalState;
					hasPosition = finalState.hasPosition;
					vector = finalState.position;
					if (hasPosition)
					{
						num = 2;
						break;
					}
					goto IL_013a;
				case 5:
				{
					Quaternion quaternion = (finalState.rotation) * (Quaternion.Inverse((continuationState.accumulatedRotationDelta)));
					rotation = ((Quaternion*)((nint)(&quaternion)))->normalized;
					goto IL_0182;
				}
				case 12:
					originState = continuationState.sourceOriginState;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					if (((StoryFlowTransformRunIdentity*)((nint)(&runIdentity)))->Equals((_runIdentity)))
					{
						num = 9;
						break;
					}
					goto IL_00fb;
				case 2:
					if (continuationState.hasAccumulatedPositionDelta)
					{
						num = 4;
						break;
					}
					goto IL_013a;
				case 0:
					{
						originState = new StoryFlowTransformState(hasPosition, vector, hasRotation, rotation);
						return originState.isValid;
					}
					IL_00fb:
					num = 1;
					break;
					IL_013a:
					num = 7;
					break;
					IL_0182:
					num = 0;
					break;
				}
			}
		}

		private void RebuildRuntimeStatesForTimelineSeek(float rootTime)
		{
			List<StoryFlowRootMotionClip> list = default;
			int num2 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
						goto __obf_state_401_default;
			__obf_state_401_default:
				((StoryFlowRootMotionTrack)(this)).EnsureTimelineOriginState();
				list = ((StoryFlowRootMotionTrack)(this)).GetOrderedRootMotionClips();
				_clipRuntimeStates.Clear();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0020;
			__obf_state_401_2:
				{
					StoryFlowTransformState storyFlowTransformState = ((StoryFlowRootMotionTrack)(this)).ResolveTimelineTargetFromCurrentStates((((Slate.ActionClip)(storyFlowRootMotionClip)).startTime), (IReadOnlyList<StoryFlowRootMotionClip>)(list));
					_clipRuntimeStates[storyFlowRootMotionClip] = ((StoryFlowRootMotionTrack)(this)).CreateClipRuntimeState((StoryFlowRootMotionClip)(storyFlowRootMotionClip), (storyFlowTransformState));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0020;
				}
			__obf_state_401_0:
				storyFlowRootMotionClip = list[num2];
				if (!(rootTime < ((Slate.ActionClip)(storyFlowRootMotionClip)).startTime))
				{
					goto __obf_state_401_2;
				}
				return;
			__obf_state_401_1:
				{
					if (num2 < list.Count)
					{
						goto __obf_state_401_0;
					}
					return;
				}
			IL_0020:
				goto __obf_state_401_1;


		}

		private unsafe StoryFlowRootMotionRuntimeState CreateClipRuntimeState(StoryFlowRootMotionClip clip, StoryFlowTransformState originState)
		{
			int num = 2;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			StoryFlowRootMotionRuntimeState storyFlowRootMotionRuntimeState = default;
			Vector3 originPosition = default;
			Quaternion originRotation = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((StoryFlowRootMotionClip)(clip)).TrySampleRootMotionAnchor(out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample))))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((StoryFlowRootMotionRuntimeState)(storyFlowRootMotionRuntimeState)).SetAnchorSample((storyFlowRootMotionSample));
					break;
				default:
					((StoryFlowRootMotionTrack)(this)).ResolveOriginPositionRotation((originState), out *(Vector3*)((UIntPtr)(&originPosition)), out *(Quaternion*)((UIntPtr)(&originRotation)));
					storyFlowRootMotionRuntimeState = new StoryFlowRootMotionRuntimeState(originPosition, originRotation);
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return storyFlowRootMotionRuntimeState;
		}

		private unsafe StoryFlowTransformState ResolveTimelineTargetFromCurrentStates(float rootTime, IReadOnlyList<StoryFlowRootMotionClip> orderedClips)
		{
			int num = 12;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			StoryFlowRootMotionWeightedBlend storyFlowRootMotionWeightedBlend = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			ref StoryFlowRootMotionWeightedBlend reference7 = default;
			ref StoryFlowRootMotionWeightedBlend reference3 = default;
			int num7 = default;
			int num8 = default;
			ref StoryFlowRootMotionWeightedBlend reference4 = default;
			int num5 = default;
			StoryFlowTransformState result = default;
			StoryFlowTransformState storyFlowTransformState = default;
			StoryFlowRootMotionRuntimeState value = default;
			float num9 = default;
			float num4 = default;
			ref StoryFlowRootMotionWeightedBlend reference = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				ref StoryFlowRootMotionWeightedBlend reference6;
				int num12;
				ref StoryFlowRootMotionWeightedBlend reference5;
				int num10;
				int num11;
				switch (num)
				{
				case 0:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowRootMotionClip)).endTime))
					{
						num = 5;
						break;
					}
					goto IL_023a;
				case 17:
					num = (_hasTimelineOriginState ? 15 : 7);
					break;
				case 3:
					num = ((!((StoryFlowRootMotionWeightedBlend*)((nint)(&storyFlowRootMotionWeightedBlend)))->hasAnyContribution) ? 2 : 13);
					break;
				case 9:
					if (storyFlowRootMotionSample.hasPosition)
					{
						reference7 = ref storyFlowRootMotionWeightedBlend;
						num = 10;
					}
					else
					{
						reference7 = ref storyFlowRootMotionWeightedBlend;
						num = 1;
					}
					break;
				case 1:
					reference6 = ref reference7;
					num12 = 0;
					goto IL_033a;
				case 4:
				{
					ref StoryFlowRootMotionWeightedBlend reference2 = ref reference3;
					int num6 = num7;
					if (storyFlowRootMotionSample.hasRotation)
					{
						num8 = num6;
						reference4 = ref reference2;
						num = 16;
					}
					else
					{
						num8 = num6;
						reference4 = ref reference2;
						num = 18;
					}
					break;
				}
				default:
					storyFlowRootMotionWeightedBlend = StoryFlowRootMotionWeightedBlend.Create();
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c5;
				case 2:
					if (!((StoryFlowRootMotionTrack)(this)).TryResolveBoundaryStateFromCurrentStates((rootTime), (IReadOnlyList<StoryFlowRootMotionClip>)(orderedClips), out *(StoryFlowTransformState*)((UIntPtr)(&result))))
					{
						num = 17;
						break;
					}
					return result;
				case 14:
					if (!(rootTime < ((Slate.ActionClip)(storyFlowRootMotionClip)).startTime))
					{
						num = 0;
						break;
					}
					goto IL_023a;
				case 10:
					reference6 = ref reference7;
					num12 = (storyFlowTransformState.hasPosition ? 1 : 0);
					goto IL_033a;
				case 6:
					if (((StoryFlowRootMotionTrack)(this)).TryResolveClipSample((StoryFlowRootMotionClip)(storyFlowRootMotionClip), (StoryFlowRootMotionRuntimeState)(value), (num9), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample)), out *(StoryFlowTransformState*)((UIntPtr)(&storyFlowTransformState))))
					{
						num = 9;
						break;
					}
					goto IL_023a;
				case 19:
					num5 += 1;
					goto IL_01c5;
				case 20:
					num = ((num5 < orderedClips.Count) ? 11 : 3);
					break;
				case 18:
					reference5 = ref reference4;
					num10 = num8;
					num11 = 0;
					goto IL_036a;
				case 7:
					return StoryFlowTransformState.PositionRotation((((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).position), (((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).rotation));
				case 13:
					return ((StoryFlowRootMotionWeightedBlend*)((nint)(&storyFlowRootMotionWeightedBlend)))->Resolve();
				case 16:
					reference5 = ref reference4;
					num10 = num8;
					num11 = (storyFlowTransformState.hasRotation ? 1 : 0);
					goto IL_036a;
				case 5:
					num9 = Mathf.Clamp((rootTime - ((Slate.ActionClip)(storyFlowRootMotionClip)).startTime), (1913848805), (((Slate.ActionClip)(storyFlowRootMotionClip)).length));
					num4 = ((StoryFlowActorActionClipBase)(storyFlowRootMotionClip)).EvaluateFadeWeight((num9));
					if (!(num4 <= 1913848805))
					{
						num = 6;
						break;
					}
					goto IL_023a;
				case 11:
					storyFlowRootMotionClip = orderedClips[num5];
					if (_clipRuntimeStates.TryGetValue(storyFlowRootMotionClip, out value))
					{
						num = 14;
						break;
					}
					goto IL_023a;
				case 8:
					((StoryFlowRootMotionWeightedBlend*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->Accumulate((((byte)num2)) != 0, (((byte)num3)) != 0, (storyFlowTransformState), (num4));
					goto IL_023a;
				case 15:
					{
						return _timelineOriginState;
					}
					IL_036a:
					num3 = num11;
					num2 = num10;
					reference = ref reference5;
					num = 8;
					break;
					IL_033a:
					num7 = num12;
					reference3 = ref reference6;
					num = 4;
					break;
					IL_023a:
					num = 19;
					break;
					IL_01c5:
					num = 20;
					break;
				}
			}
		}

		private unsafe bool TryResolveBoundaryStateFromCurrentStates(float rootTime, IReadOnlyList<StoryFlowRootMotionClip> orderedClips, out StoryFlowTransformState state)
		{
			int num = 5;
			int num2 = default;
			StoryFlowRootMotionClip storyFlowRootMotionClip = default;
			StoryFlowRootMotionRuntimeState value = default;
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
			while (true)
			{
				switch (num)
				{
				default:
					state = StoryFlowTransformState.Invalid;
					num2 = ExprUtility.Subtract((orderedClips.Count), (1));
					goto IL_00dd;
				case 7:
					num = ((num2 < 0) ? 3 : 1);
					break;
				case 8:
					return state.isValid;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num2 -= 1;
					goto IL_00dd;
				case 2:
					num = (((StoryFlowRootMotionTrack)(this)).TryResolveClipSample((StoryFlowRootMotionClip)(storyFlowRootMotionClip), (StoryFlowRootMotionRuntimeState)(value), (((Slate.ActionClip)(storyFlowRootMotionClip)).length), out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample)), out state) ? 8 : 4);
					break;
				case 1:
					storyFlowRootMotionClip = orderedClips[num2];
					if (!(rootTime < ((Slate.ActionClip)(storyFlowRootMotionClip)).endTime))
					{
						num = 6;
						break;
					}
					goto IL_007c;
				case 6:
					if (_clipRuntimeStates.TryGetValue(storyFlowRootMotionClip, out value))
					{
						num = 2;
						break;
					}
					goto IL_007c;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_007c:
					num = 0;
					break;
					IL_00dd:
					num = 7;
					break;
				}
			}
		}

		private unsafe bool TryResolveClipSample(StoryFlowRootMotionClip clip, StoryFlowRootMotionRuntimeState state, float localTime, out StoryFlowRootMotionSample sample, out StoryFlowTransformState sampledState)
		{
			StoryFlowRootMotionSample storyFlowRootMotionSample = default;
						goto __obf_state_402_default;
			__obf_state_402_3:
				if (((StoryFlowRootMotionClip)(clip)).TrySampleRootMotionAnchor(out *(StoryFlowRootMotionSample*)((UIntPtr)(&storyFlowRootMotionSample))))
				{
					goto __obf_state_402_6;
				}
				goto IL_002a;
			__obf_state_402_2:
				if (!((StoryFlowRootMotionRuntimeState)(state)).hasAnchorSample)
				{
					goto __obf_state_402_3;
				}
				goto IL_002a;
			__obf_state_402_default:
				sample = default;
				sampledState = StoryFlowTransformState.Invalid;
				if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null) && state != null)
				{
					goto __obf_state_402_1;
				}
				goto IL_003a;
			__obf_state_402_1:
				if (!((StoryFlowRootMotionClip)(clip)).TrySampleRootMotion((localTime), out sample))
				{
					goto IL_003a;
				}
				goto __obf_state_402_2;
			__obf_state_402_0:
				return (byte)(0) != 0;
			__obf_state_402_6:
				((StoryFlowRootMotionRuntimeState)(state)).SetAnchorSample((storyFlowRootMotionSample));
				goto IL_002a;
			__obf_state_402_4:
				{
					sampledState = ((StoryFlowRootMotionRuntimeState)(state)).ResolveSample((sample));
					return sampledState.isValid;
				}
			IL_002a:
				goto __obf_state_402_4;
			IL_003a:
				goto __obf_state_402_0;


		}

		private void ResolveOriginPositionRotation(StoryFlowTransformState originState, out Vector3 position, out Quaternion rotation)
		{
			int num = 7;
			ref Vector3 reference3 = default;
			ref Vector3 reference5 = default;
			ref Quaternion reference8 = default;
			ref Vector3 reference10 = default;
			Vector3 vector2 = default;
			ref Quaternion reference7 = default;
			ref Quaternion reference = default;
			Quaternion quaternion = default;
			while (true)
			{
				ref Vector3 reference4;
				Vector3 vector;
				ref Vector3 reference2;
				ref Quaternion reference9;
				ref Quaternion reference6;
				Quaternion quaternion2;
				switch (num)
				{
				case 9:
					reference4 = ref reference3;
					vector = ((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).position;
					goto IL_017e;
				case 12:
					reference4 = ref reference3;
					vector = _timelineOriginState.position;
					goto IL_017e;
				default:
					if (!originState.hasPosition)
					{
						reference5 = ref position;
						num = 11;
					}
					else
					{
						reference5 = ref position;
						num = 8;
					}
					break;
				case 11:
					reference2 = ref reference5;
					if (_hasTimelineOriginState)
					{
						reference3 = ref reference2;
						num = 0;
						break;
					}
					goto IL_015a;
				case 6:
					reference9 = ref reference8;
					if (!_timelineOriginState.hasRotation)
					{
						goto IL_01a6;
					}
					reference8 = ref reference9;
					num = 3;
					break;
				case 5:
					reference10 = vector2;
					if (!originState.hasRotation)
					{
						reference7 = ref rotation;
						num = 4;
					}
					else
					{
						reference7 = ref rotation;
						num = 2;
					}
					break;
				case 4:
					reference9 = ref reference7;
					if (_hasTimelineOriginState)
					{
						reference8 = ref reference9;
						num = 6;
						break;
					}
					goto IL_01a6;
				case 10:
					reference6 = ref reference8;
					quaternion2 = ((Transform)(((GameObject)(((CutsceneTrack)(this)).actor)).transform)).rotation;
					goto IL_01cd;
				case 3:
					reference6 = ref reference8;
					quaternion2 = _timelineOriginState.rotation;
					goto IL_01cd;
				case 2:
					reference6 = ref reference7;
					quaternion2 = originState.rotation;
					goto IL_01cd;
				case 8:
					reference4 = ref reference5;
					vector = originState.position;
					goto IL_017e;
				case 0:
					reference2 = ref reference3;
					if (!_timelineOriginState.hasPosition)
					{
						goto IL_015a;
					}
					reference3 = ref reference2;
					num = 12;
					break;
				case 1:
					{
						reference = quaternion;
						return;
					}
					IL_01cd:
					quaternion = quaternion2;
					reference = ref reference6;
					num = 1;
					break;
					IL_015a:
					reference3 = ref reference2;
					num = 9;
					break;
					IL_01a6:
					reference8 = ref reference9;
					num = 10;
					break;
					IL_017e:
					vector2 = vector;
					reference10 = ref reference4;
					num = 5;
					break;
				}
			}
		}

		private void ReleaseStaleRuntimeStates()
		{
			switch (0)
			{
			default:
			{
				_runtimeStateRemovalBuffer.Clear();
				Dictionary<StoryFlowRootMotionClip, StoryFlowRootMotionRuntimeState>.Enumerator enumerator = _clipRuntimeStates.GetEnumerator();
				int num;
				try
				{
					StoryFlowRootMotionClip key = default;
					while (true)
					{
						IL_008e:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0040;
								}
								num = 1;
								continue;
							default:
								key = enumerator.Current.Key;
								if (!(UnityEngine.Object)(key) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								goto IL_00dd;
							case 2:
								if (((CutsceneTrack)(this)).clips.Contains(key))
								{
									break;
								}
								goto IL_00dd;
							case 3:
								if (!(UnityEngine.Object)(((StoryFlowRootMotionClip)(key)).rootMotionAsset) == (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								goto IL_00dd;
							case 4:
								{
									_runtimeStateRemovalBuffer.Add(key);
									break;
								}
								IL_00dd:
								num = 4;
								continue;
							}
							goto IL_008e;
							continue;
							end_IL_0040:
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
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						_clipRuntimeStates.Remove(_runtimeStateRemovalBuffer[num2]);
						num2 += 1;
						goto IL_0150;
					case 3:
						num = ((num2 < _runtimeStateRemovalBuffer.Count) ? 1 : 2);
						break;
					default:
						num2 = 0;
						goto IL_0150;
					case 2:
						{
							_runtimeStateRemovalBuffer.Clear();
							return;
						}
						IL_0150:
						num = 3;
						break;
					}
				}
			}
			}
		}
	}
}
