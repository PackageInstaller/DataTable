#define LOG_WARNING
using System;
using CSnap.Core;

namespace Model;

public class RedDotUnitInfo
{
	public eRedDotUnit RedDotUnit { get; private set; }

	public eRedDotScope RedDotScope { get; private set; }

	public bool IsMultipy { get; private set; }

	public Func<int> RedDotUnitCalculateFunc { get; private set; }

	public Func<int, int> RedDotUnitCalculateFunc_Mul { get; private set; }

	private RedDotUnitInfo()
	{
	}

	public RedDotUnitInfo(eRedDotUnit redDotUnit, eRedDotScope redDotScope, Func<int> redDotUnitCalculateFunc)
	{
		IsMultipy = false;
		RedDotUnit = redDotUnit;
		RedDotScope = redDotScope;
		RedDotUnitCalculateFunc = redDotUnitCalculateFunc;
	}

	public RedDotUnitInfo(eRedDotUnit redDotUnit, eRedDotScope redDotScope, Func<int, int> redDotUnitCalculateFunc)
	{
		IsMultipy = true;
		RedDotUnit = redDotUnit;
		RedDotScope = redDotScope;
		RedDotUnitCalculateFunc_Mul = redDotUnitCalculateFunc;
	}

	public int CalcuValue(int param = 0)
	{
		if (!IsMultipy && param > 0)
		{
			CSnapLogInstance.Warning($"[ModelRedDot] error: {RedDotUnit}不支持传参！");
		}
		if (!IsMultipy)
		{
			return RedDotUnitCalculateFunc();
		}
		return RedDotUnitCalculateFunc_Mul(param);
	}
}
