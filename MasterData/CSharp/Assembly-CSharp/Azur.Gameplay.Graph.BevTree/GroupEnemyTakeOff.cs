using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("组起飞", 0)]
[Description("怪物组起飞，假设怪物组不全不跑此节点")]
public class GroupEnemyTakeOff : EntityUpdateBaseAction
{
	public BBParameter<int> groupId;

	private List<int> m_EntityIdList = new List<int>();

	protected override string info => $"组起飞 [{groupId}]";

	private void InitEntityIdList()
	{
		WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(groupId.value);
		if (worldMapUnit == null || worldMapUnit.Group == null)
		{
			return;
		}
		for (int i = 0; i < worldMapUnit.Group.MaxEnemyCount; i++)
		{
			int entityIDByEnemyIndex = worldMapUnit.Group.GetEntityIDByEnemyIndex(i);
			if (entityIDByEnemyIndex > 0)
			{
				m_EntityIdList.Add(entityIDByEnemyIndex);
			}
		}
	}

	protected override EStartStatus OnStart()
	{
		InitEntityIdList();
		int count = m_EntityIdList.Count;
		for (int i = 0; i < count; i++)
		{
			AliveEntity aliveEntity = EntityManager.GetAliveEntity(m_EntityIdList.get_Item(i))?.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				return EStartStatus.Failure;
			}
			aliveEntity.StartTakeOff();
		}
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		int count = m_EntityIdList.Count;
		for (int i = 0; i < count; i++)
		{
			AliveEntity aliveEntity = EntityManager.GetAliveEntity(m_EntityIdList.get_Item(i))?.GetEntity<AliveEntity>();
			if (aliveEntity == null)
			{
				return false;
			}
			if (!aliveEntity.CheckTakeOffComplete())
			{
				return true;
			}
		}
		OnEndPlay();
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_EntityIdList.Clear();
	}
}
