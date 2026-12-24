namespace System.Linq.Expressions
{
	internal static class ArrayBuilderExtensions
	{
		public static ReadOnlyCollection<T> ToReadOnly<T>(this ArrayBuilder<T> builder)
		{
			return new TrueReadOnlyCollection<T>(builder.ToArray());
		}
	}
}
