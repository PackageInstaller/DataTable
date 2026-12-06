using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using BehaviorDesigner.Runtime.Tasks;
using GF2.Battle.Meta;
using Google.Protobuf;

namespace BehaviorDesigner.Runtime;

public static class BinaryDeserialization
{
	private static class ReflectionCache
	{
		private static readonly Dictionary<Type, string> _typeNameCache = new Dictionary<Type, string>();

		private static readonly Dictionary<Type, FieldInfo[]> _serializableFieldsCache = new Dictionary<Type, FieldInfo[]>();

		private static readonly Dictionary<Type, Type[]> _genericArgumentsCache = new Dictionary<Type, Type[]>();

		public static string GetTypeName(Type type)
		{
			if (type == null)
			{
				return string.Empty;
			}
			if (!_typeNameCache.TryGetValue(type, out var value))
			{
				value = type.Name;
				_typeNameCache.set_Item(type, value);
			}
			return value;
		}

		public static FieldInfo[] GetSerializableFields(Type type)
		{
			if (!_serializableFieldsCache.TryGetValue(type, out var value))
			{
				value = TaskUtility.GetSerializableFields(type);
				_serializableFieldsCache.set_Item(type, value);
			}
			return value;
		}

		public static Type[] GetGenericArguments(Type type)
		{
			if (!_genericArgumentsCache.TryGetValue(type, out var value))
			{
				value = type.GetGenericArguments();
				_genericArgumentsCache.set_Item(type, value);
			}
			return value;
		}
	}

	public class ObjectFieldMap
	{
		public object obj;

		public FieldInfo fieldInfo;

		public ObjectFieldMap(object o, FieldInfo f)
		{
			obj = o;
			fieldInfo = f;
		}
	}

	private class ObjectFieldMapComparer : IEqualityComparer<ObjectFieldMap>
	{
		public bool Equals(ObjectFieldMap a, ObjectFieldMap b)
		{
			if (a != null && b != null && a.obj.Equals(b.obj))
			{
				return a.fieldInfo.Equals(b.fieldInfo);
			}
			return false;
		}

		public int GetHashCode(ObjectFieldMap a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = ((a.obj != null) ? a.obj.GetHashCode() : 0);
			int num2 = ((a.fieldInfo != null) ? a.fieldInfo.GetHashCode() : 0);
			return (num * 397) ^ num2;
		}

		public ObjectFieldMapComparer()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	private static int animationCurveAdvance = 20;

	private static GlobalVariables globalVariables;

	private static Dictionary<ObjectFieldMap, List<int>> taskIDs;

	private static bool updatedSerialization;

	private static bool enumSerialization;

	private static byte[] sBigEndianFourByteArray;

	private static byte[] sBigEndianEightByteArray;

	public static Dictionary<ObjectFieldMap, List<int>> TaskIDs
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

	private static byte[] BigEndianFourByteArray
	{
		get
		{
			if (sBigEndianFourByteArray == null)
			{
				sBigEndianFourByteArray = new byte[4];
			}
			return sBigEndianFourByteArray;
		}
		set
		{
			sBigEndianFourByteArray = value;
		}
	}

	private static byte[] BigEndianEightByteArray
	{
		get
		{
			if (sBigEndianEightByteArray == null)
			{
				sBigEndianEightByteArray = new byte[8];
			}
			return sBigEndianEightByteArray;
		}
		set
		{
			sBigEndianEightByteArray = value;
		}
	}

	public static void Load(BehaviorSource behaviorSource, BehaviorSource parentSource)
	{
		Load(behaviorSource.TaskData, behaviorSource, parentSource);
	}

