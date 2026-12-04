using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_StartPart : BaseBattleCommand
{
	public long partGuid;

	public int skillID;

	public int aiMoveType;

	public bool callByAi;

	public List<int>[] targetGuid;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_long(partGuid);
		_buf.Write_int(skillID);
		_buf.Write_int(aiMoveType);
		_buf.Write_boolean(callByAi);
		_buf.Write_boolean(targetGuid != null);
		if (targetGuid != null)
		{
			_buf.Write_int(targetGuid.Length);
			for (int i = 0; i < targetGuid.Length; i++)
			{
				SerializeCustomPODUtil.SerializeListInt(_buf, targetGuid[i]);
			}
		}
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		partGuid = _buf.Read_long();
		skillID = _buf.Read_int();
		aiMoveType = _buf.Read_int();
		callByAi = _buf.Read_boolean();
		if (_buf.Read_boolean())
		{
			targetGuid = new List<int>[_buf.Read_int()];
			for (int i = 0; i < targetGuid.Length; i++)
			{
				SerializeCustomPODUtil.DeSerializeListInt(_buf, ref targetGuid[i]);
			}
		}
		OnDeSerialize(_buf);
	}
}
