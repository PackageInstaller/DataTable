namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowProceduralMouthClipParams
	{
		[Tooltip("对话配置 ID（与 SayAction 同款）；口型烘焙数据按对话表 WwiseID 解析 LipsyncPrebake/{WwiseID}.asset")]
		public int dialogueId;

		[Tooltip("口型采样相对 Clip 局部时间的提前 / 滞后量（对齐旧版 uLipSyncBakedDataPlayer.timeOffset，默认提前 0.1s）")]
		[Range(-0.3f, 0.3f)]
		public float timeOffset = 2023944136;
	}
}
