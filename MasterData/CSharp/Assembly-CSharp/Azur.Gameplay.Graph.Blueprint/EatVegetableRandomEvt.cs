using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件进食", 0)]
[Category("世界/随机事件")]
[Description("随机事件进食节点")]
public class EatVegetableRandomEvt : WorldFlowNode
{
	[Name("啃食几次", 0)]
	public int eatCount;

	[BlackboardOnly]
	[Name("随机初始Entity列表", 0)]
	public BBParameter<List<int>> srcEntityList;

	[BlackboardOnly]
	[Name("随机目标Entity列表", 0)]
	public BBParameter<List<int>> tarEntityList;

	[BlackboardOnly]
	[Name("随机目标Entity位置", 0)]
	public BBParameter<Vector3> tarEntityPos;

	private int m_RandomSrcEntity;

	private int m_RandomTarEntity;

	private Vector3 m_TarEntityPos;

	private EntityHandle m_TarEntity;

	private FlowOutput m_OutputFlow;

	private int m_CurEatCount;

	private List<EntityHandle> m_TempEntityList = new List<EntityHandle>();

	protected override void RegisterPorts()
	{
		AddFlowInput(" ", OnInput);
		m_OutputFlow = AddFlowOutput("");
	}

	private void OnInput(Flow f)
	{
		m_TempEntityList.Clear();
		for (int i = 0; i < tarEntityList.value.Count; i++)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(tarEntityList.value.get_Item(i));
			if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is WorldItemEntity worldItemEntity && AzurWorld.WorldMapMgr.GetWorldMapUnit(worldItemEntity.GetWorldGuid()) is BreakableItem breakableItem && breakableItem.IsBreakItemFullHp())
			{
				m_TempEntityList.Add(entityHandle);
			}
		}
		m_RandomSrcEntity = srcEntityList.value.SafeGetDataSlient(Random.Range(0, srcEntityList.value.Count), 0);
		m_TarEntity = m_TempEntityList.SafeGetDataSlient(Random.Range(0, m_TempEntityList.Count));
		if (m_TarEntity != null)
		{
			m_RandomTarEntity = m_TarEntity.entity.data.entityId;
			m_TarEntityPos = m_TarEntity.entity.transform.position;
		}
		srcEntityList.value.Clear();
		srcEntityList.value.Add(m_RandomSrcEntity);
		tarEntityList.value.Clear();
		tarEntityList.value.Add(m_RandomTarEntity);
		tarEntityPos.value = m_TarEntityPos;
		m_CurEatCount = 0;
		AzurWorld.RandomEvtMgr.RegEntityEvt(OnEntityEvtCb);
		m_OutputFlow.Call(f);
	}

	private void OnEntityEvtCb(ERandomEvtEntityEvtType evtType, VarList varList)
	{
		if (evtType != ERandomEvtEntityEvtType.AnimEvt || !(varList.GetObject(0) is EntityHandle entityHandle) || !entityHandle.IsValid() || m_TarEntity == null || !m_TarEntity.IsValid())
		{
			return;
		}
		Entity entity = entityHandle.GetEntity<Entity>();
		if (varList.GetInt(1) == 2 && m_RandomSrcEntity == entity.data.entityId)
		{
			Vector3 hitPoint = entity.transform.position;
			if (m_TarEntity.entity is WorldItemEntity worldItemEntity && AzurWorld.WorldMapMgr.GetWorldMapUnit(worldItemEntity.GetWorldGuid()) is BreakableItem breakableItem)
			{
				breakableItem.SetDamageRecord(hitPoint, breakableItem.GetEatHpCost(), 0, 0, WorldObjInteractType.InteractAttacked);
			}
			m_CurEatCount++;
			if (m_CurEatCount >= eatCount)
			{
				AzurWorld.RandomEvtMgr.UnRegEntityEvt(OnEntityEvtCb);
			}
		}
	}

	protected override void OnStop()
	{
		AzurWorld.RandomEvtMgr.UnRegEntityEvt(OnEntityEvtCb);
	}
}
