namespace YIUIFramework
{
	[Serializable]
	public class SerializedRefKVPair<TKey, TValue>
	{
		public TKey Key;

		[SerializeReference]
		public TValue Value;

		public SerializedRefKVPair()
		{
		}

		public SerializedRefKVPair(TKey key, TValue value)
		{
			Key = key;
			Value = value;
		}
	}
}
