using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamPushEntity : BaseEntityDynamicParam, ISerializeByteBuf
{
	public string pushMeshConfig;

	public override EntityDynamicParamType type => EntityDynamicParamType.PushEntity;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteString(pushMeshConfig);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		pushMeshConfig = _buf.ReadString();
	}
}
