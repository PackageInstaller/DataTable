using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Morph : BaseBattleCommand
{
	public string resName;

	public int entityType;

	public bool active;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_string(resName);
		_buf.Write_int(entityType);
		_buf.Write_boolean(active);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		resName = _buf.Read_string();
		entityType = _buf.Read_int();
		active = _buf.Read_boolean();
		OnDeSerialize(_buf);
	}
}
