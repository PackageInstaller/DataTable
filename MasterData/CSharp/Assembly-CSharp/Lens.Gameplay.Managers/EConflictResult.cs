namespace Lens.Gameplay.Managers;

public enum EConflictResult
{
	None = 0,
	CacheExisting = 1025,
	OverriderExisting = 1026,
	CacheComing = 2049,
	RejectComing = 2050,
	OverriderAndRecalculate = 2051
}
