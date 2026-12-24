namespace VGame.Model
{
	[AttributeUsage(AttributeTargets.Class)]
	public class CultivationCharacterCheckerBindingAttribute : BaseAttribute
	{
		public ECultivationCharacterPropertyType PropertyType { get; }

		public CultivationCharacterCheckerBindingAttribute(ECultivationCharacterPropertyType type)
		{
			PropertyType = type;
		}
	}
}
