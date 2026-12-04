using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_HaloRotate : BaseBattleCommand
{
	public int haloId;

	public long targetAngle;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(haloId);
		_buf.Write_long(targetAngle);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		haloId = _buf.Read_int();
		targetAngle = _buf.Read_long();
		OnDeSerialize(_buf);
	}
}
