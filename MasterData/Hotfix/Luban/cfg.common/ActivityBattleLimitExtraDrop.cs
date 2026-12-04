using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ActivityBattleLimitExtraDrop : BeanBase
{
	public readonly int Id;

	public readonly int ActivityId;

	public readonly int ModleId;

	public readonly bool IsLocalTime;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly int MaxCount;

	public readonly Dictionary<int, int> Reward;

	public const int __ID__ = -1304875154;

	public ActivityBattleLimitExtraDrop(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActivityId = _buf.ReadInt();
		ModleId = _buf.ReadInt();
		IsLocalTime = _buf.ReadBool();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		MaxCount = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Reward = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Reward.Add(key, value);
		}
	}

	public static ActivityBattleLimitExtraDrop DeserializeActivityBattleLimitExtraDrop(ByteBuf _buf)
	{
		return new ActivityBattleLimitExtraDrop(_buf);
	}

	public override int GetTypeId()
	{
		return -1304875154;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ActivityId:" + ActivityId + ",ModleId:" + ModleId + ",isLocalTime:" + IsLocalTime + ",startTime:" + StartTime + ",endTime:" + EndTime + ",maxCount:" + MaxCount + ",reward:" + StringUtil.CollectionToString(Reward) + ",}";
	}
}
