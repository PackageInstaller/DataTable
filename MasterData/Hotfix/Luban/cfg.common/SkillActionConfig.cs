using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SkillActionConfig : BeanBase
{
	public readonly int Id;

	public readonly int ActionType;

	public readonly List<int> ActionParamA;

	public readonly List<int> ActionParamB;

	public readonly List<int> ActionParamC;

	public readonly List<int> ActionParamD;

	public readonly List<string> ActionParamE;

	public const int __ID__ = -541089626;

	public SkillActionConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActionType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamA = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ActionParamA.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamB = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			ActionParamB.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamC = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			ActionParamC.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamD = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			ActionParamD.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamE = new List<string>(num5);
		for (int m = 0; m < num5; m++)
		{
			string item5 = _buf.ReadString();
			ActionParamE.Add(item5);
		}
	}

	public static SkillActionConfig DeserializeSkillActionConfig(ByteBuf _buf)
	{
		return new SkillActionConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -541089626;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",actionType:" + ActionType + ",actionParamA:" + StringUtil.CollectionToString(ActionParamA) + ",actionParamB:" + StringUtil.CollectionToString(ActionParamB) + ",actionParamC:" + StringUtil.CollectionToString(ActionParamC) + ",actionParamD:" + StringUtil.CollectionToString(ActionParamD) + ",actionParamE:" + StringUtil.CollectionToString(ActionParamE) + ",}";
	}
}
