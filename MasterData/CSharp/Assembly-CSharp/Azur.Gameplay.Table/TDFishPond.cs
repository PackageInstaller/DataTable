using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFishPond
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString fishPondName => Singleton<TableMgr>.Instance.GetLangStr("fish_pond", TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("fish_pond", TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetVString(rowOffset, 2));

	public int fishGroup => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 3);

	public int fishGroupTime => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 4);

	public int cameraDistance => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 5);

	public int cameraAngle => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 6);

	public int cameraHeight => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 7);

	public int mapId => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 8);

	public int worldMapObject => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 9);

	public int interactiveObject => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 10);

	public int fishSalvaging => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 11);

	public int fishEncounter => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 12);

	public int fishSalvagingWeight => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 13);

	public int fishEncounterWeight => TDBaseTable<TDFishPondTable, TDFishPond, int>.GetInstance().GetInt(rowOffset, 14);

	public static bool operator ==(TDFishPond left, TDFishPond right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishPond left, TDFishPond right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishPond? left, TDFishPond? right)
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

	public static bool operator !=(TDFishPond? left, TDFishPond? right)
	{
		return !(left == right);
	}
}
