namespace StoryFlowSequencer
{
	internal sealed class StoryFlowHandOverrideContext : StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>
	{
		internal readonly struct StoredHandOverrideSubmission(object owner, StoryFlowHandOverrideSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowHandOverrideSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		internal static readonly object RightHandSentinelOwner = new object();

		internal static readonly object LeftHandSentinelOwner = new object();

		private readonly IStoryFlowCharacterChannelPorts _ports;

		private readonly StoryFlowHandOverrideFrameResolver _frameResolver = new StoryFlowHandOverrideFrameResolver();

		private readonly StoryFlowAnimationGraphSettingsBuilder _rightSettingsBuilder = new StoryFlowAnimationGraphSettingsBuilder();

		private readonly StoryFlowAnimationGraphSettingsBuilder _leftSettingsBuilder = new StoryFlowAnimationGraphSettingsBuilder();

		private StoryFlowHandOverrideSubmission? _derivedRight;

		private StoryFlowHandOverrideSubmission? _derivedLeft;

		private bool _hasEverHadInput;

		private readonly List<StoryFlowAnimationPlayableClipBinding> _bindingBuffer = new List<StoryFlowAnimationPlayableClipBinding>();

		private readonly List<StoryFlowAnimationClipState> _emptyPoseStates = new List<StoryFlowAnimationClipState>();

		private readonly StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState> _clipStatesPool;

		private bool _hasLoggedRightMaskMissing;

		private bool _hasLoggedLeftMaskMissing;

		public StoryFlowResolvedHandOverrideFrame resolvedFrame => ((StoryFlowHandOverrideFrameResolver)(_frameResolver)).resolvedFrame;

		public bool hasAnyInput => _hasEverHadInput;

		public StoryFlowHandOverrideContext(IStoryFlowCharacterChannelPorts ports)
		{
			_ports = ports;
			_clipStatesPool = ((StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>)(this)).CreateBufferPool<StoryFlowAnimationClipState>();
		}

		public unsafe void SubmitHandOverride(StoryFlowHandOverrideSubmission submission, object owner)
		{
			int num;
			if (owner != null)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00b0;
			IL_00b0:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					if (submission.clipStates != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
				{
					List<StoryFlowAnimationClipState> list = ((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_clipStatesPool)).BeginBuild((owner), (IList<StoryFlowAnimationClipState>)(submission.clipStates));
					if (((StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>)(this)).Submit((((StoryFlowHandOverrideSubmission*)((nint)(&submission)))->WithClipStates((IList<StoryFlowAnimationClipState>)(list))), (owner)).stored)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 3:
					((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_clipStatesPool)).CommitStored((owner));
					return;
				case 0:
					((StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>)(this)).Submit((submission), (owner));
					return;
				case 1:
					if (submission.clipStates.Count != 0)
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			goto IL_00b0;
		}

		internal void SetDerivedOverride(StoryFlowHandOverrideSubmission? derivedRight, StoryFlowHandOverrideSubmission? derivedLeft)
		{
						goto __obf_state_94_default;
			__obf_state_94_2:
				if (derivedLeft.HasValue)
				{
					goto IL_0061;
				}
				return;
			__obf_state_94_default:
				_derivedRight = derivedRight;
				_derivedLeft = derivedLeft;
				if (!derivedRight.HasValue)
				{
					goto __obf_state_94_2;
				}
				goto IL_0061;
			__obf_state_94_1:
				{
					_hasEverHadInput = (byte)(1) != 0;
					return;
				}
			IL_0061:
				goto __obf_state_94_1;


		}

		public void CommitPendingFrame()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_hasEverHadInput)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowHandOverrideFrameResolver)(_frameResolver)).Resolve((Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection)(((StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>)(this)).storedSubmissions), (_derivedRight), (_derivedLeft));
					((StoryFlowHandOverrideContext)(this)).SubmitHandToAnimation((((byte)(1))) != 0);
					((StoryFlowHandOverrideContext)(this)).SubmitHandToAnimation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 0;
			}
		}

		private unsafe void SubmitHandToAnimation(bool isRight)
		{
			int num = ((!isRight) ? 9 : 8);
			int num2 = 18;
			StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder5 = default;
			ref StoryFlowAnimationLayerSettings reference3 = default;
			StoryFlowHandOverrideHandFrame storyFlowHandOverrideHandFrame = default;
			int num4 = default;
			IList<StoryFlowAnimationClipState> list = default;
			ref StoryFlowAnimationSubmission reference2 = default;
			object obj3 = default;
			IStoryFlowCharacterChannelPorts storyFlowCharacterChannelPorts3 = default;
			StoryFlowAnimationSubmission storyFlowAnimationSubmission3 = default;
			ref StoryFlowAnimationSubmission reference4 = default;
			StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder7 = default;
			ref StoryFlowAnimationLayerSettings reference5 = default;
			float weight = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			StoryFlowAnimationLayerDescriptor storyFlowAnimationLayerDescriptor = default;
			AvatarMask avatarMask = default;
			ref StoryFlowAnimationSubmission reference10 = default;
			object trackId = default;
			StoryFlowFrameSourceId sourceId = default;
			StoryFlowAnimationLayerType storyFlowAnimationLayerType = default;
			IList<StoryFlowAnimationClipState> list2 = default;
			StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder2 = default;
			StoryFlowAnimationSubmission storyFlowAnimationSubmission4 = default;
			StoryFlowHandOverrideHandFrame storyFlowHandOverrideHandFrame3 = default;
			ref StoryFlowAnimationSubmission reference8 = default;
			object obj6 = default;
			StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder3 = default;
			IStoryFlowCharacterChannelPorts storyFlowCharacterChannelPorts = default;
			StoryFlowAnimationSubmission storyFlowAnimationSubmission = default;
			object obj = default;
			while (true)
			{
				StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder8;
				ref StoryFlowAnimationLayerSettings reference6;
				float num3;
				ref StoryFlowAnimationSubmission reference;
				object obj2;
				StoryFlowFrameSourceId storyFlowFrameSourceId;
				IStoryFlowCharacterChannelPorts storyFlowCharacterChannelPorts2;
				StoryFlowAnimationSubmission storyFlowAnimationSubmission2;
				object obj4;
				ref StoryFlowAnimationSubmission reference9;
				string text;
				StoryFlowHandOverrideHandFrame storyFlowHandOverrideHandFrame2;
				StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder;
				switch (num2)
				{
				case 28:
					storyFlowAnimationGraphSettingsBuilder8 = storyFlowAnimationGraphSettingsBuilder5;
					reference6 = ref reference3;
					num3 = Mathf.Clamp01((storyFlowHandOverrideHandFrame.weight));
					goto IL_04d5;
				case 11:
					if (num4 >= list.Count)
					{
						goto IL_02f6;
					}
					num2 = 6;
					break;
				case 6:
					_bindingBuffer.Add(new StoryFlowAnimationPlayableClipBinding(list[num4].key, list[num4].clip));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0388;
				case 21:
					reference = ref reference2;
					obj2 = obj3;
					storyFlowFrameSourceId = storyFlowHandOverrideHandFrame.sourceId;
					goto IL_0533;
				case 1:
					storyFlowCharacterChannelPorts2 = storyFlowCharacterChannelPorts3;
					storyFlowAnimationSubmission2 = storyFlowAnimationSubmission3;
					obj4 = LeftHandSentinelOwner;
					goto IL_0565;
				case 12:
					list = _emptyPoseStates;
					goto IL_00b8;
				case 25:
					reference9 = ref reference4;
					text = "HandOverrideLeft";
					goto IL_0503;
				case 7:
				{
					StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder6 = storyFlowAnimationGraphSettingsBuilder7;
					reference5.weight = weight;
					storyFlowAnimationLayerSettings.blendMode = storyFlowAnimationLayerDescriptor.defaultBlendMode;
					storyFlowAnimationLayerSettings.mask = avatarMask;
					storyFlowAnimationLayerSettings.applyFootIK = (byte)(0) != 0;
					storyFlowAnimationLayerSettings.normalizeOverlappedClipWeights = (byte)(1) != 0;
					((StoryFlowAnimationGraphSettingsBuilder)(storyFlowAnimationGraphSettingsBuilder6)).SetLayerSettings((storyFlowAnimationLayerSettings));
					num2 = (storyFlowHandOverrideHandFrame.hasOverride ? 2 : 12);
					break;
				}
				case 20:
					storyFlowCharacterChannelPorts2 = storyFlowCharacterChannelPorts3;
					storyFlowAnimationSubmission2 = storyFlowAnimationSubmission3;
					obj4 = RightHandSentinelOwner;
					goto IL_0565;
				case 16:
				{
					reference10 = new StoryFlowAnimationSubmission((string)trackId, sourceId, (StoryFlowTrackStateKind)(4), storyFlowAnimationLayerType, storyFlowAnimationLayerDescriptor.defaultPriority, storyFlowHandOverrideHandFrame.rootTime, storyFlowHandOverrideHandFrame.previousRootTime, _bindingBuffer, list2, ((StoryFlowAnimationGraphSettingsBuilder)(storyFlowAnimationGraphSettingsBuilder2)).Build(), (byte)(0) != 0, (byte)(0) != 0, storyFlowHandOverrideHandFrame.transitionDuration, storyFlowHandOverrideHandFrame.transitionCurve, ((StoryFlowHandOverrideContext)(this)).ResolveSentinelTransitionMode(in *(StoryFlowHandOverrideHandFrame*)((UIntPtr)(&storyFlowHandOverrideHandFrame)), ((isRight ? ((byte)1) : ((byte)0))) != 0));
					IStoryFlowCharacterChannelPorts ports = _ports;
					StoryFlowAnimationSubmission storyFlowAnimationSubmission5 = storyFlowAnimationSubmission4;
					if (!isRight)
					{
						storyFlowAnimationSubmission3 = storyFlowAnimationSubmission5;
						storyFlowCharacterChannelPorts3 = ports;
						num2 = 1;
					}
					else
					{
						storyFlowAnimationSubmission3 = storyFlowAnimationSubmission5;
						storyFlowCharacterChannelPorts3 = ports;
						num2 = 20;
					}
					break;
				}
				case 2:
					list = storyFlowHandOverrideHandFrame.clipStates;
					goto IL_00b8;
				case 4:
					_bindingBuffer.Clear();
					if (storyFlowHandOverrideHandFrame.hasOverride && list != null)
					{
						num2 = 13;
						break;
					}
					goto IL_02f6;
				case 19:
					reference9 = ref reference4;
					text = "HandOverrideRight";
					goto IL_0503;
				case 10:
					storyFlowAnimationGraphSettingsBuilder8 = storyFlowAnimationGraphSettingsBuilder5;
					reference6 = ref reference3;
					num3 = 1913848805;
					goto IL_04d5;
				case 17:
					storyFlowHandOverrideHandFrame = storyFlowHandOverrideHandFrame3;
					storyFlowAnimationLayerDescriptor = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)storyFlowAnimationLayerType));
					avatarMask = StoryFlowHandOverrideContext.ResolveMask(((isRight ? ((byte)1) : ((byte)0))) != 0);
					if (storyFlowHandOverrideHandFrame.hasOverride)
					{
						num2 = 26;
						break;
					}
					goto IL_02de;
				case 14:
					list2 = list;
					if (list2 == null)
					{
						num2 = 9;
						break;
					}
					goto IL_013f;
				case 9:
					list2 = _emptyPoseStates;
					goto IL_013f;
				case 26:
					if ((UnityEngine.Object)(avatarMask) == (UnityEngine.Object)(null))
					{
						num2 = 15;
						break;
					}
					goto IL_02de;
				default:
					storyFlowAnimationLayerType = (StoryFlowAnimationLayerType)num;
					num2 = ((!isRight) ? 0 : 23);
					break;
				case 22:
				{
					ref StoryFlowAnimationSubmission reference7 = ref reference8;
					object obj5 = obj6;
					if (!storyFlowHandOverrideHandFrame.hasOverride)
					{
						obj3 = obj5;
						reference2 = ref reference7;
						num2 = 24;
					}
					else
					{
						obj3 = obj5;
						reference2 = ref reference7;
						num2 = 21;
					}
					break;
				}
				case 13:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0388;
				case 0:
					storyFlowHandOverrideHandFrame2 = ((StoryFlowHandOverrideFrameResolver)(_frameResolver)).resolvedFrame.leftHand;
					goto IL_0499;
				case 3:
					if (!isRight)
					{
						reference4 = ref storyFlowAnimationSubmission4;
						num2 = 25;
					}
					else
					{
						reference4 = ref storyFlowAnimationSubmission4;
						num2 = 19;
					}
					break;
				case 27:
				{
					storyFlowAnimationGraphSettingsBuilder2 = storyFlowAnimationGraphSettingsBuilder3;
					((StoryFlowAnimationGraphSettingsBuilder)(storyFlowAnimationGraphSettingsBuilder2)).Begin((default));
					StoryFlowAnimationGraphSettingsBuilder storyFlowAnimationGraphSettingsBuilder4 = storyFlowAnimationGraphSettingsBuilder2;
					storyFlowAnimationLayerSettings = new StoryFlowAnimationLayerSettings
					{
						layerType = storyFlowAnimationLayerType,
						priority = storyFlowAnimationLayerDescriptor.defaultPriority
					};
					if (!storyFlowHandOverrideHandFrame.hasOverride)
					{
						reference3 = ref storyFlowAnimationLayerSettings;
						storyFlowAnimationGraphSettingsBuilder5 = storyFlowAnimationGraphSettingsBuilder4;
						num2 = 10;
					}
					else
					{
						reference3 = ref storyFlowAnimationLayerSettings;
						storyFlowAnimationGraphSettingsBuilder5 = storyFlowAnimationGraphSettingsBuilder4;
						num2 = 28;
					}
					break;
				}
				case 23:
					storyFlowHandOverrideHandFrame2 = ((StoryFlowHandOverrideFrameResolver)(_frameResolver)).resolvedFrame.rightHand;
					goto IL_0499;
				case 24:
					reference = ref reference2;
					obj2 = obj3;
					storyFlowFrameSourceId = default;
					goto IL_0533;
				case 15:
					((StoryFlowHandOverrideContext)(this)).LogMaskMissingOnce(((isRight ? ((byte)1) : ((byte)0))) != 0);
					storyFlowHandOverrideHandFrame = StoryFlowHandOverrideHandFrame.WithoutOverride();
					goto IL_02de;
				case 5:
					storyFlowAnimationGraphSettingsBuilder = _leftSettingsBuilder;
					goto IL_04a7;
				case 8:
					{
						((IStoryFlowChannelWritePorts)(storyFlowCharacterChannelPorts)).SubmitAnimation((storyFlowAnimationSubmission), (obj));
						return;
					}
					IL_02f6:
					num2 = 14;
					break;
					IL_04d5:
					weight = num3;
					reference5 = ref reference6;
					storyFlowAnimationGraphSettingsBuilder7 = storyFlowAnimationGraphSettingsBuilder8;
					num2 = 7;
					break;
					IL_0499:
					storyFlowHandOverrideHandFrame3 = storyFlowHandOverrideHandFrame2;
					num2 = 17;
					break;
					IL_0503:
					obj6 = text;
					reference8 = ref reference9;
					num2 = 22;
					break;
					IL_00b8:
					num2 = 4;
					break;
					IL_013f:
					num2 = 3;
					break;
					IL_0565:
					obj = obj4;
					storyFlowAnimationSubmission = storyFlowAnimationSubmission2;
					storyFlowCharacterChannelPorts = storyFlowCharacterChannelPorts2;
					num2 = 8;
					break;
					IL_02de:
					if (isRight)
					{
						storyFlowAnimationGraphSettingsBuilder = _rightSettingsBuilder;
						goto IL_04a7;
					}
					num2 = 5;
					break;
					IL_0533:
					sourceId = storyFlowFrameSourceId;
					trackId = obj2;
					reference10 = ref reference;
					num2 = 16;
					break;
					IL_04a7:
					storyFlowAnimationGraphSettingsBuilder3 = storyFlowAnimationGraphSettingsBuilder;
					num2 = 27;
					break;
					IL_0388:
					num2 = 11;
					break;
				}
			}
		}

		private StoryFlowTransitionMode ResolveSentinelTransitionMode(in StoryFlowHandOverrideHandFrame handFrame, bool isRight)
		{
			int num = 4;
			object obj2 = default;
			StoryFlowHandOverrideContext storyFlowHandOverrideContext2 = default;
			StoryFlowHandOverrideContext storyFlowHandOverrideContext3 = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				StoryFlowHandOverrideContext storyFlowHandOverrideContext;
				object obj;
				object obj3;
				switch (num)
				{
				case 5:
					return handFrame.transitionMode;
				default:
					if (handFrame.sourceKind == StoryFlowHandOverrideSourceKind.TrackExplicit)
					{
						num = 0;
						break;
					}
					goto IL_0036;
				case 8:
					if (handFrame.owner == null)
					{
						goto IL_0036;
					}
					num = 7;
					break;
				case 6:
					return (StoryFlowTransitionMode)(0);
				case 0:
					if (((StoryFlowTransitionMode)((int)handFrame.transitionMode)).StartsNewTransition())
					{
						num = 8;
						break;
					}
					goto IL_0036;
				case 7:
				{
					object owner = handFrame.owner;
					if (!isRight)
					{
						obj2 = owner;
						storyFlowHandOverrideContext2 = this;
						num = 3;
					}
					else
					{
						obj2 = owner;
						storyFlowHandOverrideContext2 = this;
						num = 1;
					}
					break;
				}
				case 1:
					storyFlowHandOverrideContext = storyFlowHandOverrideContext2;
					obj = obj2;
					obj3 = RightHandSentinelOwner;
					goto IL_00fd;
				case 9:
					num = (((StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>)(storyFlowHandOverrideContext3)).TryConsumeFreshInput((obj4), (obj5)) ? 2 : 6);
					break;
				case 3:
					storyFlowHandOverrideContext = storyFlowHandOverrideContext2;
					obj = obj2;
					obj3 = LeftHandSentinelOwner;
					goto IL_00fd;
				case 2:
					{
						return handFrame.transitionMode;
					}
					IL_00fd:
					obj5 = obj3;
					obj4 = obj;
					storyFlowHandOverrideContext3 = storyFlowHandOverrideContext;
					num = 9;
					break;
					IL_0036:
					num = 5;
					break;
				}
			}
		}

		private static AvatarMask ResolveMask(bool isRight)
		{
			int num = 2;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return storyFlowCharacterPerformConfig.handOverrideLeftMask;
				case 0:
					return storyFlowCharacterPerformConfig.handOverrideRightMask;
				}
				storyFlowCharacterPerformConfig = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
				if ((UnityEngine.Object)(storyFlowCharacterPerformConfig) == (UnityEngine.Object)(null))
				{
					return null;
				}
				num = (isRight ? 0 : 1);
			}
		}

		private void LogMaskMissingOnce(bool isRight)
		{
			int num = (isRight ? 6 : 0);
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 3:
					if (!isRight)
					{
						obj4 = "[HandOverride] 手部覆写主张缺少 AvatarMask（显式配置与角色表现总配置默认值都缺失），该手覆写不生效。手 = ";
						num = 7;
					}
					else
					{
						obj4 = "[HandOverride] 手部覆写主张缺少 AvatarMask（显式配置与角色表现总配置默认值都缺失），该手覆写不生效。手 = ";
						num = 4;
					}
					break;
				case 7:
					obj3 = obj4;
					text = "左手";
					goto IL_00ce;
				case 2:
					_hasLoggedLeftMaskMissing = (byte)(1) != 0;
					goto IL_0033;
				case 0:
					if (_hasLoggedLeftMaskMissing)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					_hasLoggedRightMaskMissing = (byte)(1) != 0;
					goto IL_0033;
				default:
					if (_hasLoggedRightMaskMissing)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					obj3 = obj4;
					text = "右手";
					goto IL_00ce;
				case 1:
					{
						StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)(obj2))), (UnityEngine.Object)(((IStoryFlowActorScope)(_ports)).actor));
						return;
					}
					IL_00ce:
					obj2 = text;
					obj = obj3;
					num = 1;
					break;
					IL_0033:
					num = 3;
					break;
				}
			}
		}

		public void Destroy()
		{
			((StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>)(this)).Clear();
			_derivedRight = null;
			_derivedLeft = null;
			_hasEverHadInput = (byte)(0) != 0;
			((StoryFlowHandOverrideFrameResolver)(_frameResolver)).Clear();
			((StoryFlowAnimationGraphSettingsBuilder)(_rightSettingsBuilder)).Clear();
			((StoryFlowAnimationGraphSettingsBuilder)(_leftSettingsBuilder)).Clear();
			((IStoryFlowChannelWritePorts)(_ports)).ReleaseAnimationOwner((RightHandSentinelOwner));
			((IStoryFlowChannelWritePorts)(_ports)).ReleaseAnimationOwner((LeftHandSentinelOwner));
		}

		public StoryFlowHandOverrideDebugSnapshot GetDebugSnapshot()
		{
			StoryFlowResolvedHandOverrideFrame storyFlowResolvedHandOverrideFrame = ((StoryFlowHandOverrideFrameResolver)(_frameResolver)).resolvedFrame;
			return new StoryFlowHandOverrideDebugSnapshot(storyFlowResolvedHandOverrideFrame.rightHand.hasOverride, storyFlowResolvedHandOverrideFrame.rightHand.sourceKind, StoryFlowHandOverrideContext.ResolveClipName((storyFlowResolvedHandOverrideFrame.rightHand)), storyFlowResolvedHandOverrideFrame.leftHand.hasOverride, storyFlowResolvedHandOverrideFrame.leftHand.sourceKind, StoryFlowHandOverrideContext.ResolveClipName((storyFlowResolvedHandOverrideFrame.leftHand)), ((StoryFlowDepartmentContextBase<StoryFlowHandOverrideSubmission, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>)(this)).submissionCount);
		}

		private static string ResolveClipName(StoryFlowHandOverrideHandFrame handFrame)
		{
			AnimationClip clip = default;
						goto __obf_state_95_default;
			__obf_state_95_4:
				if (handFrame.clipStates != null)
				{
					goto __obf_state_95_3;
				}
				goto IL_0051;
			__obf_state_95_3:
				if (handFrame.clipStates.Count == 0)
				{
					goto IL_0051;
				}
				goto __obf_state_95_0;
			__obf_state_95_0:
				clip = handFrame.clipStates[0].clip;
				if (!(UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
				{
					return "<Clip缺失>";
				}
				goto __obf_state_95_1;
			__obf_state_95_default:
				if (handFrame.hasOverride)
				{
					goto __obf_state_95_4;
				}
				goto IL_0051;
			__obf_state_95_1:
				{
					return ((UnityEngine.Object)(clip)).name;
				}
			IL_0051:
				return string.Empty;


		}

		protected unsafe override StoryFlowHandOverrideSubmission PrepareSubmission(StoryFlowHandOverrideSubmission submission)
		{
			int num = 4;
			List<StoryFlowAnimationClipState> list = default;
			IList<StoryFlowAnimationClipState> clipStates = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					list.Add(clipStates[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0070;
				case 5:
					num = ((num2 < clipStates.Count) ? 2 : 6);
					break;
				case 1:
					if (((StoryFlowSubmissionBufferPool<StoryFlowAnimationClipState>)(_clipStatesPool)).Owns((IList<StoryFlowAnimationClipState>)(clipStates)))
					{
						goto IL_0035;
					}
					num = 0;
					break;
				case 3:
					if (clipStates.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_0035;
				default:
					clipStates = submission.clipStates;
					if (clipStates != null)
					{
						num = 3;
						break;
					}
					goto IL_0035;
				case 0:
					list = new List<StoryFlowAnimationClipState>(clipStates.Count);
					num2 = 0;
					goto IL_0070;
				case 6:
					{
						return ((StoryFlowHandOverrideSubmission*)((nint)(&submission)))->WithClipStates((IList<StoryFlowAnimationClipState>)(list));
					}
					IL_0035:
					return submission;
					IL_0070:
					num = 5;
					break;
				}
			}
		}

		protected unsafe override bool AreEquivalent(StoredHandOverrideSubmission previousSubmission, StoryFlowHandOverrideSubmission currentSubmission)
		{
						goto __obf_state_96_default;
			__obf_state_96_1:
				if (previousSubmission.submission.transitionMode != currentSubmission.transitionMode)
				{
					goto IL_006a;
				}
				goto __obf_state_96_3;
			__obf_state_96_default:
				if (((StoryFlowFrameSourceId*)((nint)(&previousSubmission.submission.sourceId)))->Equals((currentSubmission.sourceId)))
				{
					goto __obf_state_96_5;
				}
				goto IL_006a;
			__obf_state_96_0:
				return (byte)(0) != 0;
			__obf_state_96_4:
				if (previousSubmission.submission.targetHands == currentSubmission.targetHands)
				{
					goto __obf_state_96_1;
				}
				goto IL_006a;
			__obf_state_96_5:
				if (previousSubmission.submission.sourceKind == currentSubmission.sourceKind)
				{
					goto __obf_state_96_4;
				}
				goto IL_006a;
			__obf_state_96_3:
				{
					return StoryFlowAnimationStateUtility.AreStatesEquivalent((IList<StoryFlowAnimationClipState>)(previousSubmission.submission.clipStates), (IList<StoryFlowAnimationClipState>)(currentSubmission.clipStates), (((byte)(0))) != 0);
				}
			IL_006a:
				goto __obf_state_96_0;


		}

		protected override StoredHandOverrideSubmission CreateStoredSubmission(object owner, StoryFlowHandOverrideSubmission submission, int submitOrder)
		{
			return new StoredHandOverrideSubmission(owner, submission, submitOrder);
		}

		protected override void OnSubmitted(StoryFlowDepartmentSubmitResult<StoryFlowHandOverrideSubmission> result)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (result.stored)
					{
						break;
					}
					return;
				case 1:
					_hasEverHadInput = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}
	}
}
