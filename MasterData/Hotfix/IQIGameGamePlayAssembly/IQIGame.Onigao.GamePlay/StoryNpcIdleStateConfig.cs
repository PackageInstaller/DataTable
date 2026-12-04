using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNpcIdleStateConfig : SerializeCustomConfig
{
	public int npc;

	public string idleName;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(npc);
		_buf.WriteString(idleName);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		npc = _buf.ReadInt();
		idleName = _buf.ReadString();
		OnDeSerialize(_buf);
	}
}
