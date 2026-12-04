using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_AddSkill : BaseBattleCommand
{
	public int skillID;

	public bool add;

	public int lv;

	public int baseSkill;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(skillID);
		_buf.Write_boolean(add);
		_buf.Write_int(lv);
		_buf.Write_int(baseSkill);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		skillID = _buf.Read_int();
		add = _buf.Read_boolean();
		lv = _buf.Read_int();
		baseSkill = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
