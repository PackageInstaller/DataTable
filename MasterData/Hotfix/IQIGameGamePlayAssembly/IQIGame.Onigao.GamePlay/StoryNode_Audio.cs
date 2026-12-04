using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Audio : SerializeCustomConfig
{
	public int audio;

	public bool stop;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(audio);
		_buf.WriteBool(stop);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		audio = _buf.ReadInt();
		stop = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
