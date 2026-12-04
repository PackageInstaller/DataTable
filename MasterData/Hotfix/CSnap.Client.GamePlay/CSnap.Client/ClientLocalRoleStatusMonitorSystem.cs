#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientLocalRoleStatusMonitorSystem : PostExecuteSystemBase<Game>
{
	private List<StatusEffectOverTimeRecord> overtimeList = CollectionPool<List<StatusEffectOverTimeRecord>, StatusEffectOverTimeRecord>.Get();

	public override bool ExecuteInOBMode => false;

	public ClientLocalRoleStatusMonitorSystem()
		: base((IMatcher)null)
	{
	}

	public override void PostExecute()
	{
		World world = GetWorld();
		uint commandFrame = world.CommandFrame;
		if (!LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress) || !LevelUtils.CheckInHurtPhase(world))
		{
			return;
		}
		Dictionary<EStatusEffectType, uint> statusBeginFrameDict = world.GetSingletonComponent<ClientSkillRebuildMonitorSingletonComponent>().StatusBeginFrameDict;
		overtimeList.Clear();
		foreach (var (type, num2) in statusBeginFrameDict)
		{
			if (num2 + 900 <= commandFrame)
			{
				StatusEffectOverTimeRecord item = new StatusEffectOverTimeRecord
				{
					type = type,
					durationFrame = (int)(commandFrame - num2)
				};
				overtimeList.Add(item);
				Log.Error($"[ClientLocalRoleStatusMonitorSystem] Status Overtime:{item.type} duration:{item.durationFrame}");
			}
		}
		if (overtimeList.Count > 0 && ReliableMsgManager.Alloc(ReliableEventIndex<C2SReportPkgLossReliableMsg>.Index) is C2SReportPkgLossReliableMsg c2SReportPkgLossReliableMsg)
		{
			Entity entity = PawnUtil.LocalRoleEntity(GetWorld());
			c2SReportPkgLossReliableMsg.ConnectId = (entity?.GetComponent<EntityReplicationDataComponent, Game>()?.ConnectId).GetValueOrDefault();
			c2SReportPkgLossReliableMsg.RoleId = entity?.ID ?? 0;
			c2SReportPkgLossReliableMsg.StatusEffectOvertimeList.AddRange(overtimeList);
			ReliableEventUtil.ClientSendReliableEvent(GetWorld(), c2SReportPkgLossReliableMsg);
		}
		foreach (StatusEffectOverTimeRecord overtime in overtimeList)
		{
			statusBeginFrameDict.Remove(overtime.type);
		}
		overtimeList.Clear();
	}
}
