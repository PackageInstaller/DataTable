using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBattleInfo
{
	public int rowOffset;

	public int attrVal => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 0);

	public string attrID => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString attrIDVStr => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 1);

	public int isRatio => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("battle_info", TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> attrGroup => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 4));

	public int infoDesc => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] iconRogue => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 7));

	public int showType => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 8);

	public int sort => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 9);

	public int showTypeOutside => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 10);

	public int showTypeLvUp => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 11);

	public int petShowType => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 12);

	public int petSort => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 13);

	public int petWeaken => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 14);

	public int attrDefault => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 15);

	public int isCalRatio => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 16);

	public bool useMininumValue => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetBool(rowOffset, 17);

	public int minimumValue => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 18);

	public bool useMaximumValue => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetBool(rowOffset, 19);

	public int maximumValue => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 20);

	public string[] pixelEffect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 21));

	public List<List<int>> pixelEffectFrame => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetVString(rowOffset, 22));

	public int elementType => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetInt(rowOffset, 23);

	public bool isObsolete => TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetInstance().GetBool(rowOffset, 24);

	public static bool operator ==(TDBattleInfo left, TDBattleInfo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleInfo left, TDBattleInfo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleInfo? left, TDBattleInfo? right)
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

	public static bool operator !=(TDBattleInfo? left, TDBattleInfo? right)
	{
		return !(left == right);
	}
}
