using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_WeaknessBreak_ConfigData : SkillCustomConfig
{
	public ETargetRelation relation;

	public int buffTag;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)relation);
		_buf.WriteInt(buffTag);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		relation = (ETargetRelation)_buf.ReadInt();
		buffTag = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
