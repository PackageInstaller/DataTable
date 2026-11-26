using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGamepadLight
{
	public int rowOffset;

	public int id => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetInt(rowOffset, 0);

	public string curve => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString curveVStr => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetVString(rowOffset, 1);

	public List<int> color => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetVString(rowOffset, 2));

	public float duration => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetFloat(rowOffset, 3);

	public int loop => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetInt(rowOffset, 4);

	public int blend => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetInt(rowOffset, 5);

	public int retrigger => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetInt(rowOffset, 6);

	public int maxStackCount => TDBaseTable<TDGamepadLightTable, TDGamepadLight, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDGamepadLight left, TDGamepadLight right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGamepadLight left, TDGamepadLight right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGamepadLight? left, TDGamepadLight? right)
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

	public static bool operator !=(TDGamepadLight? left, TDGamepadLight? right)
	{
		return !(left == right);
	}
}
