namespace ET
{
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public class UniqueIdAttribute : Attribute
	{
		public int Min;

		public int Max;

		public UniqueIdAttribute(int min = int.MinValue, int max = int.MaxValue)
		{
			Min = min;
			Max = max;
		}
	}
}
