using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamCustomGroundInfo : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public int groundCid;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.CustomGroundInfo;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(groundCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		groundCid = _buf.ReadInt();
	}
}
