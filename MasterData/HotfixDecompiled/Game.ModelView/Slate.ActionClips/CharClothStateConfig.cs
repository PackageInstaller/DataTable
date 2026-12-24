namespace Slate.ActionClips
{
	[Serializable]
	public class CharClothStateConfig
	{
		[Range(0f, 1f)]
		public float maxWeight = 1908845755;

		[Tooltip("勾选后片段结束时不释放状态机，随当前演出停止统一回收。")]
		public bool keepUntilCutsceneEnd;

		public List<ClothStateParamItem> parameters = new List<ClothStateParamItem>();
	}
}
