using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldAbility.Ecology;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("Npc组移动", 0)]
[Description("控制Npc组沿配置路径点移动")]
public class NpcGroupMoveAction : EntityUpdateBaseAction
{
	[Name("Npc组Id", 0)]
	public BBParameter<int> npcGroupId;

	[Name("路径点循环方式", 0)]
	public ENpcGroupMovePathLoopType loopType;

	[Name("表演配置", 0)]
	public List<NpcGroupMovePerformData> performData;

	[Name("移动类型", 0)]
	public BBParameter<EWorldMoveSpeedType> moveType = EWorldMoveSpeedType.Walk;

	[Name("移动速度", 0)]
	public BBParameter<float> moveSpeed;

	[Name("到达精度", 0)]
	public BBParameter<float> arriveThreshold;

	private int m_EcologyId;

	private bool m_IsStarter;

	protected override string info => $"Npc组移动 [{npcGroupId}]";

	protected override EStartStatus OnStart()
	{
		if (npcGroupId == null || npcGroupId.value <= 0)
		{
			return EStartStatus.Failure;
		}
		int value = npcGroupId.value;
		if (!TryGetWorldMapId(out var worldMapId))
		{
			MJLog.LogError("Npc组移动: OnStart 找不到WorldMapId, NpcGroupId: {0}", value, ELogModule.WorldNpc);
			return EStartStatus.Failure;
		}
		if (AzurWorld.EcologyMgr.NpcGroupMove_IsStarted(value))
		{
			m_IsStarter = false;
		}
		else
		{
			NpcGroupMoveData npcGroupMoveData = EcologyNpcGroupMoveSubManager.GetNpcGroupMoveData();
			npcGroupMoveData.SetData(value, worldMapId, loopType, performData, moveSpeed.value, moveType.value, arriveThreshold.value, (loopType == ENpcGroupMovePathLoopType.Once) ? new Action(OnOnceFinish) : null);
			if (!AzurWorld.EcologyMgr.StartEcology(npcGroupMoveData, out m_EcologyId))
			{
				MJLog.LogError("Npc组移动: 启动失败, NpcGroupId: {0}", value, ELogModule.WorldNpc);
			}
			m_IsStarter = true;
		}
		AzurWorld.EcologyMgr.NpcGroupMove_Join(value, worldMapId, performData, (loopType == ENpcGroupMovePathLoopType.Once) ? new NpcGroupMoveJoinedOnOnceFinish(OnOnceFinish) : null);
		return EStartStatus.Running;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (npcGroupId != null && npcGroupId.value > 0)
		{
			int value = npcGroupId.value;
			if (!TryGetWorldMapId(out var worldMapId))
			{
				MJLog.LogError("Npc组移动: OnEnd 找不到WorldMapId, NpcGroupId: {0}", npcGroupId.value, ELogModule.WorldNpc);
			}
			else
			{
				AzurWorld.EcologyMgr.NpcGroupMove_Leave(value, worldMapId);
			}
		}
	}

	protected override bool OnPlay()
	{
		return true;
	}

	private void OnOnceFinish()
	{
		EndAction(success: true);
		if (m_IsStarter)
		{
			AzurWorld.EcologyMgr.StopEcology(EcologyActionType.NpcGroupMove, m_EcologyId);
			m_EcologyId = 0;
		}
	}

	private bool TryGetWorldMapId(out int worldMapId)
	{
		worldMapId = -1;
		if (entity != null && entity.IsValid())
		{
			NpcEntity npcEntity = entity.GetEntity<NpcEntity>();
			if (npcEntity != null)
			{
				worldMapId = npcEntity.worldData.worldMapId;
			}
		}
		else if (unitId != 0L && AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc)
		{
			worldMapId = worldNpc.WorldMapId;
		}
		return worldMapId != -1;
	}
}
