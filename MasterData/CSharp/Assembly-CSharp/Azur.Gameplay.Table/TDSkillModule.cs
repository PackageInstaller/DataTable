using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDSkillModule
{
	public int rowOffset;

	public int id => TDBaseTable<TDSkillModuleTable, TDSkillModule, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> moduleTags => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillModuleTable, TDSkillModule, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDSkillModule left, TDSkillModule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillModule left, TDSkillModule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillModule? left, TDSkillModule? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDSkillModule? left, TDSkillModule? right)
	{
		return !(left == right);
	}
}
