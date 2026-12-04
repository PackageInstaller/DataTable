using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_PosChange : BaseBattleCommand
{
	public UpdateVector2 pos;

	public UpdateVector2 forward;

	public List<UpdateVector2> path = new List<UpdateVector2>();

	public int uniGuid;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		SerializeCustomPODUtil.SerializeObject(_buf, pos);
		SerializeCustomPODUtil.SerializeObject(_buf, forward);
		SerializeCustomPODUtil.SerializeList(_buf, path);
		_buf.Write_int(uniGuid);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref pos);
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref forward);
		SerializeCustomPODUtil.DeSerializeList(_buf, ref path);
		uniGuid = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
