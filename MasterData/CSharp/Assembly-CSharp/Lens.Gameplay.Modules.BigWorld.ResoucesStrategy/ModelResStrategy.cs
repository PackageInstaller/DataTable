namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ModelResStrategy : ResStrategyModule
{
	public enum ModelStrategyProperty
	{
		modelCacheTime,
		resCacheTIme
	}

	public float modelCacheTIme => GetValue<float>(0);

	public float resCacheTIme => GetValue<float>(1);

	public override void InitProperty()
	{
		AddChangeProperty(0, 20f, 30f, 40f, "模型缓存时长");
		AddChangeProperty(1, 20f, 30f, 40f, "资源缓存时长");
	}
}
