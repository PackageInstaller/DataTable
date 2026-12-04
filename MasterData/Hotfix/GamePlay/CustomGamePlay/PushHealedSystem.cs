using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class PushHealedSystem : ExecuteSystemBase<Game>
{
	private const float REFRESH_INTERVAL = 0.5f;

	private float _lastRunTime;

	public PushHealedSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		float commandFrameTime = world.CommandFrameTime;
		if (_lastRunTime + 0.5f >= commandFrameTime)
		{
			return;
		}
		_lastRunTime = commandFrameTime;
		GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		foreach (uint healedRoleEntityId in singletonComponent.HealedRoleEntityIdList)
		{
			BattleHealedEntityNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleHealedEntityNotifyKeyMsg>();
			oneObject.HealedEntityId = healedRoleEntityId;
			BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
		}
		singletonComponent.HealedRoleEntityIdList.Clear();
	}
}
