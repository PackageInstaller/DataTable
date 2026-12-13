using System;
using SimpleJson;

namespace BlackJack.ProjectU.Utility;

public class JsonUtility
{
	public static string Serialize(object _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		return global::SimpleJson.SimpleJson.SerializeObject(_1);
	}

	public static object Deserialize(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		try
		{
			return global::SimpleJson.SimpleJson.DeserializeObject(_1);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static T Deserialize<T>(string _1) where T : class
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		try
		{
			return global::SimpleJson.SimpleJson.DeserializeObject<T>(_1);
		}
		catch (Exception ex)
		{
			Debug.LogError($"SimpleJson.DeserializeObject from {_1} failed, error: {ex.Message}");
			return null;
		}
	}

	public static string SerializeObject(JsonObject _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		return global::SimpleJson.SimpleJson.SerializeObject(_1);
	}

	public static string SerializeArray(JsonArray _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		return global::SimpleJson.SimpleJson.SerializeObject(_1);
	}

	public static JsonObject DeserializeObject(string _1)
	{
		return Deserialize(_1) as JsonObject;
	}

	public static JsonArray DeserializeArray(string _1)
	{
		return Deserialize(_1) as JsonArray;
	}

	public static JsonArray AddArray(JsonObject _1, string _1)
	{
		return (JsonArray)(_1[_1] = new JsonArray());
	}

	public static JsonObject AddObject(JsonObject _1, string _1)
	{
		return (JsonObject)(_1[_1] = new JsonObject());
	}

	public static JsonObject AddObject(JsonArray _1)
	{
		JsonObject jsonObject = new JsonObject();
		_1.Add(jsonObject);
		return jsonObject;
	}

	public static JsonObject GetObject(JsonObject _1, string _1)
	{
		return GetObj(_1, _1) as JsonObject;
	}

	public static JsonArray GetArray(JsonObject _1, string _1)
	{
		return GetObj(_1, _1) as JsonArray;
	}

	private static object GetObj(JsonObject _1, string _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		if (!_1.TryGetValue(_1, out var _2))
		{
			return null;
		}
		return _2;
	}

	public static void Set(JsonObject _1, string _1, long _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref long _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = (long)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, int _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref int _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = (int)(long)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, uint _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref uint _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = (uint)(long)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, short _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref short _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = (short)(long)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, ushort _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref ushort _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = (ushort)(long)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, sbyte _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref sbyte _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = (sbyte)(long)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, byte _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref byte _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = (byte)(long)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, double _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref double _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(double))
		{
			return false;
		}
		_1 = (double)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, float _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref float _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(double))
		{
			return false;
		}
		_1 = (float)(double)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, bool _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref bool _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(bool))
		{
			return false;
		}
		_1 = (bool)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, string _1)
	{
		_1[_1] = _1;
	}

	public static bool Get(JsonObject _1, string _1, ref string _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(string))
		{
			return false;
		}
		_1 = (string)obj;
		return true;
	}

	public static void Set(JsonObject _1, string _1, DateTime _1)
	{
		_1[_1] = _1.ToBinary();
	}

	public static bool Get(JsonObject _1, string _1, ref DateTime _1)
	{
		object obj = GetObj(_1, _1);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		_1 = DateTime.FromBinary((long)obj);
		return true;
	}
}
