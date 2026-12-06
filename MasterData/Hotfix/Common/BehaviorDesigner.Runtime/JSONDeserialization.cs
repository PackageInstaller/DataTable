using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime;

public class JSONDeserialization
{
	public struct TaskField(BehaviorTree.Task t, FieldInfo f)
	{
		public BehaviorTree.Task task = t;

		public FieldInfo fieldInfo = f;
	}

	private static Dictionary<TaskField, List<int>> taskIDs = null;

	private static GlobalVariables globalVariables = null;

	public static bool updatedSerialization = true;

	private static Dictionary<int, Dictionary<string, object>> serializationCache = new Dictionary<int, Dictionary<string, object>>();

	public static Dictionary<TaskField, List<int>> TaskIDs
	{
		get
		{
			return taskIDs;
		}
		set
		{
			taskIDs = value;
		}
	}

	public static void Load(TaskSerializationData taskData, BehaviorSource behaviorSource)
	{
		behaviorSource.EntryTask = null;
		behaviorSource.RootTask = null;
		behaviorSource.DetachedTasks = null;
		behaviorSource.Variables = null;
		behaviorSource.behaviorName = taskData.BehaviorName;
		if (!serializationCache.TryGetValue(taskData.JSONSerialization.GetHashCode(), out var value))
		{
			value = MiniJSON.Deserialize(taskData.JSONSerialization) as Dictionary<string, object>;
			serializationCache.Add(taskData.JSONSerialization.GetHashCode(), value);
		}
		if (value == null)
		{
			Logger.Log("Failed to deserialize");
			return;
		}
		taskIDs = new Dictionary<TaskField, List<int>>();
		updatedSerialization = new Version(taskData.Version).CompareTo(new Version("1.5.7")) >= 0;
		Dictionary<int, BehaviorTree.Task> IDtoTask = new Dictionary<int, BehaviorTree.Task>();
		DeserializeVariables(behaviorSource, value);
		if (value.ContainsKey("EntryTask"))
		{
			behaviorSource.EntryTask = DeserializeTask(behaviorSource, value.get_Item("EntryTask") as Dictionary<string, object>, ref IDtoTask);
		}
		if (value.ContainsKey("RootTask"))
		{
			behaviorSource.RootTask = DeserializeTask(behaviorSource, value.get_Item("RootTask") as Dictionary<string, object>, ref IDtoTask);
		}
		if (value.ContainsKey("DetachedTasks"))
		{
			List<BehaviorTree.Task> list = new List<BehaviorTree.Task>();
			foreach (Dictionary<string, object> item in value.get_Item("DetachedTasks") as IEnumerable)
			{
				list.Add(DeserializeTask(behaviorSource, item, ref IDtoTask));
			}
			behaviorSource.DetachedTasks = list;
		}
		if (taskIDs == null || taskIDs.Count <= 0)
		{
			return;
		}
		foreach (TaskField key in taskIDs.Keys)
		{
			List<int> list2 = taskIDs.get_Item(key);
			Type fieldType = key.fieldInfo.FieldType;
			if (key.fieldInfo.FieldType.IsArray)
			{
				int num = 0;
				for (int i = 0; i < list2.Count; i++)
				{
					BehaviorTree.Task task = IDtoTask.get_Item(list2.get_Item(i));
					if (task.GetType().Equals(fieldType.GetElementType()) || task.GetType().IsSubclassOf(fieldType.GetElementType()))
					{
						num++;
					}
				}
				Array array = Array.CreateInstance(fieldType.GetElementType(), num);
				int num2 = 0;
				for (int j = 0; j < list2.Count; j++)
				{
					BehaviorTree.Task task2 = IDtoTask.get_Item(list2.get_Item(j));
					if (task2.GetType().Equals(fieldType.GetElementType()) || task2.GetType().IsSubclassOf(fieldType.GetElementType()))
					{
						array.SetValue(task2, num2);
						num2++;
					}
				}
				key.fieldInfo.SetValue(key.task, array);
			}
			else
			{
				BehaviorTree.Task task3 = IDtoTask.get_Item(list2.get_Item(0));
				if (task3.GetType().Equals(key.fieldInfo.FieldType) || task3.GetType().IsSubclassOf(key.fieldInfo.FieldType))
				{
					key.fieldInfo.SetValue(key.task, task3);
				}
			}
		}
		taskIDs = null;
	}

