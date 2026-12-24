namespace Game.Base.UniScript.CanvasCore.Design
{
	[Conditional("UNITY_EDITOR")]
	public class FPRangeAttribute : Attribute
	{
		public float Min { get; private set; }

		public float Max { get; private set; }

		public FPRangeAttribute(float min, float max)
		{
			((FPRangeAttribute)(this)).Min = (min);
			((FPRangeAttribute)(this)).Max = (max);
		}
	}
}
