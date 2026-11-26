using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.EditorTool.Config;
using Azur.Gameplay.Log;
using Gameplay.EditorTools.Config;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class EntitySampleInfoRecorder
{
	private static Dictionary<int, Dictionary<string, EntitySampleInfoCSV>> animRecorder = new Dictionary<int, Dictionary<string, EntitySampleInfoCSV>>();

	private static Dictionary<int, Dictionary<int, EntitySampleInfoCSV>> skillRecorder = new Dictionary<int, Dictionary<int, EntitySampleInfoCSV>>();

	public static bool isOpen { get; set; } = false;

	public static void WriteAnim(int entityId, string stateName, int overrideTypeId)
	{
		if (isOpen && entityId != 0)
		{
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null && !BattleManager.IsInBattle(entity))
			{
				InsertAnim(entity.entity, stateName, overrideTypeId);
			}
		}
	}

	private static EntitySampleInfoCSV InsertAnim(Entity entity, string stateName, int overrideTypeId)
	{
		if (entity == null)
		{
			return null;
		}
		int configId = entity.data.configId;
		if (!animRecorder.TryGetValue(configId, out var value))
		{
			value = new Dictionary<string, EntitySampleInfoCSV>();
			animRecorder.Add(configId, value);
		}
		if (!value.TryGetValue(stateName, out var value2))
		{
			value2 = new EntitySampleInfoCSV();
			value2.configId = configId;
			value2.inBattle = 0;
			value2.stateName = stateName;
			value2.animatorControllerName = entity.data.animator.defaultAnimatorController.name;
			value2.entityType = entity.data.entityType.ToString();
			value2.overrideTypeId = overrideTypeId;
			value.Add(stateName, value2);
		}
		return value2;
	}

	private static void InsertAnim(EntitySampleInfoCSV entitySampleInfo, Dictionary<int, Dictionary<string, EntitySampleInfoCSV>> recorder = null)
	{
		if (recorder == null)
		{
			recorder = animRecorder;
		}
		int configId = entitySampleInfo.configId;
		if (!recorder.TryGetValue(configId, out var value))
		{
			value = new Dictionary<string, EntitySampleInfoCSV>();
			recorder.Add(configId, value);
		}
		if (!value.TryGetValue(entitySampleInfo.stateName, out var _))
		{
			value.Add(entitySampleInfo.stateName, entitySampleInfo);
		}
	}

	public static void WriteSkill(int entityId, int skillId)
	{
		if (isOpen && entityId != 0)
		{
			WriteSkill(EntityManager.GetEntity(entityId), skillId);
		}
	}

	public static void WriteSkill(EntityHandle handle, int skillId)
	{
		if (handle != null && BattleManager.IsInBattle(handle))
		{
			InsertSkill(handle.entity, skillId);
		}
	}

	private static EntitySampleInfoCSV InsertSkill(Entity entity, int skillId)
	{
		if (entity == null)
		{
			return null;
		}
		int configId = entity.data.configId;
		if (!skillRecorder.TryGetValue(configId, out var value))
		{
			value = new Dictionary<int, EntitySampleInfoCSV>();
			skillRecorder.Add(configId, value);
		}
		if (!value.TryGetValue(skillId, out var value2))
		{
			value2 = new EntitySampleInfoCSV();
			value2.configId = configId;
			value2.inBattle = 1;
			value2.skillId = skillId;
			value.Add(skillId, value2);
		}
		return value2;
	}

	private static void InsertSkill(EntitySampleInfoCSV entitySampleInfo, Dictionary<int, Dictionary<int, EntitySampleInfoCSV>> recorder = null)
	{
		if (recorder == null)
		{
			recorder = skillRecorder;
		}
		int configId = entitySampleInfo.configId;
		if (!recorder.TryGetValue(configId, out var value))
		{
			value = new Dictionary<int, EntitySampleInfoCSV>();
			recorder.Add(configId, value);
		}
		if (!value.TryGetValue(entitySampleInfo.skillId, out var _))
		{
			value.Add(entitySampleInfo.skillId, entitySampleInfo);
		}
	}

	public static void Insert(EntitySampleInfoCSV item, Dictionary<int, Dictionary<string, EntitySampleInfoCSV>> aR = null, Dictionary<int, Dictionary<int, EntitySampleInfoCSV>> sR = null)
	{
		if (item.animatorControllerName == null)
		{
			item.animatorControllerName = string.Empty;
		}
		if (item.inBattle == 0)
		{
			InsertAnim(item, aR);
		}
		else
		{
			InsertSkill(item, sR);
		}
	}

	public static void Clear()
	{
		animRecorder.Clear();
	}

	public static void ExportCsv(bool isClear = false)
	{
		try
		{
			IEnumerable<EntitySampleInfoCSV> enumerable = CsvContext.ReadData<EntitySampleInfoCSV>(Application.persistentDataPath + "/anim.csv");
			if (enumerable != null)
			{
				foreach (EntitySampleInfoCSV item in enumerable)
				{
					Insert(item);
				}
			}
			List<EntitySampleInfoCSV> list = new List<EntitySampleInfoCSV>();
			foreach (KeyValuePair<int, Dictionary<string, EntitySampleInfoCSV>> item2 in animRecorder)
			{
				foreach (KeyValuePair<string, EntitySampleInfoCSV> item3 in item2.Value)
				{
					list.Add(item3.Value);
				}
			}
			foreach (KeyValuePair<int, Dictionary<int, EntitySampleInfoCSV>> item4 in skillRecorder)
			{
				foreach (KeyValuePair<int, EntitySampleInfoCSV> item5 in item4.Value)
				{
					list.Add(item5.Value);
				}
			}
			CsvContext.WriteData(list, Application.persistentDataPath + "/anim.csv");
			if (isClear)
			{
				Clear();
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.Message);
		}
	}

	public static void CombineExportAll()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(TableConfig.editorConfigFolder + "/region/cn/csv/battleTemp");
		Dictionary<int, Dictionary<string, EntitySampleInfoCSV>> dictionary = new Dictionary<int, Dictionary<string, EntitySampleInfoCSV>>();
		Dictionary<int, Dictionary<int, EntitySampleInfoCSV>> dictionary2 = new Dictionary<int, Dictionary<int, EntitySampleInfoCSV>>();
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			if (fileInfo.Name.IndexOf("temp_entity_info", StringComparison.Ordinal) <= -1)
			{
				continue;
			}
			string text = "battleTemp/" + fileInfo.Name;
			text = text.Substring(0, text.LastIndexOf(".", StringComparison.Ordinal));
			foreach (EntitySampleInfoCSV item in CsvContext.ReadData<EntitySampleInfoCSV>(text))
			{
				Insert(item, dictionary, dictionary2);
			}
		}
		IEnumerable<AnimatorStatePriorityCSV> enumerable = CsvContext.ReadData<AnimatorStatePriorityCSV>();
		Dictionary<string, Dictionary<string, AnimatorStatePriorityCSV>> dictionary3 = new Dictionary<string, Dictionary<string, AnimatorStatePriorityCSV>>();
		foreach (AnimatorStatePriorityCSV item2 in enumerable)
		{
			if (item2.animatorName == null)
			{
				item2.animatorName = string.Empty;
			}
			if (!dictionary3.TryGetValue(item2.animatorName, out var value))
			{
				value = new Dictionary<string, AnimatorStatePriorityCSV>();
				dictionary3.Add(item2.animatorName, value);
			}
			value.set_Item(item2.stateName, item2);
		}
		foreach (KeyValuePair<int, Dictionary<string, EntitySampleInfoCSV>> item3 in dictionary)
		{
			int num = 0;
			int num2 = Mathf.CeilToInt((float)item3.Value.Count / 3f);
			foreach (KeyValuePair<string, EntitySampleInfoCSV> item4 in item3.Value)
			{
				int priority = math.min(++num / num2, 3) + 1;
				AddInAnimatorStatePriorityCSV(dictionary3, item4.Value, priority);
			}
		}
		IEnumerable<SkillPriorityCSV> enumerable2 = CsvContext.ReadData<SkillPriorityCSV>();
		Dictionary<int, SkillPriorityCSV> dictionary4 = new Dictionary<int, SkillPriorityCSV>();
		if (enumerable2 != null)
		{
			foreach (SkillPriorityCSV item5 in enumerable2)
			{
				dictionary4.set_Item(item5.skillId, item5);
			}
		}
		foreach (KeyValuePair<int, Dictionary<int, EntitySampleInfoCSV>> item6 in dictionary2)
		{
			int num3 = 0;
			int num4 = Mathf.CeilToInt((float)item6.Value.Count / 3f);
			foreach (KeyValuePair<int, EntitySampleInfoCSV> item7 in item6.Value)
			{
				EntitySampleInfoCSV value2 = item7.Value;
				if (!dictionary4.TryGetValue(value2.skillId, out var value3))
				{
					value3 = new SkillPriorityCSV
					{
						skillId = value2.skillId,
						priority = math.min(++num3 / num4, 4)
					};
					dictionary4.Add(value2.skillId, value3);
				}
			}
		}
		List<SkillPriorityCSV> list = new List<SkillPriorityCSV>();
		foreach (KeyValuePair<int, SkillPriorityCSV> item8 in dictionary4)
		{
			list.Add(item8.Value);
		}
		CsvContext.WriteData(list);
		MJLog.LogError("skill_priority.csv 导出完成!");
		List<AnimatorStatePriorityCSV> list2 = new List<AnimatorStatePriorityCSV>();
		int num5 = 0;
		foreach (KeyValuePair<string, Dictionary<string, AnimatorStatePriorityCSV>> item9 in dictionary3)
		{
			foreach (KeyValuePair<string, AnimatorStatePriorityCSV> item10 in item9.Value)
			{
				item10.Value.id = num5++;
				list2.Add(item10.Value);
			}
		}
		CsvContext.WriteData(list2);
		MJLog.LogError("animator_state_priority.csv 导出完成!");
	}

	private static void AddInAnimatorStatePriorityCSV(Dictionary<string, Dictionary<string, AnimatorStatePriorityCSV>> map, EntitySampleInfoCSV VARIABLE, int priority)
	{
		if (!map.TryGetValue(VARIABLE.animatorControllerName, out var value))
		{
			value = new Dictionary<string, AnimatorStatePriorityCSV>();
			map.Add(VARIABLE.animatorControllerName, value);
		}
		if (!value.TryGetValue(VARIABLE.stateName, out var value2))
		{
			value2 = new AnimatorStatePriorityCSV();
			value2.stateName = VARIABLE.stateName;
			value2.animatorName = VARIABLE.animatorControllerName;
			value2.priority = priority;
			value.Add(VARIABLE.stateName, value2);
		}
	}
}
