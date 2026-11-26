using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBattlefieldItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int itemType => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetInt(rowOffset, 1);

	public string[] path => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString displayName => Singleton<TableMgr>.Instance.GetLangStr("battlefield_item", TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<string, float> param => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 4));

	public Dictionary<string, string> stringParam => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<int, int> skillList => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] skillBytesPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 7));

	public string modelParam => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString modelParamVStr => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 8);

	public string fxParam => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString fxParamVStr => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetVString(rowOffset, 9);

	public bool lockCheck => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetBool(rowOffset, 10);

	public bool aiLockCheck => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetBool(rowOffset, 11);

	public bool risingDamageText => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetBool(rowOffset, 12);

	public bool independenceRisingDamageText => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetBool(rowOffset, 13);

	public bool barrier => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetBool(rowOffset, 14);

	public bool canBeAttacked => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetBool(rowOffset, 15);

	public int collisionType => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetInt(rowOffset, 16);

	public int element => TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetInstance().GetInt(rowOffset, 17);

	public Dictionary<string, float> GetParam()
	{
		return param;
	}

	public Dictionary<string, string> GetStringParam()
	{
		return stringParam;
	}

	public Dictionary<int, int> GetSkillList()
	{
		return skillList;
	}

	public Dictionary<string, string> GetModelParam()
	{
		return Singleton<TableMgr>.Instance.GetStrStrDict(modelParamVStr);
	}

	public Dictionary<string, string> GetFxParam()
	{
		return Singleton<TableMgr>.Instance.GetStrStrDict(fxParamVStr);
	}

	public static bool operator ==(TDBattlefieldItem left, TDBattlefieldItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattlefieldItem left, TDBattlefieldItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattlefieldItem? left, TDBattlefieldItem? right)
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

	public static bool operator !=(TDBattlefieldItem? left, TDBattlefieldItem? right)
	{
		return !(left == right);
	}
}
