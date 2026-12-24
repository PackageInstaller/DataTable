namespace Sirenix.Serialization
{
	public interface IDictionaryKeyPathProvider<T> : IDictionaryKeyPathProvider
	{
		string GetPathStringFromKey(T key);

		new T GetKeyFromPathString(string pathStr);

		int Compare(T x, T y);
	}
}
