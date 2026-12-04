using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InstantFireBehaviorGroup : BeanBase
{
	public readonly int Id;

	public readonly List<int> OnCreateList;

	public readonly List<int> OnHitList;

	public readonly List<int> OnRemoveList;

	public const int __ID__ = -295948391;

	public InstantFireBehaviorGroup(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCreateList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			OnCreateList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnHitList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			OnHitList.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnRemoveList = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			OnRemoveList.Add(item3);
		}
	}

	public static InstantFireBehaviorGroup DeserializeInstantFireBehaviorGroup(ByteBuf _buf)
	{
		return new InstantFireBehaviorGroup(_buf);
	}

	public override int GetTypeId()
	{
		return -295948391;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",onCreateList:" + StringUtil.CollectionToString(OnCreateList) + ",onHitList:" + StringUtil.CollectionToString(OnHitList) + ",onRemoveList:" + StringUtil.CollectionToString(OnRemoveList) + ",}";
	}
}
