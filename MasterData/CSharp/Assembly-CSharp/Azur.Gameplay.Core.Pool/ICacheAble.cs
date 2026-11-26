namespace Azur.Gameplay.Core.Pool;

public interface ICacheAble
{
	bool cacheFlag { get; set; }

	void Reset2Cache();
}
