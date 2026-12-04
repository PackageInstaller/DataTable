using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Pull_ConfigData : SkillCustomConfig
{
	public List<Vector2Data> pullPos = new List<Vector2Data>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeList(pullPos);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		pullPos = _buf.DeSerializeList<Vector2Data>();
		OnDeSerialize(_buf);
	}
}
