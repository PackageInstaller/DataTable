using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamLedgeData : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int jumpDistance;

	public int jumpHeight;

	public override EntityDynamicParamType type => EntityDynamicParamType.Ledge;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(jumpDistance);
		_buf.WriteInt(jumpHeight);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		jumpDistance = _buf.ReadInt();
		jumpHeight = _buf.ReadInt();
	}
}
