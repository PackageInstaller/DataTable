using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class FavorabilityConditionConfig : NodeCustomConfig, ISerializeByteBuf
{
	public int minFavorability;

	public int maxFavorability;

	public new void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(minFavorability);
		_buf.WriteInt(maxFavorability);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		minFavorability = _buf.ReadInt();
		maxFavorability = _buf.ReadInt();
	}
}
