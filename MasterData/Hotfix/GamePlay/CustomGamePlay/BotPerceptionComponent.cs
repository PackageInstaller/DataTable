using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class BotPerceptionComponent : BaseComponent
{
	public VersionList<ReactionState> EnemyQueue = new VersionList<ReactionState>(20);

	public BotSeneInfo LastSene;

	public int EnemyQueueIndex;

	public int EnemyQueueCount;

	public int EnemyQueueAttendIndex;

	public uint TaskEntityId;

	public AIActionType ActionType;

	public BotProfiler BotProfiler;

	public void InitComp()
	{
		EnemyQueue.Clear();
		for (int i = 0; i < 20; i++)
		{
			EnemyQueue.Add(new ReactionState(0u, isReloading: false, isProtectedByShield: false));
		}
		ActionType = AIActionType.Combat;
	}

	public uint GetTargetEnemyId()
	{
		return EnemyQueue.get_Item(EnemyQueueAttendIndex).EntityId;
	}

	public bool IsTargetEnemyEmpty(World world)
	{
		if (world == null)
		{
			return true;
		}
		uint targetEnemyId = GetTargetEnemyId();
		Entity entity = world.GetEntity(targetEnemyId);
		if (entity != null && PawnUtil.IsAlive(entity))
		{
			return false;
		}
		return true;
	}

	public void ClearTarget()
	{
		LastSene = new BotSeneInfo(0u, 0f, float3.zero);
		if (EnemyQueueAttendIndex >= 0 && EnemyQueueAttendIndex < EnemyQueue.Count)
		{
			EnemyQueue.set_Item(EnemyQueueAttendIndex, new ReactionState(0u, isReloading: false, isProtectedByShield: false));
		}
	}

	public override void OnReset()
	{
		LastSene = new BotSeneInfo(0u, 0f, float3.zero);
		EnemyQueueIndex = 0;
		EnemyQueueCount = 0;
		EnemyQueueAttendIndex = 0;
		TaskEntityId = 0u;
		EnemyQueue.Clear();
		ActionType = AIActionType.Combat;
		BotProfiler = default;
	}
}
