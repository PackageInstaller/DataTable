using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ActivityTask : BeanBase
{
	public readonly int Id;

	public readonly int Prefix;

	public readonly int Postfix;

	public readonly int Content;

	public readonly int SkipId;

	public readonly int[][] UnlockCondition;

	public readonly int[][] CompleteCondition;

	public readonly Dictionary<int, int> Rewards;

	public readonly int Order;

	public readonly int Navigate;

	public readonly int Taskexplain;

	public readonly List<int> ObtainId;

	public readonly int ListNgate;

	public readonly int[][] MRewardShow;

	public readonly bool IfHint;

	public readonly bool Ifshow;

	public readonly List<int> RelatedTag;

	public readonly bool Takedown;

	public const int __ID__ = 1903134839;

	public ActivityTask(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Prefix = _buf.ReadInt();
		Postfix = _buf.ReadInt();
		Content = _buf.ReadInt();
		SkipId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		UnlockCondition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			UnlockCondition[i] = array;
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		CompleteCondition = new int[num4][];
		for (int k = 0; k < num4; k++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num5];
			for (int l = 0; l < num5; l++)
			{
				int num6 = _buf.ReadInt();
				array2[l] = num6;
			}
			CompleteCondition[k] = array2;
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		Rewards = new Dictionary<int, int>(num7 * 3 / 2);
		for (int m = 0; m < num7; m++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Rewards.Add(key, value);
		}
		Order = _buf.ReadInt();
		Navigate = _buf.ReadInt();
		Taskexplain = _buf.ReadInt();
		int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
		ObtainId = new List<int>(num8);
		for (int n = 0; n < num8; n++)
		{
			int item = _buf.ReadInt();
			ObtainId.Add(item);
		}
		ListNgate = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		MRewardShow = new int[num9][];
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array3 = new int[num11];
			for (int num12 = 0; num12 < num11; num12++)
			{
				int num13 = _buf.ReadInt();
				array3[num12] = num13;
			}
			MRewardShow[num10] = array3;
		}
		IfHint = _buf.ReadBool();
		Ifshow = _buf.ReadBool();
		int num14 = Math.Min(_buf.ReadSize(), _buf.Size);
		RelatedTag = new List<int>(num14);
		for (int num15 = 0; num15 < num14; num15++)
		{
			int item2 = _buf.ReadInt();
			RelatedTag.Add(item2);
		}
		Takedown = _buf.ReadBool();
	}

	public static ActivityTask DeserializeActivityTask(ByteBuf _buf)
	{
		return new ActivityTask(_buf);
	}

	public override int GetTypeId()
	{
		return 1903134839;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Prefix:" + Prefix + ",Postfix:" + Postfix + ",content:" + Content + ",skipId:" + SkipId + ",unlockCondition:" + StringUtil.CollectionToString(UnlockCondition) + ",completeCondition:" + StringUtil.CollectionToString(CompleteCondition) + ",rewards:" + StringUtil.CollectionToString(Rewards) + ",Order:" + Order + ",Navigate:" + Navigate + ",Taskexplain:" + Taskexplain + ",obtainId:" + StringUtil.CollectionToString(ObtainId) + ",ListNgate:" + ListNgate + ",MRewardShow:" + StringUtil.CollectionToString(MRewardShow) + ",IfHint:" + IfHint + ",Ifshow:" + Ifshow + ",relatedTag:" + StringUtil.CollectionToString(RelatedTag) + ",Takedown:" + Takedown + ",}";
	}
}
