using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SelfAddBuff_ConfigData : SkillCustomConfig
{
	public int buffID;

	public int tag;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(buffID);
		_buf.WriteInt(tag);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		buffID = _buf.ReadInt();
		tag = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
