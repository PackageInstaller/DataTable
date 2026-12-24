namespace VGame.Mono
{
	[CreateAssetMenu(fileName = "CurveAsset", menuName = "VGame/Curve", order = 0)]
	public class CurveAsset : ScriptableObject
	{
		public AnimationCurve Value;
	}
}
