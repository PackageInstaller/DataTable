using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Catapult : BaseBattleCommand
{
	public bool isStart;

	public int index;

	public int target;

	public int respGuid;

	public SkillEffectivePackageResponse resp;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_boolean(isStart);
		_buf.Write_int(index);
		_buf.Write_int(target);
		_buf.Write_int(respGuid);
		SerializeCustomPODUtil.SerializeObject(_buf, resp);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		isStart = _buf.Read_boolean();
		index = _buf.Read_int();
		target = _buf.Read_int();
		respGuid = _buf.Read_int();
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref resp);
		OnDeSerialize(_buf);
	}
}
