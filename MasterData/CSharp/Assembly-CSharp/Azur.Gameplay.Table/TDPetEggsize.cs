using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetEggsize
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetEggsizeTable, TDPetEggsize, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString size => Singleton<TableMgr>.Instance.GetLangStr("pet_eggsize", TDBaseTable<TDPetEggsizeTable, TDPetEggsize, int>.GetInstance().GetVString(rowOffset, 1));

	public int sizeRatio => TDBaseTable<TDPetEggsizeTable, TDPetEggsize, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDPetEggsize left, TDPetEggsize right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetEggsize left, TDPetEggsize right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetEggsize? left, TDPetEggsize? right)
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

	public static bool operator !=(TDPetEggsize? left, TDPetEggsize? right)
	{
		return !(left == right);
	}
}
