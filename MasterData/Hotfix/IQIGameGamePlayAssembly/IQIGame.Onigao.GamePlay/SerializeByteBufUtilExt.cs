using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class SerializeByteBufUtilExt
{
	public static void SerializeDictStringInt32(ByteBuf _buf, IReadOnlyDictionary<string, int> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, int> item in dict)
		{
			_buf.WriteString(item.Key);
			_buf.WriteInt(item.Value);
		}
	}

	public static Dictionary<string, int> DeserializeDictStringInt32(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictEntityDynamicParamTypeBaseEntityDynamicParam(ByteBuf _buf, IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<EntityDynamicParamType, BaseEntityDynamicParam> item in dict)
		{
			_buf.WriteInt((int)item.Key);
			_buf.WriteInt(BaseEntityDynamicParamSubMap.GetEnumValue(item.Value));
			(item.Value as ISerializeByteBuf)?.Serialize(_buf);
		}
	}

	public static Dictionary<EntityDynamicParamType, BaseEntityDynamicParam> DeserializeDictEntityDynamicParamTypeBaseEntityDynamicParam(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<EntityDynamicParamType, BaseEntityDynamicParam> dictionary = new Dictionary<EntityDynamicParamType, BaseEntityDynamicParam>();
		for (int i = 0; i < num; i++)
		{
			EntityDynamicParamType key = (EntityDynamicParamType)_buf.ReadInt();
			ISerializeByteBuf serializeByteBuf = BaseEntityDynamicParamSubMap.CreateObj(_buf.ReadInt());
			serializeByteBuf?.DeSerialize(_buf);
			BaseEntityDynamicParam value = serializeByteBuf as BaseEntityDynamicParam;
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictInt32LevelServiceConfig(ByteBuf _buf, IReadOnlyDictionary<int, LevelServiceConfig> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, LevelServiceConfig> item in dict)
		{
			_buf.WriteInt(item.Key);
			_buf.SerializeObject(item.Value);
		}
	}

	public static Dictionary<int, LevelServiceConfig> DeserializeDictInt32LevelServiceConfig(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<int, LevelServiceConfig> dictionary = new Dictionary<int, LevelServiceConfig>();
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			LevelServiceConfig value = _buf.DeSerializeObject<LevelServiceConfig>();
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictInt32Int32(ByteBuf _buf, IReadOnlyDictionary<int, int> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in dict)
		{
			_buf.WriteInt(item.Key);
			_buf.WriteInt(item.Value);
		}
	}

	public static Dictionary<int, int> DeserializeDictInt32Int32(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictInt32Boolean(ByteBuf _buf, IReadOnlyDictionary<int, bool> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, bool> item in dict)
		{
			_buf.WriteInt(item.Key);
			_buf.WriteBool(item.Value);
		}
	}

	public static Dictionary<int, bool> DeserializeDictInt32Boolean(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			bool value = _buf.ReadBool();
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictMainCityEntityDynParamTypeBaseMainCityEntityDynParam(ByteBuf _buf, IReadOnlyDictionary<MainCityEntityDynParamType, BaseMainCityEntityDynParam> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<MainCityEntityDynParamType, BaseMainCityEntityDynParam> item in dict)
		{
			_buf.WriteInt((int)item.Key);
			_buf.WriteInt(BaseMainCityEntityDynParamSubMap.GetEnumValue(item.Value));
			(item.Value as ISerializeByteBuf)?.Serialize(_buf);
		}
	}

	public static Dictionary<MainCityEntityDynParamType, BaseMainCityEntityDynParam> DeserializeDictMainCityEntityDynParamTypeBaseMainCityEntityDynParam(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<MainCityEntityDynParamType, BaseMainCityEntityDynParam> dictionary = new Dictionary<MainCityEntityDynParamType, BaseMainCityEntityDynParam>();
		for (int i = 0; i < num; i++)
		{
			MainCityEntityDynParamType key = (MainCityEntityDynParamType)_buf.ReadInt();
			ISerializeByteBuf serializeByteBuf = BaseMainCityEntityDynParamSubMap.CreateObj(_buf.ReadInt());
			serializeByteBuf?.DeSerialize(_buf);
			BaseMainCityEntityDynParam value = serializeByteBuf as BaseMainCityEntityDynParam;
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictInt16ConfigBehavScriptNode(ByteBuf _buf, IReadOnlyDictionary<short, ConfigBehavScriptNode> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<short, ConfigBehavScriptNode> item in dict)
		{
			_buf.WriteShort(item.Key);
			_buf.WriteInt(ConfigBehavScriptNodeSubMap.GetEnumValue(item.Value));
			(item.Value as ISerializeByteBuf)?.Serialize(_buf);
		}
	}

	public static Dictionary<short, ConfigBehavScriptNode> DeserializeDictInt16ConfigBehavScriptNode(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<short, ConfigBehavScriptNode> dictionary = new Dictionary<short, ConfigBehavScriptNode>();
		for (int i = 0; i < num; i++)
		{
			short key = _buf.ReadShort();
			ISerializeByteBuf serializeByteBuf = ConfigBehavScriptNodeSubMap.CreateObj(_buf.ReadInt());
			serializeByteBuf?.DeSerialize(_buf);
			ConfigBehavScriptNode value = serializeByteBuf as ConfigBehavScriptNode;
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictStringEffectRoleReuseConfig(ByteBuf _buf, IReadOnlyDictionary<string, EffectRoleReuseConfig> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, EffectRoleReuseConfig> item in dict)
		{
			_buf.WriteString(item.Key);
			_buf.SerializeObject(item.Value);
		}
	}

	public static Dictionary<string, EffectRoleReuseConfig> DeserializeDictStringEffectRoleReuseConfig(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<string, EffectRoleReuseConfig> dictionary = new Dictionary<string, EffectRoleReuseConfig>();
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			EffectRoleReuseConfig value = _buf.DeSerializeObject<EffectRoleReuseConfig>();
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictStringString(ByteBuf _buf, IReadOnlyDictionary<string, string> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in dict)
		{
			_buf.WriteString(item.Key);
			_buf.WriteString(item.Value);
		}
	}

	public static Dictionary<string, string> DeserializeDictStringString(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			string value = _buf.ReadString();
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static void SerializeDictStringHomeLandInteractConfig(ByteBuf _buf, IReadOnlyDictionary<string, HomeLandInteractConfig> dict)
	{
		int num = dict?.Count ?? 0;
		_buf.WriteInt(num);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, HomeLandInteractConfig> item in dict)
		{
			_buf.WriteString(item.Key);
			_buf.SerializeObject(item.Value);
		}
	}

	public static Dictionary<string, HomeLandInteractConfig> DeserializeDictStringHomeLandInteractConfig(ByteBuf _buf)
	{
		int num = _buf.ReadInt();
		Dictionary<string, HomeLandInteractConfig> dictionary = new Dictionary<string, HomeLandInteractConfig>();
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			HomeLandInteractConfig value = _buf.DeSerializeObject<HomeLandInteractConfig>();
			dictionary.Add(key, value);
		}
		return dictionary;
	}
}
