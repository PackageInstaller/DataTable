namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class CallbackAttribute : DrawerAttribute
	{
		public readonly string methodName;

		public override bool isDecorator => (byte)(1) != 0;

		public override int priority => ExprUtility.Add((2018297415), (-2018297411));

		public CallbackAttribute(string methodName)
		{
			this.methodName = methodName;
		}
	}
}
