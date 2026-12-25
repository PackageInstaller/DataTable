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
	object IDictionary.get_Item(object p1)
	{
		return EnsureDictionary().get_Item(p1);
	}

	void IDictionary.set_Item(object p1, object p2)
	{
		if (!(p1 is string))
		{
			throw new ArgumentException("The key has to be a string");
		}
		JsonData p2 = ToJsonData(value);
		this[(string)p1] = p2;
	}

	// C# has no syntax for parameterized property 'System.Collections.Specialized.IOrderedDictionary.Item'.
	object IOrderedDictionary.get_Item(int p1)
	{
		EnsureDictionary();
		return object_list.get_Item(p1).Value;
	}

	void IOrderedDictionary.set_Item(int p1, object p2)
	{
		EnsureDictionary();
		JsonData value2 = ToJsonData(value);
		KeyValuePair<string, JsonData> keyValuePair = object_list.get_Item(p1);
		inst_object.set_Item(keyValuePair.Key, value2);
		KeyValuePair<string, JsonData> value3 = new KeyValuePair<string, JsonData>(keyValuePair.Key, value2);
		object_list.set_Item(p1, value3);
	}

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int p1)
	{
		return EnsureList().get_Item(p1);
	}

	void IList.set_Item(int p1, object p2)
	{
		EnsureList();
		JsonData p2 = ToJsonData(value);
		this[p1] = p2;
	}

	public JsonData this[string p1]
	{
		get
		{
			EnsureDictionary();
			return inst_object.get_Item(p1);
		}
		set
		{
			EnsureDictionary();
			KeyValuePair<string, JsonData> keyValuePair = new KeyValuePair<string, JsonData>(p1, value);
			if (inst_object.ContainsKey(p1))
			{
				for (int i = 0; i < object_list.Count; i++)
				{
					if (object_list.get_Item(i).Key == p1)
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
			inst_object.set_Item(p1, value);
			json = null;
		}
	}

	public JsonData this[int p1]
	{
		get
		{
			EnsureCollection();
			if (type == JsonType.Array)
			{
				return inst_array.get_Item(p1);
			}
			return object_list.get_Item(p1).Value;
		}
		set
		{
			EnsureCollection();
			if (type == JsonType.Array)
			{
				inst_array.set_Item(p1, value);
			}
			else
			{
				KeyValuePair<string, JsonData> keyValuePair = object_list.get_Item(p1);
				KeyValuePair<string, JsonData> value2 = new KeyValuePair<string, JsonData>(keyValuePair.Key, value);
				object_list.set_Item(p1, value2);
				inst_object.set_Item(keyValuePair.Key, value);
			}
			json = null;
		}
	}

	public JsonData()
	{
	}

	public JsonData(bool p1)
	{
		type = JsonType.Boolean;
		inst_boolean = p1;
	}

	public JsonData(double p1)
	{
		type = JsonType.Double;
		inst_double = p1;
	}

	public JsonData(int p1)
	{
		type = JsonType.Int;
		inst_int = p1;
	}

	public JsonData(long p1)
	{
		type = JsonType.Long;
		inst_long = p1;
	}

	public JsonData(object p1)
	{
		if (p1 is bool)
		{
			type = JsonType.Boolean;
			inst_boolean = (bool)p1;
			return;
		}
		if (p1 is double)
		{
			type = JsonType.Double;
			inst_double = (double)p1;
			return;
		}
		if (p1 is int)
		{
			type = JsonType.Int;
			inst_int = (int)p1;
			return;
		}
		if (p1 is long)
		{
			type = JsonType.Long;
			inst_long = (long)p1;
			return;
		}
		if (p1 is string)
		{
			type = JsonType.String;
			inst_string = (string)p1;
			return;
		}
		throw new ArgumentException("Unable to wrap the given object with JsonData");
	}

	public JsonData(string p1)
	{
		type = JsonType.String;
		inst_string = p1;
	}

	public static implicit operator JsonData(bool p1)
	{
		return new JsonData(p1);
	}

	public static implicit operator JsonData(double p1)
	{
		return new JsonData(p1);
	}

	public static implicit operator JsonData(int p1)
	{
		return new JsonData(p1);
	}

	public static implicit operator JsonData(long p1)
	{
		return new JsonData(p1);
	}

	public static implicit operator JsonData(string p1)
	{
		return new JsonData(p1);
	}

	public static explicit operator bool(JsonData p1)
	{
		if (p1.type != JsonType.Boolean)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold a double");
		}
		return p1.inst_boolean;
	}

	public static explicit operator double(JsonData p1)
	{
		if (p1.type != JsonType.Double)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold a double");
		}
		return p1.inst_double;
	}

	public static explicit operator int(JsonData p1)
	{
		if (p1.type != JsonType.Int)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold an int");
		}
		return p1.inst_int;
	}

	public static explicit operator long(JsonData p1)
	{
		if (p1.type != JsonType.Long)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold an int");
		}
		return p1.inst_long;
	}

	public static explicit operator string(JsonData p1)
	{
		if (p1.type != JsonType.String)
		{
			throw new InvalidCastException("Instance of JsonData doesn't hold a string");
		}
		return p1.inst_string;
	}

	void ICollection.CopyTo(Array p1, int p2)
	{
		EnsureCollection().CopyTo(p1, p2);
	}

	void IDictionary.Add(object p1, object p2)
	{
		JsonData value = ToJsonData(p2);
		EnsureDictionary().Add(p1, value);
		KeyValuePair<string, JsonData> item = new KeyValuePair<string, JsonData>((string)p1, value);
		object_list.Add(item);
		json = null;
	}

	void IDictionary.Clear()
	{
		EnsureDictionary().Clear();
		object_list.Clear();
		json = null;
	}

	bool IDictionary.Contains(object p1)
	{
		return EnsureDictionary().Contains(p1);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return ((IOrderedDictionary)this).GetEnumerator();
	}

	void IDictionary.Remove(object p1)
	{
		EnsureDictionary().Remove(p1);
		for (int i = 0; i < object_list.Count; i++)
		{
			if (object_list.get_Item(i).Key == (string)p1)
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

	void IJsonWrapper.SetBoolean(bool p1)
	{
		type = JsonType.Boolean;
		inst_boolean = p1;
		json = null;
	}

	void IJsonWrapper.SetDouble(double p1)
	{
		type = JsonType.Double;
		inst_double = p1;
		json = null;
	}

	void IJsonWrapper.SetInt(int p1)
	{
		type = JsonType.Int;
		inst_int = p1;
		json = null;
	}

	void IJsonWrapper.SetLong(long p1)
	{
		type = JsonType.Long;
		inst_long = p1;
		json = null;
	}

	void IJsonWrapper.SetString(string p1)
	{
		type = JsonType.String;
		inst_string = p1;
		json = null;
	}

	string IJsonWrapper.ToJson()
	{
		return ToJson();
	}

	void IJsonWrapper.ToJson(JsonWriter p1)
	{
		ToJson(p1);
	}

	int IList.Add(object p1)
	{
		return Add(p1);
	}

	void IList.Clear()
	{
		EnsureList().Clear();
		json = null;
	}

	bool IList.Contains(object p1)
	{
		return EnsureList().Contains(p1);
	}

	int IList.IndexOf(object p1)
	{
		return EnsureList().IndexOf(p1);
	}

	void IList.Insert(int p1, object p2)
	{
		EnsureList().Insert(p1, p2);
		json = null;
	}

	void IList.Remove(object p1)
	{
		EnsureList().Remove(p1);
		json = null;
	}

	void IList.RemoveAt(int p1)
	{
		EnsureList().RemoveAt(p1);
		json = null;
	}

	IDictionaryEnumerator IOrderedDictionary.GetEnumerator()
	{
		EnsureDictionary();
		return new OrderedDictionaryEnumerator(object_list.GetEnumerator());
	}

	void IOrderedDictionary.Insert(int p1, object p2, object p3)
	{
		string text = (string)p2;
		JsonData value = (this[text] = ToJsonData(p3));
		KeyValuePair<string, JsonData> item = new KeyValuePair<string, JsonData>(text, value);
		object_list.Insert(p1, item);
	}

	void IOrderedDictionary.RemoveAt(int p1)
	{
		EnsureDictionary();
		inst_object.Remove(object_list.get_Item(p1).Key);
		object_list.RemoveAt(p1);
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

	private JsonData ToJsonData(object p1)
	{
		if (p1 == null)
		{
			return null;
		}
		if (p1 is JsonData)
		{
			return (JsonData)p1;
		}
		return new JsonData(p1);
	}

	private static void WriteJson(IJsonWrapper p1, JsonWriter p2)
	{
		if (p1.IsString)
		{
			p2.Write(p1.GetString());
		}
		else if (p1.IsBoolean)
		{
			p2.Write(p1.GetBoolean());
		}
		else if (p1.IsDouble)
		{
			p2.Write(p1.GetDouble());
		}
		else if (p1.IsInt)
		{
			p2.Write(p1.GetInt());
		}
		else if (p1.IsLong)
		{
			p2.Write(p1.GetLong());
		}
		else if (p1.IsArray)
		{
			p2.WriteArrayStart();
			foreach (JsonData item in (IEnumerable)p1)
			{
				WriteJson(item, p2);
			}
			p2.WriteArrayEnd();
		}
		else
		{
			if (!p1.IsObject)
			{
				return;
			}
			p2.WriteObjectStart();
			foreach (DictionaryEntry item2 in (IDictionary)p1)
			{
				p2.WritePropertyName((string)item2.Key);
				WriteJson((JsonData)item2.Value, p2);
			}
			p2.WriteObjectEnd();
		}
	}

	public int Add(object p1)
	{
		JsonData value = ToJsonData(p1);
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

	public bool Equals(JsonData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.type != type)
		{
			return false;
		}
		return type switch
		{
			JsonType.None => true, 
			JsonType.Object => inst_object.Equals(p1.inst_object), 
			JsonType.Array => inst_array.Equals(p1.inst_array), 
			JsonType.String => inst_string.Equals(p1.inst_string), 
			JsonType.Int => inst_int.Equals(p1.inst_int), 
			JsonType.Long => inst_long.Equals(p1.inst_long), 
			JsonType.Double => inst_double.Equals(p1.inst_double), 
			JsonType.Boolean => inst_boolean.Equals(p1.inst_boolean), 
			_ => false, 
		};
	}

	public JsonType GetJsonType()
	{
		return type;
	}

	public void SetJsonType(JsonType p1)
	{
		if (type != p1)
		{
			switch (p1)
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
			type = p1;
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

	public void ToJson(JsonWriter p1)
	{
		bool validate = p1.Validate;
		p1.Validate = false;
		WriteJson(this, p1);
		p1.Validate = validate;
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
