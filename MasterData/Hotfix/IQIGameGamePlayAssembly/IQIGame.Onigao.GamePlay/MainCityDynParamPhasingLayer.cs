using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamPhasingLayer : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public int followQuestCid;

	public int customLayer;

	public int customLayerPriority;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.PhasingLayer;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(followQuestCid);
		_buf.WriteInt(customLayer);
		_buf.WriteInt(customLayerPriority);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		followQuestCid = _buf.ReadInt();
		customLayer = _buf.ReadInt();
		customLayerPriority = _buf.ReadInt();
	}
}
