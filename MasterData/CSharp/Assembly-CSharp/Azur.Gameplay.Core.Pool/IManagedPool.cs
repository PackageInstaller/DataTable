namespace Azur.Gameplay.Core.Pool;

internal interface IManagedPool
{
	internal void Set2MinCount(float time);

	internal void AutoCheck(float time);

	void ReleaseAll();

	internal int GetCacheTypeHash();
}
