using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.KiboDuelArena;

public class BattleFieldComponent : BaseComponent
{
	private List<int> m_NpcList = new List<int>(4);

	private bool m_IsNpcLoaded;

	public override bool IsPreLoadEnd
	{
		get
		{
			return base.IsPreLoadEnd;
		}
		protected set
		{
			base.IsPreLoadEnd = value;
		}
	}

	protected override void OnCreate()
	{
		m_IsNpcLoaded = false;
	}

	protected override void OnDispose()
	{
		foreach (int npc in m_NpcList)
		{
			EntityManager.RemoveEntityWithEntityId(npc);
		}
		m_NpcList.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
	}

	public override void OnPreload()
	{
	}

	public override void OnStart()
	{
		if (KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE || m_NpcList == null)
		{
			return;
		}
		foreach (int npc in m_NpcList)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, npc, EEntityHideSource.DungeonPreloadHide);
		}
	}

	public void OnStartPreloadNpc()
	{
		int worldSpawnerId = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_Data.mapId).worldSpawnerId;
		string customAIPath = "Config/Battle/BehaviorTree/ast_battleKiboRing_npc.asset";
		TDKiboDuelMap tdKiboDuelMap = m_Controller.SceneData.tdKiboDuelMap;
		Vector3 endPos = m_Controller.SceneData.GetEndPos(ECampType.Blue);
		Quaternion rot = Quaternion.LookRotation(m_Controller.SceneData.GetEndPos(ECampType.Red) - endPos);
		Vector3 pos = tdKiboDuelMap.GetNpcPos();
		TDWorldPosPath data = TDWorldPosPathTable.GetData(tdKiboDuelMap.prefabID, tdKiboDuelMap.nestBorthPos2.get_Item(1), tdKiboDuelMap.nestBorthPos2.get_Item(2));
		if (data != null)
		{
			pos = data.posPoint.ToVec3();
		}
		int num = EntityManager.CreateKiBoRingNpcEntity(new EntityManager.CreateKiBoRingNpcData
		{
			uuid = 0uL,
			campType = ECampType.Red,
			unitPropertyId = 500836,
			customAIPath = customAIPath,
			spawnId = worldSpawnerId,
			rot = rot,
			pos = pos
		}, (EntityHandle npcEntity) =>
		{
			npcEntity.entity.Transmit(ETransmitType.HideAllHud, null);
			npcEntity.GetEntity<AliveEntity>().ai.StopGraph();
		});
		AzurWorld.visbleMgr.SetEntityVisible(show: false, num, EEntityHideSource.DungeonPreloadHide);
		m_NpcList.Add(num);
		m_IsNpcLoaded = true;
	}
}
