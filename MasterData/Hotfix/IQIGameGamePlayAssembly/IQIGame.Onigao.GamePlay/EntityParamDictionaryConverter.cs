using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IQIGame.Onigao.GamePlay;

public class EntityParamDictionaryConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam>);
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		Dictionary<EntityDynamicParamType, BaseEntityDynamicParam> dictionary = new Dictionary<EntityDynamicParamType, BaseEntityDynamicParam>();
		foreach (JProperty item in JObject.Load(reader).Properties())
		{
			EntityDynamicParamType entityDynamicParamType = (EntityDynamicParamType)Enum.Parse(typeof(EntityDynamicParamType), item.Name);
			BaseEntityDynamicParam baseEntityDynamicParam = null;
			switch (entityDynamicParamType)
			{
			case EntityDynamicParamType.PatrolPath:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamPatrolPath>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.TriggerRect:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamTriggerRect>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.Ledge:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamLedgeData>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.Elevator:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamElevator>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.House:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamHouse>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.EntitySwitchState:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamSwitchState>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.Area:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamArea>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.CheckPoint:
				baseEntityDynamicParam = item.Value.ToObject<EntityParamCheckPoint>(serializer);
				dictionary.Add(entityDynamicParamType, baseEntityDynamicParam);
				break;
			case EntityDynamicParamType.None:
				throw new JsonSerializationException($"Unexpected EntityDynamicParamType: {entityDynamicParamType}");
			default:
				throw new JsonSerializationException($"Unexpected EntityDynamicParamType: {entityDynamicParamType}");
			}
		}
		return dictionary;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		throw new NotImplementedException("Unnecessary because CanWrite is false. The type will skip the converter.");
	}
}
