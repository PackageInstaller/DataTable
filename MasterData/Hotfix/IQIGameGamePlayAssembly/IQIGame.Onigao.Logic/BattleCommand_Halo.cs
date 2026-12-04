using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Halo : BaseBattleCommand
{
	public int parentHaloId;

	public int haloId;

	public int targetRelation;

	public int targetBuffId;

	public int sourceBuffGuid;

	public int shapeType;

	public long param1;

	public long param2;

	public long param3;

	public long param4;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(parentHaloId);
		_buf.Write_int(haloId);
		_buf.Write_int(targetRelation);
		_buf.Write_int(targetBuffId);
		_buf.Write_int(sourceBuffGuid);
		_buf.Write_int(shapeType);
		_buf.Write_long(param1);
		_buf.Write_long(param2);
		_buf.Write_long(param3);
		_buf.Write_long(param4);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		parentHaloId = _buf.Read_int();
		haloId = _buf.Read_int();
		targetRelation = _buf.Read_int();
		targetBuffId = _buf.Read_int();
		sourceBuffGuid = _buf.Read_int();
		shapeType = _buf.Read_int();
		param1 = _buf.Read_long();
		param2 = _buf.Read_long();
		param3 = _buf.Read_long();
		param4 = _buf.Read_long();
		OnDeSerialize(_buf);
	}
}
