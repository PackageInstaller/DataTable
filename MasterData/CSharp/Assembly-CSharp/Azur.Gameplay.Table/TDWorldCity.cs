using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldCity
{
	public int rowOffset;

	public EWorldType WorldType => (EWorldType)type;

	public List<int> blockList => featureBlockList;

	public bool canTrace => !TDWorldCityTable.IsDisableTrace((EWorldType)type);

	public int id => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString city => Singleton<TableMgr>.Instance.GetLangStr("world_city", TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> cityStory => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 3));

	public int mountAvailable => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 4);

	public int defaultTime => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 5);

	public int timePassAvailable => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 6);

	public int lobbyUsers => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 7);

	public int sceneRebornTime => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 8);

	public int exploreSwitch => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 9);

	public string formationSence => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString formationSenceVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 10);

	public int charge => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 11);

	public string bgm => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString bgmVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 12);

	public string amb => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString ambVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 13);

	public string artScene => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString artSceneVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 14);

	public string playModule => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString playModuleVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 15);

	public List<int> featureBlockList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 16));

	public Dictionary<int, int> enterPoint => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 17));

	public int defaultHeightLimit => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 18);

	public int isBigWorld => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 19);

	public int resReadMode => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetInt(rowOffset, 20);

	public string backgroundTexturePath => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString backgroundTexturePathVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 21);

	public string backgroundTextureSize => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString backgroundTextureSizeVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 22);

	public string backgroundCenterOffset => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString backgroundCenterOffsetVStr => TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetInstance().GetVString(rowOffset, 23);

	public static bool operator ==(TDWorldCity left, TDWorldCity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldCity left, TDWorldCity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldCity? left, TDWorldCity? right)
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

	public static bool operator !=(TDWorldCity? left, TDWorldCity? right)
	{
		return !(left == right);
	}
}
