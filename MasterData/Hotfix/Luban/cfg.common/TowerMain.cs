using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class TowerMain : BeanBase
{
	public readonly int Id;

	public readonly int Model;

	public readonly bool PassPage;

	public readonly int[][] Condition;

	public readonly List<int> OpenCycle;

	public readonly int FunSwitch;

	public readonly int TowerName;

	public readonly string ImageResource;

	public readonly Dictionary<int, int> TFirstCompReward;

	public readonly int RankRuleId;

	public const int __ID__ = 455288831;

	public TowerMain(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Model = _buf.ReadInt();
		PassPage = _buf.ReadBool();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			Condition[i] = array;
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		OpenCycle = new List<int>(num4);
		for (int k = 0; k < num4; k++)
		{
			int item = _buf.ReadInt();
			OpenCycle.Add(item);
		}
		FunSwitch = _buf.ReadInt();
		TowerName = _buf.ReadInt();
		ImageResource = _buf.ReadString();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		TFirstCompReward = new Dictionary<int, int>(num5 * 3 / 2);
		for (int l = 0; l < num5; l++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			TFirstCompReward.Add(key, value);
		}
		RankRuleId = _buf.ReadInt();
	}

	public static TowerMain DeserializeTowerMain(ByteBuf _buf)
	{
		return new TowerMain(_buf);
	}

	public override int GetTypeId()
	{
		return 455288831;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Model:" + Model + ",PassPage:" + PassPage + ",Condition:" + StringUtil.CollectionToString(Condition) + ",OpenCycle:" + StringUtil.CollectionToString(OpenCycle) + ",FunSwitch:" + FunSwitch + ",TowerName:" + TowerName + ",ImageResource:" + ImageResource + ",TFirstCompReward:" + StringUtil.CollectionToString(TFirstCompReward) + ",RankRuleId:" + RankRuleId + ",}";
	}
}
