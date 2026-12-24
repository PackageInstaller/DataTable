namespace Animancer
{
	public class ListPool<T> : CollectionPool<T, List<T>>
	{
		public static ListPool<T> Instance = new ListPool<T>();

		protected override List<T> New()
		{
			return new List<T>();
		}
	}
}
