using System;
using System.IO;
using System.Reflection;
using Lens.Gameplay.Managers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProtoBuf;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Core.Net;

public static class ProtoJsonSerializer
{
	private static readonly JsonSerializerSettings s_settings = new JsonSerializerSettings
	{
		Formatting = Formatting.None,
		NullValueHandling = NullValueHandling.Ignore,
		ReferenceLoopHandling = ReferenceLoopHandling.Ignore
	};

	public static string ToJson(ProtoReplay protoReplay)
	{
		try
		{
			JObject jObject = new JObject
			{
				["protoId"] = protoReplay.protoId,
				["playerId"] = protoReplay.playerId,
				["seqNo"] = protoReplay.seqNo,
				["protoName"] = string.Empty,
				["isReceive"] = protoReplay.isReceive,
				["errorCode"] = protoReplay.errorCode,
				["proto"] = ((protoReplay.proto != null) ? JToken.FromObject(protoReplay.proto, JsonSerializer.Create(s_settings)) : null)
			};
			if (protoReplay.proto != null)
			{
				jObject.set_Item("protoName", (JToken)protoReplay.proto.GetType().Name);
				jObject.set_Item("proto", JToken.FromObject(protoReplay.proto, JsonSerializer.Create(s_settings)));
			}
			else if (protoReplay.bytes != null)
			{
				string text = LuaShitManager.GetTable("MsgGenCode").Get<LuaTable>("req").Get<int, string>(protoReplay.protoId);
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Substring(3);
					Type type = Type.GetType("Protocal.Cs." + text + ",AzurProto");
					using MemoryStream memoryStream = new MemoryStream(protoReplay.bytes);
					jObject.set_Item("protoName", (JToken)text);
					IExtensible o = RuntimeTypeModel.Default.Deserialize(memoryStream, type, (int)memoryStream.Length) as IExtensible;
					jObject.set_Item("proto", JToken.FromObject(o, JsonSerializer.Create(s_settings)));
				}
			}
			return jObject.ToString(s_settings.Formatting);
		}
		catch (Exception ex)
		{
			Debug.LogError("[ProtoJsonSerializer] Serialize failed: " + ex.Message);
			return "{}";
		}
	}

	public static object DeepCreate(Type _type)
	{
		object obj = Activator.CreateInstance(_type);
		FieldInfo[] fields = _type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.FieldType.IsClass && !fieldInfo.FieldType.IsArray && !fieldInfo.FieldType.IsGenericType)
			{
				fieldInfo.SetValue(obj, DeepCreate(fieldInfo.FieldType));
			}
		}
		return obj;
	}

	public static ProtoReplay FromJson(string json)
	{
		try
		{
			if (string.IsNullOrEmpty(json))
			{
				return default;
			}
			JObject jObject = JObject.Parse(json);
			JToken? jToken = jObject.get_Item("protoId");
			ushort protoId = (ushort)((jToken != null) ? jToken.Value<ushort>() : 0);
			JToken? jToken2 = jObject.get_Item("playerId");
			uint playerId = ((jToken2 != null) ? jToken2.Value<uint>() : 0u);
			JToken? jToken3 = jObject.get_Item("seqNo");
			uint seqNo = ((jToken3 != null) ? jToken3.Value<uint>() : 0u);
			JToken? jToken4 = jObject.get_Item("isReceive");
			bool isReceive = jToken4 != null && jToken4.Value<bool>();
			JToken? jToken5 = jObject.get_Item("errorCode");
			ushort errorCode = (ushort)((jToken5 != null) ? jToken5.Value<ushort>() : 0);
			JToken? jToken6 = jObject.get_Item("repeatCount");
			int repeatCount = ((jToken6 == null) ? 1 : jToken6.Value<int>());
			IExtensible proto = null;
			JToken jToken7 = jObject.get_Item("proto");
			if (jToken7 != null && jToken7.Type != JTokenType.Null)
			{
				JToken? jToken8 = jObject.get_Item("protoName");
				string text = ((jToken8 != null) ? jToken8.Value<string>() : null);
				Type type = Type.GetType("Protocal.Cs." + text + ",AzurProto");
				if (type != null)
				{
					proto = jToken7.ToObject(type) as IExtensible;
				}
			}
			return new ProtoReplay
			{
				protoId = protoId,
				playerId = playerId,
				seqNo = seqNo,
				isReceive = isReceive,
				errorCode = errorCode,
				proto = proto,
				repeatCount = repeatCount
			};
		}
		catch (Exception ex)
		{
			Debug.LogError("[ProtoJsonSerializer] Deserialize failed: " + ex.Message);
			return default;
		}
	}
}
