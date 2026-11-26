using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public class PlayableComponent : BaseComponent
{
	private PlayableUnit m_PlayableUnit;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		if (m_PlayableUnit != null)
		{
			AzurWorld.PlayableUnitMgr.DestroyUnit(m_PlayableUnit);
			m_PlayableUnit = null;
		}
	}

	protected override void OnReadyForPlayLogic()
	{
		LoadPlayable();
	}

	private void LoadPlayable()
	{
		List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(m_Data.sceneId, 1000);
		if (allDataByTagId == null || allDataByTagId.Count < 1)
		{
			return;
		}
		TDWorldmap tDWorldmap = allDataByTagId.get_Item(0);
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(tDWorldmap.spawnerId);
		if (data == null)
		{
			return;
		}
		int expandId = tDWorldmap.expandId;
		if (data.objectType != 101)
		{
			return;
		}
		if (expandId == 0)
		{
			MJLog.LogError("[玩法组件][玩法创建失败, 呼叫策划! worldmap id = {0}, 玩法 id = 0]", tDWorldmap.id, ELogModule.Rogue);
			return;
		}
		m_PlayableUnit = AzurWorld.PlayableUnitMgr.GetUnit(expandId);
		if (m_PlayableUnit == null)
		{
			m_PlayableUnit = AzurWorld.PlayableUnitMgr.CreateUnit(expandId, tDWorldmap.Position);
		}
		if (m_PlayableUnit != null)
		{
			m_PlayableUnit.InitAppearCond(tDWorldmap.AppearCondList, tDWorldmap.DisappearCondList);
		}
	}
}
