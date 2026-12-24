namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.All)]
	public class BuffFieldAttribute : System.Attribute
	{
		public int index;

		public BuffFieldAttribute(int i)
		{
			index = i;
		}
	}
}
