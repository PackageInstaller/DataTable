using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ChangePeopertyConditionArrayData
{
	public List<ChangePropertyConditionData> conditions = new List<ChangePropertyConditionData>();

	public ConditionOperate conditionOperate;

	public ChangePropertyInfo changeProperty = new ChangePropertyInfo();
}
