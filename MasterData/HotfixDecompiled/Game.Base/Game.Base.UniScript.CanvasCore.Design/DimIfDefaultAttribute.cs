namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class DimIfDefaultAttribute : DrawerAttribute
	{
		public override bool isDecorator => (byte)(1) != 0;

		public override int priority => ExprUtility.Multiply((-1691519837), (0));
	}
}
