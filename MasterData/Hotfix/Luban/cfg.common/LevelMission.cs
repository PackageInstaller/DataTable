using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LevelMission : BeanBase
{
	public readonly long ID;

	public readonly int GroupId;

	public readonly bool FinishGroup;

	public readonly int? Desc;

	public readonly int? MissionDesc;

	public readonly int Priority;

	public readonly int Depth;

	public readonly bool IsMissionDescHiding;

	public readonly string FlowPath;

	public readonly List<List<long>> SuccessCondition;

	public readonly List<List<long>> FailureCondition;

	public readonly List<int> MissionDropType;

	public readonly List<List<int>> MissionDropNum;

	public readonly int PlayerCoinScoreBase;

	public readonly int MissionInsert;

	public readonly List<int> MissionStateTips;

	public readonly long ConflictType;

	public const int __ID__ = -1672065877;

	public LevelMission(ByteBuf _buf)
	{
		ID = _buf.ReadLong();
		GroupId = _buf.ReadInt();
		FinishGroup = _buf.ReadBool();
		if (_buf.ReadBool())
		{
			Desc = _buf.ReadInt();
		}
		else
		{
			Desc = null;
		}
		if (_buf.ReadBool())
		{
			MissionDesc = _buf.ReadInt();
		}
		else
		{
			MissionDesc = null;
		}
		Priority = _buf.ReadInt();
		Depth = _buf.ReadInt();
		IsMissionDescHiding = _buf.ReadBool();
		FlowPath = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		SuccessCondition = new List<List<long>>(num);
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<long> list = new List<long>(num2);
			for (int j = 0; j < num2; j++)
			{
				long item = _buf.ReadLong();
				list.Add(item);
			}
			SuccessCondition.Add(list);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		FailureCondition = new List<List<long>>(num3);
		for (int k = 0; k < num3; k++)
		{
			int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<long> list2 = new List<long>(num4);
			for (int l = 0; l < num4; l++)
			{
				long item2 = _buf.ReadLong();
				list2.Add(item2);
			}
			FailureCondition.Add(list2);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		MissionDropType = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item3 = _buf.ReadInt();
			MissionDropType.Add(item3);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		MissionDropNum = new List<List<int>>(num6);
		for (int n = 0; n < num6; n++)
		{
			int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list3 = new List<int>(num7);
			for (int num8 = 0; num8 < num7; num8++)
			{
				int item4 = _buf.ReadInt();
				list3.Add(item4);
			}
			MissionDropNum.Add(list3);
		}
		PlayerCoinScoreBase = _buf.ReadInt();
		MissionInsert = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		MissionStateTips = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item5 = _buf.ReadInt();
			MissionStateTips.Add(item5);
		}
		ConflictType = _buf.ReadLong();
	}

	public static LevelMission DeserializeLevelMission(ByteBuf _buf)
	{
		return new LevelMission(_buf);
	}

	public override int GetTypeId()
	{
		return -1672065877;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",GroupId:" + GroupId + ",finishGroup:" + FinishGroup + ",desc:" + Desc + ",MissionDesc:" + MissionDesc + ",Priority:" + Priority + ",Depth:" + Depth + ",IsMissionDescHiding:" + IsMissionDescHiding + ",flowPath:" + FlowPath + ",SuccessCondition:" + StringUtil.CollectionToString(SuccessCondition) + ",FailureCondition:" + StringUtil.CollectionToString(FailureCondition) + ",MissionDropType:" + StringUtil.CollectionToString(MissionDropType) + ",MissionDropNum:" + StringUtil.CollectionToString(MissionDropNum) + ",PlayerCoinScoreBase:" + PlayerCoinScoreBase + ",MissionInsert:" + MissionInsert + ",MissionStateTips:" + StringUtil.CollectionToString(MissionStateTips) + ",ConflictType:" + ConflictType + ",}";
	}
}
