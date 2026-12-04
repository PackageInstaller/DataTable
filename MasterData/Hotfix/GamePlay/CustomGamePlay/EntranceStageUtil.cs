using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class EntranceStageUtil
{
	public static EntranceStageFsmComponent InitEntranceStageComponent(World world, Entity entity)
	{
		EntranceStageFsmComponent component = entity.GetComponent<EntranceStageFsmComponent, Game>();
		component.CustomFSM = new EEntranceStageFSM();
		component.CustomFSM.EnableLog(CustomFSMCfg.EnableFSMLOG, entity.ID);
		bool isAutonomous = entity.IsAutonomousEntity(world);
		component.CustomFSM.AddState(0, new EntranceStageFsmState_Waiting(entity, world, isAutonomous));
		component.CustomFSM.AddState(1, new EntranceStageFsmState_OnEntrance(entity, world, isAutonomous));
		component.CustomFSM.AddState(2, new EntranceStageFsmState_End(entity, world, isAutonomous));
		component.CurrentState = 0;
		component.CustomFSM.SetStartState(component.CurrentState);
		component.CustomFSM.Init();
		return component;
	}
}
