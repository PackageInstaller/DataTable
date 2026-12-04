using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Catapult_ConfigData : SkillCustomConfig
{
	public long range;

	public int maxCount;

	public bool reSelected;

	public ETargetRelation targetRelation;

	public List<SkillActionNode> actions = new List<SkillActionNode>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(range);
		_buf.WriteInt(maxCount);
		_buf.WriteBool(reSelected);
		_buf.WriteInt((int)targetRelation);
		_buf.SerializeList(actions);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		range = _buf.ReadLong();
		maxCount = _buf.ReadInt();
		reSelected = _buf.ReadBool();
		targetRelation = (ETargetRelation)_buf.ReadInt();
		actions = _buf.DeSerializeList<SkillActionNode>();
		OnDeSerialize(_buf);
	}
}
