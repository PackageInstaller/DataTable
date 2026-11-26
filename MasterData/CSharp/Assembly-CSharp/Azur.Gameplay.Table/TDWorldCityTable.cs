using System.Collections.Generic;
using Azur.Gameplay.World.Proxy;

namespace Azur.Gameplay.Table;

public class TDWorldCityTable : TDBaseTable<TDWorldCityTable, TDWorldCity, int>
{
	private readonly EWorldType[] m_DisableTraceWorldType = new EWorldType[10]
	{
		EWorldType.Invalid,
		EWorldType.Dungeon,
		EWorldType.Rogue,
		EWorldType.MultipleWorld,
		EWorldType.MultiDungeon,
		EWorldType.Photo,
		EWorldType.HomeDorm,
		EWorldType.HomeStory,
		EWorldType.Abyss,
		EWorldType.CulTrial
	};

	protected override string tableName => "world_city";

	protected override string fingerprint => "41062ef32de14b43cccc2d907a025950";

	public static EWorldType GetWorldType(int sceneId)
	{
		return (EWorldType)TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId).type;
	}

	protected override void ClearExtend()
	{
	}

	public static bool IsDisableTrace(EWorldType type)
	{
		EWorldType[] disableTraceWorldType = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().m_DisableTraceWorldType;
		for (int i = 0; i < disableTraceWorldType.Length; i++)
		{
			if (disableTraceWorldType[i] == type)
			{
				return true;
			}
		}
		return false;
	}

	protected override TDWorldCity OnGenData(TDWorldCity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "city", 1 },
			{ "type", 2 },
			{ "cityStory", 3 },
			{ "mountAvailable", 4 },
			{ "defaultTime", 5 },
			{ "timePassAvailable", 6 },
			{ "lobbyUsers", 7 },
			{ "sceneRebornTime", 8 },
			{ "exploreSwitch", 9 },
			{ "formationSence", 10 },
			{ "charge", 11 },
			{ "bgm", 12 },
			{ "amb", 13 },
			{ "artScene", 14 },
			{ "playModule", 15 },
			{ "featureBlockList", 16 },
			{ "EnterPoint", 17 },
			{ "defaultHeightLimit", 18 },
			{ "isBigWorld", 19 },
			{ "resReadMode", 20 },
			{ "backgroundTexturePath", 21 },
			{ "backgroundTextureSize", 22 },
			{ "backgroundCenterOffset", 23 }
		};
	}
}
