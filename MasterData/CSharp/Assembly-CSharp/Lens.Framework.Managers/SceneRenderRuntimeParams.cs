using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

public class SceneRenderRuntimeParams
{
	public bool EnableRetileParams;

	public bool EnablePrefabRetileParams;

	public bool EnableHLodParams;

	public Dictionary<int, List<QRetileRuntimeParam>> RetileParamMaps;

	public Dictionary<int, List<QRetileRuntimeParam>> PrefabRetileParamMaps;

	public Dictionary<int, QHLODRuntimeParam> HLodParamMaps;

	public SceneRenderRuntimeParams(QSceneRenderConfig config)
	{
		EnableRetileParams = config.EnableRetileParams;
		if (EnableRetileParams)
		{
			RetileParamMaps = new Dictionary<int, List<QRetileRuntimeParam>>();
			RetileParamMaps.set_Item(1, new List<QRetileRuntimeParam>());
			RetileParamMaps.set_Item(2, new List<QRetileRuntimeParam>());
			RetileParamMaps.set_Item(3, new List<QRetileRuntimeParam>());
			RetileParamMaps.set_Item(4, new List<QRetileRuntimeParam>());
			AddQRetileParamList(config.RetileParams, RetileParamMaps);
			AddQRetileParamList(config.FixedRetileParams, RetileParamMaps);
		}
		EnablePrefabRetileParams = config.EnablePrefabRetileParams;
		if (EnablePrefabRetileParams)
		{
			PrefabRetileParamMaps = new Dictionary<int, List<QRetileRuntimeParam>>();
			PrefabRetileParamMaps.set_Item(1, new List<QRetileRuntimeParam>());
			PrefabRetileParamMaps.set_Item(2, new List<QRetileRuntimeParam>());
			PrefabRetileParamMaps.set_Item(3, new List<QRetileRuntimeParam>());
			PrefabRetileParamMaps.set_Item(4, new List<QRetileRuntimeParam>());
			AddQRetileParamList(config.FixedRetileParams, PrefabRetileParamMaps);
			AddQRetileParamList(config.PrefabRetileParams, PrefabRetileParamMaps);
		}
		EnableHLodParams = config.EnableHLodParams;
		if (!EnableHLodParams)
		{
			return;
		}
		HLodParamMaps = new Dictionary<int, QHLODRuntimeParam>();
		List<QHLODParam> hLODParams = config.HLODParams;
		for (int i = 0; i < hLODParams.Count; i++)
		{
			QHLODParam qHLODParam = hLODParams.get_Item(i);
			DeviceGradingManager.EDeviceGrade eDeviceGrade = (Enum.IsDefined(typeof(DeviceGradingManager.EDeviceGrade), qHLODParam.QualityLevel) ? qHLODParam.QualityLevel : ((DeviceGradingManager.EDeviceGrade)(1 + i)));
			if (Enum.IsDefined(typeof(DeviceGradingManager.EDeviceGrade), eDeviceGrade))
			{
				HLodParamMaps.set_Item((int)eDeviceGrade, new QHLODRuntimeParam
				{
					HLod1_X = qHLODParam.HLod1_X,
					HLod1_Y = qHLODParam.HLod1_Y,
					HLod0_X = qHLODParam.HLod0_X
				});
			}
		}
		static void AddQRetileParamList(List<QRetileParam> srcDatas, Dictionary<int, List<QRetileRuntimeParam>> dstMaps)
		{
			for (int j = 0; j < srcDatas.Count; j++)
			{
				QRetileParam qRetileParam = srcDatas.get_Item(j);
				dstMaps.get_Item(1).Add(new QRetileRuntimeParam
				{
					LevelName = qRetileParam.LevelName,
					RetileRange = qRetileParam.RetileRange_Low
				});
				dstMaps.get_Item(2).Add(new QRetileRuntimeParam
				{
					LevelName = qRetileParam.LevelName,
					RetileRange = qRetileParam.RetileRange_Middle
				});
				dstMaps.get_Item(3).Add(new QRetileRuntimeParam
				{
					LevelName = qRetileParam.LevelName,
					RetileRange = qRetileParam.RetileRange_High
				});
				dstMaps.get_Item(4).Add(new QRetileRuntimeParam
				{
					LevelName = qRetileParam.LevelName,
					RetileRange = qRetileParam.RetileRange_Ultra
				});
			}
		}
	}
}
