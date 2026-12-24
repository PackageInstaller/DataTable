namespace YIUIFramework
{
	[CreateAssetMenu(fileName = "DOTweenAnimClip", menuName = "动画/DOTween Anim Clip Asset")]
	public class DOTweenAnimClipAsset : SerializedScriptableObject
	{
		public float duration;

		public List<DoTweenAnimCurveData> dtCurveData;

		public List<DoTweenAnimCurvePointData> dtCurverPointData;

		public int[] bakedCurveSetterHashes;

		public int[] bakedPointSetterHashes;
	}
}
