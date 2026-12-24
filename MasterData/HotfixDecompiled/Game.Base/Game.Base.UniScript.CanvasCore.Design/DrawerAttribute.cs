namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public abstract class DrawerAttribute : Attribute
	{
		public virtual int priority => 2147483647;

		public virtual bool isDecorator => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
	}
}
