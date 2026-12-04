using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamBindEffect : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int effectResId;

	public int bindCid;

	public override EntityDynamicParamType type => EntityDynamicParamType.BindEffect;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(effectResId);
		_buf.WriteInt(bindCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		effectResId = _buf.ReadInt();
		bindCid = _buf.ReadInt();
	}
}
