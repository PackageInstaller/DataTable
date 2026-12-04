using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SignIn : BeanBase
{
	public readonly int Id;

	public readonly Dictionary<int, int> Rewards;

	public readonly int Type;

	public readonly int Days;

	public readonly int Activity;

	public readonly int RechargeId;

	public const int __ID__ = -54663867;

	public SignIn(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Rewards = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Rewards.Add(key, value);
		}
		Type = _buf.ReadInt();
		Days = _buf.ReadInt();
		Activity = _buf.ReadInt();
		RechargeId = _buf.ReadInt();
	}

	public static SignIn DeserializeSignIn(ByteBuf _buf)
	{
		return new SignIn(_buf);
	}

	public override int GetTypeId()
	{
		return -54663867;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",rewards:" + StringUtil.CollectionToString(Rewards) + ",type:" + Type + ",days:" + Days + ",activity:" + Activity + ",RechargeId:" + RechargeId + ",}";
	}
}
