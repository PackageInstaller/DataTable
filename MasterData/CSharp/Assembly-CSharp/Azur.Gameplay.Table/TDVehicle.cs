using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDVehicle
{
	public int rowOffset;

	public List<List<float>> scalebyRiderE => Singleton<TableMgr>.Instance.GetListListFloat(scalebyRiderVStr);

	public List<List<float>> saddleOffsetbyRiderE => Singleton<TableMgr>.Instance.GetListListFloat(saddleOffsetbyRiderVStr);

	public int id => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("vehicle", TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("vehicle", TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 2));

	public int rarity => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString moveDesc => Singleton<TableMgr>.Instance.GetLangStr("vehicle", TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] vehiclePixelIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString vehicleshoptag => Singleton<TableMgr>.Instance.GetLangStr("vehicle", TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 7));

	public List<float> vehiclePixelPosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 8));

	public List<float> shopunitPositionGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 9));

	public List<float> shopunitRotationGet => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 10));

	public int shopunitScale => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 11);

	public string[] vehicleShopIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString shopdesc => Singleton<TableMgr>.Instance.GetLangStr("vehicle", TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] vehicleGetBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 14));

	public int baseAttributeId => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 15);

	public int unitId => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 16);

	public List<int> moveType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 17));

	public int defaultMoveType => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 18);

	public int defaultMoveTypeWater => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 19);

	public int defaultMoveTypeAir => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 20);

	public string[] controlConfig => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 21));

	public Dictionary<int, int> riderAnimatorModeType => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 22));

	public string saddleOffsetbyRider => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 23).value;

	public VString saddleOffsetbyRiderVStr => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 23);

	public string riderStateNamePrefix => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 24).value;

	public VString riderStateNamePrefixVStr => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 24);

	public int bulletFiringActionType => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 25);

	public string scalebyRider => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 26).value;

	public VString scalebyRiderVStr => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 26);

	public float landing_distance => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 27);

	public List<float> sprint_cd => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 28));

	public int collisionType => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 29);

	public float min_water_depth => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 30);

	public List<float> collider_info => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetVString(rowOffset, 31));

	public float changeFlyOffset => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 32);

	public float rideonAirOffset => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 33);

	public float paragliderMaxStamina => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 34);

	public float paragliderStaminaCost => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 35);

	public float paragliderStaminaRecover => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 36);

	public float paragliderStaminaGiveOut => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetFloat(rowOffset, 37);

	public int isFixedspeed => TDBaseTable<TDVehicleTable, TDVehicle, int>.GetInstance().GetInt(rowOffset, 38);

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

	public static bool operator ==(TDVehicle left, TDVehicle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDVehicle left, TDVehicle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDVehicle? left, TDVehicle? right)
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

	public static bool operator !=(TDVehicle? left, TDVehicle? right)
	{
		return !(left == right);
	}
}
