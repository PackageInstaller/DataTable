namespace IQIGame.Onigao.Framework;

public interface IPoolObject : IReusableClass, ILinkedListNode
{
	string AssetName { get; }

	float LastUseTime { get; }

	bool isLoaded { get; }

	void OnInit(string assetName);

	void OnLoadComplete();

	void OnGetFromPool();

	void OnPutBackToPool();
}
