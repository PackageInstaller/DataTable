using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TriggerConditionParams
{
	public string className;

	public TriggerData.ConditionConnectionOperator connectionOperator;

	public List<int> customInt = new List<int>();

	public List<string> customString = new List<string>();

	public List<MyFloat> customFloat = new List<MyFloat>();

	public List<MyVector3> customVector = new List<MyVector3>();
}
