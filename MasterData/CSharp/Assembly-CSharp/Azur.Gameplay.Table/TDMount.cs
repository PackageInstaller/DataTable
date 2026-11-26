using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMount
{
	public int rowOffset;

	public int id => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("mount", TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> moveType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 2));

	public int defaultMoveType => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 3);

	public int defaultMoveTypeWater => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 4);

	public int defaultMoveTypeAir => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString moveDesc => Singleton<TableMgr>.Instance.GetLangStr("mount", TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("mount", TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 7));

	public int rarity => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 8);

	public string[] controlConfig => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 9));

	public string icon => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString iconVStr => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 10);

	public string[] defaultSaddle => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 11));

	public int unlock => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 12);

	public string unlockCondition => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString unlockConditionVStr => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 13);

	public int homelevelshow => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 14);

	public int fast_move_speed => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 15);

	public float deceleration => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 16);

	public float max_fly_distance => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 17);

	public float landing_distance => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 18);

	public List<float> sprint_cd => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 19));

	public int collisionType => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 20);

	public string consume => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString consumeVStr => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 21);

	public float dashCost => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 22);

	public float jumpCost => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 23);

	public float skillCost => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 24);

	public float min_water_depth => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 25);

	public List<float> collider_info => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 26));

	public int skillAbility => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 27);

	public float craftRange => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 28);

	public Dictionary<int, int> skillCastType => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetVString(rowOffset, 29));

	public float changeFlyOffset => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 30);

	public float rideonAirOffset => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 31);

	public float paragliderMaxStamina => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 32);

	public float paragliderStaminaCost => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 33);

	public float paragliderStaminaRecover => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 34);

	public float paragliderStaminaGiveOut => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetFloat(rowOffset, 35);

	public int isFixedspeed => TDBaseTable<TDMountTable, TDMount, int>.GetInstance().GetInt(rowOffset, 36);

	public List<int> GetMoveType()
	{
		return moveType;
	}

	public List<float> GetSprintCd()
	{
		return sprint_cd;
	}

	public List<float> GetColliderInfo()
	{
		return collider_info;
	}

	public static bool operator ==(TDMount left, TDMount right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMount left, TDMount right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMount? left, TDMount? right)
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

	public static bool operator !=(TDMount? left, TDMount? right)
	{
		return !(left == right);
	}
}
