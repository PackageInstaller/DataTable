using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_CastSkillComplete : BaseBattleCommand
{
	public int skillID;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(skillID);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		skillID = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
