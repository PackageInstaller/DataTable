using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class LevelEntityConfig : ISerializeByteBuf
{
	public int id;

	public int entityCid;

	public int infoCid;

	public bool isActive;

	public bool isObstacleActive;

	public Vector3Int position;

	public Vector3Int initDirEuler;

	public IReadOnlyList<ushort> tags;

	public byte interactType;

	public ObstacleInfo obstacle;

	public IReadOnlyDictionary<string, int> serviceDynamicParam;

	public IReadOnlyList<int> services;

	public IReadOnlyList<int> executionCounts;

	public string behaviourName;

	public string stateMachineName;

	public string behavScriptName;

	public int viewRange;

	public int viewAngle;

	public IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> paramMap;

	public bool isNonpersistent;

	public bool ignoreNavAdjust;

	public int initShowCondition;

	public bool dontFreezeOnOutOfView;

	public int mapUIEntityCid;

	public int defaultAnimation;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(id);
		_buf.WriteInt(entityCid);
		_buf.WriteInt(infoCid);
		_buf.WriteBool(isActive);
		_buf.WriteBool(isObstacleActive);
		position.Serialize(_buf);
		initDirEuler.Serialize(_buf);
		_buf.SerializeListUshort(tags);
		_buf.WriteByte(interactType);
		_buf.SerializeObject(obstacle);
		SerializeByteBufUtilExt.SerializeDictStringInt32(_buf, serviceDynamicParam);
		_buf.SerializeListInt(services);
		_buf.SerializeListInt(executionCounts);
		_buf.WriteString(behaviourName);
		_buf.WriteString(stateMachineName);
		_buf.WriteString(behavScriptName);
		_buf.WriteInt(viewRange);
		_buf.WriteInt(viewAngle);
		SerializeByteBufUtilExt.SerializeDictEntityDynamicParamTypeBaseEntityDynamicParam(_buf, paramMap);
		_buf.WriteBool(isNonpersistent);
		_buf.WriteBool(ignoreNavAdjust);
		_buf.WriteInt(initShowCondition);
		_buf.WriteBool(dontFreezeOnOutOfView);
		_buf.WriteInt(mapUIEntityCid);
		_buf.WriteInt(defaultAnimation);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		id = _buf.ReadInt();
		entityCid = _buf.ReadInt();
		infoCid = _buf.ReadInt();
		isActive = _buf.ReadBool();
		isObstacleActive = _buf.ReadBool();
		position = default;
		position = position.Deserialize(_buf);
		initDirEuler = default;
		initDirEuler = initDirEuler.Deserialize(_buf);
		tags = _buf.DeSerializeListUshort();
		interactType = _buf.ReadByte();
		obstacle = _buf.DeSerializeObject<ObstacleInfo>();
		serviceDynamicParam = SerializeByteBufUtilExt.DeserializeDictStringInt32(_buf);
		services = _buf.DeSerializeListInt();
		executionCounts = _buf.DeSerializeListInt();
		behaviourName = _buf.ReadString();
		stateMachineName = _buf.ReadString();
		behavScriptName = _buf.ReadString();
		viewRange = _buf.ReadInt();
		viewAngle = _buf.ReadInt();
		paramMap = SerializeByteBufUtilExt.DeserializeDictEntityDynamicParamTypeBaseEntityDynamicParam(_buf);
		isNonpersistent = _buf.ReadBool();
		ignoreNavAdjust = _buf.ReadBool();
		initShowCondition = _buf.ReadInt();
		dontFreezeOnOutOfView = _buf.ReadBool();
		mapUIEntityCid = _buf.ReadInt();
		defaultAnimation = _buf.ReadInt();
	}
}
