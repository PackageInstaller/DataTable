using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using UnityEngine;

public class JSONObject : IEnumerable
{
	public enum Type
	{
		NULL,
		STRING,
		NUMBER,
		OBJECT,
		ARRAY,
		BOOL,
		BAKED
	}

	public delegate void AddJSONContents(JSONObject self);

	public delegate void FieldNotFound(string name);

	public delegate void GetFieldResponse(JSONObject obj);

	private const int MAX_DEPTH = 100;

	private const string INFINITY = "\"INFINITY\"";

	private const string NEGINFINITY = "\"NEGINFINITY\"";

	private const string NaN = "\"NaN\"";

	public static readonly char[] WHITESPACE = new char[6] { ' ', '\r', '\n', '\t', '\ufeff', '\t' };

	public Type type;

	public List<JSONObject> list;

	public List<string> keys;

	public string str;

	public float n;

	public bool useInt;

	public long i;

	public bool b;

	private const float maxFrameTime = 0.008f;

	private static readonly Stopwatch printWatch = new Stopwatch();

	public bool isContainer
	{
		get
		{
			if (type != Type.ARRAY)
			{
				return type == Type.OBJECT;
			}
			return true;
		}
	}

	public int Count
	{
		get
		{
			if (list == null)
			{
				return -1;
			}
			return list.Count;
		}
	}

	public float f => n;

	public static JSONObject nullJO => Create(Type.NULL);

	public static JSONObject obj => Create(Type.OBJECT);

	public static JSONObject arr => Create(Type.ARRAY);

	public bool IsNumber => type == Type.NUMBER;

	public bool IsNull => type == Type.NULL;

	public bool IsString => type == Type.STRING;

	public bool IsBool => type == Type.BOOL;

	public bool IsArray => type == Type.ARRAY;

	public bool IsObject
	{
		get
		{
			if (type != Type.OBJECT)
			{
				return type == Type.BAKED;
			}
			return true;
		}
	}

	public JSONObject this[int index]
	{
		get
		{
			if (list.Count > index)
			{
				return list.get_Item(index);
			}
			return null;
		}
		set
		{
			if (list.Count > index)
			{
				list.set_Item(index, value);
			}
		}
	}

	public JSONObject this[string index]
	{
		get
		{
			return GetField(index);
		}
		set
		{
			SetField(index, value);
		}
	}

	public JSONObject(Type t)
	{
		type = t;
		switch (t)
		{
		case Type.ARRAY:
			list = new List<JSONObject>();
			break;
		case Type.OBJECT:
			list = new List<JSONObject>();
			keys = new List<string>();
			break;
		}
	}

	public JSONObject(bool b)
	{
		type = Type.BOOL;
		this.b = b;
	}

	public JSONObject(float f)
	{
		type = Type.NUMBER;
		n = f;
	}

	public JSONObject(int i)
	{
		type = Type.NUMBER;
		this.i = i;
		useInt = true;
		n = i;
	}

	public JSONObject(long l)
	{
		type = Type.NUMBER;
		i = l;
		useInt = true;
		n = l;
	}

	public JSONObject(Dictionary<string, string> dic)
	{
		type = Type.OBJECT;
		keys = new List<string>();
		list = new List<JSONObject>();
		foreach (KeyValuePair<string, string> item in dic)
		{
			keys.Add(item.Key);
			list.Add(CreateStringObject(item.Value));
		}
	}

	public JSONObject(Dictionary<string, JSONObject> dic)
	{
		type = Type.OBJECT;
		keys = new List<string>();
		list = new List<JSONObject>();
		foreach (KeyValuePair<string, JSONObject> item in dic)
		{
			keys.Add(item.Key);
			list.Add(item.Value);
		}
	}

	public JSONObject(AddJSONContents content)
	{
		content(this);
	}

	public JSONObject(JSONObject[] objs)
	{
		type = Type.ARRAY;
		list = new List<JSONObject>(objs);
	}

