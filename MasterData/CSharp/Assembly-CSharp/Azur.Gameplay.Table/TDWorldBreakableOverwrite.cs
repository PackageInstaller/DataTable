using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldBreakableOverwrite
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetInt(rowOffset, 0);

	public float speed => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 1);

	public float duration => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 2);

	public float amount => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 3);

	public int useBlink => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetInt(rowOffset, 4);

	public string blinkColor => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString blinkColorVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 5);

	public float blinkRange => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 6);

	public List<string> mediaPack => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 7));

	public string mediaPackAttack => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString mediaPackAttackVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 8);

	public float mediaPackOffset => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 9);

	public float gravity => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 10);

	public float shrink => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 11);

	public float yForceSpeed => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 12);

	public float messChaos => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 13);

	public float forceMin => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 14);

	public float forceMax => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 15);

	public float rForceMin => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 16);

	public float rForceMax => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 17);

	public float allStep => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 18);

	public string allBloodList => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString allBloodListVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 19);

	public string allWeaponDamage => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString allWeaponDamageVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 20);

	public string disWeapon => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString disWeaponVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 21);

	public string advWeapon => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 22).value;

	public VString advWeaponVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 22);

	public float canAttackCD => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 23);

	public string effectLoopName => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString effectLoopNameVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 24);

	public string effectHitName => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 25).value;

	public VString effectHitNameVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 25);

	public int breakableType => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetInt(rowOffset, 26);

	public string disElemental => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 27).value;

	public VString disElementalVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 27);

	public string advElemental => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString advElementalVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 28);

	public int rightSkillId => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetInt(rowOffset, 29);

	public int wrongSkillId => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetInt(rowOffset, 30);

	public Dictionary<string, float> param => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 31));

	public Dictionary<string, string> stringParam => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 32));

	public Dictionary<string, int> intParam => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 33));

	public string boolParam => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 34).value;

	public VString boolParamVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 34);

	public int toolTypeID => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetInt(rowOffset, 35);

	public float itemDistance => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 36);

	public float attackForceScale => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 37);

	public float attackYDelta => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 38);

	public float mediaPackScale => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 39);

	public int eatHp => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetInt(rowOffset, 40);

	public float trackHud => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 41);

	public float aoiType => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetFloat(rowOffset, 42);

	public string elementReward => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 43).value;

	public VString elementRewardVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 43);

	public string elementMedia => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 44).value;

	public VString elementMediaVStr => TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetInstance().GetVString(rowOffset, 44);

	public static bool operator ==(TDWorldBreakableOverwrite left, TDWorldBreakableOverwrite right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldBreakableOverwrite left, TDWorldBreakableOverwrite right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldBreakableOverwrite? left, TDWorldBreakableOverwrite? right)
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

	public static bool operator !=(TDWorldBreakableOverwrite? left, TDWorldBreakableOverwrite? right)
	{
		return !(left == right);
	}
}
