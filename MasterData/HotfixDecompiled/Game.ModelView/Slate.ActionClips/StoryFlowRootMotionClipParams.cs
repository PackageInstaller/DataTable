namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowRootMotionClipParams
	{
		[Tooltip("RootMotion 累计位移/旋转曲线资产引用（相对本段起点的 delta，经资源 key 缓存解析）")]
		public StoryFlowRootMotionAssetRef rootMotionAssetRef = new StoryFlowRootMotionAssetRef();

		[Tooltip("启用 RootMotion 起始点层：出发位姿取资产上的起始位置/旋转（世界坐标）；不启用时绝对位置由槽位站位负责")]
		public bool useStartTransform;

		[Tooltip("镜像根运动的位移与转向；需与肢体层 Clip 的镜像开关配合，否则动作与位移方向不一致")]
		public bool mirror;
	}
}
