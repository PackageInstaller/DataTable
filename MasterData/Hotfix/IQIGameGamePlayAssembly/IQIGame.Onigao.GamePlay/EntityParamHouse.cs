using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamHouse : BaseEntityDynamicParam, ISerializeByteBuf
{
	public HouseWallTransparentMode wallTransparentMode;

	public override EntityDynamicParamType type => EntityDynamicParamType.House;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt((int)wallTransparentMode);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		wallTransparentMode = (HouseWallTransparentMode)_buf.ReadInt();
	}
}
