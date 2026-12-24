public abstract class SerializableHashSetBase
{
	public abstract class Storage
	{
	}

	protected class HashSet<TValue> : System.Collections.Generic.HashSet<TValue>
	{
		public HashSet()
		{
		}

		public HashSet(ISet<TValue> set)
			: base((IEnumerable<TValue>)set)
		{
		}

		public HashSet(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
