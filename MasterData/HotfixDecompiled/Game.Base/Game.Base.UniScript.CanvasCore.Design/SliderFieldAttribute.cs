namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	[Conditional("UNITY_EDITOR")]
	public class SliderFieldAttribute : DrawerAttribute
	{
		public readonly float min;

		public readonly float max;

		public SliderFieldAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		public SliderFieldAttribute(int min, int max)
		{
			this.min = min;
			this.max = max;
		}
	}
}
