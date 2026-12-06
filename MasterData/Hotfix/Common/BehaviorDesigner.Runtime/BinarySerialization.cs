using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BehaviorDesigner.Runtime.Tasks;
using GF2.Battle.Meta;
using Google.Protobuf;

namespace BehaviorDesigner.Runtime;

public class BinarySerialization
{
	private static readonly HashSet<int> fieldHashes = new HashSet<int>();

	private static int fieldIndex;

	private static TaskSerializationData taskSerializationData;

	private static FieldSerializationData fieldSerializationData;

	private const int DefaultCacheSize = 524288;

	private static readonly List<byte> ByteStringCache = new List<byte>(524288);

	private static readonly byte[] S_BYTE_CACHE = new byte[524288];

	private static int MaxLength;

	public static void Save(BehaviorSource behaviorSource)
	{
		fieldIndex = 0;
		taskSerializationData = new TaskSerializationData();
		taskSerializationData.FieldSerializationData = new FieldSerializationData();
		fieldSerializationData = taskSerializationData.FieldSerializationData;
		ByteStringCache.Clear();
		if (behaviorSource.Variables != null)
		{
			for (int i = 0; i < behaviorSource.Variables.Count; i++)
			{
				taskSerializationData.VariableStartIndex.Add(fieldSerializationData.StartIndex.Count);
				SaveSharedVariable(behaviorSource.Variables.get_Item(i), 0);
			}
		}
		if (behaviorSource.EntryTask != null)
		{
			SaveTask(behaviorSource.EntryTask, -1);
		}
		if (behaviorSource.RootTask != null)
		{
			SaveTask(behaviorSource.RootTask, 0);
		}
		if (behaviorSource.DetachedTasks != null)
		{
			for (int j = 0; j < behaviorSource.DetachedTasks.Count; j++)
			{
				SaveTask(behaviorSource.DetachedTasks.get_Item(j), -1);
			}
		}
		taskSerializationData.Version = "1.6.6";
		taskSerializationData.BehaviorName = behaviorSource.behaviorName;
		WriteByteToData();
		behaviorSource.TaskData = taskSerializationData;
	}

	public static void Save(GlobalVariables globalVariables)
	{
		if (globalVariables == null)
		{
			return;
		}
		fieldIndex = 0;
		globalVariables.VariableData = new VariableSerializationData();
		if (globalVariables.Variables != null && globalVariables.Variables.Count != 0)
		{
			fieldSerializationData = globalVariables.VariableData.fieldSerializationData;
			ByteStringCache.Clear();
			for (int i = 0; i < globalVariables.Variables.Count; i++)
			{
				globalVariables.VariableData.variableStartIndex.Add(fieldSerializationData.StartIndex.Count);
				SaveSharedVariable(globalVariables.Variables.get_Item(i), 0);
			}
			globalVariables.Version = "1.6.6";
			WriteByteToData();
		}
	}

	private static void SaveTask(BehaviorTree.Task task, int parentTaskIndex)
	{
		taskSerializationData.Types_.Add(task.GetType().ToString());
		taskSerializationData.ParentIndex.Add(parentTaskIndex);
		taskSerializationData.StartIndex.Add(fieldSerializationData.StartIndex.Count);
		SaveField(typeof(int), "ID", 0, task.ID);
		SaveField(typeof(string), "FriendlyName", 0, task.FriendlyName);
		SaveField(typeof(bool), "IsInstant", 0, task.IsInstant);
		SaveField(typeof(bool), "Disabled", 0, task.Disabled);
		SaveNodeData(task.NodeData);
		SaveFields(task, 0);
		if (!(task is ParentTask))
		{
			return;
		}
		ParentTask parentTask = task as ParentTask;
		if (parentTask.Children != null && parentTask.Children.Count > 0)
		{
			for (int i = 0; i < parentTask.Children.Count; i++)
			{
				SaveTask(parentTask.Children.get_Item(i), parentTask.ID);
			}
		}
	}

