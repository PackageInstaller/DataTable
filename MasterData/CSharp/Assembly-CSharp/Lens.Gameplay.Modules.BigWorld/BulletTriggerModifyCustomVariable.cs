using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletTriggerModifyCustomVariable : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletData data = m_bulletLogicAgent.GetEntity().GetData<BulletData>();
		ConfigActionModifyCustomVariable actionModifyCustomVariable = m_bulletActionConfig.actionModifyCustomVariable;
		if (actionModifyCustomVariable == null || actionModifyCustomVariable.customVariables == null || actionModifyCustomVariable.customVariables.Count == 0)
		{
			return;
		}
		for (int i = 0; i < actionModifyCustomVariable.customVariables.Count; i++)
		{
			ConfigCustomVariable_ActionModifyCustomVariable configCustomVariable_ActionModifyCustomVariable = actionModifyCustomVariable.customVariables[i];
			float customVariable = data.GetCustomVariable(configCustomVariable_ActionModifyCustomVariable.variableKey);
			switch (configCustomVariable_ActionModifyCustomVariable.modifyType)
			{
			case BulletActionObject.ActionModifyCustomVariable.CustomVariable.EModifyType.Cover:
				data.SetCustomVariable(configCustomVariable_ActionModifyCustomVariable.variableKey, configCustomVariable_ActionModifyCustomVariable.variableValue);
				break;
			case BulletActionObject.ActionModifyCustomVariable.CustomVariable.EModifyType.Overlying:
				data.SetCustomVariable(configCustomVariable_ActionModifyCustomVariable.variableKey, customVariable + configCustomVariable_ActionModifyCustomVariable.variableValue);
				break;
			}
		}
	}
}
