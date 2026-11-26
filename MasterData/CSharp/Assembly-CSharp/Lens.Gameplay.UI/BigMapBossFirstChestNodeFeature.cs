using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.MapManager;

namespace Lens.Gameplay.UI;

internal sealed class BigMapBossFirstChestNodeFeature
{
	private readonly Func<mapSievingType, List<MapNodeBase>> m_GetNodeList;

	public BigMapBossFirstChestNodeFeature(Func<mapSievingType, List<MapNodeBase>> getNodeList)
	{
		m_GetNodeList = getNodeList;
	}

	public void BindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshBossFirstChestNode, OnEventRefreshBossFirstChestNode);
	}

	public void UnbindEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossFirstChestNode, OnEventRefreshBossFirstChestNode);
	}

	private void OnEventRefreshBossFirstChestNode(EMapStoreEvent id, VarList args)
	{
		int targetId = ((args != null && args.count > 0) ? args.GetInt(0) : 0);
		RefreshBossFirstChestNodes(targetId);
		RefreshMonsterBossFirstChestNodes(targetId);
	}

	private void RefreshBossFirstChestNodes(int targetId)
	{
		List<MapNodeBase> list = m_GetNodeList?.Invoke(mapSievingType.boss);
		if (list == null)
		{
			return;
		}
		foreach (MapNodeBase item in list)
		{
			if (item is MapBossNode mapBossNode && (targetId <= 0 || mapBossNode.id == targetId))
			{
				mapBossNode.RefreshFirstChestBox();
			}
		}
	}

	private void RefreshMonsterBossFirstChestNodes(int targetId)
	{
		List<MapNodeBase> list = m_GetNodeList?.Invoke(mapSievingType.monsterBoss);
		if (list == null)
		{
			return;
		}
		foreach (MapNodeBase item in list)
		{
			if (item is MapMonsterBossNode mapMonsterBossNode && (targetId <= 0 || mapMonsterBossNode.id == targetId))
			{
				mapMonsterBossNode.RefreshFirstChestBox();
			}
		}
	}
}
