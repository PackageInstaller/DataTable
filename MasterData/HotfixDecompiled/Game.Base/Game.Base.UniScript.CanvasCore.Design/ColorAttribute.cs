namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Class)]
	public class ColorAttribute : Attribute
	{
		public readonly string hexColor;

		public readonly string hexColor2;

		public ColorAttribute(string hexColor, string hexColor2 = "eed9a7")
		{
			this.hexColor = hexColor;
			this.hexColor2 = hexColor2;
		}
	}
}
