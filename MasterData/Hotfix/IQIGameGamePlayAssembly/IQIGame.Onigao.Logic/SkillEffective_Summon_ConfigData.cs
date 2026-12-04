using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Summon_ConfigData : SkillCustomConfig
{
	public class SummonAttrData : ISerializeByteBuf
	{
		public EAttributeType attrType;

		public LFloat attrRate = LFloat.one;

		public int formula;

		public void Serialize(ByteBuf _buf)
		{
			_buf.WriteInt((int)attrType);
			_buf.WriteLong(attrRate._val);
			_buf.WriteInt(formula);
		}

		public void DeSerialize(ByteBuf _buf)
		{
			attrType = (EAttributeType)_buf.ReadInt();
			attrRate = new LFloat(isUseRawVal: true, _buf.ReadLong());
			formula = _buf.ReadInt();
		}
	}

	public int maxCount;

	public int monsterID;

	public int power;

	public int powerType;

	public List<int> attrCorr;

	public long posX;

	public long posY;

	public List<SummonAttrData> specialAttr;

	public bool deadWithSummoner;

	public bool isTotem;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(maxCount);
		_buf.WriteInt(monsterID);
		_buf.WriteInt(power);
		_buf.WriteInt(powerType);
		_buf.SerializeListInt(attrCorr);
		_buf.WriteLong(posX);
		_buf.WriteLong(posY);
		_buf.SerializeList(specialAttr);
		_buf.WriteBool(deadWithSummoner);
		_buf.WriteBool(isTotem);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		maxCount = _buf.ReadInt();
		monsterID = _buf.ReadInt();
		power = _buf.ReadInt();
		powerType = _buf.ReadInt();
		attrCorr = _buf.DeSerializeListInt();
		posX = _buf.ReadLong();
		posY = _buf.ReadLong();
		specialAttr = _buf.DeSerializeList<SummonAttrData>();
		deadWithSummoner = _buf.ReadBool();
		isTotem = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
