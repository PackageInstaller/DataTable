using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_HaloStop : BaseBattleCommand
{
	public int parentHaloId;

	public int haloId;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(parentHaloId);
		_buf.Write_int(haloId);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		parentHaloId = _buf.Read_int();
		haloId = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
