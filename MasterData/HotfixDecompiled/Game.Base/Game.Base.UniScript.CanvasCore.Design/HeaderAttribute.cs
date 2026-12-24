namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class HeaderAttribute : DrawerAttribute
	{
		public readonly string title;

		public override bool isDecorator => (byte)(1) != 0;

		public HeaderAttribute(string title)
		{
			this.title = title;
		}
	}
}
