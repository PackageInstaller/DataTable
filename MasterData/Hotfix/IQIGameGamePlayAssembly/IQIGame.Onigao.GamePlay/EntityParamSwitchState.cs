using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamSwitchState : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int stateCid;

	public override EntityDynamicParamType type => EntityDynamicParamType.EntitySwitchState;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(stateCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		stateCid = _buf.ReadInt();
	}
}
