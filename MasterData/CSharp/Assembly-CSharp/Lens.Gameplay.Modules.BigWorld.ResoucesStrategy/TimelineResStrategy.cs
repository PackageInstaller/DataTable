namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class TimelineResStrategy : ResStrategyModule
{
	public enum TimelineStrategyProperty
	{
		modelCacheTime,
		modelClearInterval,
		resCacheTIme,
		preloadPriority,
		dontDelInstance
	}

	public float modelCacheTime => GetValue<float>(0);

	public float resCacheTIme => GetValue<float>(2);

	public EStreamLoadPriority preloadPriority => GetValue<EStreamLoadPriority>(3);

	public bool DontDelInstance => GetValue<int>(4) == 1;

	public override void InitProperty()
	{
		AddChangeProperty(0, 20f, 60f, 60f, "实例缓存时长");
		AddChangeProperty(2, 20f, 60f, 60f, "资源缓存时长");
		AddChangeProperty(3, EStreamLoadPriority.PriorityMax, EStreamLoadPriority.PriorityMiddle, EStreamLoadPriority.PriorityLow, "可预加载/缓存 优先级（3 = 不缓存）");
		AddChangeProperty(4, 0, 0, 1, "是否保存Timeline实例");
	}
}