	public static void Load(TaskSerializationData taskData, BehaviorSource behaviorSource, BehaviorSource parentSource)
	{
		behaviorSource.EntryTask = null;
		behaviorSource.RootTask = null;
		behaviorSource.DetachedTasks = null;
		behaviorSource.Variables = null;
		behaviorSource.behaviorName = taskData.BehaviorName;
		FieldSerializationData fieldSerializationData;
		if (taskData == null || (fieldSerializationData = taskData.FieldSerializationData).ByteData == null || fieldSerializationData.ByteData.Length == 0)
		{
			return;
		}
		fieldSerializationData.byteDataArray = GetByteDataArray(fieldSerializationData.ByteData, out var _);
		taskIDs = null;
		updatedSerialization = true;
		enumSerialization = true;
		animationCurveAdvance = 16;
		if (taskData.VariableStartIndex != null)
		{
			List<SharedVariable> list = new List<SharedVariable>();
			Dictionary<int, int> dictionary = ObjectPool.Get<Dictionary<int, int>>();
			for (int i = 0; i < taskData.VariableStartIndex.Count; i++)
			{
				int num = taskData.VariableStartIndex[i];
				int num2;
				if (i + 1 < taskData.VariableStartIndex.Count)
				{
					num2 = taskData.VariableStartIndex[i + 1];
				}
				else
				{
					num2 = ((taskData.StartIndex == null || taskData.StartIndex.Count <= 0) ? fieldSerializationData.StartIndex.Count : taskData.StartIndex[0]);
				}
				dictionary.Clear();
				for (int j = num; j < num2; j++)
				{
					dictionary.Add(fieldSerializationData.FieldNameHash[j], fieldSerializationData.StartIndex[j]);
				}
				SharedVariable sharedVariable = BytesToSharedVariable(fieldSerializationData, dictionary, fieldSerializationData.byteDataArray, taskData.VariableStartIndex[i], behaviorSource, fromField: false, 0);
				if (sharedVariable != null && !string.IsNullOrEmpty(sharedVariable.Name))
				{
					list.Add(sharedVariable);
				}
			}
			ObjectPool.Return(dictionary);
			if (parentSource != null)
			{
				List<SharedVariable> variables = parentSource.Variables;
				if (variables != null && variables.Count > 0)
				{
					List<SharedVariable> variables2 = parentSource.Variables;
					for (int k = 0; k < list.Count; k++)
					{
						foreach (SharedVariable item in variables2)
						{
							if (item.Name == list.get_Item(k).Name)
							{
								if (list.get_Item(k).GetType() != item.GetType())
								{
									Logger.LogError("the same variable is not cover, variable name:" + list.get_Item(k).Name + " MainTree:" + parentSource.behaviorName + " SubTree:" + behaviorSource.behaviorName);
								}
								else
								{
									list.set_Item(k, item);
								}
								break;
							}
						}
					}
				}
			}
			behaviorSource.Variables = list;
		}
		List<BehaviorTree.Task> taskList = new List<BehaviorTree.Task>();
		if (taskData.Types_ != null)
		{
			for (int l = 0; l < taskData.Types_.Count; l++)
			{
				LoadTask(taskData, fieldSerializationData, ref taskList, ref behaviorSource);
			}
		}
		if (taskData.ParentIndex.Count != taskList.Count)
		{
			Logger.LogError("Deserialization Error: parent index count does not match task list count");
			return;
		}
		for (int m = 0; m < taskData.ParentIndex.Count; m++)
		{
			if (taskData.ParentIndex[m] == -1)
			{
				if (behaviorSource.EntryTask == null)
				{
					behaviorSource.EntryTask = taskList.get_Item(m);
					continue;
				}
				if (behaviorSource.DetachedTasks == null)
				{
					behaviorSource.DetachedTasks = new List<BehaviorTree.Task>();
				}
				behaviorSource.DetachedTasks.Add(taskList.get_Item(m));
			}
			else if (taskData.ParentIndex[m] == 0)
			{
				behaviorSource.RootTask = taskList.get_Item(m);
			}
			else if (taskData.ParentIndex[m] != -1 && taskList.get_Item(taskData.ParentIndex[m]) is ParentTask parentTask)
			{
				int index = ((parentTask.Children != null) ? parentTask.Children.Count : 0);
				parentTask.InsertChild(taskList.get_Item(m), index);
			}
		}
		if (taskIDs == null)
		{
			return;
		}
		foreach (ObjectFieldMap key in taskIDs.Keys)
		{
			List<int> list2 = taskIDs.get_Item(key);
			Type fieldType = key.fieldInfo.FieldType;
			if (typeof(IList).IsAssignableFrom(fieldType))
			{
				if (fieldType.IsArray)
				{
					Type elementType = fieldType.GetElementType();
					int num3 = 0;
					for (int n = 0; n < list2.Count; n++)
					{
						BehaviorTree.Task task = taskList.get_Item(list2.get_Item(n));
						if (elementType.IsAssignableFrom(task.GetType()))
						{
							num3++;
						}
					}
					int num4 = 0;
					Array array = Array.CreateInstance(elementType, num3);
					for (int num5 = 0; num5 < array.Length; num5++)
					{
						BehaviorTree.Task task2 = taskList.get_Item(list2.get_Item(num5));
						if (elementType.IsAssignableFrom(task2.GetType()))
						{
							array.SetValue(task2, num4);
							num4++;
						}
					}
					key.fieldInfo.SetValue(key.obj, array);
					continue;
				}
				Type type = ReflectionCache.GetGenericArguments(fieldType)[0];
				IList list3 = TaskUtility.CreateInstance(fieldType) as IList;
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					BehaviorTree.Task task3 = taskList.get_Item(list2.get_Item(num6));
					if (type.IsAssignableFrom(task3.GetType()))
					{
						list3.Add(task3);
					}
				}
				key.fieldInfo.SetValue(key.obj, list3);
			}
			else
			{
				key.fieldInfo.SetValue(key.obj, taskList.get_Item(list2.get_Item(0)));
			}
		}
	}

