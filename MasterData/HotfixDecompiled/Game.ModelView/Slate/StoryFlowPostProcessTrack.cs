namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 后处理模板轨道")]
	[Description("承载后处理模板 Clip：区间内注册场景后处理，空态反注册；跨段同模板由注册表实例保留 + Reuse 承接。")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Category("StoryFlow 序列器/后期")]
	public class StoryFlowPostProcessTrack : StoryFlowClipDrivenTrackBase
	{
		public override string trackDisplayName => "StoryFlow 后处理模板轨道";

		public override string info => "后处理模板";
	}
}
