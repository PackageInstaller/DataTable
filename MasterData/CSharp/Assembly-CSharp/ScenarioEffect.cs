using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

public class ScenarioEffect
{
	private readonly Dictionary<int, int> m_shopPriceRateByGoodsType = new Dictionary<int, int>();

	private bool m_shopPriceRateDirty = true;

	public int GetDiceValue(int effectID, int count = 0)
	{
		TDGameEventsCulEffect data = TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>.GetData(effectID);
		if (data != null)
		{
			if (data.type == 16 && data.param.Count > 0 && data.param.get_Item(0).Count > 0)
			{
				return data.param.get_Item(0).get_Item(0);
			}
			if (data.type == 17 && data.param.Count > 0 && data.param.get_Item(0).Count > 0)
			{
				return -data.param.get_Item(0).get_Item(0);
			}
			if (data.type == 61 && data.param.Count > 0 && data.param.get_Item(0).Count > 0)
			{
				return (int)((long)count * (long)data.param.get_Item(0).get_Item(0) / 10000);
			}
		}
		return 0;
	}

	public void OnGrowUpStatusSynced()
	{
		RefreshShopPriceRatesIfChanged();
	}

	public int GetShopPrice(int goodsType, int baseCost)
	{
		if (baseCost <= 0)
		{
			return baseCost;
		}
		EnsureShopPriceRates();
		if (!m_shopPriceRateByGoodsType.TryGetValue(goodsType, out var value))
		{
			value = 10000;
		}
		return (int)Math.Max((long)baseCost * (long)value / 10000, 0L);
	}

	public int GetShopPriceByGoodId(int goodId)
	{
		TDGameEventsCulShop data = TDBaseTable<TDGameEventsCulShopTable, TDGameEventsCulShop, int>.GetData(goodId);
		if (data == null)
		{
			return 0;
		}
		return GetShopPrice(data.goodstype, data.cost);
	}

	private void RefreshShopPriceRatesIfChanged()
	{
		Dictionary<int, int> a = new Dictionary<int, int>(m_shopPriceRateByGoodsType);
		m_shopPriceRateDirty = true;
		EnsureShopPriceRates();
		if (!ShopPriceRatesEqual(a, m_shopPriceRateByGoodsType))
		{
			AzurWorld.scenarioManager?.Dispatch(EScenarioEvent.CVShopPriceEffectChange);
		}
	}

