using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class OpenServerCelebration : BeanBase
{
	public readonly int Id;

	public readonly int ActivityId;

	public readonly int Cardpacket;

	public readonly List<int> Itemlist;

	public readonly Dictionary<int, int> Rewards;

	public readonly int Limit;

	public readonly int TimeType;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly int Name;

	public readonly int StartDay;

	public readonly int DurationDay;

	public const int __ID__ = -366857574;

	public OpenServerCelebration(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActivityId = _buf.ReadInt();
		Cardpacket = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Itemlist = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Itemlist.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Rewards = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Rewards.Add(key, value);
		}
		Limit = _buf.ReadInt();
		TimeType = _buf.ReadInt();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		Name = _buf.ReadInt();
		StartDay = _buf.ReadInt();
		DurationDay = _buf.ReadInt();
	}

	public static OpenServerCelebration DeserializeOpenServerCelebration(ByteBuf _buf)
	{
		return new OpenServerCelebration(_buf);
	}

	public override int GetTypeId()
	{
		return -366857574;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",activityId:" + ActivityId + ",cardpacket:" + Cardpacket + ",itemlist:" + StringUtil.CollectionToString(Itemlist) + ",rewards:" + StringUtil.CollectionToString(Rewards) + ",limit:" + Limit + ",timeType:" + TimeType + ",startTime:" + StartTime + ",endTime:" + EndTime + ",name:" + Name + ",StartDay:" + StartDay + ",DurationDay:" + DurationDay + ",}";
	}
}
