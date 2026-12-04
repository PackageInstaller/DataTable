using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamAudio : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int defaultAudioCid;

	public override EntityDynamicParamType type => EntityDynamicParamType.Audio;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(defaultAudioCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		defaultAudioCid = _buf.ReadInt();
	}
}
