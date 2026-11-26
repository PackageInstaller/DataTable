using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldPlayable;

public class WorldUnitGraphComponent : AzurUnitGraphComponent
{
	protected override void OverrideGraphInitParams(AzurUnitInstanceComponentBase comp)
	{
		if (belongObject?.belongUnit == null || !(comp is WorldUnitInstanceComponent { entity: { } entity }))
		{
			return;
		}
		using BindGraphTargetArgs bindGraphTargetArgs = ClassManager.Get<BindGraphTargetArgs>();
		bindGraphTargetArgs.target = belongObject;
		entity.Transmit(ETransmitType.BindGraphTarget, bindGraphTargetArgs);
		OverrideEntityInitBevTreeParams(entity);
		OverrideEntityInitBlueprintParams(entity);
	}

	private void OverrideEntityInitBevTreeParams(WorldEntity entity)
	{
		PlayableObjectConfig playableObjectConfig = belongObject?.Cfg;
		if (playableObjectConfig == null)
		{
			return;
		}
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideAIBoolParam))
		{
			List<KeyValuePair<string, bool>> listKT = new List<KeyValuePair<string, bool>>();
			playableObjectConfig.overrideAIBoolParam.ToKeyValueList(ref listKT);
			for (int i = 0; i < listKT.Count; i++)
			{
				KeyValuePair<string, bool> keyValuePair = listKT.get_Item(i);
				overrideParamsData.boolOverrideParamDict.set_Item(keyValuePair.Key, keyValuePair.Value);
			}
		}
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideAIIntParam))
		{
			List<KeyValuePair<string, int>> listKT2 = new List<KeyValuePair<string, int>>();
			playableObjectConfig.overrideAIIntParam.ToKeyValueList(ref listKT2);
			for (int j = 0; j < listKT2.Count; j++)
			{
				KeyValuePair<string, int> keyValuePair2 = listKT2.get_Item(j);
				overrideParamsData.intOverrideParamDict.set_Item(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideAIFloatParam))
		{
			List<KeyValuePair<string, float>> listKT3 = new List<KeyValuePair<string, float>>();
			playableObjectConfig.overrideAIFloatParam.ToKeyValueList(ref listKT3);
			for (int k = 0; k < listKT3.Count; k++)
			{
				KeyValuePair<string, float> keyValuePair3 = listKT3.get_Item(k);
				overrideParamsData.floatOverrideParamDict.set_Item(keyValuePair3.Key, keyValuePair3.Value);
			}
		}
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideAIStrParam))
		{
			List<KeyValuePair<string, string>> listKT4 = new List<KeyValuePair<string, string>>();
			playableObjectConfig.overrideAIStrParam.ToKeyValueList(ref listKT4);
			for (int l = 0; l < listKT4.Count; l++)
			{
				KeyValuePair<string, string> keyValuePair4 = listKT4.get_Item(l);
				overrideParamsData.stringOverrideParamDict.set_Item(keyValuePair4.Key, keyValuePair4.Value);
			}
		}
		entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
		ClassManager.Free(overrideParamsData);
	}

	private void OverrideEntityInitBlueprintParams(WorldEntity entity)
	{
		PlayableObjectConfig playableObjectConfig = belongObject?.Cfg;
		if (playableObjectConfig == null)
		{
			return;
		}
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideBlueprintBoolParam))
		{
			List<KeyValuePair<string, bool>> listKT = new List<KeyValuePair<string, bool>>();
			playableObjectConfig.overrideBlueprintBoolParam.ToKeyValueList(ref listKT);
			for (int i = 0; i < listKT.Count; i++)
			{
				KeyValuePair<string, bool> keyValuePair = listKT.get_Item(i);
				overrideParamsData.boolOverrideParamDict.set_Item(keyValuePair.Key, keyValuePair.Value);
			}
		}
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideBlueprintIntParam))
		{
			List<KeyValuePair<string, int>> listKT2 = new List<KeyValuePair<string, int>>();
			playableObjectConfig.overrideBlueprintIntParam.ToKeyValueList(ref listKT2);
			for (int j = 0; j < listKT2.Count; j++)
			{
				KeyValuePair<string, int> keyValuePair2 = listKT2.get_Item(j);
				overrideParamsData.intOverrideParamDict.set_Item(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideBlueprintFloatParam))
		{
			List<KeyValuePair<string, float>> listKT3 = new List<KeyValuePair<string, float>>();
			playableObjectConfig.overrideBlueprintFloatParam.ToKeyValueList(ref listKT3);
			for (int k = 0; k < listKT3.Count; k++)
			{
				KeyValuePair<string, float> keyValuePair3 = listKT3.get_Item(k);
				overrideParamsData.floatOverrideParamDict.set_Item(keyValuePair3.Key, keyValuePair3.Value);
			}
		}
		if (!string.IsNullOrEmpty(playableObjectConfig.overrideBlueprintStringParam))
		{
			List<KeyValuePair<string, string>> listKT4 = new List<KeyValuePair<string, string>>();
			playableObjectConfig.overrideBlueprintStringParam.ToKeyValueList(ref listKT4);
			for (int l = 0; l < listKT4.Count; l++)
			{
				KeyValuePair<string, string> keyValuePair4 = listKT4.get_Item(l);
				overrideParamsData.stringOverrideParamDict.set_Item(keyValuePair4.Key, keyValuePair4.Value);
			}
		}
		entity.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
		ClassManager.Free(overrideParamsData);
	}

	public override bool TryGetAIIntParam(string param, out int value)
	{
		value = 0;
		if (!(m_Target is WorldUnit worldUnit))
		{
			return false;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance == null || !instance.IsValid())
		{
			return false;
		}
		if (instance.worldData.CurrentBevTreeRID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(instance.worldData.CurrentBevTreeRID, out var azurGraphOwner) && azurGraphOwner.GetGraphOwner().blackboard.variables.TryGetValue(param, out var value2) && value2 is Variable<int> variable)
		{
			value = variable.value;
			return true;
		}
		return false;
	}

	public override bool TryGetBlueprintIntParam(string param, out int value)
	{
		value = 0;
		if (!(m_Target is WorldUnit worldUnit))
		{
			return false;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance == null || !instance.IsValid())
		{
			return false;
		}
		if (instance.worldData.CurrentBlueprintID > 0 && AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(instance.worldData.CurrentBlueprintID, out var azurGraphOwner) && azurGraphOwner.GetGraphOwner().blackboard.variables.TryGetValue(param, out var value2) && value2 is Variable<int> variable)
		{
			value = variable.value;
			return true;
		}
		return false;
	}

	protected override bool TryApplyAiParams()
	{
		if (!(m_Target is WorldUnit worldUnit))
		{
			return false;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance == null || !instance.IsValid())
		{
			return false;
		}
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		foreach (KeyValuePair<string, int> item in m_CacheAIParamKv)
		{
			overrideParamsData.intOverrideParamDict.set_Item(item.Key, item.Value);
		}
		instance.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
		ClassManager.Free(overrideParamsData);
		return true;
	}

	protected override bool TryApplyBlueprintParams()
	{
		if (!(m_Target is WorldUnit worldUnit))
		{
			return false;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance == null || !instance.IsValid())
		{
			return false;
		}
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		foreach (KeyValuePair<string, int> item in m_CacheBlueprintParamKv)
		{
			overrideParamsData.intOverrideParamDict.set_Item(item.Key, item.Value);
		}
		instance.Transmit(ETransmitType.OverrideBlueprintParam, overrideParamsData);
		ClassManager.Free(overrideParamsData);
		return true;
	}
}
