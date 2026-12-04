using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ActivityTaskGroup : BeanBase
{
	public readonly int Id;

	public readonly int ActivityId;

	public readonly int OpenType;

	public readonly List<int> Params;

	public readonly int RefreshType;

	public readonly int MailId;

	public readonly int Showtype;

	public readonly List<int> TaskIdList;

	public const int __ID__ = -30134200;

	public ActivityTaskGroup(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActivityId = _buf.ReadInt();
		OpenType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Params = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Params.Add(item);
		}
		RefreshType = _buf.ReadInt();
		MailId = _buf.ReadInt();
		Showtype = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		TaskIdList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			TaskIdList.Add(item2);
		}
	}

	public static ActivityTaskGroup DeserializeActivityTaskGroup(ByteBuf _buf)
	{
		return new ActivityTaskGroup(_buf);
	}

	public override int GetTypeId()
	{
		return -30134200;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",activityId:" + ActivityId + ",openType:" + OpenType + ",params:" + StringUtil.CollectionToString(Params) + ",refreshType:" + RefreshType + ",mailId:" + MailId + ",showtype:" + Showtype + ",taskIdList:" + StringUtil.CollectionToString(TaskIdList) + ",}";
	}
}
