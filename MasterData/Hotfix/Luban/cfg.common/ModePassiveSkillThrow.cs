using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ModePassiveSkillThrow : BeanBase
{
	public readonly int ID;

	public readonly int BDModeID;

	public readonly int TriggerSeq;

	public readonly int BDFirst;

	public readonly List<int> BDGroupGrade1;

	public readonly List<int> Weight1;

	public readonly int BDSecond;

	public readonly List<int> BDGroupGrade2;

	public readonly List<int> Weight2;

	public const int __ID__ = -238186922;

	public ModePassiveSkillThrow(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		BDModeID = _buf.ReadInt();
		TriggerSeq = _buf.ReadInt();
		BDFirst = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BDGroupGrade1 = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			BDGroupGrade1.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Weight1 = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			Weight1.Add(item2);
		}
		BDSecond = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		BDGroupGrade2 = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			BDGroupGrade2.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Weight2 = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			Weight2.Add(item4);
		}
	}

	public static ModePassiveSkillThrow DeserializeModePassiveSkillThrow(ByteBuf _buf)
	{
		return new ModePassiveSkillThrow(_buf);
	}

	public override int GetTypeId()
	{
		return -238186922;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",BDModeID:" + BDModeID + ",TriggerSeq:" + TriggerSeq + ",BDFirst:" + BDFirst + ",BDGroupGrade1:" + StringUtil.CollectionToString(BDGroupGrade1) + ",Weight1:" + StringUtil.CollectionToString(Weight1) + ",BDSecond:" + BDSecond + ",BDGroupGrade2:" + StringUtil.CollectionToString(BDGroupGrade2) + ",Weight2:" + StringUtil.CollectionToString(Weight2) + ",}";
	}
}
