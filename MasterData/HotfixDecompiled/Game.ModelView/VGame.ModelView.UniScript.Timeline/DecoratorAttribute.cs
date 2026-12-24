namespace VGame.ModelView.UniScript.Timeline
{
	public class DecoratorAttribute : Attribute
	{
		public readonly System.Type targetType;

		public DecoratorAttribute(System.Type targetType)
		{
			this.targetType = targetType;
		}
	}
}
