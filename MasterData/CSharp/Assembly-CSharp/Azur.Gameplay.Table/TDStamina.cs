using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDStamina
{
	public int rowOffset;

	public int id => TDBaseTable<TDStaminaTable, TDStamina, int>.GetInstance().GetInt(rowOffset, 0);

	public int stamina => TDBaseTable<TDStaminaTable, TDStamina, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> price => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDStaminaTable, TDStamina, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDStamina left, TDStamina right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStamina left, TDStamina right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStamina? left, TDStamina? right)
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

	public static bool operator !=(TDStamina? left, TDStamina? right)
	{
		return !(left == right);
	}
}