	private static void SaveNodeData(NodeData nodeData)
	{
		SaveField(typeof(Vector2), "NodeDataOffset", 0, nodeData.Offset);
		SaveField(typeof(string), "NodeDataComment", 0, nodeData.Comment);
		SaveField(typeof(bool), "NodeDataIsBreakpoint", 0, nodeData.IsBreakpoint);
		SaveField(typeof(bool), "NodeDataCollapsed", 0, nodeData.Collapsed);
		SaveField(typeof(int), "NodeDataColorIndex", 0, nodeData.ColorIndex);
		SaveField(typeof(List<string>), "NodeDataWatchedFields", 0, nodeData.WatchedFieldNames);
	}

	private static void SaveSharedVariable(SharedVariable sharedVariable, int hashPrefix)
	{
		if (sharedVariable != null)
		{
			SaveField(typeof(string), "Type", hashPrefix, sharedVariable.GetType().ToString());
			SaveField(typeof(string), "Name", hashPrefix, sharedVariable.Name);
			if (sharedVariable.IsShared)
			{
				SaveField(typeof(bool), "IsShared", hashPrefix, sharedVariable.IsShared);
			}
			if (sharedVariable.IsGlobal)
			{
				SaveField(typeof(bool), "IsGlobal", hashPrefix, sharedVariable.IsGlobal);
			}
			if (sharedVariable.IsDynamic)
			{
				SaveField(typeof(bool), "IsDynamic", hashPrefix, sharedVariable.IsDynamic);
			}
			if (!string.IsNullOrEmpty(sharedVariable.Tooltip))
			{
				SaveField(typeof(string), "Tooltip", hashPrefix, sharedVariable.Tooltip);
			}
			if (sharedVariable.NetworkSync)
			{
				SaveField(typeof(bool), "NetworkSync", hashPrefix, sharedVariable.NetworkSync);
			}
			if (sharedVariable.DisableResetValue)
			{
				SaveField(typeof(bool), "DisableResetValue", hashPrefix, sharedVariable.DisableResetValue);
			}
			SaveFields(sharedVariable, hashPrefix);
		}
	}

	private static void SaveFields(object obj, int hashPrefix)
	{
		fieldHashes.Clear();
		FieldInfo[] allFields = TaskUtility.GetAllFields(obj.GetType());
		for (int i = 0; i < allFields.Length; i++)
		{
			if (!BehaviorDesignerUtility.HasAttribute(allFields[i], typeof(NonSerializedAttribute)) && ((!allFields[i].IsPrivate && !allFields[i].IsFamily) || BehaviorDesignerUtility.HasAttribute(allFields[i], typeof(SerializedField))) && (!(obj is ParentTask) || !allFields[i].Name.Equals("children")))
			{
				object value = allFields[i].GetValue(obj);
				if (value != null)
				{
					SaveField(allFields[i].FieldType, allFields[i].Name, hashPrefix, value, allFields[i]);
				}
			}
		}
	}

