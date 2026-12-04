using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_BuffChange : BaseBattleCommand
{
	public int triggerType;

	public BuffData buff;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(triggerType);
		SerializeCustomPODUtil.SerializeObject(_buf, buff);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		triggerType = _buf.Read_int();
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref buff);
		OnDeSerialize(_buf);
	}
}
