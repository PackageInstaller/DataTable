using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamMapRoom : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public int roomId;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.MapRoom;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(roomId);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		roomId = _buf.ReadInt();
	}
}
