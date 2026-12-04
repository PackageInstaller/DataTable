using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamService : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public IReadOnlyList<MainCityServiceConfig> services;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.Service;

	public void Serialize(ByteBuf _buf)
	{
		_buf.SerializeList(services);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		services = _buf.DeSerializeList<MainCityServiceConfig>();
	}
}
