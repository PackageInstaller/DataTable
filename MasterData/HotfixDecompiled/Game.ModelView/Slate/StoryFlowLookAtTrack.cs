namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 看向层轨道")]
	[Description("StoryFlow 角色看向轨道，支持看向相机/角色身体部位/场景物体。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/程序化层")]
	public sealed class StoryFlowLookAtTrack : StoryFlowSequencerTrackBase
	{
		private readonly struct StoryFlowLookAtClipState(StoryFlowLookAtClip clip, float localTime, int submitOrder)
		{
			public readonly StoryFlowLookAtClip clip = clip;

			public readonly float localTime = localTime;

			public readonly int submitOrder = submitOrder;
		}

		[UnityEngine.Header("未覆盖区域(None)看向参数")]
		[Tooltip("未覆盖区域（无看向目标）时的身体看向强度；None 区域默认 0（无看向）")]
		[Range(0f, 1f)]
		public float noneBodyLookAtStrength;

		[Tooltip("未覆盖区域（无看向目标）时的看向上限")]
		[Range(0f, 180f)]
		public float noneBodyStopLookingAbove = 300592973;

		[Tooltip("未覆盖区域（无看向目标）时的肩臂补偿权重")]
		[Range(0f, 1f)]
		public float noneCompensationWeight;

		[Tooltip("未覆盖区域（无看向目标）时切换补偿权重的平滑过渡时间（秒）")]
		[Range(0f, 3f)]
		public float noneCompensationWeightBlendTime = 1908845755;

		[Tooltip("目标转为 None（取消看向）时头部回正的平滑过渡时长（秒），0 = 按角度自适应（0.6~2秒）")]
		[Range(0f, 3f)]
		public float noneBodyRotateDuration;

		[Tooltip("未覆盖区域（无看向目标）时的眼睛跟随强度；None 区域默认 0（无跟随）")]
		[Range(0f, 1f)]
		public float noneEyesLookAtStrength;

		[Tooltip("未覆盖区域（无看向目标）时的眼睛旋转速度")]
		[Range(0f, 1f)]
		public float noneEyesRotationSpeed = 1908845755;

		[Tooltip("未覆盖区域（无看向目标）时的看向上限")]
		[Range(0f, 180f)]
		public float noneEyesStopLookingAbove = 599129652;

		[Tooltip("未覆盖区域（无看向目标）时的随机眼动强度——独立于看向目标与强度，无目标区域仍实际生效")]
		[Range(0f, 1f)]
		public float noneEyesRandomMoveAmount = 1671585825;

		[Tooltip("未覆盖区域（无看向目标）时的随机眼动频率——独立于看向目标与强度，无目标区域仍实际生效")]
		[Range(0f, 1f)]
		public float noneEyesRandomMoveSpeed = 1908845755;

		[Tooltip("未覆盖区域（无看向目标）时的随机眼动模式——独立于看向目标与强度，无目标区域仍实际生效；不明确时选择Default")]
		public StoryFlowLookAtRandomMoveType noneEyesRandomMoveType;

		private readonly List<StoryFlowLookAtClipState> _lookAtClipStates = new List<StoryFlowLookAtClipState>();

		private readonly List<StoryFlowLookAtClip> _orderedClips = new List<StoryFlowLookAtClip>();

		public override string info => "看向层 Clip";

		public override string trackDisplayName => "StoryFlow 看向层轨道";

		protected override bool releaseOwnerFullyOnExit => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override bool earlyOutWhenNoClipCoverage => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseCharacterRuntimeOwnerAndBuffers(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void ClearTrackFrameBuffers()
		{
			_lookAtClipStates.Clear();
			_orderedClips.Clear();
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowLookAtTrack)(this)).SubmitCoveredStates((rootTime), (previousTime));
					return;
				default:
					((StoryFlowLookAtTrack)(this)).CollectLookAtClipStates((rootTime), (List<StoryFlowLookAtTrack.StoryFlowLookAtClipState>)(_lookAtClipStates));
					num = ((_lookAtClipStates.Count > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
					break;
				case 1:
					((StoryFlowLookAtTrack)(this)).SubmitNoneState((rootTime), (previousTime));
					return;
				}
			}
		}

		private void SubmitCoveredStates(float rootTime, float previousTime)
		{
			Animator animator = default;
			int num2 = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
						goto __obf_state_392_default;
			__obf_state_392_3:
				animator = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<Animator>();
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_392_5;
				}
				goto IL_006f;
			__obf_state_392_6:
				((StoryFlowLookAtClip)(_lookAtClipStates[num2].clip)).SubmitLookAtState((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent), (this), (((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0))), (rootTime), (previousTime));
				num2 = ExprUtility.Add((num2), (1));
				goto IL_005f;
			__obf_state_392_default:
				storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
				if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_392_4;
				}
				return;
			__obf_state_392_5:
				((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).InitLookAt((StoryFlowLookAtSetting)(null), (Animator)(animator));
				goto IL_006f;
			__obf_state_392_1:
				num2 = 0;
				goto IL_005f;
			__obf_state_392_4:
				if (!((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).hasLookAt)
				{
					goto __obf_state_392_3;
				}
				goto IL_006f;
			__obf_state_392_0:
				{
					if (num2 < _lookAtClipStates.Count)
					{
						goto __obf_state_392_6;
					}
					return;
				}
			IL_005f:
				goto __obf_state_392_0;
			IL_006f:
				goto __obf_state_392_1;


		}

		private void SubmitNoneState(float rootTime, float previousTime)
		{
			int num = 1;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).hasLookAt)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitLookAt((StoryFlowLookAtSubmission.CreateNone((((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((ExprUtility.Multiply((-1691519837), (0))))), (rootTime), (previousTime), (string)(((CutsceneTrack)(this)).name), (((StoryFlowLookAtTrack)(this)).BuildNoneParams()))), (this));
					return;
				}
				storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
				if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private StoryFlowLookAtParams BuildNoneParams()
		{
			return new StoryFlowLookAtParams(noneBodyLookAtStrength, noneBodyStopLookingAbove, noneEyesLookAtStrength, noneEyesRotationSpeed, noneEyesStopLookingAbove, noneEyesRandomMoveAmount, noneEyesRandomMoveSpeed, noneEyesRandomMoveType, noneCompensationWeight, noneCompensationWeightBlendTime, noneBodyRotateDuration);
		}

		private void CollectLookAtClipStates(float rootTime, List<StoryFlowLookAtClipState> results)
		{
			StoryFlowLookAtClip storyFlowLookAtClip = default;
			int num2 = default;
						goto __obf_state_393_default;
			__obf_state_393_1:
				{
					float localTime = Mathf.Clamp((rootTime - ((Slate.ActionClip)(storyFlowLookAtClip)).startTime), (1913848805), (((Slate.ActionClip)(storyFlowLookAtClip)).length));
					results.Add(new StoryFlowLookAtClipState(storyFlowLookAtClip, localTime, num2));
					goto IL_009e;
				}
			__obf_state_393_5:
				storyFlowLookAtClip = _orderedClips[num2];
				if (!(rootTime < ((Slate.ActionClip)(storyFlowLookAtClip)).startTime))
				{
					goto __obf_state_393_2;
				}
				goto IL_009e;
			__obf_state_393_4:
				num2 += 1;
				goto IL_00c4;
			__obf_state_393_0:
				if (num2 >= _orderedClips.Count)
				{
					return;
				}
				goto __obf_state_393_5;
			__obf_state_393_2:
				if (!(rootTime >= ((Slate.ActionClip)(storyFlowLookAtClip)).endTime))
				{
					goto __obf_state_393_1;
				}
				goto IL_009e;
			__obf_state_393_default:
				{
					results.Clear();
					((StoryFlowSequencerTrackBase)(this)).CollectOrderedClips<StoryFlowLookAtClip>((List<StoryFlowLookAtClip>)(_orderedClips), (Func<StoryFlowLookAtClip, bool>)(null));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c4;
				}
			IL_009e:
				goto __obf_state_393_4;
			IL_00c4:
				goto __obf_state_393_0;


		}
	}
}
