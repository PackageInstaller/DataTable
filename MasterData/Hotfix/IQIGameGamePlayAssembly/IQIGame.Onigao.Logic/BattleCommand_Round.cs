using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Round : BaseBattleCommand
{
	public bool isEnd;

	public int roundNum;

	public int realRoundNum;

	public List<int> turnQueue;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_boolean(isEnd);
		_buf.Write_int(roundNum);
		_buf.Write_int(realRoundNum);
		SerializeCustomPODUtil.SerializeListInt(_buf, turnQueue);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		isEnd = _buf.Read_boolean();
		roundNum = _buf.Read_int();
		realRoundNum = _buf.Read_int();
		SerializeCustomPODUtil.DeSerializeListInt(_buf, ref turnQueue);
		OnDeSerialize(_buf);
	}
}
