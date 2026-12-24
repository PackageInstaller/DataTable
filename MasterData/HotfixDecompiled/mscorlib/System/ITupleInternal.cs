namespace System
{
	internal interface ITupleInternal : ITuple
	{
		string ToString(StringBuilder sb);

		int GetHashCode(IEqualityComparer comparer);
	}
}
