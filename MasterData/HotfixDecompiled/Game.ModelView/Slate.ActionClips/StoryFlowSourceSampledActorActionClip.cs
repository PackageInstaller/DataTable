namespace Slate.ActionClips
{
	public abstract class StoryFlowSourceSampledActorActionClip : StoryFlowActorActionClipBase, ISubClipContainable, IDirectable, IStoryFlowSourceRangeTimelineClip
	{
		[UnityEngine.Header("播放区间")]
		[HideInInspector]
		[InspectorName("源起始时间")]
		[Tooltip("源资源播放区间的起始时间，不能超过源资源长度，也不能超过结束时间。")]
		[FormerlySerializedAs("startTime")]
		public float sourceStartTime;

		[HideInInspector]
		[InspectorName("源结束时间")]
		[Tooltip("源资源播放区间的结束时间，可超过源资源长度；超出部分会从源资源开头循环采样。")]
		[FormerlySerializedAs("endTime")]
		public float sourceEndTime;

		[SerializeField]
		[HideInInspector]
		private StoryFlowSourcePlaybackMode _sourcePlaybackMode;

		public StoryFlowSourcePlaybackMode sourcePlaybackMode
		{
			get
			{
				return _sourcePlaybackMode;
			}
			set
			{
				_sourcePlaybackMode = value;
			}
		}

		protected virtual bool showMatchSourceAssetLengthButton => (byte)(1) != 0;

		float ISubClipContainable.subClipOffset
		{
			get
			{
				return 0f - sourceStartTime;
			}
			set
			{
				((StoryFlowSourceSampledActorActionClip)(this)).SetPlayRangeStart((0f - value));
			}
		}

		float ISubClipContainable.subClipLength
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((StoryFlowSourceSampledActorActionClip)(this)).hasSourceAsset)
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((StoryFlowSourceSampledActorActionClip)(this)).GetPlayRangeLength();
					}
					num = 0;
				}
			}
		}

		float ISubClipContainable.subClipSpeed => 1908845755;

		public override bool canCrossBlend => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected abstract UnityEngine.Object sourceAsset { get; }

		protected abstract float sourceAssetLength { get; }

		protected virtual bool hasSourceAsset => (UnityEngine.Object)(((StoryFlowSourceSampledActorActionClip)(this)).sourceAsset) != (UnityEngine.Object)(null);

		protected virtual bool timelineLengthControlsSourceRange => (byte)(1) != 0;

		protected virtual bool showSourceRangeControls => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected virtual bool forceFullSourceRange => (byte)(0) != 0;

		protected virtual bool showSourcePlaybackModeControls => (byte)(1) != 0;

		UnityEngine.Object IStoryFlowSourceRangeTimelineClip.storyFlowSourceAsset => ((StoryFlowSourceSampledActorActionClip)(this)).sourceAsset;

		float IStoryFlowSourceRangeTimelineClip.storyFlowSourceAssetLength => ((StoryFlowSourceSampledActorActionClip)(this)).sourceAssetLength;

		bool IStoryFlowSourceRangeTimelineClip.hasStoryFlowSourceAsset => ((StoryFlowSourceSampledActorActionClip)(this)).hasSourceAsset;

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

		protected override void OnCreate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StoryFlowSourceSampledActorActionClip)(this)).UseFullSourceRange();
					return;
				case 1:
					((Slate.ActionClip)(this)).TryMatchSubClipLength();
					return;
				case 3:
					num = (((StoryFlowSourceSampledActorActionClip)(this)).forceFullSourceRange ? 2 : 1);
					continue;
				}
				((Slate.ActionClip)(this)).OnCreate();
				if (((StoryFlowSourceSampledActorActionClip)(this)).hasSourceAsset)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		protected float GetMaxSourceTime()
		{
			return StoryFlowSourceRangeUtility.GetMaxSourceTime((IStoryFlowSourceRangeTimelineClip)(this));
		}

		protected float GetEffectiveEndTime()
		{
			return StoryFlowSourceRangeUtility.GetEffectiveEndTime((IStoryFlowSourceRangeTimelineClip)(this));
		}

		public float GetPlayRangeLength()
		{
			return StoryFlowSourceRangeUtility.GetPlayRangeLength((IStoryFlowSourceRangeTimelineClip)(this));
		}

		protected void UseFullSourceRange()
		{
			sourceStartTime = 1913848805;
			sourceEndTime = Mathf.Max((240918158), (((StoryFlowSourceSampledActorActionClip)(this)).sourceAssetLength));
		}

		protected void SetPlayRangeStart(float value)
		{
			StoryFlowSourceRangeUtility.SetPlayRangeStart((IStoryFlowSourceRangeTimelineClip)(this), (value));
		}

		protected void SetPlayRangeEnd(float value)
		{
			StoryFlowSourceRangeUtility.SetPlayRangeEnd((IStoryFlowSourceRangeTimelineClip)(this), (value));
		}

		public float GetSampleTime(float time)
		{
			return ((StoryFlowSourceSampledActorActionClip)(this)).GetSourceTime((time));
		}

		protected float GetSampleTime(float time, float resolvedSourceLength)
		{
			return StoryFlowSourceRangeUtility.GetSourceTime((sourceStartTime), (sourceEndTime), (((byte)(1))) != 0, (resolvedSourceLength), (time), (StoryFlowSourcePlaybackMode)((int)_sourcePlaybackMode));
		}

		protected float GetSourceTime(float time)
		{
			return StoryFlowSourceRangeUtility.GetSourceTime((IStoryFlowSourceRangeTimelineClip)(this), (time), (StoryFlowSourcePlaybackMode)((int)_sourcePlaybackMode));
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
