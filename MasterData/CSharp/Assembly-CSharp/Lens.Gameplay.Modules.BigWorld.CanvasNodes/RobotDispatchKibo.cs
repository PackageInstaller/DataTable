using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("Pve地方出兵AI,格式为：副本时间（MS）#出怪点位#宠物ID#宠物等级")]
[Name("Pve 机器人出兵", 0)]
public class RobotDispatchKibo : ActionTask
{
	[Name("出兵数据", 0)]
	[BlackboardOnly]
	public BBParameter<List<List<int>>> kiboParams;

	private int curIdx;

	private bool[] isDispatch;

	private int[] m_EntityIdArray;

	public bool isDispathPause;

	public static RobotDispatchKibo dispatchInst;

	public void ClearKibos()
	{
		if (dispatchInst != null && m_EntityIdArray != null)
		{
			for (int i = 0; i < m_EntityIdArray.Length; i++)
			{
				EntityManager.RemoveEntityWithEntityId(m_EntityIdArray[i]);
			}
		}
	}

	public void PauseDispatchKibo(bool pause)
	{
		if (dispatchInst != null)
		{
			isDispathPause = pause;
		}
	}

	protected override void OnExecute()
	{
		dispatchInst = this;
		List<List<int>> list = KiboDuelAPI.GetMapData().GetParam();
		if (Macro.IsKiboDuelSimulator)
		{
			list = KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData.summonList;
		}
		kiboParams.value = list;
		isDispatch = new bool[list.Count];
		m_EntityIdArray = new int[list.Count];
		for (int i = 0; i < isDispatch.Length; i++)
		{
			isDispatch[i] = false;
		}
	}

	protected override void OnUpdate()
	{
		if (kiboParams.value.Count > 0 && curIdx <= kiboParams.value.Count - 1)
		{
			double num = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.battleTimeStamp;
			Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(KiboDuelDefine.SelfCamp);
			Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(KiboDuelDefine.EnemyCamp);
			int num2 = kiboParams.value.get_Item(curIdx).get_Item(0) / 1000;
			if (!isDispathPause && num > (double)num2 && !isDispatch[curIdx])
			{
				int petId = kiboParams.value.get_Item(curIdx).get_Item(3);
				isDispatch[curIdx] = true;
				int value = KiboVersusAIUtility.CreateRobotKiBoEntity(KiboDuelAPI.GetPos(kiboParams.value.get_Item(curIdx).get_Item(1), kiboParams.value.get_Item(curIdx).get_Item(2)), qua: Quaternion.LookRotation(endPos - endPos2), level: kiboParams.value.get_Item(curIdx).get_Item(4), petId: petId, campType: KiboDuelDefine.EnemyCamp, kiBoShowEnd: OnKiBoShowEnd, cardIndex: curIdx, useSimulatorData: false);
				m_EntityIdArray.SafeSetData(curIdx, value);
				curIdx++;
			}
		}
	}

	private void OnKiBoShowEnd(EntityHandle obj)
	{
		obj.GetEntity<AliveEntity>().ai.StartGraph();
	}

	protected override void OnStop()
	{
		dispatchInst = null;
		isDispathPause = false;
		m_EntityIdArray = null;
		isDispatch = null;
		curIdx = 0;
	}
}
