using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetGrade
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetInt(rowOffset, 0);

	public int petRank => TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetInt(rowOffset, 1);

	public int petRare => TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetInt(rowOffset, 2);

	public float petRareParam => TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetFloat(rowOffset, 3);

	public List<int> grade => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] gradeScore => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] gradeBackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 7));

	public string[] iconSquare => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] petPixelBase => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] petGradeFrame => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 10));

	public string name => TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString nameVStr => TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 11);

	public string[] gradeIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> GetGrade()
	{
		return grade;
	}

	public static bool operator ==(TDPetGrade left, TDPetGrade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetGrade left, TDPetGrade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetGrade? left, TDPetGrade? right)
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

	public static bool operator !=(TDPetGrade? left, TDPetGrade? right)
	{
		return !(left == right);
	}
}
