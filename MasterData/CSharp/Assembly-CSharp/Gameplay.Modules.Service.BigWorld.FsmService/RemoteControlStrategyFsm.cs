using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public class RemoteControlStrategyFsm : IEntityControlStrategy_Fsm
{
	private EntityHandle m_EntityHandle;

	public RemoteControlStrategyFsm(EntityHandle handle)
	{
		m_EntityHandle = handle;
	}

	public void OnIntParamSync(int paramNameIndex, int value)
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		NetSyncDebugRecord.DebugNetSync(entity.state, "RemoteControlStrategyFsm.OnIntParamSync", entity.data.UUID, paramNameIndex, value);
		entity.state?.SetInteger(paramNameIndex, value);
	}

	public void OnFloatParamSync(int paramNameIndex, float value)
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		NetSyncDebugRecord.DebugNetSync(entity.state, "RemoteControlStrategyFsm.OnFloatParamSync", entity.data.UUID, paramNameIndex, value);
		entity.state?.SetFloat(paramNameIndex, value);
	}

	public void OnBoolParamSync(int paramNameIndex, bool value)
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		NetSyncDebugRecord.DebugNetSync(entity.state, "RemoteControlStrategyFsm.OnBoolParamSync", entity.data.UUID, paramNameIndex, value);
		entity.state?.SetBool(paramNameIndex, value);
	}

	public void OnTriggerParamSync(int paramNameIndex)
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		NetSyncDebugRecord.DebugNetSync(entity.state, "RemoteControlStrategyFsm.OnTriggerParamSync", entity.data.UUID, paramNameIndex);
		entity.state?.SetTrigger(paramNameIndex);
	}

	public void OnStateChangeSync(EFsmStateType sourceStateType, EFsmStateType targetStateType, IFsmArgs args = null)
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		NetSyncDebugRecord.DebugNetSync("RemoteControlStrategyFsm.OnStateChangeSync", entity.data.UUID, entity.state?.GetCurrentStateType() ?? EFsmStateType.None, targetStateType);
		if (!entity.state.UnequalJudgment(targetStateType))
		{
			Fsm state = entity.state;
			if (state != null && state.GetCurrentStateType() == targetStateType)
			{
				return;
			}
		}
		if (entity.data.skillSyncInfo.skillState != ESkillStateType.InSkill || entity.data.entityType != EEntityType.Hero)
		{
			entity.state?.ChangeStateFromService(sourceStateType, targetStateType, args);
		}
	}
}