	private static byte[] GetByteDataArray(ByteString byteData, out bool isZeroCopy)
	{
		if (MemoryMarshal.TryGetArray(byteData.Memory, out var segment) && segment.Array != null && segment.Offset == 0 && segment.Count == byteData.Length)
		{
			isZeroCopy = true;
			return segment.Array;
		}
		isZeroCopy = false;
		return byteData.ToByteArray();
	}

	public static void Load(GlobalVariables globalVariables, string version)
	{
		if (globalVariables == null)
		{
			return;
		}
		globalVariables.Variables = null;
		FieldSerializationData fieldSerializationData;
		if (globalVariables.VariableData == null || (fieldSerializationData = globalVariables.VariableData.fieldSerializationData).ByteData == null || fieldSerializationData.ByteData.Length == 0)
		{
			return;
		}
		VariableSerializationData variableData = globalVariables.VariableData;
		fieldSerializationData.byteDataArray = GetByteDataArray(fieldSerializationData.ByteData, out var _);
		updatedSerialization = true;
		enumSerialization = true;
		animationCurveAdvance = 16;
		if (variableData.variableStartIndex == null)
		{
			return;
		}
		List<SharedVariable> list = new List<SharedVariable>();
		Dictionary<int, int> dictionary = ObjectPool.Get<Dictionary<int, int>>();
		for (int i = 0; i < variableData.variableStartIndex.Count; i++)
		{
			int num = variableData.variableStartIndex.get_Item(i);
			int num2 = ((i + 1 >= variableData.variableStartIndex.Count) ? fieldSerializationData.StartIndex.Count : variableData.variableStartIndex.get_Item(i + 1));
			dictionary.Clear();
			for (int j = num; j < num2; j++)
			{
				dictionary.Add(fieldSerializationData.FieldNameHash[j], fieldSerializationData.StartIndex[j]);
			}
			SharedVariable sharedVariable = BytesToSharedVariable(fieldSerializationData, dictionary, fieldSerializationData.byteDataArray, variableData.variableStartIndex.get_Item(i), globalVariables, fromField: false, 0);
			if (sharedVariable != null)
			{
				list.Add(sharedVariable);
			}
		}
		ObjectPool.Return(dictionary);
		globalVariables.Variables = list;
	}

