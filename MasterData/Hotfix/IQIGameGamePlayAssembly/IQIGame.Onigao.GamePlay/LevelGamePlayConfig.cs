using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class LevelGamePlayConfig : IModularConfig, ISerializeByteBuf
{
	public Dictionary<int, LevelServiceConfig> services;

	public LevelEntityConfig[] entityConfigs;

	public IReadOnlyDictionary<string, int> weatherObjPathIDs;

	public IReadOnlyDictionary<int, int> weatherTypes;

	public BetterList<int, LevelEntityConfig> entityMap { get; private set; }

	public void Init()
	{
		entityMap = new BetterList<int, LevelEntityConfig>();
		for (int i = 0; i < entityConfigs.Length; i++)
		{
			LevelEntityConfig levelEntityConfig = entityConfigs[i];
			if (!entityMap.ContainsKey(levelEntityConfig.id))
			{
				entityMap.Add(levelEntityConfig.id, levelEntityConfig);
			}
		}
	}

	public void Serialize(ByteBuf _buf)
	{
		SerializeByteBufUtilExt.SerializeDictInt32LevelServiceConfig(_buf, services);
		_buf.SerializeList(entityConfigs);
		SerializeByteBufUtilExt.SerializeDictStringInt32(_buf, weatherObjPathIDs);
		SerializeByteBufUtilExt.SerializeDictInt32Int32(_buf, weatherTypes);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		services = SerializeByteBufUtilExt.DeserializeDictInt32LevelServiceConfig(_buf);
		entityConfigs = _buf.DeSerializeArray<LevelEntityConfig>();
		weatherObjPathIDs = SerializeByteBufUtilExt.DeserializeDictStringInt32(_buf);
		weatherTypes = SerializeByteBufUtilExt.DeserializeDictInt32Int32(_buf);
	}
}
