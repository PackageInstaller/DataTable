using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class MonsterEffect : BeanBase
{
	public readonly int Id;

	public readonly int State;

	public readonly List<int> Effect;

	public readonly List<string> AttachPoint;

	public readonly int EffectType;

	public readonly bool EffectActiveSelf;

	public const int __ID__ = -890929368;

	public MonsterEffect(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		State = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Effect = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Effect.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		AttachPoint = new List<string>(num2);
		for (int j = 0; j < num2; j++)
		{
			string item2 = _buf.ReadString();
			AttachPoint.Add(item2);
		}
		EffectType = _buf.ReadInt();
		EffectActiveSelf = _buf.ReadBool();
	}

	public static MonsterEffect DeserializeMonsterEffect(ByteBuf _buf)
	{
		return new MonsterEffect(_buf);
	}

	public override int GetTypeId()
	{
		return -890929368;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",state:" + State + ",Effect:" + StringUtil.CollectionToString(Effect) + ",AttachPoint:" + StringUtil.CollectionToString(AttachPoint) + ",EffectType:" + EffectType + ",EffectActiveSelf:" + EffectActiveSelf + ",}";
	}
}
