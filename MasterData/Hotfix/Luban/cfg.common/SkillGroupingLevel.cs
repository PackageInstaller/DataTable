using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SkillGroupingLevel : BeanBase
{
	public readonly int BDLGroupID;

	public readonly Dictionary<int, int> BDLNumT1;

	public readonly Dictionary<int, int> BDLMapT1;

	public readonly Dictionary<int, int> BDLNumT2;

	public readonly Dictionary<int, int> BDLMapT2;

	public readonly int BDLMaxLimit;

	public const int __ID__ = 229471859;

	public SkillGroupingLevel(ByteBuf _buf)
	{
		BDLGroupID = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BDLNumT1 = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			BDLNumT1.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BDLMapT1 = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			BDLMapT1.Add(key2, value2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		BDLNumT2 = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			BDLNumT2.Add(key3, value3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		BDLMapT2 = new Dictionary<int, int>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key4 = _buf.ReadInt();
			int value4 = _buf.ReadInt();
			BDLMapT2.Add(key4, value4);
		}
		BDLMaxLimit = _buf.ReadInt();
	}

	public static SkillGroupingLevel DeserializeSkillGroupingLevel(ByteBuf _buf)
	{
		return new SkillGroupingLevel(_buf);
	}

	public override int GetTypeId()
	{
		return 229471859;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ BDLGroupID:" + BDLGroupID + ",BDLNumT1:" + StringUtil.CollectionToString(BDLNumT1) + ",BDLMapT1:" + StringUtil.CollectionToString(BDLMapT1) + ",BDLNumT2:" + StringUtil.CollectionToString(BDLNumT2) + ",BDLMapT2:" + StringUtil.CollectionToString(BDLMapT2) + ",BDLMaxLimit:" + BDLMaxLimit + ",}";
	}
}
