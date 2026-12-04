using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class BulletBehaviorGroup : BeanBase
{
	public readonly int Id;

	public readonly List<int> OnBulletTweenList;

	public readonly List<int> OnCheckHitList;

	public readonly List<int> BenchMarkBehaviorList;

	public const int __ID__ = 1600571592;

	public BulletBehaviorGroup(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		OnBulletTweenList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			OnBulletTweenList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCheckHitList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			OnCheckHitList.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		BenchMarkBehaviorList = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			BenchMarkBehaviorList.Add(item3);
		}
	}

	public static BulletBehaviorGroup DeserializeBulletBehaviorGroup(ByteBuf _buf)
	{
		return new BulletBehaviorGroup(_buf);
	}

	public override int GetTypeId()
	{
		return 1600571592;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",onBulletTweenList:" + StringUtil.CollectionToString(OnBulletTweenList) + ",onCheckHitList:" + StringUtil.CollectionToString(OnCheckHitList) + ",benchMarkBehaviorList:" + StringUtil.CollectionToString(BenchMarkBehaviorList) + ",}";
	}
}
