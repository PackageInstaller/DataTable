using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetTalent
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> grade => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] pixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] nameBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] petPixelBase => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance().GetVString(rowOffset, 5));

	public int filterContentId => TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDPetTalent left, TDPetTalent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetTalent left, TDPetTalent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetTalent? left, TDPetTalent? right)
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

	public static bool operator !=(TDPetTalent? left, TDPetTalent? right)
	{
		return !(left == right);
	}
}
