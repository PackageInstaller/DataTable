using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime;

public class JSONSerialization
{
	private static TaskSerializationData taskSerializationData;

	private static FieldSerializationData fieldSerializationData;

	private static VariableSerializationData variableSerializationData;

	public static void Save(BehaviorSource behaviorSource)
	{
		taskSerializationData = new TaskSerializationData();
		fieldSerializationData = taskSerializationData.FieldSerializationData;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (behaviorSource.EntryTask != null)
		{
			dictionary.Add("EntryTask", SerializeTask(behaviorSource.EntryTask, serializeChildren: true));
		}
		if (behaviorSource.RootTask != null)
		{
			dictionary.Add("RootTask", SerializeTask(behaviorSource.RootTask, serializeChildren: true));
		}
		if (behaviorSource.DetachedTasks != null && behaviorSource.DetachedTasks.Count > 0)
		{
			Dictionary<string, object>[] array = new Dictionary<string, object>[behaviorSource.DetachedTasks.Count];
			for (int i = 0; i < behaviorSource.DetachedTasks.Count; i++)
			{
				array[i] = SerializeTask(behaviorSource.DetachedTasks.get_Item(i), serializeChildren: true);
			}
			dictionary.Add("DetachedTasks", array);
		}
		if (behaviorSource.Variables != null && behaviorSource.Variables.Count > 0)
		{
			dictionary.Add("Variables", SerializeVariables(behaviorSource.Variables));
		}
		taskSerializationData.Version = "1.6.6";
		taskSerializationData.BehaviorName = behaviorSource.behaviorName;
		taskSerializationData.JSONSerialization = MiniJSON.Serialize(dictionary);
		behaviorSource.TaskData = taskSerializationData;
	}

	public static void Save(GlobalVariables variables)
	{
		if (variables != null)
		{
			variableSerializationData = new VariableSerializationData();
			fieldSerializationData = variableSerializationData.fieldSerializationData;
			variableSerializationData.JSONSerialization = MiniJSON.Serialize(new Dictionary<string, object> { 
			{
				"Variables",
				SerializeVariables(variables.Variables)
			} });
			variables.VariableData = variableSerializationData;
			variables.Version = "1.6.6";
		}
	}

	private static Dictionary<string, object>[] SerializeVariables(List<SharedVariable> variables)
	{
		Dictionary<string, object>[] array = new Dictionary<string, object>[variables.Count];
		for (int i = 0; i < variables.Count; i++)
		{
			array[i] = SerializeVariable(variables.get_Item(i));
		}
		return array;
	}

	public static Dictionary<string, object> SerializeTask(BehaviorTree.Task task, bool serializeChildren)
	{
		Dictionary<string, object> dict = new Dictionary<string, object>();
		dict.Add("Type", task.GetType());
		dict.Add("NodeData", SerializeNodeData(task.NodeData));
		dict.Add("ID", task.ID);
		dict.Add("Name", task.FriendlyName);
		dict.Add("Instant", task.IsInstant);
		if (task.Disabled)
		{
			dict.Add("Disabled", task.Disabled);
		}
		SerializeFields(task, ref dict);
		if (serializeChildren && task is ParentTask)
		{
			ParentTask parentTask = task as ParentTask;
			if (parentTask.Children != null && parentTask.Children.Count > 0)
			{
				Dictionary<string, object>[] array = new Dictionary<string, object>[parentTask.Children.Count];
				for (int i = 0; i < parentTask.Children.Count; i++)
				{
					array[i] = SerializeTask(parentTask.Children.get_Item(i), serializeChildren);
				}
				dict.Add("Children", array);
			}
		}
		return dict;
	}

