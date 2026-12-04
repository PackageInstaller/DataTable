using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_UnitDying_ConfigData : SkillCustomConfig
{
	public int relation;

	public int buffTag;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(relation);
		_buf.WriteInt(buffTag);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		relation = _buf.ReadInt();
		buffTag = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
