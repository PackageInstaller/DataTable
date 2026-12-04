using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LadderTime : BeanBase
{
	public readonly int ID;

	public readonly int YearID;

	public readonly int SeasonName;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly string TimeTips;

	public readonly List<int> TireScoreGroup;

	public readonly string PrefabName;

	public readonly List<int> RewardShow;

	public readonly List<int> IsTest;

	public readonly string LadderStartTime;

	public readonly string LadderEndTime;

	public readonly int StartImageLocal;

	public readonly int RewardImageLocal;

	public const int __ID__ = -1938806254;

	public LadderTime(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		YearID = _buf.ReadInt();
		SeasonName = _buf.ReadInt();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		TimeTips = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		TireScoreGroup = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			TireScoreGroup.Add(item);
		}
		PrefabName = _buf.ReadString();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		RewardShow = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			RewardShow.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		IsTest = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			IsTest.Add(item3);
		}
		LadderStartTime = _buf.ReadString();
		LadderEndTime = _buf.ReadString();
		StartImageLocal = _buf.ReadInt();
		RewardImageLocal = _buf.ReadInt();
	}

	public static LadderTime DeserializeLadderTime(ByteBuf _buf)
	{
		return new LadderTime(_buf);
	}

	public override int GetTypeId()
	{
		return -1938806254;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",YearID:" + YearID + ",SeasonName:" + SeasonName + ",StartTime:" + StartTime + ",EndTime:" + EndTime + ",TimeTips:" + TimeTips + ",TireScoreGroup:" + StringUtil.CollectionToString(TireScoreGroup) + ",prefabName:" + PrefabName + ",RewardShow:" + StringUtil.CollectionToString(RewardShow) + ",IsTest:" + StringUtil.CollectionToString(IsTest) + ",LadderStartTime:" + LadderStartTime + ",LadderEndTime:" + LadderEndTime + ",StartImageLocal:" + StartImageLocal + ",RewardImageLocal:" + RewardImageLocal + ",}";
	}
}
