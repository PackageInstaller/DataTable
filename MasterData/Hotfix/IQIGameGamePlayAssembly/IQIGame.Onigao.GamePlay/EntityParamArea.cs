using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamArea : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int cameraCid;

	public int sceneEffectCid;

	public int bgmAudioCid;

	public override EntityDynamicParamType type => EntityDynamicParamType.Area;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cameraCid);
		_buf.WriteInt(sceneEffectCid);
		_buf.WriteInt(bgmAudioCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cameraCid = _buf.ReadInt();
		sceneEffectCid = _buf.ReadInt();
		bgmAudioCid = _buf.ReadInt();
	}
}
