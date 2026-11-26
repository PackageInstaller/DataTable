using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEnemyMark
{
	public int rowOffset;

	public int id => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetInt(rowOffset, 0);

	public int displaymode => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> normalmarkParameter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 2));

	public string normalnamemarkcolor => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString normalnamemarkcolorVStr => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 3);

	public string normallvmarkcolor => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString normallvmarkcolorVStr => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 4);

	public List<int> hardmarkParameter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 5));

	public string hardnamemarkcolor => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString hardnamemarkcolorVStr => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 6);

	public string hardlvmarkcolor => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString hardlvmarkcolorVStr => TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetInstance().GetVString(rowOffset, 7);

	public static bool operator ==(TDEnemyMark left, TDEnemyMark right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEnemyMark left, TDEnemyMark right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEnemyMark? left, TDEnemyMark? right)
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

	public static bool operator !=(TDEnemyMark? left, TDEnemyMark? right)
	{
		return !(left == right);
	}
}
