namespace YIUIFramework
{
	[Serializable]
	public struct SerializedKVPair<TKey, TValue>(TKey key, TValue value)
	{
		public TKey Key = key;

		public TValue Value = value;
	}
}
