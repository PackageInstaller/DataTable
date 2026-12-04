using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamShowCondition : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public int generalShowCondition;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.ShowCondition;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(generalShowCondition);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		generalShowCondition = _buf.ReadInt();
	}
}
