using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_SkillEffectiveResponseStart : BaseBattleCommand
{
	public int targetID;

	public int responseGuid;

	public long part;

	public SkillEffectiveResponse data;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(targetID);
		_buf.Write_int(responseGuid);
		_buf.Write_long(part);
		SerializeCustomPODUtil.SerializeObject(_buf, data);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		targetID = _buf.Read_int();
		responseGuid = _buf.Read_int();
		part = _buf.Read_long();
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref data);
		OnDeSerialize(_buf);
	}
}
