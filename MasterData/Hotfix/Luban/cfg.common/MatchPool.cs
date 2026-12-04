using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class MatchPool : BeanBase
{
	public readonly int Id;

	public readonly int Model;

	public readonly int RuleId;

	public readonly int TIME;

	public readonly Dictionary<int, int> MapPool;

	public readonly int FillAiRuleId;

	public const int __ID__ = -1135874274;

	public MatchPool(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Model = _buf.ReadInt();
		RuleId = _buf.ReadInt();
		TIME = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MapPool = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			MapPool.Add(key, value);
		}
		FillAiRuleId = _buf.ReadInt();
	}

	public static MatchPool DeserializeMatchPool(ByteBuf _buf)
	{
		return new MatchPool(_buf);
	}

	public override int GetTypeId()
	{
		return -1135874274;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Model:" + Model + ",RuleId:" + RuleId + ",TIME:" + TIME + ",MapPool:" + StringUtil.CollectionToString(MapPool) + ",FillAiRuleId:" + FillAiRuleId + ",}";
	}
}
