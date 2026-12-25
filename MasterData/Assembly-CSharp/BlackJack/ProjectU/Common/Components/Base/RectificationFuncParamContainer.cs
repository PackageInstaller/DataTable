using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RectificationFuncParamContainer : IRectificationFuncParamContainer
{
	private List<IRectificationFuncParamProvider> _0024zob = new List<IRectificationFuncParamProvider>();

	public void _0024zqD(IRectificationFuncParamProvider p1)
	{
		if (!_0024zob.Contains(p1))
		{
			_0024zob.Add(p1);
		}
	}

	public int _0024ZqD(RectificationFunctionType p1, int p2 = 0, int p3 = 0)
	{
		switch (p1)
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
			return _0024Mfc(p1);
		case RectificationFunctionType.AddCurrencyDailyLimit:
		case RectificationFunctionType.AddItemDailyLimit:
		case RectificationFunctionType.AddBagItemCountLimit:
		case RectificationFunctionType.AddPlantProductionQuantity:
		case RectificationFunctionType.AddFoodConversionQuantity:
		case RectificationFunctionType.AddTravelResourcesQuantity:
		case RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity:
			return _0024nfc(p1, p2);
		case RectificationFunctionType.AddLimitedResourcesQuantity:
			return _0024Nfc(p1, p2, p3);
		default:
			return 0;
		}
	}

	public void _0024mfc()
	{
		_0024zob.Clear();
	}

	private int _0024Mfc(RectificationFunctionType p1)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024zob)
		{
			foreach (RectificationParam rectificationParam in item.GetRectificationParams())
			{
				if (rectificationParam.Type == p1)
				{
					num += rectificationParam.P1;
				}
			}
		}
		return num;
	}

	private int _0024nfc(RectificationFunctionType p1, int p2)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024zob)
		{
			foreach (RectificationParam rectificationParam in item.GetRectificationParams())
			{
				if (rectificationParam.Type == p1 && rectificationParam.P1 == p2)
				{
					num += rectificationParam.P2;
				}
			}
		}
		return num;
	}

	private int _0024Nfc(RectificationFunctionType p1, int p2, int p3)
	{
		int num = 0;
		foreach (IRectificationFuncParamProvider item in _0024zob)
		{
			foreach (RectificationParam rectificationParam in item.GetRectificationParams())
			{
				if (rectificationParam.Type == p1 && rectificationParam.P1 == p2 && rectificationParam.P2 == p3)
				{
					num += rectificationParam.P3;
				}
			}
		}
		return num;
	}
}