	public static void LoadTask(TaskSerializationData taskSerializationData, FieldSerializationData fieldSerializationData, ref List<BehaviorTree.Task> taskList, ref BehaviorSource behaviorSource)
	{
		int count = taskList.Count;
		int num = taskSerializationData.StartIndex[count];
		int num2 = ((count + 1 >= taskSerializationData.StartIndex.Count) ? fieldSerializationData.StartIndex.Count : taskSerializationData.StartIndex[count + 1]);
		Dictionary<int, int> dictionary = ObjectPool.Get<Dictionary<int, int>>();
		dictionary.Clear();
		for (int i = num; i < num2; i++)
		{
			if (!dictionary.ContainsKey(fieldSerializationData.FieldNameHash[i]))
			{
				dictionary.Add(fieldSerializationData.FieldNameHash[i], fieldSerializationData.StartIndex[i]);
			}
		}
		Type type = TaskUtility.GetTypeWithinAssembly(taskSerializationData.Types_[count]);
		if (type == null)
		{
			bool flag = false;
			for (int j = 0; j < taskSerializationData.ParentIndex.Count; j++)
			{
				if (count == taskSerializationData.ParentIndex[j])
				{
					flag = true;
					break;
				}
			}
			type = ((!flag) ? typeof(UnknownTask) : typeof(UnknownParentTask));
		}
		BehaviorTree.Task task = TaskUtility.CreateInstance(type) as BehaviorTree.Task;
		if (task is UnknownTask)
		{
			UnknownTask unknownTask = task as UnknownTask;
			for (int k = num; k < num2; k++)
			{
				unknownTask.fieldNameHash.Add(fieldSerializationData.FieldNameHash[k]);
				unknownTask.startIndex.Add(fieldSerializationData.StartIndex[k] - fieldSerializationData.StartIndex[num]);
			}
			for (int l = fieldSerializationData.StartIndex[num]; l <= fieldSerializationData.StartIndex[num2 - 1]; l++)
			{
				unknownTask.dataPosition.Add(fieldSerializationData.DataPosition[l] - fieldSerializationData.DataPosition[fieldSerializationData.StartIndex[num]]);
			}
			int num3 = ((count + 1 >= taskSerializationData.StartIndex.Count || taskSerializationData.StartIndex[count + 1] >= fieldSerializationData.DataPosition.Count) ? fieldSerializationData.ByteData.Length : fieldSerializationData.DataPosition[taskSerializationData.StartIndex[count + 1]]);
			for (int m = fieldSerializationData.DataPosition[fieldSerializationData.StartIndex[num]]; m < num3; m++)
			{
				unknownTask.byteData.Add(fieldSerializationData.ByteData[m]);
			}
		}
		taskList.Add(task);
		task.ID = (int)LoadField(fieldSerializationData, dictionary, typeof(int), "ID", 0, null);
		task.FriendlyName = LoadField(fieldSerializationData, dictionary, typeof(string), "FriendlyName", 0, null) as string;
		task.IsInstant = (bool)LoadField(fieldSerializationData, dictionary, typeof(bool), "IsInstant", 0, null);
		object obj;
		if ((obj = LoadField(fieldSerializationData, dictionary, typeof(bool), "Disabled", 0, null)) != null)
		{
			task.Disabled = (bool)obj;
		}
		LoadNodeData(fieldSerializationData, dictionary, taskList.get_Item(count));
		if (task.GetType().Equals(typeof(UnknownTask)) || task.GetType().Equals(typeof(UnknownParentTask)))
		{
			if (!task.FriendlyName.Contains("Unknown "))
			{
				task.FriendlyName = $"Unknown {task.FriendlyName}";
			}
			task.NodeData.Comment = "Unknown Task. Right click and Replace to locate new task.";
		}
		LoadFields(fieldSerializationData, dictionary, taskList.get_Item(count), 0, behaviorSource);
		ObjectPool.Return(dictionary);
	}

	private static void LoadNodeData(FieldSerializationData fieldSerializationData, Dictionary<int, int> fieldIndexMap, BehaviorTree.Task task)
	{
		NodeData nodeData = new NodeData();
		task.NodeData = nodeData;
	}

