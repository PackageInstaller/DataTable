using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Impact_ConfigData : SkillCustomConfig
{
	public long maxLength;

	public long speed;

	public int checkNum;

	public int targetRelation;

	public List<SkillActionNode> actions = new List<SkillActionNode>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(maxLength);
		_buf.WriteLong(speed);
		_buf.WriteInt(checkNum);
		_buf.WriteInt(targetRelation);
		_buf.SerializeList(actions);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		maxLength = _buf.ReadLong();
		speed = _buf.ReadLong();
		checkNum = _buf.ReadInt();
		targetRelation = _buf.ReadInt();
		actions = _buf.DeSerializeList<SkillActionNode>();
		OnDeSerialize(_buf);
	}
}
