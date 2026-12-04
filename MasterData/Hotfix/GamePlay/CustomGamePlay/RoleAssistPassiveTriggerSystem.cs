using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class RoleAssistPassiveTriggerSystem : SystemBase, IExecuteSystem, ISystem
{
	public void Execute()
	{
		World world = GetWorld();
		GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		List<RoleKillAssistPassiveTriggerData> roleKillPassiveTriggerDataList = singletonComponent.roleKillPassiveTriggerDataList;
		if (roleKillPassiveTriggerDataList.Count == 0)
		{
			return;
		}
		foreach (RoleKillAssistPassiveTriggerData item in roleKillPassiveTriggerDataList)
		{
			OnAssistCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<OnAssistCommandArgs>();
			oneObject.Init(item.CasualtyEntityId);
			PassiveSkillUtils.DoCommand(world, item.CasualtyEntityId, item.AssistEntityId, CommandID.EOnAssist, oneObject);
		}
		roleKillPassiveTriggerDataList.Clear();
	}
}
