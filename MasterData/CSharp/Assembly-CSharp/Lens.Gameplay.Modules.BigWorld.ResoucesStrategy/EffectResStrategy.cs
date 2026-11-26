using System;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class EffectResStrategy : ResStrategyModule
{
	public enum EffectStrategyProperty
	{
		goCacheTime,
		resCacheTime,
		resCacheTimeWithMark,
		firstTimeDestroyDelay,
		priorityDelayTime,
		IsPreInstantiate,
		PreInstantiatePercent
	}

	public float goCacheTime => GetValue<float>(0);

	public float resCacheTime => GetValue<float>(1);

	public float resCacheTimeWithMark => GetValue<float>(2);

	public float FirstTimeDestroyDelay => GetValue<float>(3);

	public float priorityDelayTime => GetValue<float>(4);

	public int PreloadPercent => Math.Clamp(GetValue<int>(6), 0, 100);

	public override void InitProperty()
	{
		AddChangeProperty(0, 15f, 20f, 30f, "实例缓存时长");
		AddChangeProperty(1, 10f, 15f, 20f, "资源缓存时长");
		AddChangeProperty(2, 15f, 20f, 999999f, "资源缓存时长(被预加载)");
		AddChangeProperty(3, 5f, 5f, 5f, "预加载缓存延时");
		AddChangeProperty(4, 2f, 3f, 5f, "高优特效延迟卸载时长(s/级)");
		AddChangeProperty(6, 0, 70, 100, "预实例化百分比");
	}
}
