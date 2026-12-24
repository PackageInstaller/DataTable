namespace Sirenix.Serialization
{
	public interface IDictionaryKeyPathProvider
	{
		string ProviderID { get; }

		string GetPathStringFromKey(object key);

		object GetKeyFromPathString(string pathStr);

		int Compare(object x, object y);
	}
}
