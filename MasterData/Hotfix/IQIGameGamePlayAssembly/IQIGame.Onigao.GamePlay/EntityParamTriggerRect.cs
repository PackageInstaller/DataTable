using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamTriggerRect : BaseEntityDynamicParam, ISerializeByteBuf
{
	public bool isRotatable;

	public bool isPhysicNavTrigger;

	public RectInt rect;

	public int halfHeight;

	public override EntityDynamicParamType type => EntityDynamicParamType.TriggerRect;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isRotatable);
		_buf.WriteBool(isPhysicNavTrigger);
		rect.Serialize(_buf);
		_buf.WriteInt(halfHeight);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isRotatable = _buf.ReadBool();
		isPhysicNavTrigger = _buf.ReadBool();
		rect = default;
		rect = rect.Deserialize(_buf);
		halfHeight = _buf.ReadInt();
	}
}
