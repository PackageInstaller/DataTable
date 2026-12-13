using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;

public class JsonData : IJsonWrapper, IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary, IEquatable<JsonData>
{
	private IList<JsonData> inst_array;

	private bool inst_boolean;

	private double inst_double;

	private int inst_int;

	private long inst_long;

	private IDictionary<string, JsonData> inst_object;

	private string inst_string;

	private string json;

	private JsonType type;

	private IList<KeyValuePair<string, JsonData>> object_list;

	public int Count => EnsureCollection().Count;

	public bool IsArray => type == JsonType.Array;

	public bool IsBoolean => type == JsonType.Boolean;

	public bool IsDouble => type == JsonType.Double;

	public bool IsInt => type == JsonType.Int;

	public bool IsLong => type == JsonType.Long;

	public bool IsObject => type == JsonType.Object;

	public bool IsString => type == JsonType.String;

	int ICollection.Count => Count;

	bool ICollection.IsSynchronized => EnsureCollection().IsSynchronized;

	object ICollection.SyncRoot => EnsureCollection().SyncRoot;

	bool IDictionary.IsFixedSize => EnsureDictionary().IsFixedSize;

	bool IDictionary.IsReadOnly => EnsureDictionary().IsReadOnly;

	ICollection IDictionary.Keys
	{
		get
		{
			EnsureDictionary();
			IList<string> list = new List<string>();
			foreach (KeyValuePair<string, JsonData> item in object_list)
			{
				list.Add(item.Key);
			}
			return (ICollection)list;
		}
	}

	ICollection IDictionary.Values
	{
		get
		{
			EnsureDictionary();
			IList<JsonData> list = new List<JsonData>();
			foreach (KeyValuePair<string, JsonData> item in object_list)
			{
				list.Add(item.Value);
			}
			return (ICollection)list;
		}
	}

	bool IJsonWrapper.IsArray => IsArray;

	bool IJsonWrapper.IsBoolean => IsBoolean;

	bool IJsonWrapper.IsDouble => IsDouble;

	bool IJsonWrapper.IsInt => IsInt;

	bool IJsonWrapper.IsLong => IsLong;

	bool IJsonWrapper.IsObject => IsObject;

	bool IJsonWrapper.IsString => IsString;

	bool IList.IsFixedSize => EnsureList().IsFixedSize;

	bool IList.IsReadOnly => EnsureList().IsReadOnly;

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	object IDictionary.get_Item(object _1)
	{
		return EnsureDictionary().get_Item(_1);
	}

	void IDictionary.set_Item(object _1, object _1)
	{
		if (!(_1 is string))
		{
			throw new ArgumentException("The key has to be a string");
		}
		JsonData jsonData = ToJsonData(value);
		this[(string)_1] = jsonData;
	}

	// C# has no syntax for parameterized property 'System.Collections.Specialized.IOrderedDictionary.Item'.
	object IOrderedDictionary.get_Item(int _1)
	{
		EnsureDictionary();
		return object_list.get_Item(_1).Value;
	}

