namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowSitHeightClipParams
	{
		[Tooltip("骨盆的世界 Y 轴偏移量（负值 = 下沉）；body/手/非钉扎脚的基准同步偏移。")]
		public float heightOffset;

		[Tooltip("高度下降时脚钉在动画位（= 钉地），膝盖随身体下沉弯曲。")]
		public bool useFootPin = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("高度上升时脚是否也钉地（默认开）；关闭则脚跟随身体上升。")]
		public bool useFootPinWhenBodyUp = (byte)(1) != 0;
	}
}
