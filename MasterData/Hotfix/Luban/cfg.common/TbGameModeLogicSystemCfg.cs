using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class TbGameModeLogicSystemCfg : BeanBase
{
	public readonly int Id;

	public readonly string Note;

	public readonly List<int> ApplyMode;

	public readonly int LifeTime;

	public readonly bool UseAdditionalParams;

	public readonly int UseAdditionalParamsMode;

	public readonly List<int> EventParamA;

	public readonly string StrEventParamA;

	public readonly List<int> EventParamB;

	public readonly string StrEventParamB;

	public readonly List<int> EventParamC;

	public readonly string StrEventParamC;

	public readonly List<int> EventParamD;

	public readonly string StrEventParamD;

	public readonly List<int> EventParamE;

	public const int __ID__ = 1475493085;

	public TbGameModeLogicSystemCfg(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Note = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ApplyMode = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ApplyMode.Add(item);
		}
		LifeTime = _buf.ReadInt();
		UseAdditionalParams = _buf.ReadBool();
		UseAdditionalParamsMode = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamA = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			EventParamA.Add(item2);
		}
		StrEventParamA = _buf.ReadString();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamB = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			EventParamB.Add(item3);
		}
		StrEventParamB = _buf.ReadString();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamC = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			EventParamC.Add(item4);
		}
		StrEventParamC = _buf.ReadString();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamD = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			EventParamD.Add(item5);
		}
		StrEventParamD = _buf.ReadString();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamE = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			EventParamE.Add(item6);
		}
	}

	public static TbGameModeLogicSystemCfg DeserializeTbGameModeLogicSystemCfg(ByteBuf _buf)
	{
		return new TbGameModeLogicSystemCfg(_buf);
	}

	public override int GetTypeId()
	{
		return 1475493085;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Note:" + Note + ",ApplyMode:" + StringUtil.CollectionToString(ApplyMode) + ",LifeTime:" + LifeTime + ",useAdditionalParams:" + UseAdditionalParams + ",useAdditionalParamsMode:" + UseAdditionalParamsMode + ",eventParamA:" + StringUtil.CollectionToString(EventParamA) + ",strEventParamA:" + StrEventParamA + ",eventParamB:" + StringUtil.CollectionToString(EventParamB) + ",strEventParamB:" + StrEventParamB + ",eventParamC:" + StringUtil.CollectionToString(EventParamC) + ",strEventParamC:" + StrEventParamC + ",eventParamD:" + StringUtil.CollectionToString(EventParamD) + ",strEventParamD:" + StrEventParamD + ",eventParamE:" + StringUtil.CollectionToString(EventParamE) + ",}";
	}
}
