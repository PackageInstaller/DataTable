using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SocialFission : BeanBase
{
	public readonly int Id;

	public readonly Dictionary<int, int> BinderRewards;

	public readonly Dictionary<int, int> BindeeRewards;

	public readonly int BindeeRewardLimit;

	public readonly string Prefix;

	public readonly int Time;

	public readonly int Mail;

	public readonly string Share;

	public const int __ID__ = 1844640693;

	public SocialFission(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BinderRewards = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			BinderRewards.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BindeeRewards = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			BindeeRewards.Add(key2, value2);
		}
		BindeeRewardLimit = _buf.ReadInt();
		Prefix = _buf.ReadString();
		Time = _buf.ReadInt();
		Mail = _buf.ReadInt();
		Share = _buf.ReadString();
	}

	public static SocialFission DeserializeSocialFission(ByteBuf _buf)
	{
		return new SocialFission(_buf);
	}

	public override int GetTypeId()
	{
		return 1844640693;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",binderRewards:" + StringUtil.CollectionToString(BinderRewards) + ",bindeeRewards:" + StringUtil.CollectionToString(BindeeRewards) + ",bindeeRewardLimit:" + BindeeRewardLimit + ",prefix:" + Prefix + ",time:" + Time + ",mail:" + Mail + ",share:" + Share + ",}";
	}
}
