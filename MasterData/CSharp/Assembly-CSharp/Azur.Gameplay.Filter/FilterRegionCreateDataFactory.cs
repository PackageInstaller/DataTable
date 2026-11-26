using Azur.Gameplay.Log;
using Azur.Gameplay.PhysicsSimulation;
using Azur.Gameplay.Range;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Filter;

public static class FilterRegionCreateDataFactory
{
	public static FilterRegionCreateData MakeCreateData(Vector3 position, Quaternion rotation, RangeData associatedRangeData, FilterRegionData instanceData, FilterRegionData templateData)
	{
		if (instanceData == null || instanceData.useTemplateWhole)
		{
			return MakeCreateDataWithTemplate(position, rotation, associatedRangeData, templateData);
		}
		if (instanceData.useAssociatedLogicRegion)
		{
			return MakeCreateDataWithActualDetails(position, rotation, associatedRangeData);
		}
		Vector3 position2;
		if (instanceData.useTemplateRelativePos)
		{
			if (templateData == null)
			{
				MJLog.LogError("Make FilterRegionCreateData Failed. No Valid Data For Position.", ELogModule.World);
			}
			position2 = (templateData.useAssociatedLogicRegion ? position : (position + rotation * templateData.position));
		}
		else
		{
			position2 = instanceData.position;
		}
		Quaternion rotation2;
		if (instanceData.useTemplateRelativeRot || instanceData.rangeData.rangeType == ERangeType.None)
		{
			if (templateData == null)
			{
				MJLog.LogError("Make FilterRegionCreateData Failed. No Valid Data For Rotation.", ELogModule.World);
			}
			rotation2 = (templateData.useAssociatedLogicRegion ? rotation : (rotation * Quaternion.Euler(templateData.rotation)));
		}
		else
		{
			rotation2 = Quaternion.Euler(instanceData.rotation);
		}
		RangeData rangeData;
		if (instanceData.useTemplateRange)
		{
			if (templateData == null)
			{
				MJLog.LogError("Make FilterRegionCreateData Failed. No Valid Data For Range.", ELogModule.World);
			}
			rangeData = (templateData.useAssociatedLogicRegion ? associatedRangeData : templateData.rangeData);
		}
		else
		{
			rangeData = instanceData.rangeData;
		}
		return MakeCreateDataWithActualDetails(position2, rotation2, rangeData);
	}

	public static FilterRegionCreateData MakeCreateDataWithTemplate(Vector3 position, Quaternion rotation, RangeData associatedRangeData, FilterRegionData templateData)
	{
		if (templateData == null)
		{
			MJLog.LogError("Make FilterRegionCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
		if (templateData.useAssociatedLogicRegion)
		{
			return MakeCreateDataWithActualDetails(position, rotation, associatedRangeData);
		}
		Vector3 position2 = position + rotation * templateData.position;
		Quaternion rotation2 = rotation * Quaternion.Euler(templateData.rotation);
		return MakeCreateDataWithActualDetails(position2, rotation2, templateData.rangeData);
	}

	public static FilterRegionCreateData MakeCreateDataWithActualDetails(Vector3 position, Quaternion rotation, RangeData rangeData)
	{
		FilterRegionCreateData filterRegionCreateData = ClassManager.Get<FilterRegionCreateData>();
		filterRegionCreateData.rangeCreateData = RangeCreateDataFactory.MakeCreateData(position, rotation, rangeData);
		return filterRegionCreateData;
	}
}
