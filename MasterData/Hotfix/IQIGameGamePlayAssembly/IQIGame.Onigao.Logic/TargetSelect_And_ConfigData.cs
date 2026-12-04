using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_And_ConfigData : SkillCustomConfig
{
	public List<TargetSelectConfig> children = new List<TargetSelectConfig>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeList(children);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		children = _buf.DeSerializeList<TargetSelectConfig>();
		OnDeSerialize(_buf);
	}
}
