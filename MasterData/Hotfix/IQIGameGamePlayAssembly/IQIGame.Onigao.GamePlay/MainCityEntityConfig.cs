using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityEntityConfig : ISerializeByteBuf
{
	public int id;

	public int npcCid;

	public bool isActive;

	public bool isObstacleActive;

	public Vector3Int position;

	public Vector3Int initDirEuler;

	public byte interactType;

	public ObstacleInfo obstacle;

	public string behaviourName;

	public string stateMachineName;

	public string behavScriptName;

	public int viewRange;

	public int viewAngle;

	public IReadOnlyDictionary<MainCityEntityDynParamType, BaseMainCityEntityDynParam> paramMap;

	public int mapUIEntityCid;

	public int defaultAnimation;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(id);
		_buf.WriteInt(npcCid);
		_buf.WriteBool(isActive);
		_buf.WriteBool(isObstacleActive);
		position.Serialize(_buf);
		initDirEuler.Serialize(_buf);
		_buf.WriteByte(interactType);
		_buf.SerializeObject(obstacle);
		_buf.WriteString(behaviourName);
		_buf.WriteString(stateMachineName);
		_buf.WriteString(behavScriptName);
		_buf.WriteInt(viewRange);
		_buf.WriteInt(viewAngle);
		SerializeByteBufUtilExt.SerializeDictMainCityEntityDynParamTypeBaseMainCityEntityDynParam(_buf, paramMap);
		_buf.WriteInt(mapUIEntityCid);
		_buf.WriteInt(defaultAnimation);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		id = _buf.ReadInt();
		npcCid = _buf.ReadInt();
		isActive = _buf.ReadBool();
		isObstacleActive = _buf.ReadBool();
		position = default;
		position = position.Deserialize(_buf);
		initDirEuler = default;
		initDirEuler = initDirEuler.Deserialize(_buf);
		interactType = _buf.ReadByte();
		obstacle = _buf.DeSerializeObject<ObstacleInfo>();
		behaviourName = _buf.ReadString();
		stateMachineName = _buf.ReadString();
		behavScriptName = _buf.ReadString();
		viewRange = _buf.ReadInt();
		viewAngle = _buf.ReadInt();
		paramMap = SerializeByteBufUtilExt.DeserializeDictMainCityEntityDynParamTypeBaseMainCityEntityDynParam(_buf);
		mapUIEntityCid = _buf.ReadInt();
		defaultAnimation = _buf.ReadInt();
	}
}
