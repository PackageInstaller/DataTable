using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AccountSkillPassive : BeanBase
{
	public readonly int BDGroupID;

	public readonly List<int> BdGroupList;

	public const int __ID__ = 927892928;

	public AccountSkillPassive(ByteBuf _buf)
	{
		BDGroupID = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BdGroupList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			BdGroupList.Add(item);
		}
	}

	public static AccountSkillPassive DeserializeAccountSkillPassive(ByteBuf _buf)
	{
		return new AccountSkillPassive(_buf);
	}

	public override int GetTypeId()
	{
		return 927892928;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ BDGroupID:" + BDGroupID + ",bdGroupList:" + StringUtil.CollectionToString(BdGroupList) + ",}";
	}
}
