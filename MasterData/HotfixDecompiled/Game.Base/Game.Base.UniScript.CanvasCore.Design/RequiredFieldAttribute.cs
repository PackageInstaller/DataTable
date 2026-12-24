namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class RequiredFieldAttribute : DrawerAttribute
	{
		public override bool isDecorator => (byte)(0) != 0;

		public override int priority => 2;
	}
}
