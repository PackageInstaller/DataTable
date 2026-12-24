namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 循环区间轨道")]
	[Description("用于在时间轴上标记可循环播放的区间。播放进入循环区间后，Slate 会在区间结尾跳回区间开头。")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Category("StoryFlow 序列器/播放控制")]
	public class StoryFlowLoopAreaTrack : StoryFlowSequencerPlaybackConfigTrackBase
	{
		public override string info => "循环区间标记";

		public override string trackDisplayName => "StoryFlow 循环区间轨道";
	}
}
