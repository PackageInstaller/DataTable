using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_UnitDie_ConfigData : SkillCustomConfig
{
	public int relation;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(relation);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		relation = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
