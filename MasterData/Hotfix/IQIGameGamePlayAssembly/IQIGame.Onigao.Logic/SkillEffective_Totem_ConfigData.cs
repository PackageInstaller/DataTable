using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Totem_ConfigData : SkillCustomConfig
{
	[Flags]
	public enum EActiveType
	{
		None = 0,
		RoundEnd = 1,
		Now = 2,
		RoundStart = 4,
		Move = 8
	}

	public bool deadWithSummoner;

	public long range;

	public EActiveType activeType;

	public ETargetRelation targetRelation;

	public string effectName;

	public List<SkillActionNode> actions = new List<SkillActionNode>();

	public int duration;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteBool(deadWithSummoner);
		_buf.WriteLong(range);
		_buf.WriteInt((int)activeType);
		_buf.WriteInt((int)targetRelation);
		_buf.WriteString(effectName);
		_buf.SerializeList(actions);
		_buf.WriteInt(duration);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		deadWithSummoner = _buf.ReadBool();
		range = _buf.ReadLong();
		activeType = (EActiveType)_buf.ReadInt();
		targetRelation = (ETargetRelation)_buf.ReadInt();
		effectName = _buf.ReadString();
		actions = _buf.DeSerializeList<SkillActionNode>();
		duration = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
