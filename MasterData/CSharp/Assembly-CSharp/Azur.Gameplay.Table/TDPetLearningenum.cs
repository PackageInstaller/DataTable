using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetLearningenum
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_learningenum", TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetVString(rowOffset, 1));

	public int attributeEnum => TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetInt(rowOffset, 2);

	public int order => TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetInt(rowOffset, 3);

	public string color => TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString colorVStr => TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetVString(rowOffset, 4);

	public string[] newIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDPetLearningenum left, TDPetLearningenum right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetLearningenum left, TDPetLearningenum right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetLearningenum? left, TDPetLearningenum? right)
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

	public static bool operator !=(TDPetLearningenum? left, TDPetLearningenum? right)
	{
		return !(left == right);
	}
}
