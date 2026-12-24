namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 肢体层轨道")]
	[Description("StoryFlow 肢体层/主动画轨道，支持在 Slate 时间轴拖拽预览、播放以及同类型 Clip 重叠混合。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/基础动画")]
	public class StoryFlowBodyAnimationTrack : StoryFlowAnimatorBlendTrack<StoryFlowBodyAnimationClip>
	{
		private struct ActiveBodyClipInfo
		{
			public StoryFlowBodyAnimationClip clip;

			public float localTime;

			public float objectSampleTime;

			public float overlapWeight;

			public StoryFlowClipIdentity clipIdentity;

			public int[] mapping;

			public bool hasValidConfigId;

			public bool useHandheld;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<ActiveBodyClipInfo> <>9__31_0;

			internal int <CollectActiveBodyClips>b__31_0(ActiveBodyClipInfo a, ActiveBodyClipInfo b)
			{
				return b.overlapWeight.CompareTo(a.overlapWeight);
			}
		}

		[UnityEngine.Header("肢体层")]
		[InspectorName("角色遮罩")]
		public AvatarMask mask;

		[InspectorName("混合模式")]
		public AnimationBlendMode blendMode;

		[InspectorName("启用脚部 IK")]
		public bool applyFootIK;

		[InspectorName("保留动画控制器")]
		public bool keepAnimatorController = (byte)(1) != 0;

		[InspectorName("禁用根运动")]
		public bool disableAnimatorRootMotion = (byte)(1) != 0;

		private readonly StoryFlowHandheldConfigCache _handheldConfigCache = new StoryFlowHandheldConfigCache();

		private readonly List<StoryFlowHandheldSlotState> _derivedSlotStates = new List<StoryFlowHandheldSlotState>();

		private readonly List<StoryFlowAnimationClipState> _derivedObjectStates = new List<StoryFlowAnimationClipState>();

		private readonly List<StoryFlowAnimationClipState> _derivedOverrideStates = new List<StoryFlowAnimationClipState>();

		private bool _hasLoggedHandheldRequiresConfigId;

		private bool _hasEverSubmittedHandheldClaim;

		private const int StoryFlowHandheldMappingSlots = 5;

		private readonly List<ActiveBodyClipInfo> _activeBodyClips = new List<ActiveBodyClipInfo>();

		private readonly List<StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset> _slotAssets = new List<StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset>();

		private readonly List<StoryFlowHandheldInstanceKey> _slotInstanceKeys = new List<StoryFlowHandheldInstanceKey>();

		protected override StoryFlowAnimationTrackProfile animationTrackProfile => StoryFlowAnimationTrackProfile.Body;

		protected override void OnCreate()
		{
			((StoryFlowTransitionDrivenTrackBase)(this)).OnCreate();
			blendMode = ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.defaultBlendMode;
		}

		protected override StoryFlowAnimationGraphGlobalSettings CreateGlobalSettings()
		{
			return new StoryFlowAnimationGraphGlobalSettings
			{
				keepAnimatorController = keepAnimatorController
			};
		}

		protected override StoryFlowAnimationLayerSettings CreateLayerSettings()
		{
			int num = 1;
			ref StoryFlowAnimationLayerSettings reference3 = default;
			StoryFlowBodyAnimationTrack storyFlowBodyAnimationTrack3 = default;
			ref StoryFlowAnimationLayerSettings reference = default;
			StoryFlowBodyAnimationTrack storyFlowBodyAnimationTrack = default;
			float num2 = default;
			StoryFlowAnimationLayerSettings result = default;
			while (true)
			{
				ref StoryFlowAnimationLayerSettings reference2;
				StoryFlowBodyAnimationTrack storyFlowBodyAnimationTrack2;
				float num3;
				switch (num)
				{
				case 3:
					reference2 = ref reference3;
					storyFlowBodyAnimationTrack2 = storyFlowBodyAnimationTrack3;
					num3 = 1913848805;
					goto IL_00a7;
				case 0:
					reference2 = ref reference3;
					storyFlowBodyAnimationTrack2 = storyFlowBodyAnimationTrack3;
					num3 = ((Slate.IDirector)(((CutsceneTrack)(this)).root)).currentTime;
					goto IL_00a7;
				case 2:
					{
						reference.bodyFaceOverrideWeight = ((StoryFlowBodyAnimationTrack)(storyFlowBodyAnimationTrack)).CollectFullCharacterAnimWeight((num2));
						return result;
					}
					IL_00a7:
					num2 = num3;
					storyFlowBodyAnimationTrack = storyFlowBodyAnimationTrack2;
					reference = ref reference2;
					num = 2;
					continue;
				}
				result = ((StoryFlowAnimatorBlendTrackBase)(this)).CreateLayerSettings();
				result.mask = mask;
				result.blendMode = blendMode;
				result.applyFootIK = applyFootIK;
				if (((CutsceneTrack)(this)).root == null)
				{
					storyFlowBodyAnimationTrack3 = this;
					reference3 = ref result;
					num = 3;
				}
				else
				{
					storyFlowBodyAnimationTrack3 = this;
					reference3 = ref result;
					num = 0;
				}
			}
		}

		private float CollectFullCharacterAnimWeight(float rootTime)
		{
			int num = 7;
			float num2 = default;
			List<ActionClip> list = default;
			int num3 = default;
			StoryFlowBodyAnimationClip storyFlowBodyAnimationClip = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1913848805;
					list = ((CutsceneTrack)(this)).clips;
					num3 = 0;
					goto IL_0113;
				case 2:
				{
					float num4 = Mathf.Clamp((rootTime - ((Slate.ActionClip)(storyFlowBodyAnimationClip)).startTime), (1913848805), (((Slate.ActionClip)(storyFlowBodyAnimationClip)).length));
					num2 += ((StoryFlowActorActionClipBase)(storyFlowBodyAnimationClip)).EvaluateFadeWeight((num4));
					goto IL_011f;
				}
				case 6:
					if (((Behaviour)(storyFlowBodyAnimationClip)).enabled)
					{
						num = 8;
						break;
					}
					goto IL_011f;
				case 0:
					num3 += 1;
					goto IL_0113;
				case 4:
					storyFlowBodyAnimationClip = list[num3] as StoryFlowBodyAnimationClip;
					if (!(UnityEngine.Object)(storyFlowBodyAnimationClip) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_011f;
				case 5:
					if (((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>)(storyFlowBodyAnimationClip)).GetCfg().isFullCharacterAnim)
					{
						num = 2;
						break;
					}
					goto IL_011f;
				case 3:
					num = ((num3 >= list.Count) ? 9 : 4);
					break;
				case 8:
					if (!(rootTime < ((Slate.ActionClip)(storyFlowBodyAnimationClip)).startTime))
					{
						num = 1;
						break;
					}
					goto IL_011f;
				case 1:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowBodyAnimationClip)).endTime))
					{
						num = 5;
						break;
					}
					goto IL_011f;
				case 9:
					{
						return Mathf.Clamp01((num2));
					}
					IL_0113:
					num = 3;
					break;
					IL_011f:
					num = 0;
					break;
				}
			}
		}

		protected override bool ShouldDisableAnimatorRootMotion()
		{
			return disableAnimatorRootMotion;
		}

		protected override void OnEvaluateTrack(float currentTime, float previousTime)
		{
			((StoryFlowAnimatorBlendTrackBase)(this)).OnEvaluateTrack((currentTime), (previousTime));
			((StoryFlowBodyAnimationTrack)(this)).SubmitBodyDerivedHandheld((currentTime), (previousTime));
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_hasEverSubmittedHandheldClaim = (byte)(0) != 0;
					return;
				}
				((StoryFlowAnimatorBlendTrackBase)(this)).OnReleaseTrackOwner(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
				_derivedSlotStates.Clear();
				_derivedObjectStates.Clear();
				_derivedOverrideStates.Clear();
				if (fullRelease)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void SubmitBodyDerivedHandheld(float rootTime, float previousTime)
		{
			int num = 12;
			bool flag = default;
			int num2 = default;
			int num4 = default;
			int num7 = default;
			int num8 = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = default;
			while (true)
			{
				int num3;
				int num5;
				switch (num)
				{
				case 10:
					_hasLoggedHandheldRequiresConfigId = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)("[Handheld] Body Clip 开启了关联手持物自动挂载，但动画资产不是配表 ID 模式（映射表以配表 ID 为主键），不派生手持物。"), (UnityEngine.Object)(((CutsceneTrack)(this)).actor));
					goto IL_01d8;
				case 1:
					_derivedSlotStates.Clear();
					_derivedObjectStates.Clear();
					_derivedOverrideStates.Clear();
					num = (flag ? 8 : 2);
					continue;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f8;
				case 5:
					num3 = num4;
					num5 = (((StoryFlowBodyAnimationTrack)(this)).HasAnyValidConfigId() ? 1 : 0);
					goto IL_025c;
				case 11:
					if (!_hasEverSubmittedHandheldClaim)
					{
						return;
					}
					goto IL_0138;
				case 6:
				{
					int num6 = num7;
					flag = (byte)num8 != 0;
					if (num6 != 0 && !flag)
					{
						num = 3;
						continue;
					}
					goto IL_01d8;
				}
				case 13:
					_derivedSlotStates.Add(StoryFlowHandheldSubmissionBuilder.BuildEmptySlotState((num2)));
					num2 += 1;
					goto IL_00f8;
				case 3:
					if (!_hasLoggedHandheldRequiresConfigId)
					{
						num = 10;
						continue;
					}
					goto IL_01d8;
				case 0:
					num3 = num4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_025c;
				case 9:
					storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					if (num2 >= 5)
					{
						goto IL_00eb;
					}
					num = 13;
					continue;
				case 8:
					((StoryFlowBodyAnimationTrack)(this)).CollectDerivedSlotStates();
					goto IL_00eb;
				case 7:
					{
						StoryFlowTransitionResolution storyFlowTransitionResolution = ((StoryFlowAnimatorBlendTrackBase)(this)).LastTrackTransitionResolution;
						StoryFlowHandheldSubmission storyFlowHandheldSubmission = new StoryFlowHandheldSubmission(((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime, storyFlowTrackEvaluationSignals.effectivePreviousTime, ((CutsceneTrack)(this)).name, (StoryFlowHandheldSourceKind)(1), _derivedSlotStates, _derivedObjectStates, _derivedOverrideStates, storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve);
						((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitHandheld((storyFlowHandheldSubmission), (this));
						_hasEverSubmittedHandheldClaim = (byte)(1) != 0;
						return;
					}
					IL_00eb:
					num = 7;
					continue;
					IL_0138:
					num = 9;
					continue;
					IL_01d8:
					if (!flag)
					{
						num = 11;
						continue;
					}
					goto IL_0138;
					IL_025c:
					num8 = num5;
					num7 = num3;
					num = 6;
					continue;
					IL_00f8:
					num = 4;
					continue;
				}
				storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
				((StoryFlowBodyAnimationTrack)(this)).CollectActiveBodyClips((rootTime));
				bool flag2 = ((StoryFlowBodyAnimationTrack)(this)).HasAnyHandheldRelevantClip();
				if (flag2)
				{
					num4 = (flag2 ? 1 : 0);
					num = 5;
				}
				else
				{
					num4 = (flag2 ? 1 : 0);
					num = 0;
				}
			}
		}

		private unsafe void CollectDerivedSlotStates()
		{
			int num = 22;
			int num9 = default;
			int num11 = default;
			StoryFlowHandheldInstanceKey storyFlowHandheldInstanceKey = default;
			ActiveBodyClipInfo activeBodyClipInfo = default;
			bool flag2 = default;
			ActiveBodyClipInfo activeBodyClipInfo2 = default;
			StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset3 = default;
			int num3 = default;
			int num12 = default;
			int count = default;
			int count2 = default;
			bool flag = default;
			float num8 = default;
			float num7 = default;
			int num4 = default;
			while (true)
			{
				StoryFlowHandheldInstanceKey storyFlowHandheldInstanceKey2;
				StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset;
				int num10;
				switch (num)
				{
				case 3:
					num = ((num9 >= _activeBodyClips.Count) ? 17 : 16);
					continue;
				case 0:
					num11 += 1;
					goto IL_0307;
				case 6:
					storyFlowHandheldInstanceKey2 = _slotInstanceKeys[num11];
					if (((StoryFlowHandheldInstanceKey*)((nint)(&storyFlowHandheldInstanceKey2)))->Equals((storyFlowHandheldInstanceKey)))
					{
						num = 18;
						continue;
					}
					goto IL_027b;
				case 18:
					if (!(activeBodyClipInfo.overlapWeight <= 1913848805))
					{
						num = 4;
						continue;
					}
					goto IL_027b;
				case 14:
					resolvedHandheldAsset = _slotAssets[num9];
					if (StoryFlowBodyAnimationTrack.HasOverrideClaim(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&resolvedHandheldAsset))))
					{
						if (flag2)
						{
							num = 13;
							continue;
						}
						goto IL_033f;
					}
					num = 15;
					continue;
				case 16:
					activeBodyClipInfo2 = _activeBodyClips[num9];
					num = ((!_slotAssets[num9].isValid) ? 10 : 12);
					continue;
				case 4:
					if ((UnityEngine.Object)(resolvedHandheldAsset3.objectAnimation) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_02e3;
				case 9:
					if (num3 >= 5)
					{
						return;
					}
					num = 5;
					continue;
				case 8:
					flag2 = (byte)num12 != 0;
					if (flag2)
					{
						num = 19;
						continue;
					}
					goto IL_01a4;
				case 10:
					num10 = 0;
					break;
				case 2:
					num = ((num11 >= _activeBodyClips.Count) ? 21 : 25);
					continue;
				case 26:
					_derivedSlotStates.Add(StoryFlowHandheldSubmissionBuilder.BuildEmptySlotState((num3)));
					goto IL_042b;
				case 17:
					count = _derivedObjectStates.Count;
					count2 = _derivedOverrideStates.Count;
					num11 = 0;
					goto IL_0307;
				case 24:
					if ((UnityEngine.Object)(resolvedHandheldAsset3.handOverrideAnimation) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_027b;
				case 15:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_033f;
				case 19:
					num8 += activeBodyClipInfo2.overlapWeight;
					goto IL_01a4;
				case 13:
					num7 += activeBodyClipInfo2.overlapWeight;
					goto IL_033f;
				case 25:
					activeBodyClipInfo = _activeBodyClips[num11];
					resolvedHandheldAsset3 = _slotAssets[num11];
					if (resolvedHandheldAsset3.isValid)
					{
						num = 6;
						continue;
					}
					goto IL_027b;
				case 11:
					num9 = ExprUtility.Add((num9), (1));
					goto IL_041f;
				case 12:
					storyFlowHandheldInstanceKey2 = _slotInstanceKeys[num9];
					num10 = (((StoryFlowHandheldInstanceKey*)((nint)(&storyFlowHandheldInstanceKey2)))->Equals((storyFlowHandheldInstanceKey)) ? 1 : 0);
					break;
				case 20:
					num3 += 1;
					goto IL_022a;
				case 5:
					((StoryFlowBodyAnimationTrack)(this)).ResolveSlotAssets((num3));
					num4 = ((StoryFlowBodyAnimationTrack)(this)).FindSlotWinnerIndex();
					num = ((num4 < 0) ? 26 : 23);
					continue;
				case 23:
					storyFlowHandheldInstanceKey = _slotInstanceKeys[num4];
					num8 = 1913848805;
					num7 = 1913848805;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_041f;
				case 7:
					_derivedObjectStates.Add(new StoryFlowAnimationClipState(activeBodyClipInfo.clipIdentity, resolvedHandheldAsset3.objectAnimation, activeBodyClipInfo.objectSampleTime, StoryFlowTimelineClipBlendUtility.EvaluateGroupBlendWeight((activeBodyClipInfo.overlapWeight), (num8), (((byte)(0))) != 0, (1908845755))));
					goto IL_02e3;
				default:
					num3 = 0;
					goto IL_022a;
				case 1:
					_derivedOverrideStates.Add(new StoryFlowAnimationClipState(activeBodyClipInfo.clipIdentity, resolvedHandheldAsset3.handOverrideAnimation, activeBodyClipInfo.localTime, StoryFlowTimelineClipBlendUtility.EvaluateGroupBlendWeight((activeBodyClipInfo.overlapWeight), (num7), ((flag ? ((byte)1) : ((byte)0))) != 0, (((StoryFlowActorActionClipBase)(activeBodyClipInfo.clip)).EvaluateExplicitFadeWeight((activeBodyClipInfo.localTime))))));
					goto IL_027b;
				case 21:
					{
						List<StoryFlowHandheldSlotState> derivedSlotStates = _derivedSlotStates;
						int num2 = num3;
						resolvedHandheldAsset = _slotAssets[num4];
						int num5 = count;
						int num6 = _derivedObjectStates.Count - count;
						StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset2 = _slotAssets[num4];
						StoryFlowHandheldHandOverrideConfig storyFlowHandheldHandOverrideConfig = StoryFlowHandheldSubmissionBuilder.BuildHandOverride(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&resolvedHandheldAsset2)), (count2), (_derivedOverrideStates.Count - count2));
						derivedSlotStates.Add(StoryFlowHandheldSubmissionBuilder.BuildSlotState((num2), in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&resolvedHandheldAsset)), (num5), (num6), in *(StoryFlowHandheldHandOverrideConfig*)((UIntPtr)(&storyFlowHandheldHandOverrideConfig))));
						goto IL_042b;
					}
					IL_0307:
					num = 2;
					continue;
					IL_022a:
					num = 9;
					continue;
					IL_041f:
					num = 3;
					continue;
					IL_042b:
					num = 20;
					continue;
					IL_027b:
					num = 0;
					continue;
					IL_01a4:
					num = 14;
					continue;
					IL_033f:
					num = 11;
					continue;
					IL_02e3:
					num = 24;
					continue;
				}
				num12 = num10;
				num = 8;
			}
		}

		private unsafe void ResolveSlotAssets(int slotIndex)
		{
			int num = 1;
			ActiveBodyClipInfo activeBodyClipInfo = default;
			int num2 = default;
			StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset item = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 4:
					num5 = StoryFlowBodyAnimationTrack.GetSlotHandheldId((activeBodyClipInfo.mapping), (slotIndex));
					break;
				case 6:
					activeBodyClipInfo = _activeBodyClips[num2];
					item = default;
					num = ((activeBodyClipInfo.mapping != null) ? 4 : 7);
					continue;
				case 7:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 3:
					item = ((StoryFlowHandheldConfigCache)(_handheldConfigCache)).ResolveByConfigId((num3));
					goto IL_008f;
				case 5:
					num3 = num4;
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_008f;
				case 2:
					_slotAssets.Add(item);
					_slotInstanceKeys.Add(StoryFlowHandheldSubmissionBuilder.ResolveInstanceKey(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&item))));
					num2 += 1;
					goto IL_007a;
				default:
					_slotAssets.Clear();
					_slotInstanceKeys.Clear();
					num2 = 0;
					goto IL_007a;
				case 0:
					{
						if (num2 < _activeBodyClips.Count)
						{
							num = 6;
							continue;
						}
						return;
					}
					IL_007a:
					num = 0;
					continue;
					IL_008f:
					num = 2;
					continue;
				}
				num4 = num5;
				num = 5;
			}
		}

		private static bool HasOverrideClaim(in StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset asset)
		{
						goto __obf_state_382_default;
			__obf_state_382_1:
				if (asset.overrideTargets != StoryFlowHandOverrideTargets.None)
				{
					goto __obf_state_382_3;
				}
				goto IL_002e;
			__obf_state_382_3:
				return (UnityEngine.Object)(asset.handOverrideAnimation) != (UnityEngine.Object)(null);
			__obf_state_382_default:
				if (asset.isValid)
				{
					goto __obf_state_382_1;
				}
				goto IL_002e;
			__obf_state_382_2:
				{
					return (byte)(0) != 0;
				}
			IL_002e:
				goto __obf_state_382_2;


		}

		private int FindSlotWinnerIndex()
		{
			int num2 = default;
						goto __obf_state_383_default;
			__obf_state_383_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_001e;
			__obf_state_383_0:
				if (num2 < _activeBodyClips.Count)
				{
					goto __obf_state_383_3;
				}
				return -1;
			__obf_state_383_3:
				if (_slotAssets[num2].isValid)
				{
					return num2;
				}
				goto __obf_state_383_1;
			__obf_state_383_default:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_383_0;


		}

		private static int GetSlotHandheldId(int[] mapping, int slotIndex)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return mapping[slotIndex];
				}
				num = ((slotIndex < mapping.Length) ? 1 : 0);
			}
		}

		private void CollectActiveBodyClips(float rootTime)
		{
			int num = 1;
			StoryFlowBodyAnimationClip storyFlowBodyAnimationClip = default;
			StoryFlowBodyAnimationParams storyFlowBodyAnimationParams = default;
			ActiveBodyClipInfo item = default;
			float num6 = default;
			float num7 = default;
			int num2 = default;
			List<ActionClip> list2 = default;
			Comparison<ActiveBodyClipInfo> comparison = default;
			List<ActiveBodyClipInfo> list = default;
			int num4 = default;
			while (true)
			{
				int num5;
				List<ActiveBodyClipInfo> list3;
				Comparison<ActiveBodyClipInfo> comparison2;
				switch (num)
				{
				case 7:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowBodyAnimationClip)).endTime))
					{
						num = 9;
						break;
					}
					goto IL_0174;
				case 0:
					storyFlowBodyAnimationParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>)(storyFlowBodyAnimationClip)).GetCfg();
					item = new ActiveBodyClipInfo
					{
						clip = storyFlowBodyAnimationClip,
						localTime = num6,
						objectSampleTime = ((StoryFlowSourceSampledActorActionClip)(storyFlowBodyAnimationClip)).GetSampleTime((num6)),
						overlapWeight = num7,
						clipIdentity = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(storyFlowBodyAnimationClip)),
						useHandheld = storyFlowBodyAnimationParams.useBodyRelevantHandheld
					};
					if (item.useHandheld)
					{
						num = 12;
						break;
					}
					goto IL_031e;
				case 8:
					num2 += 1;
					goto IL_0312;
				case 4:
					num = ((num2 >= list2.Count) ? 10 : 16);
					break;
				case 2:
					num5 = 0;
					goto IL_033b;
				case 13:
					_activeBodyClips.Add(item);
					goto IL_0174;
				case 16:
					storyFlowBodyAnimationClip = list2[num2] as StoryFlowBodyAnimationClip;
					if (!(UnityEngine.Object)(storyFlowBodyAnimationClip) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0174;
				case 9:
					num6 = Mathf.Clamp((ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(storyFlowBodyAnimationClip)).startTime))), (1913848805), (((Slate.ActionClip)(storyFlowBodyAnimationClip)).length));
					num7 = ((StoryFlowActorActionClipBase)(storyFlowBodyAnimationClip)).EvaluateOverlapWeight((num6));
					if (!(num7 <= 1913848805))
					{
						num = 0;
						break;
					}
					goto IL_0174;
				case 6:
					num5 = storyFlowBodyAnimationParams.animationClipRef.configId;
					goto IL_033b;
				case 15:
					if (((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowBodyAnimationParams.animationClipRef)).isConfigDriven)
					{
						num = 6;
						break;
					}
					goto IL_0180;
				case 17:
					if (!(rootTime < ((Slate.ActionClip)(storyFlowBodyAnimationClip)).startTime))
					{
						num = 7;
						break;
					}
					goto IL_0174;
				case 10:
					list3 = _activeBodyClips;
					comparison2 = <>c.<>9__31_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list3;
						num = 3;
						break;
					}
					goto IL_0359;
				default:
					_activeBodyClips.Clear();
					list2 = ((CutsceneTrack)(this)).clips;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0312;
				case 5:
					if (((Behaviour)(storyFlowBodyAnimationClip)).enabled)
					{
						num = 17;
						break;
					}
					goto IL_0174;
				case 14:
				{
					int num3 = num4;
					item.mapping = StoryFlowSequencerConfigManager.GetBodyHandheldMapping((num3));
					item.hasValidConfigId = item.mapping != null;
					goto IL_031e;
				}
				case 3:
					list3 = list;
					comparison2 = (<>c.<>9__31_0 = (ActiveBodyClipInfo a, ActiveBodyClipInfo b) => b.overlapWeight.CompareTo(a.overlapWeight));
					goto IL_0359;
				case 12:
					if (storyFlowBodyAnimationParams.animationClipRef != null)
					{
						num = 15;
						break;
					}
					goto IL_0180;
				case 11:
					{
						list.Sort(comparison);
						return;
					}
					IL_031e:
					num = 13;
					break;
					IL_0359:
					comparison = comparison2;
					list = list3;
					num = 11;
					break;
					IL_0180:
					num = 2;
					break;
					IL_0312:
					num = 4;
					break;
					IL_0174:
					num = 8;
					break;
					IL_033b:
					num4 = num5;
					num = 14;
					break;
				}
			}
		}

		private bool HasAnyHandheldRelevantClip()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_activeBodyClips[num2].useHandheld ? 4 : 5);
					break;
				case 5:
					num2 += 1;
					goto IL_0026;
				default:
					num2 = 0;
					goto IL_0026;
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = ((num2 < _activeBodyClips.Count) ? 1 : 3);
					break;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0026:
					num = 2;
					break;
				}
			}
		}

		private bool HasAnyValidConfigId()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += 1;
					goto IL_003e;
				case 3:
					num = ((!_activeBodyClips[num2].hasValidConfigId) ? 5 : 0);
					break;
				case 0:
					return (byte)(1) != 0;
				case 4:
					num = ((num2 >= _activeBodyClips.Count) ? 1 : 3);
					break;
				default:
					num2 = 0;
					goto IL_003e;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_003e:
					num = 4;
					break;
				}
			}
		}
	}
}
