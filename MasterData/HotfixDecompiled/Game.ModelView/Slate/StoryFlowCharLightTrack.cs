namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 角色光照模板轨道")]
	[Description("承载角色光照模板 Clip：区间内设置角色 Cutscene 光照层，空态清除该 Clip 设置的层。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/角色光照")]
	public class StoryFlowCharLightTrack : StoryFlowClipDrivenTrackBase
	{
		public override string trackDisplayName => "StoryFlow 角色光照模板轨道";

		public override string info => "角色光照模板";
	}
}
