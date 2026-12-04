using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_PackageActionCondition_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamBool condition;

	public List<SkillActionNode> trueActions;

	public List<SkillActionNode> falseActions;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(condition);
		_buf.SerializeList(trueActions);
		_buf.SerializeList(falseActions);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		condition = _buf.DeSerializeObject<SkillEffectiveAction_ParamBool>();
		trueActions = _buf.DeSerializeList<SkillActionNode>();
		falseActions = _buf.DeSerializeList<SkillActionNode>();
		OnDeSerialize(_buf);
	}
}
