using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetDna
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_dna", TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetVString(rowOffset, 1));

	public int rarity => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 2);

	public bool isRarity => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetBool(rowOffset, 3);

	public int gradeScore => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] iconCondition => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] iconEffect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetVString(rowOffset, 6));

	public int evoDnaId => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 7);

	public int type => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 8);

	public int talentDnaType => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 9);

	public int nestCoopTag => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 10);

	public int dnaElement => TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetInstance().GetInt(rowOffset, 11);

	public static bool operator ==(TDPetDna left, TDPetDna right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetDna left, TDPetDna right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetDna? left, TDPetDna? right)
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

	public static bool operator !=(TDPetDna? left, TDPetDna? right)
	{
		return !(left == right);
	}
}
