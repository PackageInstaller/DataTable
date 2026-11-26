using Azur.Gameplay.World.Object;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class OverrideFSMParamAction : BaseCommonAction
{
	protected override void OnExecute()
	{
		if (!m_CommonBlackBoard.GetValue<int>("entityId", out var value))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(value);
		if (entity == null || entity.entity == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		OverrideFSMParamActionData overrideFSMParamActionData = GetConfigData<OverrideFSMParamActionData>();
		if (string.IsNullOrEmpty(overrideFSMParamActionData.paramName))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (overrideFSMParamActionData.unitID > 0 && entity.entity is AliveEntity aliveEntity && aliveEntity.data.unitConfig.id != overrideFSMParamActionData.unitID)
		{
			SetStatus(ECommonActionStatus.Success);
			return;
		}
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		switch (overrideFSMParamActionData.propertyValueType)
		{
		case EPropertyValueType.Int:
			overrideParamsData.intOverrideParamDict.Add(overrideFSMParamActionData.paramName, overrideFSMParamActionData.intValue);
			break;
		case EPropertyValueType.Float:
			overrideParamsData.floatOverrideParamDict.Add(overrideFSMParamActionData.paramName, overrideFSMParamActionData.floatValue);
			break;
		case EPropertyValueType.Bool:
			overrideParamsData.boolOverrideParamDict.Add(overrideFSMParamActionData.paramName, overrideFSMParamActionData.boolValue);
			break;
		case EPropertyValueType.String:
			overrideParamsData.stringOverrideParamDict.Add(overrideFSMParamActionData.paramName, overrideFSMParamActionData.strValue);
			break;
		}
		entity.entity.Transmit(ETransmitType.OverrideFSMParams, overrideParamsData);
		ClassManager.Free(overrideParamsData);
		SetStatus(ECommonActionStatus.Success);
	}
}
