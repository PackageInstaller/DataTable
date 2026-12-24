namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowBodyAnimationParams
	{
		[Tooltip("配表 ID：从 Body 动画配表下拉选择；直填资源 ID：一次性资产免填表")]
		public StoryFlowBodyAnimationClipRef animationClipRef = new StoryFlowBodyAnimationClipRef();

		[Tooltip("按角色表现总配置中的动画镜像表把骨骼左右互换；镜像表未配置时该开关无效果")]
		public bool mirrorAnim;

		[Tooltip("勾选后本 Clip 生效范围内面部轨道（眉眼/嘴部/眨眼/闭眼/程序化眨眼）随权重让位，body 自带的面部动画即最终表现（A 类电影动画资产天然勾选）")]
		public bool isFullCharacterAnim;

		[Tooltip("按 Body 动画配表 ID 查询手持物映射表，自动挂载关联手持物；仅配表 ID 模式有效")]
		public bool useBodyRelevantHandheld;

		[Tooltip("本 Clip 开始播放时补一次眨眼；需同时处于程序化眨眼 Clip 覆盖区间且其\"动作切换时眨眼\"开启")]
		public bool useBodySwitchBlink;
	}
}