	void IOrderedDictionary.set_Item(int _1, object _1)
	{
		EnsureDictionary();
		JsonData value2 = ToJsonData(value);
		KeyValuePair<string, JsonData> keyValuePair = object_list.get_Item(_1);
		inst_object.set_Item(keyValuePair.Key, value2);
		KeyValuePair<string, JsonData> value3 = new KeyValuePair<string, JsonData>(keyValuePair.Key, value2);
		object_list.set_Item(_1, value3);
	}

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int _1)
	{
		return EnsureList().get_Item(_1);
	}

	void IList.set_Item(int _1, object _1)
	{
		EnsureList();
		JsonData jsonData = ToJsonData(value);
		this[_1] = jsonData;
	}

	public JsonData this[string _1]
	{
		get
		{
			EnsureDictionary();
			return inst_object.get_Item(_1);
		}
		set
		{
			EnsureDictionary();
			KeyValuePair<string, JsonData> keyValuePair = new KeyValuePair<string, JsonData>(_1, value);
			if (inst_object.ContainsKey(_1))
			{
				for (int i = 0; i < object_list.Count; i++)
				{
					if (object_list.get_Item(i).Key == _1)
					{
						object_list.set_Item(i, keyValuePair);
						break;
					}
				}
			}
			else
			{
				object_list.Add(keyValuePair);
			}
			inst_object.set_Item(_1, value);
			json = null;
		}
	}

	public JsonData this[int _1]
	{
		get
		{
			EnsureCollection();
			if (type == JsonType.Array)
			{
				return inst_array.get_Item(_1);
			}
			return object_list.get_Item(_1).Value;
		}
		set
		{
			EnsureCollection();
			if (type == JsonType.Array)
			{
				inst_array.set_Item(_1, value);
			}
			else
			{
				KeyValuePair<string, JsonData> keyValuePair = object_list.get_Item(_1);
				KeyValuePair<string, JsonData> value2 = new KeyValuePair<string, JsonData>(keyValuePair.Key, value);
				object_list.set_Item(_1, value2);
				inst_object.set_Item(keyValuePair.Key, value);
			}
			json = null;
		}
	}

	public JsonData()
	{
	}

	public JsonData(bool _1)
	{
		type = JsonType.Boolean;
		inst_boolean = _1;
	}

	public JsonData(double _1)
	{
		type = JsonType.Double;
		inst_double = _1;
	}

	public JsonData(int _1)
	{
		type = JsonType.Int;
		inst_int = _1;
	}

	public JsonData(long _1)
	{
		type = JsonType.Long;
		inst_long = _1;
	}

	public JsonData(object _1)
	{
		if (_1 is bool)
		{
			type = JsonType.Boolean;
			inst_boolean = (bool)_1;
			return;
		}
		if (_1 is double)
		{
			type = JsonType.Double;
			inst_double = (double)_1;
			return;
		}
		if (_1 is int)
		{
			type = JsonType.Int;
			inst_int = (int)_1;
			return;
		}
		if (_1 is long)
		{
			type = JsonType.Long;
			inst_long = (long)_1;
			return;
		}
		if (_1 is string)
		{
			type = JsonType.String;
			inst_string = (string)_1;
			return;
		}
		throw new ArgumentException("Unable to wrap the given object with JsonData");
	}

	public JsonData(string _1)
	{
		type = JsonType.String;
		inst_string = _1;
	}

	public static implicit operator JsonData(bool _1)
	{
		return new JsonData(_1);
	}

	public static implicit operator JsonData(double _1)
	{
		return new JsonData(_1);
	}

	public static implicit operator JsonData(int _1)
	{
		return new JsonData(_1);
	}

	public static implicit operator JsonData(long _1)
	{
		return new JsonData(_1);
	}

	public static implicit operator JsonData(string _1)
	{
		return new JsonData(_1);
	}

	public static explicit operator bool(JsonData _1)
	{
		if (_1.type != JsonType.Boolean)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold a double");
		}
		return _1.inst_boolean;
	}

	public static explicit operator double(JsonData _1)
	{
		if (_1.type != JsonType.Double)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold a double");
		}
		return _1.inst_double;
	}

	public static explicit operator int(JsonData _1)
	{
		if (_1.type != JsonType.Int)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold an int");
		}
		return _1.inst_int;
	}

	public static explicit operator long(JsonData _1)
	{
		if (_1.type != JsonType.Long)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold an int");
		}
		return _1.inst_long;
	}

	public static explicit operator string(JsonData _1)
	{
		if (_1.type != JsonType.String)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold a string");
		}
		return _1.inst_string;
	}

	void ICollection.CopyTo(Array _1, int _1)
	{
		EnsureCollection().CopyTo(_1, _1);
	}

	void IDictionary.Add(object _1, object _1)
	{
		JsonData value = ToJsonData(_1);
		EnsureDictionary().Add(_1, value);
		KeyValuePair<string, JsonData> item = new KeyValuePair<string, JsonData>((string)_1, value);
		object_list.Add(item);
		json = null;
	}

	void IDictionary.Clear()
	{
		EnsureDictionary().Clear();
		object_list.Clear();
		json = null;
	}

	bool IDictionary.Contains(object _1)
	{
		return EnsureDictionary().Contains(_1);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return ((IOrderedDictionary)this).GetEnumerator();
	}

	void IDictionary.Remove(object _1)
	{
		EnsureDictionary().Remove(_1);
		for (int i = 0; i < object_list.Count; i++)
		{
			if (object_list.get_Item(i).Key == (string)_1)
			{
				object_list.RemoveAt(i);
				break;
			}
		}
		json = null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return EnsureCollection().GetEnumerator();
	}

	bool IJsonWrapper.GetBoolean()
	{
		if (type != JsonType.Boolean)
		{
			throw new InvalidOperationException("JsonData instance doesn't hold a boolean");
		}
		return inst_boolean;
	}

	double IJsonWrapper.GetDouble()
	{
		if (type != JsonType.Double)
		{
			throw new InvalidOperationException("JsonData instance doesn't hold a double");
		}
		return inst_double;
	}

	int IJsonWrapper.GetInt()
	{
		if (type != JsonType.Int)
		{
			throw new InvalidOperationException("JsonData instance doesn't hold an int");
		}
		return inst_int;
	}

	long IJsonWrapper.GetLong()
	{
		if (type != JsonType.Long)
		{
			throw new InvalidOperationException("JsonData instance doesn't hold a long");
		}
		return inst_long;
	}

	string IJsonWrapper.GetString()
	{
		if (type != JsonType.String)
		{
			throw new InvalidOperationException("JsonData instance doesn't hold a string");
		}
		return inst_string;
	}

	void IJsonWrapper.SetBoolean(bool _1)
	{
		type = JsonType.Boolean;
		inst_boolean = _1;
		json = null;
	}

	void IJsonWrapper.SetDouble(double _1)
	{
		type = JsonType.Double;
		inst_double = _1;
		json = null;
	}

	void IJsonWrapper.SetInt(int _1)
	{
		type = JsonType.Int;
		inst_int = _1;
		json = null;
	}

	void IJsonWrapper.SetLong(long _1)
	{
		type = JsonType.Long;
		inst_long = _1;
		json = null;
	}

	void IJsonWrapper.SetString(string _1)
	{
		type = JsonType.String;
		inst_string = _1;
		json = null;
	}

	string IJsonWrapper.ToJson()
	{
		return ToJson();
	}

	void IJsonWrapper.ToJson(JsonWriter _1)
	{
		ToJson(_1);
	}

	int IList.Add(object _1)
	{
		return Add(_1);
	}

	void IList.Clear()
	{
		EnsureList().Clear();
		json = null;
	}

	bool IList.Contains(object _1)
	{
		return EnsureList().Contains(_1);
	}

	int IList.IndexOf(object _1)
	{
		return EnsureList().IndexOf(_1);
	}

	void IList.Insert(int _1, object _1)
	{
		EnsureList().Insert(_1, _1);
		json = null;
	}

	void IList.Remove(object _1)
	{
		EnsureList().Remove(_1);
		json = null;
	}

	void IList.RemoveAt(int _1)
	{
		EnsureList().RemoveAt(_1);
		json = null;
	}

	IDictionaryEnumerator IOrderedDictionary.GetEnumerator()
	{
		EnsureDictionary();
		return new OrderedDictionaryEnumerator(object_list.GetEnumerator());
	}

	void IOrderedDictionary.Insert(int _1, object _1, object _1)
	{
		string text = (string)_1;
		JsonData value = (this[text] = ToJsonData(_1));
		KeyValuePair<string, JsonData> item = new KeyValuePair<string, JsonData>(text, value);
		object_list.Insert(_1, item);
	}

	void IOrderedDictionary.RemoveAt(int _1)
	{
		EnsureDictionary();
		inst_object.Remove(object_list.get_Item(_1).Key);
		object_list.RemoveAt(_1);
	}

	private ICollection EnsureCollection()
	{
		if (type == JsonType.Array)
		{
			return (ICollection)inst_array;
		}
		if (type == JsonType.Object)
		{
			return (ICollection)inst_object;
		}
		throw new InvalidOperationException("The JsonData instance has to be initialized first");
	}

	private IDictionary EnsureDictionary()
	{
		if (type == JsonType.Object)
		{
			return (IDictionary)inst_object;
		}
		if (type != JsonType.None)
		{
			throw new InvalidOperationException("Instance of JsonData is not a dictionary");
		}
		type = JsonType.Object;
		inst_object = new Dictionary<string, JsonData>();
		object_list = new List<KeyValuePair<string, JsonData>>();
		return (IDictionary)inst_object;
	}

	private IList EnsureList()
	{
		if (type == JsonType.Array)
		{
			return (IList)inst_array;
		}
		if (type != JsonType.None)
		{
			throw new InvalidOperationException("Instance of JsonData is not a list");
		}
		type = JsonType.Array;
		inst_array = new List<JsonData>();
		return (IList)inst_array;
	}

	private JsonData ToJsonData(object _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (_1 is JsonData)
		{
			return (JsonData)_1;
		}
		return new JsonData(_1);
	}

	private static void WriteJson(IJsonWrapper _1, JsonWriter _1)
	{
		if (_1.IsString)
		{
			_1.Write(_1.GetString());
		}
		else if (_1.IsBoolean)
		{
			_1.Write(_1.GetBoolean());
		}
		else if (_1.IsDouble)
		{
			_1.Write(_1.GetDouble());
		}
		else if (_1.IsInt)
		{
			_1.Write(_1.GetInt());
		}
		else if (_1.IsLong)
		{
			_1.Write(_1.GetLong());
		}
		else if (_1.IsArray)
		{
			_1.WriteArrayStart();
			foreach (JsonData item in (IEnumerable)_1)
			{
				WriteJson(item, _1);
			}
			_1.WriteArrayEnd();
		}
		else
		{
			if (!_1.IsObject)
			{
				return;
			}
			_1.WriteObjectStart();
			foreach (DictionaryEntry item2 in (IDictionary)_1)
			{
				_1.WritePropertyName((string)item2.Key);
				WriteJson((JsonData)item2.Value, _1);
			}
			_1.WriteObjectEnd();
		}
	}

	public int Add(object _1)
	{
		JsonData value = ToJsonData(_1);
		json = null;
		return EnsureList().Add(value);
	}

	public void Clear()
	{
		if (IsObject)
		{
			((IDictionary)this).Clear();
		}
		else if (IsArray)
		{
			((IList)this).Clear();
		}
	}

	public bool Equals(JsonData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.type != type)
		{
			return false;
		}
		return type switch
		{
			JsonType.None => true, 
			JsonType.Object => inst_object.Equals(_1.inst_object), 
			JsonType.Array => inst_array.Equals(_1.inst_array), 
			JsonType.String => inst_string.Equals(_1.inst_string), 
			JsonType.Int => inst_int.Equals(_1.inst_int), 
			JsonType.Long => inst_long.Equals(_1.inst_long), 
			JsonType.Double => inst_double.Equals(_1.inst_double), 
			JsonType.Boolean => inst_boolean.Equals(_1.inst_boolean), 
			_ => false, 
		};
	}

	public JsonType GetJsonType()
	{
		return type;
	}

	public void SetJsonType(JsonType _1)
	{
		if (type != _1)
		{
			switch (_1)
			{
			case JsonType.Object:
				inst_object = new Dictionary<string, JsonData>();
				object_list = new List<KeyValuePair<string, JsonData>>();
				break;
			case JsonType.Array:
				inst_array = new List<JsonData>();
				break;
			case JsonType.String:
				inst_string = null;
				break;
			case JsonType.Int:
				inst_int = 0;
				break;
			case JsonType.Long:
				inst_long = 0L;
				break;
			case JsonType.Double:
				inst_double = 0.0;
				break;
			case JsonType.Boolean:
				inst_boolean = false;
				break;
			}
			type = _1;
		}
	}

	public string ToJson()
	{
		if (json != null)
		{
			return json;
		}
		StringWriter stringWriter = new StringWriter();
		JsonWriter jsonWriter = new JsonWriter(stringWriter);
		jsonWriter.Validate = false;
		WriteJson(this, jsonWriter);
		json = stringWriter.ToString();
		return json;
	}

	public void ToJson(JsonWriter _1)
	{
		bool validate = _1.Validate;
		_1.Validate = false;
		WriteJson(this, _1);
		_1.Validate = validate;
	}

	public override string ToString()
	{
		return type switch
		{
			JsonType.Array => "JsonData array", 
			JsonType.Boolean => inst_boolean.ToString(), 
			JsonType.Double => inst_double.ToString(), 
			JsonType.Int => inst_int.ToString(), 
			JsonType.Long => inst_long.ToString(), 
			JsonType.Object => "JsonData object", 
			JsonType.String => inst_string, 
			_ => "Uninitialized JsonData", 
		};
	}
}