	public static void Load(string serialization, GlobalVariables globalVariables, string version)
	{
		if (globalVariables == null)
		{
			return;
		}
		if (!(MiniJSON.Deserialize(serialization) is Dictionary<string, object> dict))
		{
			Logger.Log("Failed to deserialize");
			return;
		}
		if (globalVariables.VariableData == null)
		{
			globalVariables.VariableData = new VariableSerializationData();
		}
		updatedSerialization = new Version(globalVariables.Version).CompareTo(new Version("1.5.7")) >= 0;
		DeserializeVariables(globalVariables, dict);
	}

	private static void DeserializeVariables(IVariableSource variableSource, Dictionary<string, object> dict)
	{
		if (dict.TryGetValue("Variables", out var value))
		{
			List<SharedVariable> list = new List<SharedVariable>();
			IList list2 = value as IList;
			for (int i = 0; i < list2.Count; i++)
			{
				SharedVariable item = DeserializeSharedVariable(list2.get_Item(i) as Dictionary<string, object>, variableSource, fromSource: true);
				list.Add(item);
			}
			variableSource.SetAllVariables(list);
		}
	}

	public static BehaviorTree.Task DeserializeTask(BehaviorSource behaviorSource, Dictionary<string, object> dict, ref Dictionary<int, BehaviorTree.Task> IDtoTask)
	{
		BehaviorTree.Task task = null;
		try
		{
			task = TaskUtility.CreateInstance(TaskUtility.GetTypeWithinAssembly(dict.get_Item("Type") as string) ?? ((!dict.ContainsKey("Children")) ? typeof(UnknownTask) : typeof(UnknownParentTask))) as BehaviorTree.Task;
			if (task is UnknownTask)
			{
				(task as UnknownTask).JSONSerialization = MiniJSON.Serialize(dict);
			}
		}
		catch (Exception)
		{
		}
		if (task == null)
		{
			return null;
		}
		task.ID = Convert.ToInt32(dict.get_Item("ID"), CultureInfo.InvariantCulture);
		if (dict.TryGetValue("Name", out var value))
		{
			task.FriendlyName = (string)value;
		}
		if (dict.TryGetValue("Instant", out value))
		{
			task.IsInstant = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		if (dict.TryGetValue("Disabled", out value))
		{
			task.Disabled = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		IDtoTask.Add(task.ID, task);
		task.NodeData = DeserializeNodeData(dict.get_Item("NodeData") as Dictionary<string, object>, task);
		if (task.GetType().Equals(typeof(UnknownTask)) || task.GetType().Equals(typeof(UnknownParentTask)))
		{
			if (!task.FriendlyName.Contains("Unknown "))
			{
				task.FriendlyName = $"Unknown {task.FriendlyName}";
			}
			task.NodeData.Comment = "Unknown Task. Right click and Replace to locate new task.";
		}
		DeserializeObject(task, task, dict, behaviorSource);
		if (task is ParentTask && dict.TryGetValue("Children", out value) && task is ParentTask parentTask)
		{
			foreach (Dictionary<string, object> item in value as IEnumerable)
			{
				BehaviorTree.Task child = DeserializeTask(behaviorSource, item, ref IDtoTask);
				int index = ((parentTask.Children != null) ? parentTask.Children.Count : 0);
				parentTask.InsertChild(child, index);
			}
		}
		return task;
	}

	private static NodeData DeserializeNodeData(Dictionary<string, object> dict, BehaviorTree.Task task)
	{
		NodeData nodeData = new NodeData();
		if (dict.TryGetValue("Offset", out var value))
		{
			nodeData.Offset = StringToVector2((string)value);
		}
		if (dict.TryGetValue("FriendlyName", out value))
		{
			task.FriendlyName = (string)value;
		}
		if (dict.TryGetValue("Comment", out value))
		{
			nodeData.Comment = (string)value;
		}
		if (dict.TryGetValue("IsBreakpoint", out value))
		{
			nodeData.IsBreakpoint = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		if (dict.TryGetValue("Collapsed", out value))
		{
			nodeData.Collapsed = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		if (dict.TryGetValue("ColorIndex", out value))
		{
			nodeData.ColorIndex = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		if (dict.TryGetValue("WatchedFields", out value))
		{
			nodeData.WatchedFieldNames = new List<string>();
			nodeData.WatchedFields = new List<FieldInfo>();
			IList list = value as IList;
			for (int i = 0; i < list.Count; i++)
			{
				FieldInfo field = task.GetType().GetField((string)list.get_Item(i), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					nodeData.WatchedFieldNames.Add(field.Name);
					nodeData.WatchedFields.Add(field);
				}
			}
		}
		return nodeData;
	}

	private static SharedVariable DeserializeSharedVariable(Dictionary<string, object> dict, IVariableSource variableSource, bool fromSource)
	{
		if (dict == null)
		{
			return null;
		}
		SharedVariable sharedVariable = null;
		if (!fromSource && variableSource != null && dict.TryGetValue("Name", out var value) && !dict.ContainsKey("IsDynamic"))
		{
			dict.TryGetValue("IsGlobal", out var value2);
			if (!dict.TryGetValue("IsGlobal", out value2) || !Convert.ToBoolean(value2, CultureInfo.InvariantCulture))
			{
				sharedVariable = variableSource.GetVariable(value as string);
			}
			else
			{
				if (globalVariables == null)
				{
					globalVariables = GlobalVariables.Instance;
				}
				if (globalVariables != null)
				{
					sharedVariable = globalVariables.GetVariable(value as string);
				}
			}
		}
		Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(dict.get_Item("Type") as string);
		if (typeWithinAssembly == null)
		{
			return null;
		}
		bool flag = true;
		if (sharedVariable == null || !(flag = sharedVariable.GetType().Equals(typeWithinAssembly)))
		{
			sharedVariable = TaskUtility.CreateInstance(typeWithinAssembly) as SharedVariable;
			sharedVariable.Name = dict.get_Item("Name") as string;
			if (dict.TryGetValue("IsShared", out var value3))
			{
				sharedVariable.IsShared = Convert.ToBoolean(value3, CultureInfo.InvariantCulture);
			}
			if (dict.TryGetValue("IsGlobal", out value3))
			{
				sharedVariable.IsGlobal = Convert.ToBoolean(value3, CultureInfo.InvariantCulture);
			}
			if (dict.TryGetValue("IsDynamic", out value3))
			{
				sharedVariable.IsDynamic = Convert.ToBoolean(value3, CultureInfo.InvariantCulture);
				variableSource.SetVariable(sharedVariable.Name, sharedVariable);
			}
			if (dict.TryGetValue("Tooltip", out value3))
			{
				sharedVariable.Tooltip = value3 as string;
			}
			if (dict.TryGetValue("NetworkSync", out value3))
			{
				sharedVariable.NetworkSync = Convert.ToBoolean(value3, CultureInfo.InvariantCulture);
			}
			if (dict.TryGetValue("DisableResetValue", out value3))
			{
				sharedVariable.DisableResetValue = Convert.ToBoolean(value3, CultureInfo.InvariantCulture);
			}
			if (!flag)
			{
				sharedVariable.IsShared = true;
			}
			DeserializeObject(null, sharedVariable, dict, variableSource);
		}
		return sharedVariable;
	}

	private static void DeserializeObject(BehaviorTree.Task task, object obj, Dictionary<string, object> dict, IVariableSource variableSource)
	{
		if (dict == null)
		{
			return;
		}
		FieldInfo[] serializableFields = TaskUtility.GetSerializableFields(obj.GetType());
		for (int i = 0; i < serializableFields.Length; i++)
		{
			string key = ((!updatedSerialization) ? (serializableFields[i].FieldType.Name.GetHashCode() + serializableFields[i].Name.GetHashCode()).ToString() : (serializableFields[i].FieldType.Name + serializableFields[i].Name));
			if (dict.TryGetValue(key, out var value))
			{
				if (typeof(IList).IsAssignableFrom(serializableFields[i].FieldType))
				{
					if (!(value is IList list))
					{
						continue;
					}
					Type type;
					if (serializableFields[i].FieldType.IsArray)
					{
						type = serializableFields[i].FieldType.GetElementType();
					}
					else
					{
						Type type2 = serializableFields[i].FieldType;
						while (!type2.IsGenericType)
						{
							type2 = type2.BaseType;
						}
						type = type2.GetGenericArguments()[0];
					}
					if (type.Equals(typeof(BehaviorTree.Task)) || type.IsSubclassOf(typeof(BehaviorTree.Task)))
					{
						if (taskIDs != null)
						{
							List<int> list2 = new List<int>();
							for (int j = 0; j < list.Count; j++)
							{
								list2.Add(Convert.ToInt32(list.get_Item(j), CultureInfo.InvariantCulture));
							}
							taskIDs.Add(new TaskField(task, serializableFields[i]), list2);
						}
						continue;
					}
					if (serializableFields[i].FieldType.IsArray)
					{
						Array array = Array.CreateInstance(type, list.Count);
						for (int k = 0; k < list.Count; k++)
						{
							if (list.get_Item(k) == null)
							{
								array.SetValue(null, k);
								continue;
							}
							object obj2 = ValueToObject(task, type, list.get_Item(k), variableSource);
							if (!type.IsInstanceOfType(obj2))
							{
								array.SetValue(null, k);
							}
							else
							{
								array.SetValue(obj2, k);
							}
						}
						serializableFields[i].SetValue(obj, array);
						continue;
					}
					IList list3 = ((!serializableFields[i].FieldType.IsGenericType) ? (TaskUtility.CreateInstance(serializableFields[i].FieldType) as IList) : (TaskUtility.CreateInstance(typeof(List<>).MakeGenericType(type)) as IList));
					for (int l = 0; l < list.Count; l++)
					{
						if (list.get_Item(l) == null)
						{
							list3.Add(null);
							continue;
						}
						object obj3 = ValueToObject(task, type, list.get_Item(l), variableSource);
						if (obj3 != null && !obj3.Equals(null))
						{
							list3.Add(ValueToObject(task, type, list.get_Item(l), variableSource));
						}
						else
						{
							list3.Add(null);
						}
					}
					serializableFields[i].SetValue(obj, list3);
					continue;
				}
				Type fieldType = serializableFields[i].FieldType;
				if (fieldType.Equals(typeof(BehaviorTree.Task)) || fieldType.IsSubclassOf(typeof(BehaviorTree.Task)))
				{
					if (TaskUtility.HasAttribute(serializableFields[i], typeof(InspectTaskAttribute)))
					{
						Dictionary<string, object> dictionary = value as Dictionary<string, object>;
						Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(dictionary.get_Item("Type") as string);
						if (typeWithinAssembly != null)
						{
							BehaviorTree.Task task2 = TaskUtility.CreateInstance(typeWithinAssembly) as BehaviorTree.Task;
							DeserializeObject(task2, task2, dictionary, variableSource);
							serializableFields[i].SetValue(task, task2);
						}
					}
					else if (taskIDs != null)
					{
						taskIDs.Add(new TaskField(task, serializableFields[i]), new List<int> { Convert.ToInt32(value, CultureInfo.InvariantCulture) });
					}
				}
				else
				{
					object obj4 = ValueToObject(task, fieldType, value, variableSource);
					if (obj4 != null && !obj4.Equals(null) && fieldType.IsAssignableFrom(obj4.GetType()))
					{
						serializableFields[i].SetValue(obj, obj4);
					}
				}
			}
			else
			{
				if (!typeof(SharedVariable).IsAssignableFrom(serializableFields[i].FieldType) || serializableFields[i].FieldType.IsAbstract)
				{
					continue;
				}
				if (dict.TryGetValue((serializableFields[i].FieldType.Name.GetHashCode() + serializableFields[i].Name.GetHashCode()).ToString(), out value))
				{
					SharedVariable sharedVariable = TaskUtility.CreateInstance(serializableFields[i].FieldType) as SharedVariable;
					sharedVariable.SetValue(ValueToObject(task, serializableFields[i].FieldType, value, variableSource));
					serializableFields[i].SetValue(obj, sharedVariable);
					continue;
				}
				SharedVariable sharedVariable2 = TaskUtility.CreateInstance(serializableFields[i].FieldType) as SharedVariable;
				if (serializableFields[i].GetValue(obj) is SharedVariable sharedVariable3)
				{
					sharedVariable2.SetValue(sharedVariable3.GetValue());
				}
				serializableFields[i].SetValue(obj, sharedVariable2);
			}
		}
	}

	private static object ValueToObject(BehaviorTree.Task task, Type type, object obj, IVariableSource variableSource)
	{
		if (typeof(SharedVariable).IsAssignableFrom(type))
		{
			return DeserializeSharedVariable(obj as Dictionary<string, object>, variableSource, fromSource: false) ?? (TaskUtility.CreateInstance(type) as SharedVariable);
		}
		if (!type.IsPrimitive && !type.Equals(typeof(string)))
		{
			if (type.IsSubclassOf(typeof(Enum)))
			{
				try
				{
					return Enum.Parse(type, (string)obj);
				}
				catch (Exception)
				{
					return null;
				}
			}
			if (type.Equals(typeof(Vector2)))
			{
				return StringToVector2((string)obj);
			}
			object obj2 = TaskUtility.CreateInstance(type);
			DeserializeObject(task, obj2, obj as Dictionary<string, object>, variableSource);
			return obj2;
		}
		try
		{
			return Convert.ChangeType(obj, type);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static Vector2 StringToVector2(string vector2String)
	{
		string[] array = vector2String.Substring(1, vector2String.Length - 2).Split(FOLNGIKNDAM.DLOCGCPIOLD);
		return new Vector2(float.Parse(array[0], CultureInfo.InvariantCulture), float.Parse(array[1], CultureInfo.InvariantCulture));
	}

	public JSONDeserialization()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
