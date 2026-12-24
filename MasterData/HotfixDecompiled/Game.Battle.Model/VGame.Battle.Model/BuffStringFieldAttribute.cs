namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.All)]
	public class BuffStringFieldAttribute : System.Attribute
	{
		public int index;

		public BuffStringFieldAttribute(int i)
		{
			index = i;
		}
	}
}
