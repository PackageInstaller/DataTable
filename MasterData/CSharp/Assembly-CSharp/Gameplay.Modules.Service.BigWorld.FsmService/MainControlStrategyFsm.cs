using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.Service.BigWorld.FsmService;

public class MainControlStrategyFsm : IEntityControlStrategy_Fsm
{
	private EntityHandle m_EntityHandle;

	public MainControlStrategyFsm(EntityHandle entityHandle)
	{
		m_EntityHandle = entityHandle;
	}

	public void OnIntParamSync(int paramNameIndex, int value)
	{
	}

	public void OnFloatParamSync(int paramNameIndex, float value)
	{
	}

	public void OnBoolParamSync(int paramNameIndex, bool value)
	{
	}

	public void OnTriggerParamSync(int paramNameIndex)
	{
	}

	public void OnStateChangeSync(EFsmStateType sourceStateType, EFsmStateType targetStateType, IFsmArgs args = null)
	{
	}
}
