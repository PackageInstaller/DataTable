using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Video : SerializeCustomConfig
{
	public string video;

	public float skipTime;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(video);
		_buf.WriteFloat(skipTime);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		video = _buf.ReadString();
		skipTime = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}
