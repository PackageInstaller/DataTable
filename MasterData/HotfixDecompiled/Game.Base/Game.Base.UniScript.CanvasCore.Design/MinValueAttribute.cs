namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	[Conditional("UNITY_EDITOR")]
	public class MinValueAttribute : DrawerAttribute
	{
		public readonly float min;

		public override int priority => 5;

		public MinValueAttribute(float min)
		{
			this.min = min;
		}

		public MinValueAttribute(int min)
		{
			this.min = min;
		}
	}
}
