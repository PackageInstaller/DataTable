namespace VGame.ModelView
{
	public sealed class TurnResRefComparer : IEqualityComparer<object>
	{
		public static readonly TurnResRefComparer Instance = new TurnResRefComparer();

		public new bool Equals(object x, object y)
		{
			return x == y;
		}

		public int GetHashCode(object obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}
	}
}
