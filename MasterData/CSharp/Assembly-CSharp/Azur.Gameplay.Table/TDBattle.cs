using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBattle
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("battle", TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 1));

	public int battleType => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 2);

	public int noEscape => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 3);

	public int canRiding => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 4);

	public string mapDataPath => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString mapDataPathVStr => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 5);

	public int worldId => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 6);

	public int battleZoneId => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 7);

	public int difficultyID => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 8);

	public int levelId => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 9);

	public string bgm => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString bgmVStr => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 10);

	public List<string> opening => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 11));

	public string ending => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString endingVStr => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 12);

	public List<float> birthPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 13));

	public List<float> birthRotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 14));

	public int isDefaultWin => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetInt(rowOffset, 15);

	public string battleFsm => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString battleFsmVStr => TDBaseTable<TDBattleTable, TDBattle, int>.GetInstance().GetVString(rowOffset, 16);

	public static bool operator ==(TDBattle left, TDBattle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattle left, TDBattle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattle? left, TDBattle? right)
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

	public static bool operator !=(TDBattle? left, TDBattle? right)
	{
		return !(left == right);
	}
}
