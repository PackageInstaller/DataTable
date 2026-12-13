using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RectificationFuncParamContainer : IRectificationFuncParamContainer
{
	private List<IRectificationFuncParamProvider> _0024bLb = new List<IRectificationFuncParamProvider>();

	public void _0024hkD(IRectificationFuncParamProvider _1)
	{
		if (!_0024bLb.Contains(_1))
		{
			_0024bLb.Add(_1);
		}
	}

	public int _0024HkD(RectificationFunctionType _1, int _1 = 0, int _1 = 0)
	{
		switch (_1)
		{
		case RectificationFunctionType.AddRegretChess:
		case RectificationFunctionType.AddSecretsSweepCount:
		case RectificationFunctionType.AddDelegateSlotCount:
		case RectificationFunctionType.AddMountainBossFree:
		case RectificationFunctionType.AddTravelCharacterExpQuantity:
		case RectificationFunctionType.AddTravelCharacterQuantity:
		case RectificationFunctionType.UnlockOneClickPlant:
		case RectificationFunctionType.UnlockOneClickGainPlant:
		case RectificationFunctionType.AddEnergyBoxLimit:
			return _0024zBc(_1);
		case RectificationFunctionType.AddCurrencyDailyLimit:
		case RectificationFunctionType.AddItemDailyLimit:
		case RectificationFunctionType.AddBagItemCountLimit:
		case RectificationFunctionType.AddPlantProductionQuantity:
		case RectificationFunctionType.AddFoodConversionQuantity:
		case RectificationFunctionType.AddTravelResourcesQuantity:
		case RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity:
			return _0024ZBc(_1, _1);
		case RectificationFunctionType.AddLimitedResourcesQuantity:
			return _0024acc(_1, _1, _1);
		default:
			return 0;
		}
	}

	public void _0024YBc()
	{
		_0024bLb.Clear();
	}

	private int _0024zBc(RectificationFunctionType _1)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024bLb)
		{
			foreach (RectificationParam rectificationParam in item.GetRectificationParams())
			{
				if (rectificationParam.Type == _1)
				{
					num += rectificationParam.P1;
				}
			}
		}
		return num;
	}

	private int _0024ZBc(RectificationFunctionType _1, int _1)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024bLb)
		{
			foreach (RectificationParam rectificationParam in item.GetRectificationParams())
			{
				if (rectificationParam.Type == _1 && rectificationParam.P1 == _1)
				{
					num += rectificationParam.P2;
				}
			}
		}
		return num;
	}

	private int _0024acc(RectificationFunctionType _1, int _1, int _1)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024bLb)
		{
			foreach (RectificationParam rectificationParam in item.GetRectificationParams())
			{
				if (rectificationParam.Type == _1 && rectificationParam.P1 == _1 && rectificationParam.P2 == _1)
				{
					num += rectificationParam.P3;
				}
			}
		}
		return num;
	}
}
