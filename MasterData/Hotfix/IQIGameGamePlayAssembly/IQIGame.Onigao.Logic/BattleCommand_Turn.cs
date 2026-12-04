using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Turn : BaseBattleCommand
{
	public bool isEnd;

	public List<int> turnQueue;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_boolean(isEnd);
		SerializeCustomPODUtil.SerializeListInt(_buf, turnQueue);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		isEnd = _buf.Read_boolean();
		SerializeCustomPODUtil.DeSerializeListInt(_buf, ref turnQueue);
		OnDeSerialize(_buf);
	}
}
