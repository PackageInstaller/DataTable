using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_SkillEffectiveStart : BaseBattleCommand
{
	public long part;

	public int index;

	public int responseGuid;

	public int skillId;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_long(part);
		_buf.Write_int(index);
		_buf.Write_int(responseGuid);
		_buf.Write_int(skillId);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		part = _buf.Read_long();
		index = _buf.Read_int();
		responseGuid = _buf.Read_int();
		skillId = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
