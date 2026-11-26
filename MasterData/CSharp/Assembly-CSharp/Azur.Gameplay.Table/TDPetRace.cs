using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPetRace
{
	public int rowOffset;

	public int iD => TDBaseTable<TDPetRaceTable, TDPetRace, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString raceType => Singleton<TableMgr>.Instance.GetLangStr("pet_race", TDBaseTable<TDPetRaceTable, TDPetRace, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDPetRace left, TDPetRace right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetRace left, TDPetRace right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetRace? left, TDPetRace? right)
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

	public static bool operator !=(TDPetRace? left, TDPetRace? right)
	{
		return !(left == right);
	}
}
