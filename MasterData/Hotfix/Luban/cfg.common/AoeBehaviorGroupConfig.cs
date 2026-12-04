using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AoeBehaviorGroupConfig : BeanBase
{
	public readonly int Id;

	public readonly string Note;

	public readonly List<int> CheckRangeList;

	public readonly List<int> OnAoeTweenList;

	public readonly List<int> BenchMarkBehaviorList;

	public const int __ID__ = -1306947333;

	public AoeBehaviorGroupConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Note = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		CheckRangeList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			CheckRangeList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnAoeTweenList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			OnAoeTweenList.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		BenchMarkBehaviorList = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			BenchMarkBehaviorList.Add(item3);
		}
	}

	public static AoeBehaviorGroupConfig DeserializeAoeBehaviorGroupConfig(ByteBuf _buf)
	{
		return new AoeBehaviorGroupConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1306947333;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",note:" + Note + ",checkRangeList:" + StringUtil.CollectionToString(CheckRangeList) + ",onAoeTweenList:" + StringUtil.CollectionToString(OnAoeTweenList) + ",benchMarkBehaviorList:" + StringUtil.CollectionToString(BenchMarkBehaviorList) + ",}";
	}
}