	private static void LoadFields(FieldSerializationData fieldSerializationData, Dictionary<int, int> fieldIndexMap, object obj, int hashPrefix, IVariableSource variableSource)
	{
		FieldInfo[] serializableFields = ReflectionCache.GetSerializableFields(obj.GetType());
		for (int i = 0; i < serializableFields.Length; i++)
		{
			if (!TaskUtility.HasAttribute(serializableFields[i], typeof(NonSerializedAttribute)) && ((!serializableFields[i].IsPrivate && !serializableFields[i].IsFamily) || TaskUtility.HasAttribute(serializableFields[i], typeof(SerializedField))) && (!(obj is ParentTask) || !serializableFields[i].Name.Equals("children")))
			{
				object obj2 = LoadField(fieldSerializationData, fieldIndexMap, serializableFields[i].FieldType, serializableFields[i].Name, hashPrefix, variableSource, obj, serializableFields[i]);
				if (obj2 != null && obj2 != null && !obj2.Equals(null) && serializableFields[i].FieldType.IsAssignableFrom(obj2.GetType()))
				{
					serializableFields[i].SetValue(obj, obj2);
				}
			}
		}
	}

	private static object LoadField(FieldSerializationData fieldSerializationData, Dictionary<int, int> fieldIndexMap, Type fieldType, string fieldName, int hashPrefix, IVariableSource variableSource, object obj = null, FieldInfo fieldInfo = null)
	{
		string typeName = ReflectionCache.GetTypeName(fieldType);
		int num = hashPrefix + (StringHash(typeName) + StringHash(fieldName));
		if (!fieldIndexMap.TryGetValue(num, out var value))
		{
			if (fieldType.IsAbstract)
			{
				return null;
			}
			if (!typeof(SharedVariable).IsAssignableFrom(fieldType))
			{
				return null;
			}
			SharedVariable sharedVariable = TaskUtility.CreateInstance(fieldType) as SharedVariable;
			if (fieldInfo.GetValue(obj) is SharedVariable sharedVariable2)
			{
				sharedVariable.SetValue(sharedVariable2.GetValue());
			}
			return sharedVariable;
		}
		object obj2 = null;
		if (typeof(SharedVariable).IsAssignableFrom(fieldType))
		{
			obj2 = BytesToSharedVariable(fieldSerializationData, fieldIndexMap, fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value], variableSource, fromField: true, num);
		}
		else if (fieldType == typeof(uint))
		{
			obj2 = BytesToUInt(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(float))
		{
			obj2 = BytesToFloat(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(double))
		{
			obj2 = BytesToDouble(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(long))
		{
			obj2 = BytesToLong(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(ulong))
		{
			obj2 = BytesToUlong(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(Unique))
		{
			obj2 = BytesToUnique(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(bool))
		{
			obj2 = BytesToBool(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(string))
		{
			obj2 = BytesToString(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value], GetFieldSize(fieldSerializationData, value));
		}
		else if (fieldType == typeof(byte))
		{
			obj2 = BytesToByte(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType == typeof(Vector2))
		{
			obj2 = BytesToVector2(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
		}
		else if (fieldType.IsEnum)
		{
			obj2 = Enum.ToObject(fieldType, LoadField(fieldSerializationData, fieldIndexMap, Enum.GetUnderlyingType(fieldType), fieldName, num, variableSource, obj, fieldInfo));
		}
		else if (fieldType == typeof(int) || (!enumSerialization && fieldType.IsEnum))
		{
			obj2 = BytesToInt(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
			if (fieldType.IsEnum)
			{
				obj2 = Enum.ToObject(fieldType, obj2);
			}
		}
		else if (typeof(IList).IsAssignableFrom(fieldType))
		{
			int num2 = BytesToInt(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
			if (fieldType.IsArray)
			{
				Type elementType = fieldType.GetElementType();
				if (elementType == null)
				{
					return null;
				}
				Array array = Array.CreateInstance(elementType, num2);
				for (int i = 0; i < num2; i++)
				{
					object obj3 = LoadField(fieldSerializationData, fieldIndexMap, elementType, i.ToString(), num / ((!updatedSerialization) ? 1 : (i + 1)), variableSource, obj, fieldInfo);
					array.SetValue((obj3 == null || obj3.Equals(null)) ? null : obj3, i);
				}
				obj2 = array;
			}
			else
			{
				Type fieldType2 = ReflectionCache.GetGenericArguments(fieldType)[0];
				IList list = (IList)TaskUtility.CreateInstance(fieldType);
				for (int j = 0; j < num2; j++)
				{
					object obj4 = LoadField(fieldSerializationData, fieldIndexMap, fieldType2, j.ToString(), num / ((!updatedSerialization) ? 1 : (j + 1)), variableSource, obj, fieldInfo);
					list.Add((obj4 == null || obj4.Equals(null)) ? null : obj4);
				}
				obj2 = list;
			}
		}
		else if (typeof(BehaviorTree.Task).IsAssignableFrom(fieldType))
		{
			if (fieldInfo != null && TaskUtility.HasAttribute(fieldInfo, typeof(InspectTaskAttribute)))
			{
				string text = BytesToString(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value], GetFieldSize(fieldSerializationData, value));
				if (!string.IsNullOrEmpty(text))
				{
					Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(text);
					if (typeWithinAssembly != null)
					{
						obj2 = TaskUtility.CreateInstance(typeWithinAssembly);
						LoadFields(fieldSerializationData, fieldIndexMap, obj2, num, variableSource);
					}
				}
			}
			else
			{
				if (taskIDs == null)
				{
					taskIDs = new Dictionary<ObjectFieldMap, List<int>>(new ObjectFieldMapComparer());
				}
				int item = BytesToInt(fieldSerializationData.byteDataArray, fieldSerializationData.DataPosition[value]);
				ObjectFieldMap key = new ObjectFieldMap(obj, fieldInfo);
				if (taskIDs.TryGetValue(key, out var value2))
				{
					value2.Add(item);
				}
				else
				{
					taskIDs.Add(key, new List<int> { item });
				}
			}
		}
		else if (fieldType.IsClass || (fieldType.IsValueType && !fieldType.IsPrimitive))
		{
			object obj5 = TaskUtility.CreateInstance(fieldType);
			LoadFields(fieldSerializationData, fieldIndexMap, obj5, num, variableSource);
			return obj5;
		}
		return obj2;
	}

	public static int StringHash(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		int num = 23;
		int length = value.Length;
		for (int i = 0; i < length; i++)
		{
			num = num * 31 + value.get_Chars(i);
		}
		return num;
	}

	private static int GetFieldSize(FieldSerializationData fieldSerializationData, int fieldIndex)
	{
		return ((fieldIndex + 1 >= fieldSerializationData.DataPosition.Count) ? fieldSerializationData.ByteData.Length : fieldSerializationData.DataPosition[fieldIndex + 1]) - fieldSerializationData.DataPosition[fieldIndex];
	}

	private static int BytesToInt(byte[] bytes, int dataPosition)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToInt32(bytes, dataPosition);
		}
		Array.Copy(bytes, dataPosition, BigEndianFourByteArray, 0, 4);
		Array.Reverse((Array)BigEndianFourByteArray);
		return BitConverter.ToInt32(BigEndianFourByteArray, 0);
	}

	private static uint BytesToUInt(byte[] bytes, int dataPosition)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToUInt32(bytes, dataPosition);
		}
		Array.Copy(bytes, dataPosition, BigEndianFourByteArray, 0, 4);
		Array.Reverse((Array)BigEndianFourByteArray);
		return BitConverter.ToUInt32(BigEndianFourByteArray, 0);
	}

	private static float BytesToFloat(byte[] bytes, int dataPosition)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToSingle(bytes, dataPosition);
		}
		Array.Copy(bytes, dataPosition, BigEndianFourByteArray, 0, 4);
		Array.Reverse((Array)BigEndianFourByteArray);
		return BitConverter.ToSingle(BigEndianFourByteArray, 0);
	}

	private static double BytesToDouble(byte[] bytes, int dataPosition)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToDouble(bytes, dataPosition);
		}
		Array.Copy(bytes, dataPosition, BigEndianEightByteArray, 0, 8);
		Array.Reverse((Array)BigEndianEightByteArray);
		return BitConverter.ToDouble(BigEndianEightByteArray, 0);
	}

