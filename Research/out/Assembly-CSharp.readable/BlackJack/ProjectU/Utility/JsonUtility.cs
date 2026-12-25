using System;
using SimpleJson;

namespace BlackJack.ProjectU.Utility;

public class JsonUtility
{
	public static string Serialize(object p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		return global::SimpleJson.SimpleJson.SerializeObject(p1);
	}

	public static object Deserialize(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		try
		{
			return global::SimpleJson.SimpleJson.DeserializeObject(p1);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static T Deserialize<T>(string p1) where T : class
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		try
		{
			return global::SimpleJson.SimpleJson.DeserializeObject<T>(p1);
		}
		catch (Exception ex)
		{
			Debug.LogError($"SimpleJson.DeserializeObject from {p1} failed, error: {ex.Message}");
			return null;
		}
	}

	public static string SerializeObject(JsonObject p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		return global::SimpleJson.SimpleJson.SerializeObject(p1);
	}

	public static string SerializeArray(JsonArray p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		return global::SimpleJson.SimpleJson.SerializeObject(p1);
	}

	public static JsonObject DeserializeObject(string p1)
	{
		return Deserialize(p1) as JsonObject;
	}

	public static JsonArray DeserializeArray(string p1)
	{
		return Deserialize(p1) as JsonArray;
	}

	public static JsonArray AddArray(JsonObject p1, string p2)
	{
		return (JsonArray)(p1[p2] = new JsonArray());
	}

	public static JsonObject AddObject(JsonObject p1, string p2)
	{
		return (JsonObject)(p1[p2] = new JsonObject());
	}

	public static JsonObject AddObject(JsonArray p1)
	{
		JsonObject jsonObject = new JsonObject();
		p1.Add(jsonObject);
		return jsonObject;
	}

	public static JsonObject GetObject(JsonObject p1, string p2)
	{
		return GetObj(p1, p2) as JsonObject;
	}

	public static JsonArray GetArray(JsonObject p1, string p2)
	{
		return GetObj(p1, p2) as JsonArray;
	}

	private static object GetObj(JsonObject p1, string p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(p2))
		{
			return false;
		}
		if (!p1.TryGetValue(p2, out var p3))
		{
			return null;
		}
		return p3;
	}

	public static void Set(JsonObject p1, string p2, long p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref long p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = (long)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, int p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref int p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = (int)(long)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, uint p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref uint p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = (uint)(long)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, short p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref short p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = (short)(long)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, ushort p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref ushort p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = (ushort)(long)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, sbyte p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref sbyte p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = (sbyte)(long)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, byte p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref byte p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = (byte)(long)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, double p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref double p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(double))
		{
			return false;
		}
		p3 = (double)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, float p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref float p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(double))
		{
			return false;
		}
		p3 = (float)(double)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, bool p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref bool p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(bool))
		{
			return false;
		}
		p3 = (bool)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, string p3)
	{
		p1[p2] = p3;
	}

	public static bool Get(JsonObject p1, string p2, ref string p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(string))
		{
			return false;
		}
		p3 = (string)obj;
		return true;
	}

	public static void Set(JsonObject p1, string p2, DateTime p3)
	{
		p1[p2] = p3.ToBinary();
	}

	public static bool Get(JsonObject p1, string p2, ref DateTime p3)
	{
		object obj = GetObj(p1, p2);
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() != typeof(long))
		{
			return false;
		}
		p3 = DateTime.FromBinary((long)obj);
		return true;
	}
}
