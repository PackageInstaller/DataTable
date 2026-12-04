using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LevelProgress : BeanBase
{
	public readonly int Id;

	public readonly List<int> InitParamA;

	public readonly int InitParamB;

	public readonly List<int> InitParamC;

	public readonly List<int> InitParamD;

	public readonly List<int> InitParamE;

	public readonly int ActionType;

	public readonly List<int> ActionParamA;

	public readonly List<int> ActionParamB;

	public readonly List<int> ActionParamC;

	public readonly List<int> ActionParamD;

	public const int __ID__ = -88712466;

	public LevelProgress(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		InitParamA = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			InitParamA.Add(item);
		}
		InitParamB = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitParamC = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			InitParamC.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitParamD = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			InitParamD.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitParamE = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			InitParamE.Add(item4);
		}
		ActionType = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamA = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			ActionParamA.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamB = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			ActionParamB.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamC = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			ActionParamC.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActionParamD = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			ActionParamD.Add(item8);
		}
	}

	public static LevelProgress DeserializeLevelProgress(ByteBuf _buf)
	{
		return new LevelProgress(_buf);
	}

	public override int GetTypeId()
	{
		return -88712466;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",InitParamA:" + StringUtil.CollectionToString(InitParamA) + ",InitParamB:" + InitParamB + ",InitParamC:" + StringUtil.CollectionToString(InitParamC) + ",InitParamD:" + StringUtil.CollectionToString(InitParamD) + ",InitParamE:" + StringUtil.CollectionToString(InitParamE) + ",actionType:" + ActionType + ",actionParamA:" + StringUtil.CollectionToString(ActionParamA) + ",actionParamB:" + StringUtil.CollectionToString(ActionParamB) + ",actionParamC:" + StringUtil.CollectionToString(ActionParamC) + ",actionParamD:" + StringUtil.CollectionToString(ActionParamD) + ",}";
	}
}
