namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class ShowIfAttribute : DrawerAttribute
	{
		public readonly string fieldName;

		public readonly int checkValue;

		public override bool isDecorator => (byte)(1) != 0;

		public override int priority => 1;

		public ShowIfAttribute(string fieldName, int checkValue)
		{
			this.fieldName = fieldName;
			this.checkValue = checkValue;
		}
	}
}
