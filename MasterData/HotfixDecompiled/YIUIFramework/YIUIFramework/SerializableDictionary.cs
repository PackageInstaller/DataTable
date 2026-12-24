namespace YIUIFramework
{
	[Serializable]
	public sealed class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		[Serializable]
		private struct KeyValuePair(TKey k, TValue v)
		{
			[SerializeField]
			public TKey Key = k;

			[SerializeField]
			public TValue Value = v;
		}

		[SerializeField]
		private KeyValuePair[] data;

		public void OnBeforeSerialize()
		{
			data = new KeyValuePair[Count];
			int num = 0;
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<TKey, TValue> current = enumerator.Current;
				data[num++] = new KeyValuePair(current.Key, current.Value);
			}
		}

		public void OnAfterDeserialize()
		{
			Clear();
			KeyValuePair[] array = data;
			for (int i = 0; i < array.Length; i++)
			{
				KeyValuePair keyValuePair = array[i];
				Add(keyValuePair.Key, keyValuePair.Value);
			}
			data = null;
		}
	}
}
