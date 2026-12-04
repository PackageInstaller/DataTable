using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_SkillExecute : BaseBattleCommand
{
	public int skillID;

	public int executeCount;

	public bool isTrigger;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(skillID);
		_buf.Write_int(executeCount);
		_buf.Write_boolean(isTrigger);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		skillID = _buf.Read_int();
		executeCount = _buf.Read_int();
		isTrigger = _buf.Read_boolean();
		OnDeSerialize(_buf);
	}
}
