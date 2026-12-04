using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Package_ConfigData : SkillCustomConfig
{
	public List<TargetSelect_PackageNode_ConfigData> nodes = new List<TargetSelect_PackageNode_ConfigData>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeList(nodes);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		nodes = _buf.DeSerializeList<TargetSelect_PackageNode_ConfigData>();
		OnDeSerialize(_buf);
	}
}