	private static long BytesToLong(byte[] bytes, int dataPosition)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToInt64(bytes, dataPosition);
		}
		Array.Copy(bytes, dataPosition, BigEndianEightByteArray, 0, 8);
		Array.Reverse((Array)BigEndianEightByteArray);
		return BitConverter.ToInt64(BigEndianEightByteArray, 0);
	}

	private static ulong BytesToUlong(byte[] bytes, int dataPosition)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToUInt64(bytes, dataPosition);
		}
		Array.Copy(bytes, dataPosition, BigEndianEightByteArray, 0, 8);
		Array.Reverse((Array)BigEndianEightByteArray);
		return BitConverter.ToUInt64(BigEndianEightByteArray, 0);
	}

	private static Unique BytesToUnique(byte[] bytes, int dataPosition)
	{
		if (BitConverter.IsLittleEndian)
		{
			return new Unique(BitConverter.ToInt64(bytes, dataPosition));
		}
		Array.Copy(bytes, dataPosition, BigEndianEightByteArray, 0, 8);
		Array.Reverse((Array)BigEndianEightByteArray);
		return new Unique(BitConverter.ToInt64(BigEndianEightByteArray, 0));
	}

	private static bool BytesToBool(byte[] bytes, int dataPosition)
	{
		return BitConverter.ToBoolean(bytes, dataPosition);
	}

	private static string BytesToString(byte[] bytes, int dataPosition, int dataSize)
	{
		if (dataSize != 0)
		{
			return Encoding.UTF8.GetString(bytes, dataPosition, dataSize);
		}
		return string.Empty;
	}

	private static byte BytesToByte(byte[] bytes, int dataPosition)
	{
		return bytes[dataPosition];
	}

	private static Vector2 BytesToVector2(byte[] bytes, int dataPosition)
	{
		Vector2 zero = Vector2.zero;
		zero.x = BytesToFloat(bytes, dataPosition);
		zero.y = BytesToFloat(bytes, dataPosition + 4);
		return zero;
	}

	private static SharedVariable BytesToSharedVariable(FieldSerializationData fieldSerializationData, Dictionary<int, int> fieldIndexMap, byte[] bytes, int dataPosition, IVariableSource variableSource, bool fromField, int hashPrefix)
	{
		SharedVariable sharedVariable = null;
		string text = LoadField(fieldSerializationData, fieldIndexMap, typeof(string), "Type", hashPrefix, null) as string;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string name = LoadField(fieldSerializationData, fieldIndexMap, typeof(string), "Name", hashPrefix, null) as string;
		bool flag = Convert.ToBoolean(LoadField(fieldSerializationData, fieldIndexMap, typeof(bool), "IsShared", hashPrefix, null));
		bool flag2 = Convert.ToBoolean(LoadField(fieldSerializationData, fieldIndexMap, typeof(bool), "IsGlobal", hashPrefix, null));
		bool flag3 = Convert.ToBoolean(LoadField(fieldSerializationData, fieldIndexMap, typeof(bool), "IsDynamic", hashPrefix, null));
		if (flag & fromField)
		{
			if (!flag2)
			{
				sharedVariable = variableSource.GetVariable(name);
			}
			else
			{
				if (globalVariables == null)
				{
					globalVariables = GlobalVariables.Instance;
				}
				if (globalVariables != null)
				{
					sharedVariable = globalVariables.GetVariable(name);
				}
			}
		}
		Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(text);
		if (typeWithinAssembly == null)
		{
			return null;
		}
		bool flag4 = true;
		if (sharedVariable == null || !(flag4 = sharedVariable.GetType().Equals(typeWithinAssembly)))
		{
			sharedVariable = TaskUtility.CreateInstance(typeWithinAssembly) as SharedVariable;
			sharedVariable.Name = name;
			sharedVariable.IsShared = flag;
			sharedVariable.IsGlobal = flag2;
			sharedVariable.IsDynamic = flag3;
			sharedVariable.DisableResetValue = Convert.ToBoolean(LoadField(fieldSerializationData, fieldIndexMap, typeof(bool), "DisableResetValue", hashPrefix, null));
			if (!flag4)
			{
				sharedVariable.IsShared = true;
			}
			if (flag3)
			{
				variableSource.SetVariable(name, sharedVariable);
			}
			LoadFields(fieldSerializationData, fieldIndexMap, sharedVariable, hashPrefix, variableSource);
		}
		return sharedVariable;
	}
}
