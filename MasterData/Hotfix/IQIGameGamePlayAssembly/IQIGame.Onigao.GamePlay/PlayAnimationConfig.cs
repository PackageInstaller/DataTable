using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class PlayAnimationConfig : NodeCustomConfig, ISerializeByteBuf
{
	public string animationName;

	public float duration;

	public new void Serialize(ByteBuf _buf)
	{
		_buf.WriteString(animationName);
		_buf.WriteFloat(duration);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		animationName = _buf.ReadString();
		duration = _buf.ReadFloat();
	}
}
