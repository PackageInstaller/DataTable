using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Object;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

public static class GraphHelper
{
	private static List<PlayableDirector> m_tempResult = new List<PlayableDirector>();

	public static Dictionary<string, List<int>> graphSplitStringDic = new Dictionary<string, List<int>>();

	public static List<int> GetSpiteDictionaryData(string str)
	{
		if (graphSplitStringDic.TryGetValue(str, out var value))
		{
			return value;
		}
		value = new List<int>();
		string[] array = str.Split('_');
		graphSplitStringDic.set_Item(str, value);
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				Converter.TryParseInt(array[i], out var result);
				value.Add(result);
			}
			catch
			{
				value.Add(0);
			}
		}
		return value;
	}

	public static T GetBlackBoardValue<T>(IBlackboard blackboard, string vName)
	{
		if (blackboard == null)
		{
			return default;
		}
		Variable<T> variable = blackboard.GetVariable<T>(vName);
		if (variable == null)
		{
			return default;
		}
		return variable.value;
	}

	public static bool GetTimeLineDirector(EntityHandle entity, string objectName, ref PlayableDirector playableDirector)
	{
		if (m_tempResult == null)
		{
			return false;
		}
		RelativeTransform transform = entity.GetEntity<AliveEntity>().transform;
		if (string.IsNullOrEmpty(objectName) || string.IsNullOrWhiteSpace(objectName))
		{
			playableDirector = transform.gameObject.GetComponentInChildren<PlayableDirector>();
			if (playableDirector == null)
			{
				return false;
			}
		}
		else
		{
			transform.gameObject.GetComponentsInChildren(includeInactive: true, m_tempResult);
			int i = 0;
			for (int count = m_tempResult.Count; i < count; i++)
			{
				PlayableDirector playableDirector2 = m_tempResult.get_Item(i);
				if (!(playableDirector2 == null) && playableDirector2.gameObject.name.Contains(objectName))
				{
					playableDirector = playableDirector2;
					return true;
				}
			}
		}
		return true;
	}

	public static bool GetTimeLineDirector(EntityHandle entity, string objectName, List<PlayableDirector> result, ref PlayableDirector playableDirector)
	{
		if (result == null)
		{
			return false;
		}
		RelativeTransform transform = entity.GetEntity<AliveEntity>().transform;
		if (string.IsNullOrEmpty(objectName) || string.IsNullOrWhiteSpace(objectName))
		{
			playableDirector = transform.gameObject.GetComponentInChildren<PlayableDirector>();
			if (playableDirector == null)
			{
				return false;
			}
		}
		else
		{
			transform.gameObject.GetComponentsInChildren(includeInactive: true, result);
			int i = 0;
			for (int count = result.Count; i < count; i++)
			{
				PlayableDirector playableDirector2 = result.get_Item(i);
				if (!(playableDirector2 == null))
				{
					string name = playableDirector2.gameObject.name;
					if (string.IsNullOrEmpty(objectName) || name.Contains(objectName))
					{
						playableDirector = playableDirector2;
						return true;
					}
				}
			}
		}
		return true;
	}

	public static void OverrideGraphParams<T>(GraphOwner graphOwner, Dictionary<string, T> param)
	{
		if (param == null)
		{
			return;
		}
		foreach (KeyValuePair<string, T> item in param)
		{
			graphOwner.SetExposedParameterValue(item.Key, item.Value);
		}
	}

	public static void OverrideGraphParams<T>(int graphOwnerRid, Dictionary<string, T> param)
	{
		if (param == null || graphOwnerRid == 0 || !AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(graphOwnerRid, out var azurGraphOwner))
		{
			return;
		}
		foreach (KeyValuePair<string, T> item in param)
		{
			azurGraphOwner.SetExposedParameterValue(item.Key, item.Value);
		}
	}

	public static void OverrideGraphFloatParams(GraphOwner graphOwner, Dictionary<string, float> param)
	{
		if (param == null)
		{
			return;
		}
		foreach (KeyValuePair<string, float> item in param)
		{
			graphOwner.SetExposedParameterValue(item.Key, item.Value);
		}
	}

	public static bool GetGraphContinerComplate(EntityHandle entity, IGraphTarget graphTarget)
	{
		int graphWorldObjectId = GetGraphWorldObjectId(entity, graphTarget);
		if (AzurWorld.service.map.IsObjectComplete(graphWorldObjectId))
		{
			return true;
		}
		return GetGraphContinerObjectId(entity, graphTarget)?.StateComplete ?? false;
	}

	public static int GetGraphContinerState(EntityHandle entity, IGraphTarget graphTarget)
	{
		return GetGraphContinerObjectId(entity, graphTarget)?.StateStep ?? int.MinValue;
	}

	public static ICommonStateBinder GetGraphContinerObjectId(EntityHandle entity, IGraphTarget graphTarget)
	{
		if (graphTarget != null && graphTarget is ICommonStateBinder result)
		{
			return result;
		}
		if (graphTarget != null && graphTarget is IDynamicContent dynamicContent)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(dynamicContent.ContainerObjId);
			if (worldMapUnit != null)
			{
				return worldMapUnit.GetComponent<WorldUnitStateComponent>();
			}
		}
		if (entity.entity is WorldEntity worldEntity)
		{
			int worldMapId = worldEntity.worldData.worldMapId;
			WorldUnit worldMapUnit2 = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
			if (worldMapUnit2 != null)
			{
				return worldMapUnit2.GetComponent<WorldUnitStateComponent>();
			}
		}
		return null;
	}

	public static int GetGraphWorldObjectId(EntityHandle entity, IGraphTarget graphTarget)
	{
		if (graphTarget != null && graphTarget is IDynamicContent dynamicContent)
		{
			return dynamicContent.ContainerObjId;
		}
		if (entity != null && entity.entity is WorldEntity worldEntity)
		{
			return worldEntity.worldData.worldMapId;
		}
		return -1;
	}

	public static void SetBluePrintParamData(TDWorldBlueprint tdData, FlowScriptController blueprint)
	{
		if (tdData.paramTemplate > 0)
		{
			SetBreakableParamData(TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetData(tdData.paramTemplate), blueprint);
		}
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetFloatParamCount(); i++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
				blueprint.SetExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int j = 0; j < tdData.GetStringParamCount(); j++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(j);
				blueprint.SetExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetIntParamCount(); k++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(k);
				blueprint.SetExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int l = 0; l < tdData.GetBoolParamCount(); l++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(l);
				blueprint.SetExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
	}

	private static void SetBreakableParamData(TDWorldBreakableTemplate tdData, FlowScriptController blueprint)
	{
		if (tdData == null)
		{
			return;
		}
		BreakableProperty propertyData = tdData.GetPropertyData();
		if (propertyData.isEmpty)
		{
			tdData.InitPropertyBoard();
		}
		int propertyDataCount = tdData.GetPropertyDataCount();
		for (int i = 0; i < propertyDataCount; i++)
		{
			string propertyDataName = tdData.GetPropertyDataName(i);
			if (!BreakablePropertyDefine.propertyDic.TryGetValue(propertyDataName, out var value))
			{
				continue;
			}
			switch (value)
			{
			case EPropertyValueType.Int:
			{
				int intProperty = propertyData.GetIntProperty(value, propertyDataName);
				if (intProperty != 0)
				{
					blueprint.SetExposedParameterValue(propertyDataName, intProperty);
				}
				break;
			}
			case EPropertyValueType.Float:
			{
				float floatProperty = propertyData.GetFloatProperty(value, propertyDataName);
				if (floatProperty != 0f)
				{
					blueprint.SetExposedParameterValue(propertyDataName, floatProperty);
				}
				break;
			}
			case EPropertyValueType.Bool:
			{
				bool boolProperty = propertyData.GetBoolProperty(value, propertyDataName);
				blueprint.SetExposedParameterValue(propertyDataName, boolProperty);
				break;
			}
			case EPropertyValueType.String:
			{
				string stringProperty = propertyData.GetStringProperty(value, propertyDataName);
				if (!string.IsNullOrEmpty(stringProperty))
				{
					blueprint.SetExposedParameterValue(propertyDataName, stringProperty);
				}
				break;
			}
			}
		}
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int j = 0; j < tdData.GetFloatParamCount(); j++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(j);
				blueprint.SetExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetStringParamCount(); k++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(k);
				blueprint.SetExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int l = 0; l < tdData.GetIntParamCount(); l++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(l);
				blueprint.SetExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int m = 0; m < tdData.GetBoolParamCount(); m++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(m);
				blueprint.SetExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
	}

	public static void SetWorldAIParamData(TDWorldAi tdData, BehaviourTreeOwner owner)
	{
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetFloatParamCount(); i++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
				owner.SetExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int j = 0; j < tdData.GetStringParamCount(); j++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(j);
				owner.SetExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetIntParamCount(); k++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(k);
				owner.SetExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int l = 0; l < tdData.GetBoolParamCount(); l++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(l);
				owner.SetExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
	}

	public static void SetPlayableAIParamData(PlayableConfig config, TDWorldAi tdData, BehaviourTreeOwner owner)
	{
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetFloatParamCount(); i++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
				owner.SetExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.aiIntParam))
		{
			List<KeyValuePair<string, int>> listKT = new List<KeyValuePair<string, int>>();
			config.aiIntParam.ToKeyValueList(ref listKT);
			for (int j = 0; j < listKT.Count; j++)
			{
				KeyValuePair<string, int> keyValuePair = listKT.get_Item(j);
				owner.SetExposedParameterValue(keyValuePair.Key, keyValuePair.Value);
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetStringParamCount(); k++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(k);
				owner.SetExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.aiFloatParam))
		{
			List<KeyValuePair<string, float>> listKT2 = new List<KeyValuePair<string, float>>();
			config.aiFloatParam.ToKeyValueList(ref listKT2);
			for (int l = 0; l < listKT2.Count; l++)
			{
				KeyValuePair<string, float> keyValuePair2 = listKT2.get_Item(l);
				owner.SetExposedParameterValue(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int m = 0; m < tdData.GetIntParamCount(); m++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(m);
				owner.SetExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.aiStringParam))
		{
			List<KeyValuePair<string, string>> listKT3 = new List<KeyValuePair<string, string>>();
			config.aiStringParam.ToKeyValueList(ref listKT3);
			for (int n = 0; n < listKT3.Count; n++)
			{
				KeyValuePair<string, string> keyValuePair3 = listKT3.get_Item(n);
				owner.SetExposedParameterValue(keyValuePair3.Key, keyValuePair3.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int num = 0; num < tdData.GetBoolParamCount(); num++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(num);
				owner.SetExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.aiBoolParam))
		{
			List<KeyValuePair<string, bool>> listKT4 = new List<KeyValuePair<string, bool>>();
			config.aiBoolParam.ToKeyValueList(ref listKT4);
			for (int num2 = 0; num2 < listKT4.Count; num2++)
			{
				KeyValuePair<string, bool> keyValuePair4 = listKT4.get_Item(num2);
				owner.SetExposedParameterValue(keyValuePair4.Key, keyValuePair4.Value);
			}
		}
	}

	public static void SetWorldFSMParamData(TDWorldFsm tdData, FSMOwner owner)
	{
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetFloatParamCount(); i++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
				owner.SetExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int j = 0; j < tdData.GetStringParamCount(); j++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(j);
				owner.SetExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetIntParamCount(); k++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(k);
				owner.SetExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int l = 0; l < tdData.GetBoolParamCount(); l++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(l);
				owner.SetExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
	}

	public static void OverrideGraphParamsList<T>(GraphOwner graphOwner, Dictionary<string, T> param)
	{
		if (param == null)
		{
			return;
		}
		foreach (KeyValuePair<string, T> item in param)
		{
			List<T> list = graphOwner.GetExposedParameterValue<List<T>>(item.Key);
			if (list == null)
			{
				list = new List<T>();
			}
			if (!list.Contains(item.Value))
			{
				list.Add(item.Value);
				graphOwner.SetExposedParameterValue(item.Key, list);
			}
		}
	}

	public static void OverrideBehaviourGraphParams(TDWorldAi tdData, BehaviourTree behaviour)
	{
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetFloatParamCount(); i++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(i);
				Variable<float> variable = behaviour.blackboard.GetVariable<float>(floatParamListData.Key);
				if (variable != null)
				{
					variable.value = floatParamListData.Value;
				}
			}
		}
		if (tdData.GetStringParamCount() > 0)
		{
			for (int j = 0; j < tdData.GetStringParamCount(); j++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(j);
				Variable<string> variable2 = behaviour.blackboard.GetVariable<string>(stringParamListData.Key);
				if (variable2 != null)
				{
					variable2.value = stringParamListData.Value;
				}
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetIntParamCount(); k++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(k);
				Variable<int> variable3 = behaviour.blackboard.GetVariable<int>(intParamListData.Key);
				if (variable3 != null)
				{
					variable3.value = intParamListData.Value;
				}
			}
		}
		if (tdData.GetBoolParamCount() <= 0)
		{
			return;
		}
		for (int l = 0; l < tdData.GetBoolParamCount(); l++)
		{
			KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(l);
			Variable<bool> variable4 = behaviour.blackboard.GetVariable<bool>(boolParamListData.Key);
			if (variable4 != null)
			{
				variable4.value = boolParamListData.Value;
			}
		}
	}

	public static void SetPlayableBluePrintParamData(PlayableConfig config, TDWorldBlueprint tdData, FlowScriptController blueprint)
	{
		if (tdData.GetStringParamCount() > 0)
		{
			for (int i = 0; i < tdData.GetStringParamCount(); i++)
			{
				KeyValuePair<string, string> stringParamListData = tdData.GetStringParamListData(i);
				blueprint.SetExposedParameterValue(stringParamListData.Key, stringParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.blueprintStrParam))
		{
			List<KeyValuePair<string, string>> listKT = new List<KeyValuePair<string, string>>();
			config.blueprintStrParam.ToKeyValueList(ref listKT);
			for (int j = 0; j < listKT.Count; j++)
			{
				KeyValuePair<string, string> keyValuePair = listKT.get_Item(j);
				blueprint.SetExposedParameterValue(keyValuePair.Key, keyValuePair.Value);
			}
		}
		if (tdData.GetFloatParamCount() > 0)
		{
			for (int k = 0; k < tdData.GetFloatParamCount(); k++)
			{
				KeyValuePair<string, float> floatParamListData = tdData.GetFloatParamListData(k);
				blueprint.SetExposedParameterValue(floatParamListData.Key, floatParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.blueprintFloatParam))
		{
			List<KeyValuePair<string, float>> listKT2 = new List<KeyValuePair<string, float>>();
			config.blueprintFloatParam.ToKeyValueList(ref listKT2);
			for (int l = 0; l < listKT2.Count; l++)
			{
				KeyValuePair<string, float> keyValuePair2 = listKT2.get_Item(l);
				blueprint.SetExposedParameterValue(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
		if (tdData.GetIntParamCount() > 0)
		{
			for (int m = 0; m < tdData.GetIntParamCount(); m++)
			{
				KeyValuePair<string, int> intParamListData = tdData.GetIntParamListData(m);
				blueprint.SetExposedParameterValue(intParamListData.Key, intParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.blueprintIntParam))
		{
			List<KeyValuePair<string, int>> listKT3 = new List<KeyValuePair<string, int>>();
			config.blueprintIntParam.ToKeyValueList(ref listKT3);
			for (int n = 0; n < listKT3.Count; n++)
			{
				KeyValuePair<string, int> keyValuePair3 = listKT3.get_Item(n);
				blueprint.SetExposedParameterValue(keyValuePair3.Key, keyValuePair3.Value);
			}
		}
		if (tdData.GetBoolParamCount() > 0)
		{
			for (int num = 0; num < tdData.GetBoolParamCount(); num++)
			{
				KeyValuePair<string, bool> boolParamListData = tdData.GetBoolParamListData(num);
				blueprint.SetExposedParameterValue(boolParamListData.Key, boolParamListData.Value);
			}
		}
		if (!string.IsNullOrEmpty(config.blueprintBoolParam))
		{
			List<KeyValuePair<string, bool>> listKT4 = new List<KeyValuePair<string, bool>>();
			config.blueprintBoolParam.ToKeyValueList(ref listKT4);
			for (int num2 = 0; num2 < listKT4.Count; num2++)
			{
				KeyValuePair<string, bool> keyValuePair4 = listKT4.get_Item(num2);
				blueprint.SetExposedParameterValue(keyValuePair4.Key, keyValuePair4.Value);
			}
		}
	}
}
