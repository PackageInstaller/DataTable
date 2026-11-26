namespace Runner;

public interface IAssetFilter
{
	bool Match(string path);
}
