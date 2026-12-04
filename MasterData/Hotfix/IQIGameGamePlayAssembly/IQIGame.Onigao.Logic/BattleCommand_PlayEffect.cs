using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_PlayEffect : BaseBattleCommand
{
	public string effectPath;

	public int dummyID;

	public float delay;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_string(effectPath);
		_buf.Write_int(dummyID);
		_buf.Write_float(delay);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		effectPath = _buf.Read_string();
		dummyID = _buf.Read_int();
		delay = _buf.Read_float();
		OnDeSerialize(_buf);
	}
}
