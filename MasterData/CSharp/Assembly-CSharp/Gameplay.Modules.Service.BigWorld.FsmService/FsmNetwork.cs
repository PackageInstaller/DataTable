using Azur.Gameplay.Core.Misc;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public class FsmNetwork : BaseNetwork
{
	private IEntityControlStrategy_Fsm _mControlStrategyFsm;

	private ulong m_triggerPreHitUniqueId;

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		UpdateControlStrategy();
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	public override void ChangePlayerNetworkState()
	{
		base.ChangePlayerNetworkState();
		UpdateControlStrategy();
	}

	private void UpdateControlStrategy()
	{
		IEntityControlStrategy_Fsm mControlStrategyFsm;
		if (!m_entity.data.isMainControl)
		{
			IEntityControlStrategy_Fsm entityControlStrategy_Fsm = new RemoteControlStrategyFsm(m_EntityHandle);
			mControlStrategyFsm = entityControlStrategy_Fsm;
		}
		else
		{
			IEntityControlStrategy_Fsm entityControlStrategy_Fsm = new MainControlStrategyFsm(m_EntityHandle);
			mControlStrategyFsm = entityControlStrategy_Fsm;
		}
		_mControlStrategyFsm = mControlStrategyFsm;
	}

	public void ClearPauseData()
	{
	}

	public void OnFsmParamChangeMessage(FsmParamChange paramChange)
	{
		if (m_entity.data.playerNetworkState != EPlayerNetworkState.RemoteControlled)
		{
			return;
		}
		switch (paramChange.paramType)
		{
		case 3:
			OnIntParamSync((int)paramChange.paramNameIndex, paramChange.intValue);
			break;
		case 1:
			OnFloatParamSync((int)paramChange.paramNameIndex, Converter.ToFloat(paramChange.intValue));
			break;
		case 4:
			OnBoolParamSync((int)paramChange.paramNameIndex, paramChange.boolValue);
			break;
		case 9:
			if (paramChange.elementUniqueId != 0)
			{
				SetTriggerPreHit(paramChange.elementUniqueId);
				if (ServiceProxy.Instance.Get<HitService>().HasPreHit(paramChange.elementUniqueId))
				{
					ServiceProxy.Instance.Get<HitService>().RemovePreHit(paramChange.elementUniqueId);
					break;
				}
				ServiceProxy.Instance.Get<HitService>().AddPreHit(paramChange.elementUniqueId);
			}
			OnTriggerParamSync((int)paramChange.paramNameIndex);
			break;
		}
	}

	public void OnFsmParamChangeMessage(FsmParamChangeData paramChange)
	{
		if (m_entity.data.playerNetworkState == EPlayerNetworkState.RemoteControlled)
		{
			switch (paramChange.paramType)
			{
			case 3:
				OnIntParamSync((int)paramChange.paramNameIndex, paramChange.intValue);
				break;
			case 1:
				OnFloatParamSync((int)paramChange.paramNameIndex, Converter.ToFloat(paramChange.intValue));
				break;
			case 4:
				OnBoolParamSync((int)paramChange.paramNameIndex, paramChange.boolValue);
				break;
			case 9:
				OnTriggerParamSync((int)paramChange.paramNameIndex);
				break;
			}
		}
	}

	public void OnStateChangeSync(FsmStateChange stateChange)
	{
		if (stateChange.elementUniqueId != 0)
		{
			if (ClearTriggerPreHit(stateChange.elementUniqueId))
			{
				return;
			}
			if (ServiceProxy.Instance.Get<HitService>().HasPreHit(stateChange.elementUniqueId))
			{
				ServiceProxy.Instance.Get<HitService>().RemovePreHit(stateChange.elementUniqueId);
				return;
			}
			ServiceProxy.Instance.Get<HitService>().AddPreHit(stateChange.elementUniqueId);
		}
		_mControlStrategyFsm.OnStateChangeSync((EFsmStateType)stateChange.sourceStateType, (EFsmStateType)stateChange.targetStateType);
	}

	public void OnStateChangeSync(FsmStateChangeData stateChange)
	{
		_mControlStrategyFsm.OnStateChangeSync((EFsmStateType)stateChange.sourceStateType, (EFsmStateType)stateChange.targetStateType);
	}

	public void OnIntParamSync(int paramNameIndex, int value)
	{
		_mControlStrategyFsm.OnIntParamSync(paramNameIndex, value);
	}

	public void OnFloatParamSync(int paramNameIndex, float value)
	{
		_mControlStrategyFsm.OnFloatParamSync(paramNameIndex, value);
	}

	public void OnBoolParamSync(int paramNameIndex, bool value)
	{
		_mControlStrategyFsm.OnBoolParamSync(paramNameIndex, value);
	}

	public void OnTriggerParamSync(int paramNameIndex)
	{
		_mControlStrategyFsm.OnTriggerParamSync(paramNameIndex);
	}

	private void SetTriggerPreHit(ulong uniqueId)
	{
		m_triggerPreHitUniqueId = uniqueId;
	}

	private bool ClearTriggerPreHit(ulong uniqueId)
	{
		bool result = m_triggerPreHitUniqueId == uniqueId;
		m_triggerPreHitUniqueId = 0uL;
		return result;
	}
}
