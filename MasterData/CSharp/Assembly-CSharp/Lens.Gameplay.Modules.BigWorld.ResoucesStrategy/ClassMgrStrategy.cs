using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ClassMgrStrategy : ResStrategyModule
{
	public enum ClassMgrStrategyProperty
	{
		ObjClearStartTime,
		ClearPercent,
		PoolDestroyTime,
		BattleClassStorePercent
	}

	public override void InitProperty()
	{
		AddChangeProperty(0, 12f, 18f, 24f, "冷却多久开始清理").ConnectOtherValue((float val) =>
		{
			ClassManager.ObjClearStartTime = val;
		}, () => ClassManager.ObjClearStartTime);
		AddChangeProperty(1, 0.6f, 0.5f, 0.4f, "清理百分比").ConnectOtherValue((float val) =>
		{
			ClassManager.ClearPercent = val;
		}, () => ClassManager.ClearPercent);
		AddChangeProperty(2, 5f, 15f, 30f, "Pool销毁时长").ConnectOtherValue((float val) =>
		{
			ClassManager.PoolDestroyTime = val;
		}, () => ClassManager.PoolDestroyTime);
		AddChangeProperty(3, 0.5f, 1f, 1f, "预缓存百分比").ConnectOtherValue((float val) =>
		{
			ClassManager.StorePercent = val;
		}, () => ClassManager.StorePercent);
	}
}
