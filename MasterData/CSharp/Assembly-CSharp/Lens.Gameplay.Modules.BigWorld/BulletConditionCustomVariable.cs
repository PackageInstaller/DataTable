using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletConditionCustomVariable : BulletConditionBase
{
	public override bool MeetTheCondition()
	{
		ConfigArray<ConfigCustomVariable> customVariables = m_bulletConditionConfig.customVariables;
		if (customVariables == null || customVariables.Count == 0)
		{
			return false;
		}
		BulletData data = m_bulletConditionInfo.bulletLogicAgent.GetEntity().GetData<BulletData>();
		for (int i = 0; i < customVariables.Count; i++)
		{
			ConfigCustomVariable configCustomVariable = customVariables[i];
			float customVariable = data.GetCustomVariable(configCustomVariable.variableKey);
			bool flag = false;
			switch (configCustomVariable.mathOperatorType)
			{
			case BulletConditionObject.CustomVariable.EMathOperatorType.Equal:
				flag = Mathf.Approximately(configCustomVariable.variableValue, customVariable);
				break;
			case BulletConditionObject.CustomVariable.EMathOperatorType.NoEqual:
				flag = !Mathf.Approximately(configCustomVariable.variableValue, customVariable);
				break;
			case BulletConditionObject.CustomVariable.EMathOperatorType.GreaterThan:
				flag = customVariable > configCustomVariable.variableValue;
				break;
			case BulletConditionObject.CustomVariable.EMathOperatorType.LessThan:
				flag = customVariable < configCustomVariable.variableValue;
				break;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}
}
