using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class Mail : BeanBase
{
	public readonly int Id;

	public readonly int Group;

	public readonly int Sender;

	public readonly int Title;

	public readonly int Content;

	public readonly int Type;

	public readonly int ExtraContent;

	public readonly Dictionary<int, int> Rewards;

	public readonly int Overtime;

	public readonly int Iconid;

	public const int __ID__ = -1971190790;

	public Mail(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Group = _buf.ReadInt();
		Sender = _buf.ReadInt();
		Title = _buf.ReadInt();
		Content = _buf.ReadInt();
		Type = _buf.ReadInt();
		ExtraContent = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Rewards = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Rewards.Add(key, value);
		}
		Overtime = _buf.ReadInt();
		Iconid = _buf.ReadInt();
	}

	public static Mail DeserializeMail(ByteBuf _buf)
	{
		return new Mail(_buf);
	}

	public override int GetTypeId()
	{
		return -1971190790;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",group:" + Group + ",sender:" + Sender + ",title:" + Title + ",content:" + Content + ",type:" + Type + ",extraContent:" + ExtraContent + ",rewards:" + StringUtil.CollectionToString(Rewards) + ",overtime:" + Overtime + ",iconid:" + Iconid + ",}";
	}
}