	public static JSONObject StringObject(string val)
	{
		return CreateStringObject(val);
	}

	public void Absorb(JSONObject obj)
	{
		list.AddRange(obj.list);
		keys.AddRange(obj.keys);
		str = obj.str;
		n = obj.n;
		useInt = obj.useInt;
		i = obj.i;
		b = obj.b;
		type = obj.type;
	}

	public static JSONObject Create()
	{
		return new JSONObject();
	}

	public static JSONObject Create(Type t)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = t;
		switch (t)
		{
		case Type.ARRAY:
			jSONObject.list = new List<JSONObject>();
			break;
		case Type.OBJECT:
			jSONObject.list = new List<JSONObject>();
			jSONObject.keys = new List<string>();
			break;
		}
		return jSONObject;
	}

	public static JSONObject Create(bool val)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = Type.BOOL;
		jSONObject.b = val;
		return jSONObject;
	}

	public static JSONObject Create(float val)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = Type.NUMBER;
		jSONObject.n = val;
		return jSONObject;
	}

	public static JSONObject Create(int val)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = Type.NUMBER;
		jSONObject.n = val;
		jSONObject.useInt = true;
		jSONObject.i = val;
		return jSONObject;
	}

	public static JSONObject Create(long val)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = Type.NUMBER;
		jSONObject.n = val;
		jSONObject.useInt = true;
		jSONObject.i = val;
		return jSONObject;
	}

	public static JSONObject CreateStringObject(string val)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = Type.STRING;
		jSONObject.str = val;
		return jSONObject;
	}

	public static JSONObject CreateBakedObject(string val)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = Type.BAKED;
		jSONObject.str = val;
		return jSONObject;
	}

	public static JSONObject Create(string val, int maxDepth = -2, bool storeExcessLevels = false, bool strict = false)
	{
		JSONObject jSONObject = Create();
		jSONObject.Parse(val, maxDepth, storeExcessLevels, strict);
		return jSONObject;
	}

	public static JSONObject Create(AddJSONContents content)
	{
		JSONObject jSONObject = Create();
		content(jSONObject);
		return jSONObject;
	}

	public static JSONObject Create(Dictionary<string, string> dic)
	{
		JSONObject jSONObject = Create();
		jSONObject.type = Type.OBJECT;
		jSONObject.keys = new List<string>();
		jSONObject.list = new List<JSONObject>();
		foreach (KeyValuePair<string, string> item in dic)
		{
			jSONObject.keys.Add(item.Key);
			jSONObject.list.Add(CreateStringObject(item.Value));
		}
		return jSONObject;
	}

	public JSONObject()
	{
	}

	public JSONObject(string str, int maxDepth = -2, bool storeExcessLevels = false, bool strict = false)
	{
		Parse(str, maxDepth, storeExcessLevels, strict);
	}

	private void Parse(string str, int maxDepth = -2, bool storeExcessLevels = false, bool strict = false)
	{
		if (!string.IsNullOrEmpty(str))
		{
			str = str.Trim(WHITESPACE);
			if (strict && str.get_Chars(0) != '[' && str.get_Chars(0) != '{')
			{
				type = Type.NULL;
			}
			else if (str.Length > 0)
			{
				if (string.Compare(str, "true", ignoreCase: true) == 0)
				{
					type = Type.BOOL;
					b = true;
					return;
				}
				if (string.Compare(str, "false", ignoreCase: true) == 0)
				{
					type = Type.BOOL;
					b = false;
					return;
				}
				if (string.Compare(str, "null", ignoreCase: true) == 0)
				{
					type = Type.NULL;
					return;
				}
				switch (str)
				{
				case "\"INFINITY\"":
					type = Type.NUMBER;
					n = float.PositiveInfinity;
					return;
				case "\"NEGINFINITY\"":
					type = Type.NUMBER;
					n = float.NegativeInfinity;
					return;
				case "\"NaN\"":
					type = Type.NUMBER;
					n = float.NaN;
					return;
				}
				if (str.get_Chars(0) == '"')
				{
					type = Type.STRING;
					this.str = str.Substring(1, str.Length - 2);
					return;
				}
				int num = 1;
				int num2 = 0;
				switch (str.get_Chars(num2))
				{
				case '{':
					type = Type.OBJECT;
					keys = new List<string>();
					list = new List<JSONObject>();
					break;
				case '[':
					type = Type.ARRAY;
					list = new List<JSONObject>();
					break;
				default:
					try
					{
						n = Convert.ToSingle(str, CultureInfo.InvariantCulture);
						if (!str.Contains("."))
						{
							i = Convert.ToInt64(str);
							useInt = true;
						}
						type = Type.NUMBER;
						return;
					}
					catch (FormatException)
					{
						type = Type.NULL;
						return;
					}
				}
				string item = "";
				bool flag = false;
				bool flag2 = false;
				int num3 = 0;
				while (++num2 < str.Length)
				{
					if (Array.IndexOf(WHITESPACE, str.get_Chars(num2)) > -1)
					{
						continue;
					}
					if (str.get_Chars(num2) == '\\')
					{
						num2++;
						continue;
					}
					if (str.get_Chars(num2) == '"')
					{
						if (flag)
						{
							if (!flag2 && num3 == 0 && type == Type.OBJECT)
							{
								item = str.Substring(num + 1, num2 - num - 1);
							}
							flag = false;
						}
						else
						{
							if (num3 == 0 && type == Type.OBJECT)
							{
								num = num2;
							}
							flag = true;
						}
					}
					if (flag)
					{
						continue;
					}
					if (type == Type.OBJECT && num3 == 0 && str.get_Chars(num2) == ':')
					{
						num = num2 + 1;
						flag2 = true;
					}
					if (str.get_Chars(num2) == '[' || str.get_Chars(num2) == '{')
					{
						num3++;
					}
					else if (str.get_Chars(num2) == ']' || str.get_Chars(num2) == '}')
					{
						num3--;
					}
					if ((str.get_Chars(num2) != ',' || num3 != 0) && num3 >= 0)
					{
						continue;
					}
					flag2 = false;
					string text = str.Substring(num, num2 - num).Trim(WHITESPACE);
					if (text.Length > 0)
					{
						if (type == Type.OBJECT)
						{
							keys.Add(item);
						}
						if (maxDepth != -1)
						{
							list.Add(Create(text, (maxDepth < -1) ? (-2) : (maxDepth - 1), storeExcessLevels));
						}
						else if (storeExcessLevels)
						{
							list.Add(CreateBakedObject(text));
						}
					}
					num = num2 + 1;
				}
			}
			else
			{
				type = Type.NULL;
			}
		}
		else
		{
			type = Type.NULL;
		}
	}

	public void Add(bool val)
	{
		Add(Create(val));
	}

	public void Add(float val)
	{
		Add(Create(val));
	}

	public void Add(int val)
	{
		Add(Create(val));
	}

	public void Add(string str)
	{
		Add(CreateStringObject(str));
	}

	public void Add(AddJSONContents content)
	{
		Add(Create(content));
	}

	public void Add(JSONObject obj)
	{
		if (!obj)
		{
			return;
		}
		if (type != Type.ARRAY)
		{
			type = Type.ARRAY;
			if (list == null)
			{
				list = new List<JSONObject>();
			}
		}
		list.Add(obj);
	}

	public void AddField(string name, bool val)
	{
		AddField(name, Create(val));
	}

	public void AddField(string name, float val)
	{
		AddField(name, Create(val));
	}

	public void AddField(string name, int val)
	{
		AddField(name, Create(val));
	}

	public void AddField(string name, long val)
	{
		AddField(name, Create(val));
	}

	public void AddField(string name, AddJSONContents content)
	{
		AddField(name, Create(content));
	}

	public void AddField(string name, string val)
	{
		AddField(name, CreateStringObject(val));
	}

	public void AddField(string name, JSONObject obj)
	{
		if (!obj)
		{
			return;
		}
		if (type != Type.OBJECT)
		{
			if (keys == null)
			{
				keys = new List<string>();
			}
			if (type == Type.ARRAY)
			{
				for (int i = 0; i < list.Count; i++)
				{
					keys.Add(i.ToString() ?? "");
				}
			}
			else if (list == null)
			{
				list = new List<JSONObject>();
			}
			type = Type.OBJECT;
		}
		keys.Add(name);
		list.Add(obj);
	}

	public void SetField(string name, string val)
	{
		SetField(name, CreateStringObject(val));
	}

	public void SetField(string name, bool val)
	{
		SetField(name, Create(val));
	}

	public void SetField(string name, float val)
	{
		SetField(name, Create(val));
	}

	public void SetField(string name, int val)
	{
		SetField(name, Create(val));
	}

	public void SetField(string name, JSONObject obj)
	{
		if (HasField(name))
		{
			list.Remove(this[name]);
			keys.Remove(name);
		}
		AddField(name, obj);
	}

	public void RemoveField(string name)
	{
		if (keys.IndexOf(name) > -1)
		{
			list.RemoveAt(keys.IndexOf(name));
			keys.Remove(name);
		}
	}

	public bool GetField(out bool field, string name, bool fallback)
	{
		field = fallback;
		return GetField(ref field, name);
	}

	public bool GetField(ref bool field, string name, FieldNotFound fail = null)
	{
		if (type == Type.OBJECT)
		{
			int num = keys.IndexOf(name);
			if (num >= 0)
			{
				field = list.get_Item(num).b;
				return true;
			}
		}
		fail?.Invoke(name);
		return false;
	}

	public bool GetField(out float field, string name, float fallback)
	{
		field = fallback;
		return GetField(ref field, name);
	}

	public bool GetField(ref float field, string name, FieldNotFound fail = null)
	{
		if (type == Type.OBJECT)
		{
			int num = keys.IndexOf(name);
			if (num >= 0)
			{
				field = list.get_Item(num).n;
				return true;
			}
		}
		fail?.Invoke(name);
		return false;
	}

	public bool GetField(out int field, string name, int fallback)
	{
		field = fallback;
		return GetField(ref field, name);
	}

	public bool GetField(ref int field, string name, FieldNotFound fail = null)
	{
		if (IsObject)
		{
			int num = keys.IndexOf(name);
			if (num >= 0)
			{
				field = (int)list.get_Item(num).n;
				return true;
			}
		}
		fail?.Invoke(name);
		return false;
	}

	public bool GetField(out long field, string name, long fallback)
	{
		field = fallback;
		return GetField(ref field, name);
	}

	public bool GetField(ref long field, string name, FieldNotFound fail = null)
	{
		if (IsObject)
		{
			int num = keys.IndexOf(name);
			if (num >= 0)
			{
				field = (long)list.get_Item(num).n;
				return true;
			}
		}
		fail?.Invoke(name);
		return false;
	}

	public bool GetField(out uint field, string name, uint fallback)
	{
		field = fallback;
		return GetField(ref field, name);
	}

	public bool GetField(ref uint field, string name, FieldNotFound fail = null)
	{
		if (IsObject)
		{
			int num = keys.IndexOf(name);
			if (num >= 0)
			{
				field = (uint)list.get_Item(num).n;
				return true;
			}
		}
		fail?.Invoke(name);
		return false;
	}

	public bool GetField(out string field, string name, string fallback)
	{
		field = fallback;
		return GetField(ref field, name);
	}

	public bool GetField(ref string field, string name, FieldNotFound fail = null)
	{
		if (IsObject)
		{
			int num = keys.IndexOf(name);
			if (num >= 0)
			{
				field = list.get_Item(num).str;
				return true;
			}
		}
		fail?.Invoke(name);
		return false;
	}

	public void GetField(string name, GetFieldResponse response, FieldNotFound fail = null)
	{
		if (response != null && IsObject)
		{
			int num = keys.IndexOf(name);
			if (num >= 0)
			{
				response(list.get_Item(num));
				return;
			}
		}
		fail?.Invoke(name);
	}

	public JSONObject GetField(string name)
	{
		if (IsObject)
		{
			for (int i = 0; i < keys.Count; i++)
			{
				if (keys.get_Item(i) == name)
				{
					return list.get_Item(i);
				}
			}
		}
		return null;
	}

	public bool HasFields(string[] names)
	{
		if (!IsObject)
		{
			return false;
		}
		for (int i = 0; i < names.Length; i++)
		{
			if (!keys.Contains(names[i]))
			{
				return false;
			}
		}
		return true;
	}

	public bool HasField(string name)
	{
		if (!IsObject)
		{
			return false;
		}
		for (int i = 0; i < keys.Count; i++)
		{
			if (keys.get_Item(i) == name)
			{
				return true;
			}
		}
		return false;
	}

	public void Clear()
	{
		type = Type.NULL;
		if (list != null)
		{
			list.Clear();
		}
		if (keys != null)
		{
			keys.Clear();
		}
		str = "";
		n = 0f;
		b = false;
	}

	public JSONObject Copy()
	{
		return Create(Print());
	}

	public void Merge(JSONObject obj)
	{
		MergeRecur(this, obj);
	}

	private static void MergeRecur(JSONObject left, JSONObject right)
	{
		if (left.type == Type.NULL)
		{
			left.Absorb(right);
		}
		else if (left.type == Type.OBJECT && right.type == Type.OBJECT)
		{
			for (int i = 0; i < right.list.Count; i++)
			{
				string text = right.keys.get_Item(i);
				if (right[i].isContainer)
				{
					if (left.HasField(text))
					{
						MergeRecur(left[text], right[i]);
					}
					else
					{
						left.AddField(text, right[i]);
					}
				}
				else if (left.HasField(text))
				{
					left.SetField(text, right[i]);
				}
				else
				{
					left.AddField(text, right[i]);
				}
			}
		}
		else
		{
			if (left.type != Type.ARRAY || right.type != Type.ARRAY)
			{
				return;
			}
			if (right.Count > left.Count)
			{
				Debug.LogError("Cannot merge arrays when right object has more elements");
				return;
			}
			for (int j = 0; j < right.list.Count; j++)
			{
				if (left[j].type == right[j].type)
				{
					if (left[j].isContainer)
					{
						MergeRecur(left[j], right[j]);
					}
					else
					{
						left[j] = right[j];
					}
				}
			}
		}
	}

	public void Bake()
	{
		if (type != Type.BAKED)
		{
			str = Print();
			type = Type.BAKED;
		}
	}

	public IEnumerable BakeAsync()
	{
		if (type == Type.BAKED)
		{
			yield break;
		}
		foreach (string item in PrintAsync())
		{
			if (item == null)
			{
				yield return item;
			}
			else
			{
				str = item;
			}
		}
		type = Type.BAKED;
	}

	public string Print(bool pretty = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Stringify(0, stringBuilder, pretty);
		return stringBuilder.ToString();
	}

	public IEnumerable<string> PrintAsync(bool pretty = false)
	{
		StringBuilder builder = new StringBuilder();
		printWatch.Reset();
		printWatch.Start();
		foreach (IEnumerable item in StringifyAsync(0, builder, pretty))
		{
			_ = item;
			yield return null;
		}
		yield return builder.ToString();
	}

	private IEnumerable StringifyAsync(int depth, StringBuilder builder, bool pretty = false)
	{
		if (depth++ > 100)
		{
			yield break;
		}
		if (printWatch.Elapsed.TotalSeconds > 0.00800000037997961)
		{
			printWatch.Reset();
			yield return null;
			printWatch.Start();
		}
		switch (type)
		{
		case Type.BAKED:
			builder.Append(str);
			break;
		case Type.STRING:
			builder.AppendFormat("\"{0}\"", str);
			break;
		case Type.NUMBER:
			if (useInt)
			{
				builder.Append(this.i.ToString());
			}
			else if (float.IsInfinity(n))
			{
				builder.Append("\"INFINITY\"");
			}
			else if (float.IsNegativeInfinity(n))
			{
				builder.Append("\"NEGINFINITY\"");
			}
			else if (float.IsNaN(n))
			{
				builder.Append("\"NaN\"");
			}
			else
			{
				builder.Append(n.ToString());
			}
			break;
		case Type.OBJECT:
			builder.Append("{");
			if (list.Count > 0)
			{
				if (pretty)
				{
					builder.Append("\n");
				}
				for (int i = 0; i < list.Count; i++)
				{
					string arg = keys.get_Item(i);
					JSONObject jSONObject = list.get_Item(i);
					if (!jSONObject)
					{
						continue;
					}
					if (pretty)
					{
						for (int j = 0; j < depth; j++)
						{
							builder.Append("\t");
						}
					}
					builder.AppendFormat("\"{0}\":", arg);
					foreach (IEnumerable item in jSONObject.StringifyAsync(depth, builder, pretty))
					{
						yield return item;
					}
					builder.Append(",");
					if (pretty)
					{
						builder.Append("\n");
					}
				}
				if (pretty)
				{
					builder.Length -= 2;
				}
				else
				{
					builder.Length--;
				}
			}
			if (pretty && list.Count > 0)
			{
				builder.Append("\n");
				for (int k = 0; k < depth - 1; k++)
				{
					builder.Append("\t");
				}
			}
			builder.Append("}");
			break;
		case Type.ARRAY:
			builder.Append("[");
			if (list.Count > 0)
			{
				if (pretty)
				{
					builder.Append("\n");
				}
				for (int i = 0; i < list.Count; i++)
				{
					if (!list.get_Item(i))
					{
						continue;
					}
					if (pretty)
					{
						for (int l = 0; l < depth; l++)
						{
							builder.Append("\t");
						}
					}
					foreach (IEnumerable item2 in list.get_Item(i).StringifyAsync(depth, builder, pretty))
					{
						yield return item2;
					}
					builder.Append(",");
					if (pretty)
					{
						builder.Append("\n");
					}
				}
				if (pretty)
				{
					builder.Length -= 2;
				}
				else
				{
					builder.Length--;
				}
			}
			if (pretty && list.Count > 0)
			{
				builder.Append("\n");
				for (int m = 0; m < depth - 1; m++)
				{
					builder.Append("\t");
				}
			}
			builder.Append("]");
			break;
		case Type.BOOL:
			if (b)
			{
				builder.Append("true");
			}
			else
			{
				builder.Append("false");
			}
			break;
		case Type.NULL:
			builder.Append("null");
			break;
		}
	}

	private void Stringify(int depth, StringBuilder builder, bool pretty = false)
	{
		if (depth++ > 100)
		{
			return;
		}
		switch (type)
		{
		case Type.BAKED:
			builder.Append(str);
			break;
		case Type.STRING:
			builder.AppendFormat("\"{0}\"", str);
			break;
		case Type.NUMBER:
			if (useInt)
			{
				builder.Append(this.i.ToString());
			}
			else if (float.IsInfinity(this.n))
			{
				builder.Append("\"INFINITY\"");
			}
			else if (float.IsNegativeInfinity(this.n))
			{
				builder.Append("\"NEGINFINITY\"");
			}
			else if (float.IsNaN(this.n))
			{
				builder.Append("\"NaN\"");
			}
			else
			{
				builder.Append(this.n.ToString());
			}
			break;
		case Type.OBJECT:
			builder.Append("{");
			if (list.Count > 0)
			{
				if (pretty)
				{
					builder.Append("\n");
				}
				for (int i = 0; i < list.Count; i++)
				{
					string arg = keys.get_Item(i);
					JSONObject jSONObject = list.get_Item(i);
					if (!jSONObject)
					{
						continue;
					}
					if (pretty)
					{
						for (int j = 0; j < depth; j++)
						{
							builder.Append("\t");
						}
					}
					builder.AppendFormat("\"{0}\":", arg);
					jSONObject.Stringify(depth, builder, pretty);
					builder.Append(",");
					if (pretty)
					{
						builder.Append("\n");
					}
				}
				if (pretty)
				{
					builder.Length -= 2;
				}
				else
				{
					builder.Length--;
				}
			}
			if (pretty && list.Count > 0)
			{
				builder.Append("\n");
				for (int k = 0; k < depth - 1; k++)
				{
					builder.Append("\t");
				}
			}
			builder.Append("}");
			break;
		case Type.ARRAY:
			builder.Append("[");
			if (list.Count > 0)
			{
				if (pretty)
				{
					builder.Append("\n");
				}
				for (int l = 0; l < list.Count; l++)
				{
					if (!list.get_Item(l))
					{
						continue;
					}
					if (pretty)
					{
						for (int m = 0; m < depth; m++)
						{
							builder.Append("\t");
						}
					}
					list.get_Item(l).Stringify(depth, builder, pretty);
					builder.Append(",");
					if (pretty)
					{
						builder.Append("\n");
					}
				}
				if (pretty)
				{
					builder.Length -= 2;
				}
				else
				{
					builder.Length--;
				}
			}
			if (pretty && list.Count > 0)
			{
				builder.Append("\n");
				for (int n = 0; n < depth - 1; n++)
				{
					builder.Append("\t");
				}
			}
			builder.Append("]");
			break;
		case Type.BOOL:
			if (b)
			{
				builder.Append("true");
			}
			else
			{
				builder.Append("false");
			}
			break;
		case Type.NULL:
			builder.Append("null");
			break;
		}
	}

	public static implicit operator WWWForm(JSONObject obj)
	{
		WWWForm wWWForm = new WWWForm();
		for (int i = 0; i < obj.list.Count; i++)
		{
			string fieldName = i.ToString() ?? "";
			if (obj.type == Type.OBJECT)
			{
				fieldName = obj.keys.get_Item(i);
			}
			string text = obj.list.get_Item(i).ToString();
			if (obj.list.get_Item(i).type == Type.STRING)
			{
				text = text.Replace("\"", "");
			}
			wWWForm.AddField(fieldName, text);
		}
		return wWWForm;
	}

	public override string ToString()
	{
		return Print();
	}

	public string ToString(bool pretty)
	{
		return Print(pretty);
	}

	public Dictionary<string, string> ToDictionary()
	{
		if (type == Type.OBJECT)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < list.Count; i++)
			{
				JSONObject jSONObject = list.get_Item(i);
				switch (jSONObject.type)
				{
				case Type.STRING:
					dictionary.Add(keys.get_Item(i), jSONObject.str);
					break;
				case Type.NUMBER:
					dictionary.Add(keys.get_Item(i), jSONObject.n.ToString() ?? "");
					break;
				case Type.BOOL:
					dictionary.Add(keys.get_Item(i), jSONObject.b.ToString() ?? "");
					break;
				}
			}
			return dictionary;
		}
		return null;
	}

	public static implicit operator bool(JSONObject o)
	{
		return o != null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public JSONObjectEnumer GetEnumerator()
	{
		return new JSONObjectEnumer(this);
	}
}
