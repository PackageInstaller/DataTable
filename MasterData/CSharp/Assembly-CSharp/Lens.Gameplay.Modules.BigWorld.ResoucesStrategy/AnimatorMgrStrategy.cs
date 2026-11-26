namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class AnimatorMgrStrategy : ResStrategyModule
{
	public enum AnimatorMgrStrategyProperty
	{
		ClipCacheTime,
		PreloadStatePriority
	}

	public float clipCacheTime => GetValue<float>(0);

	public StatePriorityMask preloadStatePriority => GetValue<StatePriorityMask>(1);

	public override void InitProperty()
	{
		AddChangeProperty(0, 20f, 40f, 60f, "动画状态缓存时长");
		AddChangeProperty(1, StatePriorityMask.Lod0, StatePriorityMask.Lod0 | StatePriorityMask.Lod1 | StatePriorityMask.Lod2, StatePriorityMask.Lod0 | StatePriorityMask.Lod1 | StatePriorityMask.Lod2 | StatePriorityMask.Lod3 | StatePriorityMask.Lod4, "预加载优先级");
	}
}
