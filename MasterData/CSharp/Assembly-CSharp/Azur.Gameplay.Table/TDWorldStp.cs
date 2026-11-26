using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldStp
{
	public int rowOffset;

	public Vector3 Position => position.ToVec3();

	public Vector3 Rotation => rotation.ToVec3();

	public ConditionData STPCondtionData => ConditionDataParser.ParseListList(conditionList);

	public bool IsRandomAction => isRandomAction;

	public bool UseSpecialPrecisePosition => useSpecialPrecisePosition;

	public Vector3 SpecialPrecisePosition
	{
		get
		{
			_ = specialPrecisePosition;
			if (specialPrecisePosition.Count != 3)
			{
				return Vector3.zero;
			}
			return new Vector3(specialPrecisePosition.get_Item(0), specialPrecisePosition.get_Item(1), specialPrecisePosition.get_Item(2));
		}
	}

	public int id => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneId => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetInt(rowOffset, 1);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 2));

	public List<float> rotation => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 3));

	public int isBorn => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetInt(rowOffset, 4);

	public float radius => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetFloat(rowOffset, 5);

	public int capacity => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetInt(rowOffset, 6);

	public float coolTime => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetFloat(rowOffset, 7);

	public int commonTag => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetInt(rowOffset, 8);

	public string stpTag => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString stpTagVStr => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 9);

	public string needTag => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString needTagVStr => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 10);

	public string conditionList => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString conditionListVStr => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 11);

	public int precisePosition => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetInt(rowOffset, 12);

	public float aoiRange => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetFloat(rowOffset, 13);

	public string specialIdle => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString specialIdleVStr => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 14);

	public float minPlayTime => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetFloat(rowOffset, 15);

	public bool isRandomAction => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetBool(rowOffset, 16);

	public string stpActionList => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString stpActionListVStr => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 17);

	public bool useSpecialPrecisePosition => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetBool(rowOffset, 18);

	public List<float> specialPrecisePosition => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetVString(rowOffset, 19));

	public float specialPreciseTransitionTime => TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().GetFloat(rowOffset, 20);

	public List<CommonActionDataBase> ParseStpActionList()
	{
		return ParseStpActionListFromCsv(stpActionList);
	}

	public static List<CommonActionDataBase> ParseStpActionListFromCsv(string csvData)
	{
		List<CommonActionDataBase> list = new List<CommonActionDataBase>();
		if (string.IsNullOrWhiteSpace(csvData))
		{
			return list;
		}
		string[] array = csvData.Split('|');
		foreach (string text in array)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			int num = text.IndexOf('@');
			if (num >= 0 && int.TryParse(text.Substring(0, num), out var result))
			{
				string[] parts = text.Substring(num + 1).Split('#');
				CommonActionDataBase commonActionDataBase = result switch
				{
					0 => ParsePlayAnimationAction(parts), 
					2 => ParseAirshipBerthAction(parts), 
					3 => ParseAirshipMoveAction(parts), 
					_ => null, 
				};
				if (commonActionDataBase != null)
				{
					list.Add(commonActionDataBase);
				}
			}
		}
		return list;
	}

	private static CommonActionDataBase ParsePlayAnimationAction(string[] parts)
	{
		if (parts.Length < 1)
		{
			return null;
		}
		float result;
		int result2;
		return new EntityPlayAnimationActionData
		{
			animName = ((parts.Length != 0) ? parts[0] : string.Empty),
			defaultWaitTime = ((parts.Length > 1 && float.TryParse(parts[1], out result)) ? result : 10f),
			weaponeId = ((parts.Length > 2 && int.TryParse(parts[2], out result2)) ? result2 : 0)
		};
	}

	private static CommonActionDataBase ParseAirshipBerthAction(string[] parts)
	{
		if (parts.Length < 1)
		{
			return null;
		}
		float result;
		return new AirshipBerthActionData
		{
			berthTime = (float.TryParse(parts[0], out result) ? result : 0f)
		};
	}

	private static CommonActionDataBase ParseAirshipMoveAction(string[] parts)
	{
		if (parts.Length < 1)
		{
			return null;
		}
		AirshipMoveData airshipMoveData = new AirshipMoveData();
		if (int.TryParse(parts[0], out var result) && result >= 1 && result <= 3)
		{
			airshipMoveData.moveType = (EAirshipMoveType)result;
			if (parts.Length >= 10)
			{
				airshipMoveData.acceleration = (float.TryParse(parts[1], out var result2) ? result2 : 0f);
				airshipMoveData.targetSpeed = (float.TryParse(parts[2], out var result3) ? result3 : 0f);
				airshipMoveData.rotationSpeed = (float.TryParse(parts[3], out var result4) ? result4 : 0f);
				airshipMoveData.approachDistanceThreshold = (float.TryParse(parts[4], out var result5) ? result5 : 0f);
				airshipMoveData.shouldDecelerate = TryParseBoolLike(parts[5]);
				airshipMoveData.translateAcceleration = (float.TryParse(parts[6], out var result6) ? result6 : 0f);
				airshipMoveData.translateSpeed = (float.TryParse(parts[7], out var result7) ? result7 : 0f);
				airshipMoveData.isDeploy = TryParseBoolLike(parts[8]);
				airshipMoveData.wingsStateChangeTime = (float.TryParse(parts[9], out var result8) ? result8 : 0f);
				return airshipMoveData;
			}
			switch (airshipMoveData.moveType)
			{
			case EAirshipMoveType.NormalMove:
			{
				airshipMoveData.acceleration = ((parts.Length > 1 && float.TryParse(parts[1], out var result12)) ? result12 : 0f);
				airshipMoveData.targetSpeed = ((parts.Length > 2 && float.TryParse(parts[2], out var result13)) ? result13 : 0f);
				airshipMoveData.rotationSpeed = ((parts.Length > 3 && float.TryParse(parts[3], out var result14)) ? result14 : 0f);
				airshipMoveData.approachDistanceThreshold = ((parts.Length > 4 && float.TryParse(parts[4], out var result15)) ? result15 : 0f);
				airshipMoveData.shouldDecelerate = parts.Length > 5 && TryParseBoolLike(parts[5]);
				break;
			}
			case EAirshipMoveType.TranslateMove:
			{
				airshipMoveData.translateAcceleration = ((parts.Length > 1 && float.TryParse(parts[1], out var result10)) ? result10 : 0f);
				airshipMoveData.translateSpeed = ((parts.Length > 2 && float.TryParse(parts[2], out var result11)) ? result11 : 0f);
				break;
			}
			case EAirshipMoveType.WingsStateChange:
			{
				airshipMoveData.isDeploy = parts.Length > 1 && TryParseBoolLike(parts[1]);
				airshipMoveData.wingsStateChangeTime = ((parts.Length > 2 && float.TryParse(parts[2], out var result9)) ? result9 : 0f);
				break;
			}
			}
			return airshipMoveData;
		}
		airshipMoveData.moveType = EAirshipMoveType.NormalMove;
		airshipMoveData.acceleration = (float.TryParse(parts[0], out var result16) ? result16 : 0f);
		airshipMoveData.targetSpeed = ((parts.Length > 1 && float.TryParse(parts[1], out var result17)) ? result17 : 0f);
		airshipMoveData.rotationSpeed = ((parts.Length > 2 && float.TryParse(parts[2], out var result18)) ? result18 : 0f);
		airshipMoveData.approachDistanceThreshold = ((parts.Length > 3 && float.TryParse(parts[3], out var result19)) ? result19 : 0f);
		return airshipMoveData;
	}

	private static bool TryParseBoolLike(string raw)
	{
		if (bool.TryParse(raw, out var result))
		{
			return result;
		}
		if (float.TryParse(raw, out var result2))
		{
			return result2 > 0.5f;
		}
		return false;
	}

	public static bool operator ==(TDWorldStp left, TDWorldStp right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldStp left, TDWorldStp right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldStp? left, TDWorldStp? right)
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

	public static bool operator !=(TDWorldStp? left, TDWorldStp? right)
	{
		return !(left == right);
	}
}
