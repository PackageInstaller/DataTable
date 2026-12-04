using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class MediaSubscribe : BeanBase
{
	public readonly int Id;

	public readonly int ActivityID;

	public readonly int SocialMediaID;

	public readonly int Content;

	public readonly Dictionary<int, int> Rewards;

	public readonly int Order;

	public readonly int Navigate;

	public readonly int Icon;

	public const int __ID__ = -531860407;

	public MediaSubscribe(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActivityID = _buf.ReadInt();
		SocialMediaID = _buf.ReadInt();
		Content = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Rewards = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Rewards.Add(key, value);
		}
		Order = _buf.ReadInt();
		Navigate = _buf.ReadInt();
		Icon = _buf.ReadInt();
	}

	public static MediaSubscribe DeserializeMediaSubscribe(ByteBuf _buf)
	{
		return new MediaSubscribe(_buf);
	}

	public override int GetTypeId()
	{
		return -531860407;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ActivityID:" + ActivityID + ",SocialMediaID:" + SocialMediaID + ",content:" + Content + ",rewards:" + StringUtil.CollectionToString(Rewards) + ",Order:" + Order + ",Navigate:" + Navigate + ",icon:" + Icon + ",}";
	}
}
