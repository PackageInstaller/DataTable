using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InstantFireBullet : BeanBase
{
	public readonly int Id;

	public readonly List<int> BulletTags;

	public readonly int BehaviorGroupId;

	public const int __ID__ = 1645455926;

	public InstantFireBullet(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BulletTags = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			BulletTags.Add(item);
		}
		BehaviorGroupId = _buf.ReadInt();
	}

	public static InstantFireBullet DeserializeInstantFireBullet(ByteBuf _buf)
	{
		return new InstantFireBullet(_buf);
	}

	public override int GetTypeId()
	{
		return 1645455926;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",bulletTags:" + StringUtil.CollectionToString(BulletTags) + ",behaviorGroupId:" + BehaviorGroupId + ",}";
	}
}
