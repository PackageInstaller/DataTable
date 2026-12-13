using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RectificationFuncParamContainer : IRectificationFuncParamContainer
{
	private List<IRectificationFuncParamProvider> _0024Bob = new List<IRectificationFuncParamProvider>();

	public void _0024xpD(IRectificationFuncParamProvider _1)
	{
		if (!_0024Bob.Contains(_1))
		{
			_0024Bob.Add(_1);
		}
	}

	public int _0024XpD(RectificationFunctionType _1, int _1 = 0, int _1 = 0)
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
			return _0024Yec(_1);
		case RectificationFunctionType.AddCurrencyDailyLimit:
		case RectificationFunctionType.AddItemDailyLimit:
		case RectificationFunctionType.AddBagItemCountLimit:
		case RectificationFunctionType.AddPlantProductionQuantity:
		case RectificationFunctionType.AddFoodConversionQuantity:
		case RectificationFunctionType.AddTravelResourcesQuantity:
		case RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity:
			return _0024zec(_1, _1);
		case RectificationFunctionType.AddLimitedResourcesQuantity:
			return _0024Zec(_1, _1, _1);
		default:
			return 0;
		}
	}

	public void _0024yec()
	{
		_0024Bob.Clear();
	}

	private int _0024Yec(RectificationFunctionType _1)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024Bob)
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

	private int _0024zec(RectificationFunctionType _1, int _1)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024Bob)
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

	private int _0024Zec(RectificationFunctionType _1, int _1, int _1)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024Bob)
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
