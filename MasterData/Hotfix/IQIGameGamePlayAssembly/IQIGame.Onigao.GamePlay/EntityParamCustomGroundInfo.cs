using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamCustomGroundInfo : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int groundCid;

	public override EntityDynamicParamType type => EntityDynamicParamType.CustomGroundInfo;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(groundCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		groundCid = _buf.ReadInt();
	}
}
