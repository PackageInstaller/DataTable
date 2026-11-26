using System.Collections.Generic;
using Azur.Gameplay.Filter;
using Azur.Gameplay.Log;
using Azur.Gameplay.PhysicsSimulation;
using Azur.Gameplay.Range;
using Azur.Gameplay.Table;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public static class EEPCreateDataFactory
{
	public static EEPCreateData MakeEEPCreateData(int eepID, int templateID)
	{
		TDWorldEep data = TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetData(eepID);
		TDWorldEepTemplate data2 = TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetData(templateID);
		List<float> position = data.position;
		List<float> rotation = data.rotation;
		if (position == null || position.Count < 3 || rotation == null || rotation.Count < 3)
		{
			MJLog.LogError("world_eep eepID: {0} 配置 position/rotation 为 null 或不足 3 项，positionCount: {1}, rotationCount: {2}（-1 表示 null），按 0 兜底，请核对配置", eepID, position?.Count ?? (-1), rotation?.Count ?? (-1), ELogModule.EEP);
		}
		EEPCreateData eEPCreateData = ClassManager.Get<EEPCreateData>();
		eEPCreateData.eepID = eepID;
		eEPCreateData.templateID = templateID;
		eEPCreateData.position = data.Position;
		eEPCreateData.rotation = Quaternion.Euler(data.Rotation);
		RangeData rangeData = data.overrideTriggerData;
		if (rangeData == null || rangeData.rangeType == ERangeType.None)
		{
			rangeData = data2.triggerData;
		}
		eEPCreateData.triggerCreateData = RangeCreateDataFactory.MakeCreateData(eEPCreateData.position, eEPCreateData.rotation, rangeData);
		eEPCreateData.conditionData = data2.eepConditionData;
		eEPCreateData.filterRulesCreateData = FilterRulesCreateDataFactory.MakeCreateData(eEPCreateData.position, eEPCreateData.rotation, rangeData, data.overrideFilterRulesData, data2.filterRulesData);
		eEPCreateData.pointList.AddRange(data.overridePositionList);
		eEPCreateData.finishStep = data2.stepMax;
		eEPCreateData.jumpStep = data2.jumpStep;
		return eEPCreateData;
	}

	public static EEPCreateData MakeEEPCreateDataWithTemplate(Vector3 position, Quaternion rotation, int templateID)
	{
		if (templateID == 0)
		{
			MJLog.LogError("Make EEPCreateData with zero templateID (no valid eepID either)", ELogModule.EEP);
			return null;
		}
		TDWorldEepTemplate data = TDBaseTable<TDWorldEepTemplateTable, TDWorldEepTemplate, int>.GetData(templateID);
		EEPCreateData eEPCreateData = ClassManager.Get<EEPCreateData>();
		eEPCreateData.templateID = templateID;
		eEPCreateData.position = position;
		eEPCreateData.rotation = rotation;
		RangeData triggerData = data.triggerData;
		eEPCreateData.triggerCreateData = RangeCreateDataFactory.MakeCreateData(eEPCreateData.position, eEPCreateData.rotation, triggerData);
		eEPCreateData.conditionData = data.eepConditionData;
		eEPCreateData.filterRulesCreateData = FilterRulesCreateDataFactory.MakeCreateDataWithTemplate(eEPCreateData.position, eEPCreateData.rotation, triggerData, data.filterRulesData);
		foreach (Vector3 position2 in data.PositionList)
		{
			eEPCreateData.pointList.Add(position + rotation * position2);
		}
		eEPCreateData.finishStep = data.stepMax;
		eEPCreateData.jumpStep = data.jumpStep;
		return eEPCreateData;
	}
}
