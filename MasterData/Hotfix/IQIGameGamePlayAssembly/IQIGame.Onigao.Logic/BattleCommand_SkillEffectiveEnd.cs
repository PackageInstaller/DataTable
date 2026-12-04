using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_SkillEffectiveEnd : BaseBattleCommand
{
	public int responseGUID;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(responseGUID);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		responseGUID = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
