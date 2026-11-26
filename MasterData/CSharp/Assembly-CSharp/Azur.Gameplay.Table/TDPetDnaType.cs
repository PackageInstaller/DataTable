using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetDnaType
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("pet_dna_type", TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDPetDnaType left, TDPetDnaType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetDnaType left, TDPetDnaType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetDnaType? left, TDPetDnaType? right)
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

	public static bool operator !=(TDPetDnaType? left, TDPetDnaType? right)
	{
		return !(left == right);
	}
}
