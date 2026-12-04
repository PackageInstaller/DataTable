using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_ObstructEnable : BaseBattleCommand
{
	public bool enable;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_boolean(enable);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		enable = _buf.Read_boolean();
		OnDeSerialize(_buf);
	}
}