	private static void SaveField(Type fieldType, string fieldName, int hashPrefix, object value, FieldInfo fieldInfo = null)
	{
		int num = hashPrefix + BinaryDeserialization.StringHash(fieldType.Name) + BinaryDeserialization.StringHash(fieldName);
		if (fieldHashes.Contains(num))
		{
			return;
		}
		fieldHashes.Add(num);
		fieldSerializationData.FieldNameHash.Add(num);
		fieldSerializationData.StartIndex.Add(fieldIndex);
		if (typeof(IList).IsAssignableFrom(fieldType))
		{
			Type fieldType2;
			if (fieldType.IsArray)
			{
				fieldType2 = fieldType.GetElementType();
			}
			else
			{
				Type type = fieldType;
				while (!type.IsGenericType)
				{
					type = type.BaseType;
				}
				fieldType2 = type.GetGenericArguments()[0];
			}
			if (!(value is IList list))
			{
				AddByteData(IntToBytes(0));
				return;
			}
			AddByteData(IntToBytes(list.Count));
			if (list.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) == null)
				{
					AddByteData(IntToBytes(-1));
				}
				else
				{
					SaveField(fieldType2, i.ToString(), num / (i + 1), list.get_Item(i), fieldInfo);
				}
			}
		}
		else if (typeof(BehaviorTree.Task).IsAssignableFrom(fieldType))
		{
			if (fieldInfo != null && BehaviorDesignerUtility.HasAttribute(fieldInfo, typeof(InspectTaskAttribute)))
			{
				AddByteData(StringToBytes(value.GetType().ToString()));
				SaveFields(value, num);
			}
			else
			{
				AddByteData(IntToBytes((value as BehaviorTree.Task).ID));
			}
		}
		else if (typeof(SharedVariable).IsAssignableFrom(fieldType))
		{
			SaveSharedVariable(value as SharedVariable, num);
		}
		else if (fieldType.Equals(typeof(int)))
		{
			AddByteData(IntToBytes((int)value));
		}
		else if (fieldType.Equals(typeof(short)))
		{
			AddByteData(Int16ToBytes((short)value));
		}
		else if (fieldType.Equals(typeof(uint)))
		{
			AddByteData(UIntToBytes((uint)value));
		}
		else if (fieldType.Equals(typeof(float)))
		{
			AddByteData(FloatToBytes((float)value));
		}
		else if (fieldType.Equals(typeof(double)))
		{
			AddByteData(DoubleToBytes((double)value));
		}
		else if (fieldType.Equals(typeof(long)))
		{
			AddByteData(LongToBytes((long)value));
		}
		else if (fieldType.Equals(typeof(ulong)))
		{
			AddByteData(UlongToBytes((ulong)value));
		}
		else if (fieldType.Equals(typeof(Unique)))
		{
			AddByteData(UniqueToBytes((Unique)value));
		}
		else if (fieldType.Equals(typeof(bool)))
		{
			AddByteData(BoolToBytes((bool)value));
		}
		else if (fieldType.Equals(typeof(string)))
		{
			AddByteData(StringToBytes((string)value));
		}
		else if (fieldType.Equals(typeof(byte)))
		{
			AddByteData(ByteToBytes((byte)value));
		}
		else if (fieldType.IsEnum)
		{
			SaveField(Enum.GetUnderlyingType(fieldType), fieldName, num, value, fieldInfo);
		}
		else if (fieldType.Equals(typeof(Vector2)))
		{
			AddByteData(Vector2ToBytes((Vector2)value));
		}
		else if (fieldType.IsClass || (fieldType.IsValueType && !fieldType.IsPrimitive))
		{
			if (value == null)
			{
				value = Activator.CreateInstance(fieldType, nonPublic: true);
			}
			SaveFields(value, num);
		}
		else
		{
			Logger.LogError("Missing Serialization for " + fieldType);
		}
	}

	private static byte[] IntToBytes(int value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] Int16ToBytes(short value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] UIntToBytes(uint value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] FloatToBytes(float value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] DoubleToBytes(double value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] LongToBytes(long value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] UlongToBytes(ulong value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] UniqueToBytes(Unique value)
	{
		return BitConverter.GetBytes(value.ID);
	}

	private static byte[] BoolToBytes(bool value)
	{
		return BitConverter.GetBytes(value);
	}

	private static byte[] StringToBytes(string str)
	{
		if (str == null)
		{
			str = string.Empty;
		}
		return Encoding.UTF8.GetBytes(str);
	}

	private static byte[] ByteToBytes(byte value)
	{
		return new byte[1] { value };
	}

	private static ICollection<byte> Vector2ToBytes(Vector2 vector2)
	{
		List<byte> list = new List<byte>();
		list.AddRange(BitConverter.GetBytes(vector2.x));
		list.AddRange(BitConverter.GetBytes(vector2.y));
		return list;
	}

	private static void AddByteData(ICollection<byte> bytes)
	{
		int item = fieldSerializationData.ByteData.Length + ByteStringCache.Count;
		fieldSerializationData.DataPosition.Add(item);
		if (bytes != null && bytes.Count > 0)
		{
			ByteStringCache.AddRange(bytes);
		}
		fieldIndex++;
	}

	private static void WriteByteToData()
	{
		int num = fieldSerializationData.ByteData.Length + ByteStringCache.Count;
		byte[] array = ((num > S_BYTE_CACHE.Length) ? new byte[num] : S_BYTE_CACHE);
		if (num > MaxLength)
		{
			MaxLength = num;
		}
		fieldSerializationData.ByteData.CopyTo(array, 0);
		ByteStringCache.CopyTo(array, fieldSerializationData.ByteData.Length);
		fieldSerializationData.ByteData = ByteString.CopyFrom(array, 0, num);
		if (ByteStringCache.Count > 524288)
		{
			ByteStringCache.Clear();
			ByteStringCache.Capacity = 524288;
		}
	}

	public BinarySerialization()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
