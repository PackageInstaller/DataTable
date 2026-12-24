namespace YIUIFramework
{
	[Serializable]
	public abstract class SortingDataBase
	{
		public int Offset;

		public abstract bool Apply(int baseOrder);
	}
}
