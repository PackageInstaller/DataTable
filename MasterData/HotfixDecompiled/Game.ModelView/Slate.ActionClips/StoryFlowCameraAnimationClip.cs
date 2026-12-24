namespace Slate.ActionClips
{
	[Name("StoryFlow 动画镜头Clip")]
	[Description("使用 AnimationClip 驱动 Cinemachine 虚拟镜头的镜头 Clip，可通过重叠与其它镜头混合。")]
	[Attachable(new System.Type[] { typeof(StoryFlowCameraTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowCameraAnimationClip : StoryFlowCameraClipBase, IStoryFlowSourceRangeTimelineClip
	{
		[Required]
		[UnityEngine.Header("镜头动画")]
		[InspectorName("动画片段")]
		public AnimationClip animationClip;

		[UnityEngine.Header("播放区间")]
		[InspectorName("源起始时间")]
		[Tooltip("源镜头动画播放区间的起始时间，不能超过源动画长度，也不能超过结束时间。")]
		[FormerlySerializedAs("startTime")]
		public float sourceStartTime;

		[InspectorName("源结束时间")]
		[Tooltip("源镜头动画播放区间的结束时间，可超过源动画长度；超出部分会从源动画开头循环采样。")]
		[FormerlySerializedAs("endTime")]
		public float sourceEndTime;

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Slate.ActionClip)(this)).info;
					case 2:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null)) ? 1 : 2);
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_669_default;
				__obf_state_669_1:
					return (((AnimationClip)(animationClip)).legacy ? 1 : 0) == 0;
				__obf_state_669_default:
					if (((Slate.ActionClip)(this)).root != null)
					{
						goto __obf_state_669_2;
					}
					goto IL_001e;
				__obf_state_669_2:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						goto __obf_state_669_1;
					}
					goto IL_001e;
				__obf_state_669_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_001e:
					goto __obf_state_669_0;


			}
		}

		UnityEngine.Object IStoryFlowSourceRangeTimelineClip.storyFlowSourceAsset => animationClip;

		float IStoryFlowSourceRangeTimelineClip.storyFlowSourceAssetLength
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((AnimationClip)(animationClip)).length;
					}
					num = 0;
				}
			}
		}

		bool IStoryFlowSourceRangeTimelineClip.hasStoryFlowSourceAsset => (UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null);

		float IStoryFlowSourceRangeTimelineClip.sourceStartTime
		{
			get
			{
				return sourceStartTime;
			}
			set
			{
				sourceStartTime = value;
			}
		}

		float IStoryFlowSourceRangeTimelineClip.sourceEndTime
		{
			get
			{
				return sourceEndTime;
			}
			set
			{
				sourceEndTime = value;
			}
		}

		public float GetPlayRangeLength()
		{
			return StoryFlowSourceRangeUtility.GetPlayRangeLength((IStoryFlowSourceRangeTimelineClip)(this));
		}

		public float GetSampleTime(float localTime)
		{
			return StoryFlowSourceRangeUtility.GetSourceTime((IStoryFlowSourceRangeTimelineClip)(this), (localTime), (StoryFlowSourcePlaybackMode)(0));
		}

		protected override void OnCreate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnCreate();
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					sourceStartTime = 1913848805;
					sourceEndTime = Mathf.Max((240918158), (((AnimationClip)(animationClip)).length));
					((Slate.ActionClip)(this)).length = (((StoryFlowCameraAnimationClip)(this)).GetPlayRangeLength());
					return;
				}
				num = 1;
			}
		}

		public override StoryFlowCameraClipState CreateCameraState(float localTime, float weight, float blendDuration, int order)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num3 = 1913848805;
						goto IL_0054;
					}
					num = 0;
					break;
				case 0:
					num3 = ((StoryFlowCameraAnimationClip)(this)).GetSampleTime((localTime));
					goto IL_0054;
				case 2:
					{
						float sampleTime = num2;
						return new StoryFlowCameraClipState(((StoryFlowBlendableDirectorActionClip)(this)).CreateClipIdentity(), ((Slate.ActionClip)(this)).info, (StoryFlowCameraClipKind)2, weight, order, sampleTime, blendDuration, ((StoryFlowCameraClipBase)(this)).IsBlendInActive((localTime)), animationClip, StoryFlowCameraPoseData.Default, default, nearClipPlane, farClipPlane);
					}
					IL_0054:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		public override AnimationClip GetAnimationClip()
		{
			return animationClip;
		}

		public override float GetAnimationTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						return 943836882;
					}
					break;
				case 1:
					return ((StoryFlowCameraAnimationClip)(this)).GetSampleTime((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime - ((Slate.ActionClip)(this)).startTime));
				}
				num = 1;
			}
		}
	}
}
