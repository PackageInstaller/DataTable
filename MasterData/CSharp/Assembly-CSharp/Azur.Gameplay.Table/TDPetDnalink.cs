using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetDnalink
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetDnalinkTable, TDPetDnalink, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> link => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetDnalinkTable, TDPetDnalink, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> attribute => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetDnalinkTable, TDPetDnalink, int>.GetInstance().GetVString(rowOffset, 2));

	public float valueParam => TDBaseTable<TDPetDnalinkTable, TDPetDnalink, int>.GetInstance().GetFloat(rowOffset, 3);

	public LangString words => Singleton<TableMgr>.Instance.GetLangStr("pet_dnalink", TDBaseTable<TDPetDnalinkTable, TDPetDnalink, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDPetDnalink left, TDPetDnalink right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetDnalink left, TDPetDnalink right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetDnalink? left, TDPetDnalink? right)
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

	public static bool operator !=(TDPetDnalink? left, TDPetDnalink? right)
	{
		return !(left == right);
	}
}
