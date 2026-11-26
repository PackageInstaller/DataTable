using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Filter;
using Azur.Gameplay.Range;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public class EEPCreateData : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public int eepID { get; set; }

	public int templateID { get; set; }

	public Vector3 position { get; set; }

	public Quaternion rotation { get; set; }

	public BaseRangeCreateData triggerCreateData { get; set; }

	public ConditionData conditionData { get; set; }

	public FilterRulesCreateData filterRulesCreateData { get; set; }

	public List<Vector3> pointList { get; set; } = new List<Vector3>();

	public int finishStep { get; set; }

	public int jumpStep { get; set; }

	void IClass.OnReset()
	{
		if (triggerCreateData != null)
		{
			ClassManager.Free(triggerCreateData);
			triggerCreateData = null;
		}
		if (filterRulesCreateData != null)
		{
			ClassManager.Free(filterRulesCreateData);
			filterRulesCreateData = null;
		}
		pointList.Clear();
		conditionData = null;
	}
}
