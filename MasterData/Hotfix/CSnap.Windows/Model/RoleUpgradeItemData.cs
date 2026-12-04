using System.Collections.Generic;
using CSnap.Core;

namespace Model;

public class RoleUpgradeItemData
{
	public int itemId;

	public long totalCount;

	public long useCount;

	public long exp;

	public int roleId;

	public Dictionary<int, long> extraExp;

	public void AddExtraExp(int roleId, long extraExp)
	{
		if (this.extraExp == null)
		{
			this.extraExp = CollectionPool<Dictionary<int, long>, KeyValuePair<int, long>>.Get();
		}
		this.extraExp.set_Item(roleId, extraExp);
	}

	public bool IsFavor()
	{
		if (extraExp != null)
		{
			return extraExp.ContainsKey(roleId);
		}
		return false;
	}

	public bool IsOtherFavor()
	{
		if (extraExp != null)
		{
			return !extraExp.ContainsKey(roleId);
		}
		return true;
	}

	public bool IsNormalItem()
	{
		if (extraExp != null)
		{
			return extraExp.Count == 0;
		}
		return true;
	}

	public long GetAddExpWithCount()
	{
		if (useCount == 0L)
		{
			return 0L;
		}
		return useCount * GetExp();
	}

	public long GetExp()
	{
		if (IsFavor())
		{
			return exp + extraExp.get_Item(roleId);
		}
		return exp;
	}
}
