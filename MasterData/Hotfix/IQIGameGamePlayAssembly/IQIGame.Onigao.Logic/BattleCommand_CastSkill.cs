using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_CastSkill : BaseBattleCommand
{
	public int skillID;

	public UpdateVector2 realPos;

	public UpdateVector2 targetPos;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(skillID);
		SerializeCustomPODUtil.SerializeObject(_buf, realPos);
		SerializeCustomPODUtil.SerializeObject(_buf, targetPos);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		skillID = _buf.Read_int();
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref realPos);
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref targetPos);
		OnDeSerialize(_buf);
	}
}
