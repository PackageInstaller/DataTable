using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class TrigParamEndBattle : BaseServiceTriggerConfig, ISerializeByteBuf
{
	public int successTeam;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(successTeam);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		successTeam = _buf.ReadInt();
	}
}