	private static Dictionary<string, object> SerializeNodeData(NodeData nodeData)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Offset", nodeData.Offset);
		if (nodeData.Comment.Length > 0)
		{
			dictionary.Add("Comment", nodeData.Comment);
		}
		if (nodeData.IsBreakpoint)
		{
			dictionary.Add("IsBreakpoint", nodeData.IsBreakpoint);
		}
		if (nodeData.Collapsed)
		{
			dictionary.Add("Collapsed", nodeData.Collapsed);
		}
		if (nodeData.ColorIndex != 0)
		{
			dictionary.Add("ColorIndex", nodeData.ColorIndex);
		}
		if (nodeData.WatchedFieldNames != null && nodeData.WatchedFieldNames.Count > 0)
		{
			dictionary.Add("WatchedFields", nodeData.WatchedFieldNames);
		}
		return dictionary;
	}

	private static Dictionary<string, object> SerializeVariable(SharedVariable sharedVariable)
	{
		if (sharedVariable == null)
		{
			return null;
		}
		Dictionary<string, object> dict = new Dictionary<string, object>();
		dict.Add("Type", sharedVariable.GetType());
		dict.Add("Name", sharedVariable.Name);
		if (sharedVariable.IsShared)
		{
			dict.Add("IsShared", sharedVariable.IsShared);
		}
		if (sharedVariable.IsGlobal)
		{
			dict.Add("IsGlobal", sharedVariable.IsGlobal);
		}
		if (sharedVariable.IsDynamic)
		{
			dict.Add("IsDynamic", sharedVariable.IsDynamic);
		}
		if (!string.IsNullOrEmpty(sharedVariable.Tooltip))
		{
			dict.Add("Tooltip", sharedVariable.Tooltip);
		}
		if (sharedVariable.NetworkSync)
		{
			dict.Add("NetworkSync", sharedVariable.NetworkSync);
		}
		if (sharedVariable.DisableResetValue)
		{
			dict.Add("DisableResetValue", sharedVariable.DisableResetValue);
		}
		SerializeFields(sharedVariable, ref dict);
		return dict;
	}

	private static void SerializeFields(object obj, ref Dictionary<string, object> dict)
	{
		FieldInfo[] serializableFields = TaskUtility.GetSerializableFields(obj.GetType());
		for (int i = 0; i < serializableFields.Length; i++)
		{
			if (BehaviorDesignerUtility.HasAttribute(serializableFields[i], typeof(NonSerializedAttribute)) || ((serializableFields[i].IsPrivate || serializableFields[i].IsFamily) && !BehaviorDesignerUtility.HasAttribute(serializableFields[i], typeof(SerializedField))) || (obj is ParentTask && serializableFields[i].Name.Equals("children")) || serializableFields[i].GetValue(obj) == null)
			{
				continue;
			}
			string key = (serializableFields[i].FieldType.Name + serializableFields[i].Name).ToString();
			if (typeof(IList).IsAssignableFrom(serializableFields[i].FieldType))
			{
				if (!(serializableFields[i].GetValue(obj) is IList list))
				{
					continue;
				}
				List<object> list2 = new List<object>();
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j) == null)
					{
						list2.Add(null);
						continue;
					}
					Type type = list.get_Item(j).GetType();
					if (list.get_Item(j) is BehaviorTree.Task)
					{
						BehaviorTree.Task task = list.get_Item(j) as BehaviorTree.Task;
						list2.Add(task.ID);
					}
					else if (list.get_Item(j) is SharedVariable)
					{
						list2.Add(SerializeVariable(list.get_Item(j) as SharedVariable));
					}
					else if (type.IsPrimitive || type.IsEnum || type.Equals(typeof(string)) || type.Equals(typeof(Vector2)))
					{
						list2.Add(list.get_Item(j));
					}
					else
					{
						Dictionary<string, object> dict2 = new Dictionary<string, object>();
						SerializeFields(list.get_Item(j), ref dict2);
						list2.Add(dict2);
					}
				}
				if (list2 != null)
				{
					dict.Add(key, list2);
				}
			}
			else if (typeof(BehaviorTree.Task).IsAssignableFrom(serializableFields[i].FieldType))
			{
				if (serializableFields[i].GetValue(obj) is BehaviorTree.Task task2)
				{
					if (BehaviorDesignerUtility.HasAttribute(serializableFields[i], typeof(InspectTaskAttribute)))
					{
						Dictionary<string, object> dict3 = new Dictionary<string, object>();
						dict3.Add("Type", task2.GetType());
						SerializeFields(task2, ref dict3);
						dict.Add(key, dict3);
					}
					else
					{
						dict.Add(key, task2.ID);
					}
				}
			}
			else if (typeof(SharedVariable).IsAssignableFrom(serializableFields[i].FieldType))
			{
				if (!dict.ContainsKey(key))
				{
					dict.Add(key, SerializeVariable(serializableFields[i].GetValue(obj) as SharedVariable));
				}
			}
			else if (serializableFields[i].FieldType.IsPrimitive || serializableFields[i].FieldType.IsEnum || serializableFields[i].FieldType.Equals(typeof(string)) || serializableFields[i].FieldType.Equals(typeof(Vector2)))
			{
				dict.Add(key, serializableFields[i].GetValue(obj));
			}
			else
			{
				Dictionary<string, object> dict4 = new Dictionary<string, object>();
				SerializeFields(serializableFields[i].GetValue(obj), ref dict4);
				dict.Add(key, dict4);
			}
		}
	}

	public JSONSerialization()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
