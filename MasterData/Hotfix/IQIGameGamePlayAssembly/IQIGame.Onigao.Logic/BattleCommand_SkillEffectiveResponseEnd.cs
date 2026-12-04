using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_SkillEffectiveResponseEnd : BaseBattleCommand
{
	public int responseGuid;

	public SkillEffectiveResponse data;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(responseGuid);
		SerializeCustomPODUtil.SerializeObject(_buf, data);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		responseGuid = _buf.Read_int();
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref data);
		OnDeSerialize(_buf);
	}
}
