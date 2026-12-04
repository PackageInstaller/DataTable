using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PassiveSkillGrouping : BeanBase
{
	public readonly int BDGroupID;

	public readonly Dictionary<int, int> BdMap;

	public readonly bool BlockAccountBD;

	public const int __ID__ = 186637008;

	public PassiveSkillGrouping(ByteBuf _buf)
	{
		BDGroupID = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BdMap = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			BdMap.Add(key, value);
		}
		BlockAccountBD = _buf.ReadBool();
	}

	public static PassiveSkillGrouping DeserializePassiveSkillGrouping(ByteBuf _buf)
	{
		return new PassiveSkillGrouping(_buf);
	}

	public override int GetTypeId()
	{
		return 186637008;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ BDGroupID:" + BDGroupID + ",BdMap:" + StringUtil.CollectionToString(BdMap) + ",BlockAccountBD:" + BlockAccountBD + ",}";
	}
}
