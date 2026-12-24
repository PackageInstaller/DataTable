namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 镜头抖动轨道")]
	[Description("承载镜头抖动 Clip：区间内三段式（淡入/恒定/淡出）驱动全局镜头震动，空态停止。")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Category("StoryFlow 序列器/镜头")]
	public class StoryFlowCameraShakeTrack : StoryFlowClipDrivenTrackBase
	{
		public override string trackDisplayName => "StoryFlow 镜头抖动轨道";

		public override string info => "镜头抖动";
	}
}
