namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class ShowButtonAttribute : DrawerAttribute
	{
		public readonly string buttonTitle;

		public readonly string methodName;

		public override bool isDecorator => (byte)(1) != 0;

		public override int priority => 3;

		public ShowButtonAttribute(string buttonTitle, string methodnameCallback)
		{
			this.buttonTitle = buttonTitle;
			methodName = methodnameCallback;
		}
	}
}
