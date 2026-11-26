using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetEggappearance
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetEggappearanceTable, TDPetEggappearance, int>.GetInstance().GetInt(rowOffset, 0);

	public int anotherId => TDBaseTable<TDPetEggappearanceTable, TDPetEggappearance, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString appearance => Singleton<TableMgr>.Instance.GetLangStr("pet_eggappearance", TDBaseTable<TDPetEggappearanceTable, TDPetEggappearance, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDPetEggappearance left, TDPetEggappearance right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetEggappearance left, TDPetEggappearance right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetEggappearance? left, TDPetEggappearance? right)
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

	public static bool operator !=(TDPetEggappearance? left, TDPetEggappearance? right)
	{
		return !(left == right);
	}
}