	private static bool ShopPriceRatesEqual(Dictionary<int, int> a, Dictionary<int, int> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item in a)
		{
			if (!b.TryGetValue(item.Key, out var value) || value != item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private void EnsureShopPriceRates()
	{
		if (!m_shopPriceRateDirty)
		{
			return;
		}
		m_shopPriceRateByGoodsType.Clear();
		RuntimeData runtimeData = AzurWorld.scenarioManager?.RuntimeData;
		if (runtimeData != null)
		{
			foreach (KeyValuePair<int, GrowUpStatus> item in runtimeData.GetGrowUpStatus)
			{
				TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(item.Key);
				if (data == null)
				{
					continue;
				}
				foreach (int item2 in data.effect)
				{
					TDGameEventsCulEffect data2 = TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>.GetData(item2);
					if (data2 == null || data2.type != 36)
					{
						continue;
					}
					List<List<int>> param = data2.param;
					if (param == null)
					{
						continue;
					}
					foreach (List<int> item3 in param)
					{
						if (item3 != null && item3.Count >= 2)
						{
							int key = item3.get_Item(0);
							int num = item3.get_Item(1);
							if (!m_shopPriceRateByGoodsType.TryGetValue(key, out var value))
							{
								value = 10000;
							}
							m_shopPriceRateByGoodsType.set_Item(key, (int)((long)value * (long)num / 10000));
						}
					}
				}
			}
		}
		m_shopPriceRateDirty = false;
	}

	public void Excute(TrainingData trainingData, int effectID, int count = 0)
	{
		TDGameEventsCulEffect data = TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>.GetData(effectID);
		if (!(data == null))
		{
			switch (data.type)
			{
			case 1:
				ExcuteType1(trainingData, data.param);
				break;
			case 2:
				ExcuteType2(trainingData, data.param);
				break;
			case 3:
				ExcuteType3(trainingData, data.param);
				break;
			case 4:
				ExcuteType4(trainingData, data.param);
				break;
			case 15:
				ExcuteType15(trainingData, data.param);
				break;
			case 23:
				ExcuteType23(trainingData, data.param);
				break;
			case 24:
				ExcuteType24(trainingData, data.param);
				break;
			case 25:
				ExcuteType25(trainingData, data.param);
				break;
			case 37:
				ExcuteType37(trainingData, data.param);
				break;
			case 59:
			case 60:
			case 62:
				ExcuteTypeCountAttr(trainingData, data.param, count);
				break;
			case 63:
				ExcuteType63(trainingData, data.param, count);
				break;
			}
		}
	}

	private void ExcuteType1(TrainingData trainingData, List<List<int>> param)
	{
		if (param.Count != 0 && param.get_Item(0).Count != 0)
		{
			trainingData.AddStamina(param.get_Item(0).get_Item(0));
		}
	}

	private void ExcuteType2(TrainingData trainingData, List<List<int>> param)
	{
		if (param.Count != 0 && param.get_Item(0).Count != 0)
		{
			trainingData.AddStamina(-param.get_Item(0).get_Item(0));
		}
	}

	private void ExcuteType3(TrainingData trainingData, List<List<int>> param)
	{
		foreach (List<int> item in param)
		{
			if (item.Count > 1)
			{
				int id = item.get_Item(0);
				int value = item.get_Item(1);
				trainingData.AddAddition(id, value);
			}
		}
	}

	private void ExcuteType4(TrainingData trainingData, List<List<int>> param)
	{
		foreach (List<int> item in param)
		{
			if (item.Count > 1)
			{
				int id = item.get_Item(0);
				int num = item.get_Item(1);
				trainingData.AddAddition(id, -num);
			}
		}
	}

	private void ExcuteType15(TrainingData trainingData, List<List<int>> param)
	{
		foreach (List<int> item in param)
		{
			if (item.Count > 1)
			{
				int id = item.get_Item(0);
				int value = item.get_Item(1);
				trainingData.AddStatusModify(id, value);
			}
		}
	}

	private void ExcuteType23(TrainingData trainingData, List<List<int>> param)
	{
		if (param.Count == 1 && param.get_Item(0).Count == 1)
		{
			trainingData.ModifyFailure(param.get_Item(0).get_Item(0) - 10000);
		}
	}

	private void ExcuteType24(TrainingData trainingData, List<List<int>> param)
	{
		if (param.Count == 1 && param.get_Item(0).Count == 1)
		{
			trainingData.ModifyStaminaMul(param.get_Item(0).get_Item(0));
		}
	}

	private void ExcuteType25(TrainingData trainingData, List<List<int>> param)
	{
		if (param.Count == 1 && param.get_Item(0).Count > 0)
		{
			trainingData.ModifyBond(param.get_Item(0).get_Item(param.get_Item(0).Count - 1));
		}
	}

	private void ExcuteType37(TrainingData trainingData, List<List<int>> param)
	{
		if (param.Count == 1 && param.get_Item(0).Count > 0)
		{
			trainingData.ModifyCurrencyCost(param.get_Item(0).get_Item(0));
		}
	}

	private void ExcuteTypeCountAttr(TrainingData trainingData, List<List<int>> param, int count)
	{
		if (param.Count != 0 && param.get_Item(0).Count != 0 && count != 0)
		{
			trainingData.AddAllStatusModify(count * param.get_Item(0).get_Item(0));
		}
	}

	private void ExcuteType63(TrainingData trainingData, List<List<int>> param, int count)
	{
		if (param.Count != 0 && param.get_Item(0).Count != 0 && count != 0)
		{
			long num = Math.Max(10000 - (long)count * (long)param.get_Item(0).get_Item(0), 0L);
			trainingData.ModifyStaminaMul((int)num);
		}
	}

	public int GetEffectDisplayAmount(int effectID, int count = 0)
	{
		TDGameEventsCulEffect data = TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>.GetData(effectID);
		if (data == null)
		{
			return 0;
		}
		float num = 0f;
		float num2 = 100f;
		switch (data.type)
		{
		case 57:
		case 58:
		case 59:
		case 60:
		case 62:
			if (data.param.Count < 1 || data.param.get_Item(0).Count < 1)
			{
				return 0;
			}
			num = count * data.param.get_Item(0).get_Item(0);
			break;
		case 61:
			if (data.param.Count < 1 || data.param.get_Item(0).Count < 1)
			{
				return 0;
			}
			num = count * data.param.get_Item(0).get_Item(0);
			num2 = 1f;
			break;
		case 63:
			if (data.param.Count < 1 || data.param.get_Item(0).Count < 1)
			{
				return 0;
			}
			num = Math.Max(count * data.param.get_Item(0).get_Item(0), 0f);
			break;
		case 64:
			if (data.param.Count < 1 || data.param.get_Item(0).Count < 2)
			{
				return 0;
			}
			num = Math.Max((float)data.param.get_Item(0).get_Item(0) - (float)count * (float)data.param.get_Item(0).get_Item(1), 0f);
			break;
		default:
			return 0;
		}
		return Mathf.FloorToInt(num * num2 / 10000f);
	}
}
