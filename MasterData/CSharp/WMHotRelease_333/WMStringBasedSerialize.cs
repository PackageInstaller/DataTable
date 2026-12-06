using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public abstract class WMStringBasedSerialize
{
	private enum DataType
	{
		Undefined,
		Int,
		Long,
		Float,
		Double,
		Bool,
		Char,
		String,
		Serializable,
		Array,
		List,
		Dictionary
	}

	private class DataTypeReflection
	{
		private static Type tInt = typeof(int);

		private static Type tLong = typeof(long);

		private static Type tFloat = typeof(float);

		private static Type tDouble = typeof(double);

		private static Type tBool = typeof(bool);

		private static Type tChar = typeof(char);

		private static Type tString = typeof(string);

		private static Type tSerializable = typeof(WMStringBasedSerialize);

		private static Type tList = typeof(IList);

		private static Type tDict = typeof(IDictionary);

		public static DataType FindType(Type t)
		{
			if (t == tInt)
			{
				return DataType.Int;
			}
			if (t == tLong)
			{
				return DataType.Long;
			}
			if (t == tFloat)
			{
				return DataType.Float;
			}
			if (t == tDouble)
			{
				return DataType.Double;
			}
			if (t == tBool)
			{
				return DataType.Bool;
			}
			if (t == tChar)
			{
				return DataType.Char;
			}
			if (t == tString)
			{
				return DataType.String;
			}
			if (t.IsSubclassOf(tSerializable))
			{
				return DataType.Serializable;
			}
			if (t.IsArray)
			{
				return DataType.Array;
			}
			if (tList.IsAssignableFrom(t))
			{
				return DataType.List;
			}
			if (tDict.IsAssignableFrom(t))
			{
				return DataType.Dictionary;
			}
			return DataType.Undefined;
		}
	}

	private class Serializer
	{
		public static char fieldSeperator;

		private const int _floatRemainDecimal = 3;

		private const int _doubleRemainDecimal = 6;

		private static Stack<StringBuilder> _sbStack = new Stack<StringBuilder>();

		private StringBuilder _sb;

		public void Initialize()
		{
			_sb = RequireStringBuilder();
		}

		public override string ToString()
		{
			string result = _sb.ToString();
			RecycleStringBuilder(_sb);
			_sb = null;
			return result;
		}

		public void SerializeInt(int value)
		{
			_sb.Append(value).Append(fieldSeperator);
		}

		public void SerializeLong(long value)
		{
			_sb.Append(value).Append(fieldSeperator);
		}

		public void SerializeFloat(float value)
		{
			_sb.Append(Math.Round(value, 3, MidpointRounding.AwayFromZero)).Append(fieldSeperator);
		}

		public void SerializeDouble(double value)
		{
			_sb.Append(Math.Round(value, 6, MidpointRounding.AwayFromZero)).Append(fieldSeperator);
		}

		public void SerializeBool(bool value)
		{
			_sb.Append((!value) ? '0' : '1').Append(fieldSeperator);
		}

		public void SerializeChar(char value)
		{
			_sb.Append(value).Append(fieldSeperator);
		}

		public void SerializeString(string value)
		{
			int value2 = value?.Length ?? (-1);
			_sb.Append(value2).Append(fieldSeperator);
			if (!string.IsNullOrEmpty(value))
			{
				_sb.Append(value).Append(fieldSeperator);
			}
		}

		public void SerializeSerializable(WMStringBasedSerialize serializable)
		{
			if (serializable == null)
			{
				_sb.Append(0).Append(fieldSeperator);
				return;
			}
			string text = serializable.Serialize();
			int value = ((!string.IsNullOrEmpty(text)) ? text.Length : 0);
			_sb.Append(value).Append(fieldSeperator);
			if (!string.IsNullOrEmpty(text))
			{
				_sb.Append(text).Append(fieldSeperator);
			}
		}

		public void SerializeArray<T>(T[] array)
		{
			DoSerializeArray(array, typeof(T));
		}

		private void SerializeArray(object array)
		{
			DoSerializeArray(array as Array, array.GetType().GetElementType());
		}

		private void DoSerializeArray(Array array, Type elementType)
		{
			DataType dataType = DataTypeReflection.FindType(elementType);
			if (dataType == DataType.Undefined)
			{
				throw new NotSupportedException(string.Concat("Array element type:", elementType, " not support!"));
			}
			if (array == null)
			{
				_sb.Append(-1).Append(fieldSeperator);
				return;
			}
			if (array.Length == 0)
			{
				_sb.Append(0).Append(fieldSeperator);
				return;
			}
			_sb.Append(array.Length).Append(fieldSeperator);
			for (int i = 0; i < array.Length; i++)
			{
				SerializeObject(array.GetValue(i), dataType);
			}
		}

		public void SerializeList<T>(List<T> list)
		{
			DoSerializeList(list, typeof(T));
		}

		private void SerializeList(object list)
		{
			DoSerializeList(list as IList, list.GetType().GetGenericArguments()[0]);
		}

		private void DoSerializeList(IList list, Type elementType)
		{
			DataType dataType = DataTypeReflection.FindType(elementType);
			if (dataType == DataType.Undefined)
			{
				throw new NotSupportedException(string.Concat("List element type:", elementType, " not support!"));
			}
			if (list == null)
			{
				_sb.Append(-1).Append(fieldSeperator);
				return;
			}
			if (list.Count == 0)
			{
				_sb.Append(0).Append(fieldSeperator);
				return;
			}
			_sb.Append(list.Count).Append(fieldSeperator);
			for (int i = 0; i < list.Count; i++)
			{
				SerializeObject(list.get_Item(i), dataType);
			}
		}

		public void SerializeDict<TK, TV>(Dictionary<TK, TV> dict)
		{
			DoSerializeDict(dict, typeof(TK), typeof(TV));
		}

		private void SerializeDict(object dict)
		{
			Type[] genericArguments = dict.GetType().GetGenericArguments();
			DoSerializeDict(dict as IDictionary, genericArguments[0], genericArguments[1]);
		}

		private void DoSerializeDict(IDictionary dict, Type keyType, Type valueType)
		{
			DataType dataType = DataTypeReflection.FindType(keyType);
			DataType dataType2 = DataTypeReflection.FindType(valueType);
			if (dataType == DataType.Undefined || dataType2 == DataType.Undefined)
			{
				throw new NotSupportedException(string.Concat("Dictionary key type:", keyType, "value type:", valueType, " not support!"));
			}
			if (dict == null)
			{
				_sb.Append(-1).Append(fieldSeperator);
				return;
			}
			if (dict.Count == 0)
			{
				_sb.Append(0).Append(fieldSeperator);
				return;
			}
			_sb.Append(dict.Count).Append(fieldSeperator);
			IDictionaryEnumerator enumerator = dict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SerializeObject(enumerator.Key, dataType);
				SerializeObject(enumerator.Value, dataType2);
			}
		}

		private void SerializeObject(object value, DataType type)
		{
			switch (type)
			{
			case DataType.Int:
				SerializeInt((int)value);
				break;
			case DataType.Long:
				SerializeLong((long)value);
				break;
			case DataType.Float:
				SerializeFloat((float)value);
				break;
			case DataType.Double:
				SerializeDouble((double)value);
				break;
			case DataType.Bool:
				SerializeBool((bool)value);
				break;
			case DataType.Char:
				SerializeChar((char)value);
				break;
			case DataType.String:
				SerializeString((string)value);
				break;
			case DataType.Serializable:
				SerializeSerializable(value as WMStringBasedSerialize);
				break;
			case DataType.Array:
				SerializeArray(value);
				break;
			case DataType.List:
				SerializeList(value);
				break;
			case DataType.Dictionary:
				SerializeDict(value);
				break;
			}
		}

		private static StringBuilder RequireStringBuilder()
		{
			if (_sbStack.Count == 0)
			{
				return new StringBuilder(256);
			}
			StringBuilder stringBuilder = _sbStack.Pop();
			stringBuilder.Length = 0;
			return stringBuilder;
		}

		private static void RecycleStringBuilder(StringBuilder strBuilder)
		{
			_sbStack.Push(strBuilder);
		}
	}

	private class Deserializer
	{
		public static char fieldSeperator;

		private string _str;

		private int _index;

		private int _length;

		public void Initialize(string str)
		{
			_str = str;
			_index = 0;
			if (str == null)
			{
				_length = 0;
			}
			else
			{
				_length = str.Length;
			}
		}

		public int DeserializeInt()
		{
			string text = NextField();
			if (int.TryParse(text, out var result))
			{
				return result;
			}
			throw new Exception("Invalid Format! substring:" + text);
		}

		public long DeserializeLong()
		{
			string text = NextField();
			if (long.TryParse(text, out var result))
			{
				return result;
			}
			throw new Exception("Invalid Format! substring:" + text);
		}

		public float DeserializeFloat()
		{
			string text = NextField();
			if (float.TryParse(text, out var result))
			{
				return result;
			}
			throw new Exception("Invalid Format! substring:" + text);
		}

		public double DeserializeDouble()
		{
			string text = NextField();
			if (double.TryParse(text, out var result))
			{
				return result;
			}
			throw new Exception("Invalid Format! substring:" + text);
		}

		public bool DeserializeBool()
		{
			string text = NextField();
			if (int.TryParse(text, out var result))
			{
				return result == 1;
			}
			throw new Exception("Invalid Format! substring:" + text);
		}

		public char DeserializeChar()
		{
			string text = NextField();
			if (char.TryParse(text, out var result))
			{
				return result;
			}
			throw new Exception("Invalid Format! substring:" + text);
		}

		public string DeserializeString()
		{
			int num = DeserializeInt();
			if (num > 0)
			{
				return DoDeserializeString(num);
			}
			if (num == 0)
			{
				return string.Empty;
			}
			return null;
		}

		private string DoDeserializeString(int length)
		{
			string text = _str.Substring(_index, length);
			if (_str.get_Chars(_index + length) != fieldSeperator)
			{
				throw new Exception("Invalid Format! substring:" + text);
			}
			_index += length + 1;
			return text;
		}

		public T DeserializeSerializable<T>() where T : WMStringBasedSerialize, new()
		{
			string text = DeserializeString();
			if (!string.IsNullOrEmpty(text))
			{
				T result = new T();
				result.Deserialize(text);
				return result;
			}
			return (T)null;
		}

		private object DeserializeSerializable(Type type)
		{
			string text = DeserializeString();
			if (!string.IsNullOrEmpty(text))
			{
				WMStringBasedSerialize wMStringBasedSerialize = Activator.CreateInstance(type) as WMStringBasedSerialize;
				wMStringBasedSerialize.Deserialize(text);
				return wMStringBasedSerialize;
			}
			return null;
		}

		public T[] DeserializeArray<T>()
		{
			return DoDeserializeArray(typeof(T[]).GetType(), typeof(T)) as T[];
		}

		private Array DeserializeArray(Type type)
		{
			return DoDeserializeArray(type, type.GetElementType());
		}

		private Array DoDeserializeArray(Type type, Type elementType)
		{
			DataType dataType = DataTypeReflection.FindType(elementType);
			if (dataType == DataType.Undefined)
			{
				throw new NotSupportedException(string.Concat("Array element type:", elementType, " not support!"));
			}
			int num = DeserializeInt();
			switch (num)
			{
			case -1:
				return null;
			case 0:
				return Activator.CreateInstance(type, 0) as Array;
			default:
			{
				Array array = Activator.CreateInstance(type, num) as Array;
				for (int i = 0; i < num; i++)
				{
					array.SetValue(DeserializeObject(dataType, elementType), i);
				}
				return array;
			}
			}
		}

		public List<T> DeserializeList<T>()
		{
			return DoDeserializeList(typeof(List<T>), typeof(T)) as List<T>;
		}

		private object DeserializeList(Type type)
		{
			return DoDeserializeList(type, type.GetGenericArguments()[0]);
		}

		private object DoDeserializeList(Type type, Type elementType)
		{
			DataType dataType = DataTypeReflection.FindType(elementType);
			if (dataType == DataType.Undefined)
			{
				throw new NotSupportedException(string.Concat("List element type:", elementType, " not support!"));
			}
			int num = DeserializeInt();
			switch (num)
			{
			case -1:
				return null;
			case 0:
				return Activator.CreateInstance(type);
			default:
			{
				object obj = Activator.CreateInstance(type);
				IList list = obj as IList;
				for (int i = 0; i < num; i++)
				{
					list.Add(DeserializeObject(dataType, elementType));
				}
				return obj;
			}
			}
		}

		public Dictionary<TKey, TValue> DeserializeDict<TKey, TValue>()
		{
			return DoDeserializeDict(typeof(Dictionary<TKey, TValue>), typeof(TKey), typeof(TValue)) as Dictionary<TKey, TValue>;
		}

		private object DeserializeDict(Type type)
		{
			Type[] genericArguments = type.GetGenericArguments();
			return DoDeserializeDict(type, genericArguments[0], genericArguments[1]);
		}

		private object DoDeserializeDict(Type type, Type keyType, Type valueType)
		{
			DataType dataType = DataTypeReflection.FindType(keyType);
			DataType dataType2 = DataTypeReflection.FindType(valueType);
			if (dataType == DataType.Undefined || dataType2 == DataType.Undefined)
			{
				throw new NotSupportedException(string.Concat("Dictionary key type:", keyType, "value type:", valueType, " not support!"));
			}
			int num = DeserializeInt();
			switch (num)
			{
			case -1:
				return null;
			case 0:
				return Activator.CreateInstance(type);
			default:
			{
				object obj = Activator.CreateInstance(type);
				IDictionary dictionary = obj as IDictionary;
				for (int i = 0; i < num; i++)
				{
					object key = DeserializeObject(dataType, keyType);
					object value = DeserializeObject(dataType2, valueType);
					dictionary.Add(key, value);
				}
				return obj;
			}
			}
		}

		private object DeserializeObject(DataType dataType, Type type)
		{
			return dataType switch
			{
				DataType.Int => DeserializeInt(), 
				DataType.Long => DeserializeLong(), 
				DataType.Float => DeserializeFloat(), 
				DataType.Double => DeserializeDouble(), 
				DataType.Bool => DeserializeBool(), 
				DataType.Char => DeserializeChar(), 
				DataType.String => DeserializeString(), 
				DataType.Serializable => DeserializeSerializable(type), 
				DataType.Array => DeserializeArray(type), 
				DataType.List => DeserializeList(type), 
				DataType.Dictionary => DeserializeDict(type), 
				_ => throw new Exception("Unsupport type:" + type), 
			};
		}

		private string NextField()
		{
			int num = _str.IndexOf(fieldSeperator, _index);
			if (num == -1)
			{
				throw new Exception("Invalid Format! string:" + _str);
			}
			string result = _str.Substring(_index, num - _index);
			_index = num + 1;
			return result;
		}
	}

	private const char _seperator = '^';

	private bool _isSerializing;

	private bool _isDeserailizing;

	private Deserializer _des;

	private Serializer _se;

	static WMStringBasedSerialize()
	{
		Deserializer.fieldSeperator = '^';
		Serializer.fieldSeperator = '^';
	}

	public string Serialize()
	{
		BeginSerialize();
		OnStreaming();
		return EndSerialize();
	}

	public void Deserialize(string str)
	{
		BeginDeserialize(str);
		OnStreaming();
		EndDeserialize();
	}

	public static T Deserialize<T>(string str) where T : WMStringBasedSerialize, new()
	{
		T result = new T();
		result.Deserialize(str);
		return result;
	}

	protected abstract void OnStreaming();

	protected void Stream(ref int value)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeInt(value);
		}
		else if (_isDeserailizing)
		{
			value = _des.DeserializeInt();
		}
	}

	protected void StreamEnum<T>(ref T value) where T : IFormattable, IConvertible, IComparable
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeInt((int)(object)value);
		}
		else if (_isDeserailizing)
		{
			value = (T)(object)_des.DeserializeInt();
		}
	}

	protected void Stream(ref long value)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeLong(value);
		}
		else if (_isDeserailizing)
		{
			value = _des.DeserializeLong();
		}
	}

	protected void Stream(ref float value)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeFloat(value);
		}
		else if (_isDeserailizing)
		{
			value = _des.DeserializeFloat();
		}
	}

	protected void Stream(ref double value)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeDouble(value);
		}
		else if (_isDeserailizing)
		{
			value = _des.DeserializeDouble();
		}
	}

	protected void Stream(ref bool value)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeBool(value);
		}
		else if (_isDeserailizing)
		{
			value = _des.DeserializeBool();
		}
	}

	protected void Stream(ref char value)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeChar(value);
		}
		else if (_isDeserailizing)
		{
			value = _des.DeserializeChar();
		}
	}

	protected void Stream(ref string value)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeString(value);
		}
		else if (_isDeserailizing)
		{
			value = _des.DeserializeString();
		}
	}

	protected void Stream<T>(ref T serializable) where T : WMStringBasedSerialize, new()
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeSerializable(serializable);
		}
		else if (_isDeserailizing)
		{
			serializable = _des.DeserializeSerializable<T>();
		}
	}

	protected void Stream<T>(ref T[] array)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeArray(array);
		}
		else if (_isDeserailizing)
		{
			array = _des.DeserializeArray<T>();
		}
	}

	protected void Stream<T>(ref List<T> list)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeList(list);
		}
		else if (_isDeserailizing)
		{
			list = _des.DeserializeList<T>();
		}
	}

	protected void Stream<TKey, TValue>(ref Dictionary<TKey, TValue> dict)
	{
		CheckContext();
		if (_isSerializing)
		{
			_se.SerializeDict(dict);
		}
		else if (_isDeserailizing)
		{
			dict = _des.DeserializeDict<TKey, TValue>();
		}
	}

	private void BeginSerialize()
	{
		if (_isSerializing)
		{
			throw new Exception("Find cyclic reference to:" + this);
		}
		_isSerializing = true;
		if (_se == null)
		{
			_se = new Serializer();
		}
		_se.Initialize();
	}

	private string EndSerialize()
	{
		_isSerializing = false;
		return _se.ToString();
	}

	private void BeginDeserialize(string str)
	{
		if (_isDeserailizing)
		{
			throw new Exception("Find cyclic reference to:" + this);
		}
		_isDeserailizing = true;
		if (_des == null)
		{
			_des = new Deserializer();
		}
		_des.Initialize(str);
	}

	private void EndDeserialize()
	{
		_des.Initialize(null);
		_isDeserailizing = false;
	}

	private void CheckContext()
	{
		if (!_isSerializing && !_isDeserailizing)
		{
			throw new Exception("Stream should be called inside OnStreaming");
		}
	}
}
