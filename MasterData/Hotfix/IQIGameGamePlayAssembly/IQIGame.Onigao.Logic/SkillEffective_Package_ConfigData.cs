using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Package_ConfigData : SkillCustomConfig
{
	public List<SkillActionNode> actions = new List<SkillActionNode>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeList(actions);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		actions = _buf.DeSerializeList<SkillActionNode>();
		OnDeSerialize(_buf);
	}
}
