using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamCheckPoint : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public bool isActive;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.CheckPoint;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isActive);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isActive = _buf.ReadBool();
	}
}
