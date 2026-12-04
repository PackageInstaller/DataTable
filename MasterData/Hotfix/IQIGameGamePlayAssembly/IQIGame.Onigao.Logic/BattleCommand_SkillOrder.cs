using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_SkillOrder : BaseBattleCommand
{
	public List<int> skillOrder;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		SerializeCustomPODUtil.SerializeListInt(_buf, skillOrder);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		SerializeCustomPODUtil.DeSerializeListInt(_buf, ref skillOrder);
		OnDeSerialize(_buf);
	}
}
