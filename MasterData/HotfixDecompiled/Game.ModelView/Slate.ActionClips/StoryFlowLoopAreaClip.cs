namespace Slate.ActionClips
{
	[Name("StoryFlow 循环区间")]
	[Description("标记一个循环播放区间。播放到 Clip 结尾时，Cutscene 会跳回 Clip 开头继续播放。")]
	[Attachable(new System.Type[] { typeof(StoryFlowLoopAreaTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowLoopAreaClip : DirectorActionClip, IStoryFlowTimelineClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((240918158), (value));
			}
		}

		public override bool loop
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					default:
						num = ((!StoryFlowLoopAreaJumpExemption.IsExempt((Slate.IDirector)(((Slate.ActionClip)(this)).root))) ? 3 : 4);
						break;
					case 4:
						return (byte)(0) != 0;
					case 3:
						num = ((!StoryFlowLoopAreaJumpExemption.HasJumpedOut((Slate.IDirector)(((Slate.ActionClip)(this)).root), (((Slate.ActionClip)(this)).endTime))) ? 1 : 2);
						break;
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}
			set
			{
			}
		}

		public override bool isValid => ((Slate.ActionClip)(this)).root != null;

		public override string info => StoryFlowSequencer.StoryFlowStringUtility.Format((string)("Loop {0:0.###}s → {1:0.###}s"), (((Slate.ActionClip)(this)).startTime), (((Slate.ActionClip)(this)).endTime));

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
			((UnityEngine.Object)(this)).name = (string)("StoryFlow Loop Area");
		}
	}
}
