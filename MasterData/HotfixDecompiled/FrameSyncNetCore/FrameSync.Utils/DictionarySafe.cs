namespace FrameSync.Utils
{
	public class DictionarySafe<TKey, TValue> : Dictionary<TKey, TValue>
	{
		public new TValue this[TKey key]
		{
			get
			{
				TValue value = default;
				TryGetValue(key, out value);
				return value;
			}
			set
			{
				base[key] = value;
			}
		}
	}
}
