namespace Azur.Gameplay.Core.Pool;

public interface ILruPoolProfiler
{
	PoolConst.LruStrategy GetStrategy();

	void SetStrategy(PoolConst.LruStrategy strategy);

	int GetCurrentCached();

	int GetRequestCount();

	int GetNewCount();

	int GetDestroyCount();
}
