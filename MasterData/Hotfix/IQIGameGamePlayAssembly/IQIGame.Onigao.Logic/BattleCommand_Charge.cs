using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Charge : BaseBattleCommand
{
	public int duration;

	public int castSkillID;

	public UpdateVector2 pos;

	public UpdateVector2 aspect;

	public int curSkill;

	public string chargePrefab;

	public byte[] targetSelectConfig;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(duration);
		_buf.Write_int(castSkillID);
		SerializeCustomPODUtil.SerializeObject(_buf, pos);
		SerializeCustomPODUtil.SerializeObject(_buf, aspect);
		_buf.Write_int(curSkill);
		_buf.Write_string(chargePrefab);
		_buf.Write_bytes(targetSelectConfig);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		duration = _buf.Read_int();
		castSkillID = _buf.Read_int();
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref pos);
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref aspect);
		curSkill = _buf.Read_int();
		chargePrefab = _buf.Read_string();
		targetSelectConfig = _buf.Read_bytes();
		OnDeSerialize(_buf);
	}
}
