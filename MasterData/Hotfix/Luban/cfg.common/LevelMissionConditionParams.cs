using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using cfg.Level;

namespace cfg.common;

public sealed class LevelMissionConditionParams : BeanBase
{
	public readonly long ID;

	public readonly EventCondition ConditionType;

	public readonly int NavigationId;

	public readonly List<string> EvnetNameParam;

	public readonly List<int> InitParamA;

	public readonly List<int> InitParamB;

	public readonly List<int> InitParamC;

	public const int __ID__ = 1061548630;

	public LevelMissionConditionParams(ByteBuf _buf)
	{
		ID = _buf.ReadLong();
		ConditionType = (EventCondition)_buf.ReadInt();
		NavigationId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EvnetNameParam = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			EvnetNameParam.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitParamA = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			InitParamA.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitParamB = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			InitParamB.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitParamC = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			InitParamC.Add(item4);
		}
	}

	public static LevelMissionConditionParams DeserializeLevelMissionConditionParams(ByteBuf _buf)
	{
		return new LevelMissionConditionParams(_buf);
	}

	public override int GetTypeId()
	{
		return 1061548630;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",ConditionType:" + ConditionType.ToString() + ",NavigationId:" + NavigationId + ",EvnetNameParam:" + StringUtil.CollectionToString(EvnetNameParam) + ",InitParamA:" + StringUtil.CollectionToString(InitParamA) + ",InitParamB:" + StringUtil.CollectionToString(InitParamB) + ",InitParamC:" + StringUtil.CollectionToString(InitParamC) + ",}";
	}
}
