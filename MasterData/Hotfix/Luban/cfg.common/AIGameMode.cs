using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AIGameMode : BeanBase
{
	public readonly int Id;

	public readonly string BotMainThree;

	public readonly string FirstPriorityTargetSubTree;

	public readonly string TargetSubTree;

	public readonly string InvestigateSubTree;

	public readonly List<int> TestAiList;

	public readonly List<int> TestAiListGroup2;

	public readonly bool WithoutRandom;

	public readonly Dictionary<int, int> HateScoreMap;

	public const int __ID__ = -795502368;

	public AIGameMode(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		BotMainThree = _buf.ReadString();
		FirstPriorityTargetSubTree = _buf.ReadString();
		TargetSubTree = _buf.ReadString();
		InvestigateSubTree = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		TestAiList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			TestAiList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		TestAiListGroup2 = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			TestAiListGroup2.Add(item2);
		}
		WithoutRandom = _buf.ReadBool();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		HateScoreMap = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			HateScoreMap.Add(key, value);
		}
	}

	public static AIGameMode DeserializeAIGameMode(ByteBuf _buf)
	{
		return new AIGameMode(_buf);
	}

	public override int GetTypeId()
	{
		return -795502368;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",BotMainThree:" + BotMainThree + ",FirstPriorityTargetSubTree:" + FirstPriorityTargetSubTree + ",TargetSubTree:" + TargetSubTree + ",InvestigateSubTree:" + InvestigateSubTree + ",TestAiList:" + StringUtil.CollectionToString(TestAiList) + ",TestAiListGroup2:" + StringUtil.CollectionToString(TestAiListGroup2) + ",WithoutRandom:" + WithoutRandom + ",HateScoreMap:" + StringUtil.CollectionToString(HateScoreMap) + ",}";
	}
}
