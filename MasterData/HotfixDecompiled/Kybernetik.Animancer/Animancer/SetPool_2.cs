namespace Animancer
{
	public class SetPool<T> : CollectionPool<T, HashSet<T>>
	{
		public static SetPool<T> Instance = new SetPool<T>();

		protected override HashSet<T> New()
		{
			return new HashSet<T>();
		}
	}
}
