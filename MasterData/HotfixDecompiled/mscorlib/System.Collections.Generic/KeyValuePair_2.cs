namespace System.Collections.Generic
{
	[Serializable]
	public readonly struct KeyValuePair<TKey, TValue>(TKey key, TValue value)
	{
		private readonly TKey key = key;

		private readonly TValue value = value;

		public TKey Key => key;

		public TValue Value => value;

		public override string ToString()
		{
			return KeyValuePair.PairToString(Key, Value);
		}

		public void Deconstruct(out TKey key, out TValue value)
		{
			key = Key;
			value = Value;
		}
	}
}
