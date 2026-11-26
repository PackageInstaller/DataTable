using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDFormation
{
	public int rowOffset;

	public int unitID => TDBaseTable<TDFormationTable, TDFormation, int>.GetInstance().GetInt(rowOffset, 0);

	public int formationScale => TDBaseTable<TDFormationTable, TDFormation, int>.GetInstance().GetInt(rowOffset, 1);

	public string formationPositionOffset => TDBaseTable<TDFormationTable, TDFormation, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString formationPositionOffsetVStr => TDBaseTable<TDFormationTable, TDFormation, int>.GetInstance().GetVString(rowOffset, 2);

	public string formationRotation => TDBaseTable<TDFormationTable, TDFormation, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString formationRotationVStr => TDBaseTable<TDFormationTable, TDFormation, int>.GetInstance().GetVString(rowOffset, 3);

	public List<float> formationCollider => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDFormationTable, TDFormation, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<float>> GetFormationPetOffsetsList()
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(formationPositionOffsetVStr);
	}

	public List<List<float>> GetFormationPetRotationList()
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(formationRotationVStr);
	}

	public static bool operator ==(TDFormation left, TDFormation right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFormation left, TDFormation right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFormation? left, TDFormation? right)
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

	public static bool operator !=(TDFormation? left, TDFormation? right)
	{
		return !(left == right);
	}
}
