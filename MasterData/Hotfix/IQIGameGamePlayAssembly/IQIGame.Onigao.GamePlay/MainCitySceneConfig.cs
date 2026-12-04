using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCitySceneConfig : IModularConfig, ISerializeByteBuf
{
	public IReadOnlyList<MainCityEntityConfig> entityConfigs;

	public Vector3Int defaultBornPoint;

	public BetterList<int, MainCityEntityConfig> entityMap { get; set; }

	public void Init()
	{
		entityMap = new BetterList<int, MainCityEntityConfig>();
		for (int i = 0; i < entityConfigs.Count; i++)
		{
			MainCityEntityConfig mainCityEntityConfig = entityConfigs.get_Item(i);
			if (!entityMap.ContainsKey(mainCityEntityConfig.id))
			{
				entityMap.Add(mainCityEntityConfig.id, mainCityEntityConfig);
			}
		}
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.SerializeList(entityConfigs);
		defaultBornPoint.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		entityConfigs = _buf.DeSerializeList<MainCityEntityConfig>();
		defaultBornPoint = default;
		defaultBornPoint = defaultBornPoint.Deserialize(_buf);
	}
}
