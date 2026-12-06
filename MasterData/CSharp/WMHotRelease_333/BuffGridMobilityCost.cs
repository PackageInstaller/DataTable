using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BuffGridMobilityCost
{
	private Dictionary<int, List<BuffGridMobilityCostData>> _costDataDebuff = new Dictionary<int, List<BuffGridMobilityCostData>>();

	private Dictionary<int, List<BuffGridMobilityCostData>> _costDataBuff = new Dictionary<int, List<BuffGridMobilityCostData>>();

	private Dictionary<int, int> _buffCostRecord = new Dictionary<int, int>();

	public static BuffGridMobilityCost inst
	{
		[CompilerGenerated]
		get
		{
			return MapGridLayout.inst.buffGridMobilityCost;
		}
	}

	public void AddData(GridVector pos, BaseUnitModel caster, int cost)
	{
		bool flag = cost > 1;
		BuffGridMobilityCostData data = new BuffGridMobilityCostData(caster, cost);
		AddDataInternal(pos.ToInt(), data, (!flag) ? _costDataBuff : _costDataDebuff);
	}

	private void AddDataInternal(int gridInt, BuffGridMobilityCostData data, Dictionary<int, List<BuffGridMobilityCostData>> costDataDic)
	{
		if (costDataDic.ContainsKey(gridInt))
		{
			costDataDic.get_Item(gridInt).Add(data);
			return;
		}
		List<BuffGridMobilityCostData> list = new List<BuffGridMobilityCostData>();
		list.Add(data);
		costDataDic.set_Item(gridInt, list);
	}

	public void RemoveData(BaseUnitModel caster)
	{
		RemoveData(_costDataBuff, caster);
		RemoveData(_costDataDebuff, caster);
	}

	private void RemoveData(Dictionary<int, List<BuffGridMobilityCostData>> costData, BaseUnitModel caster)
	{
		foreach (KeyValuePair<int, List<BuffGridMobilityCostData>> costDatum in costData)
		{
			List<BuffGridMobilityCostData> value = costDatum.Value;
			if (value == null)
			{
				continue;
			}
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value.get_Item(num).IsCaster(caster))
				{
					value.RemoveAt(num);
				}
			}
		}
	}

	public int GetMobilityCost_debuff(GridVector pos, BaseUnitModel target)
	{
		int key = pos.ToInt();
		if (!_costDataDebuff.ContainsKey(key))
		{
			return 1;
		}
		List<BuffGridMobilityCostData> list = _costDataDebuff.get_Item(key);
		if (list == null)
		{
			return 1;
		}
		int num = 1;
		for (int i = 0; i < list.Count; i++)
		{
			int cost = list.get_Item(i).GetCost(target.unitForce, target.ArmyTypes.get_Item(0), isDebuff: true, target.dynamicId);
			num = Mathf.Max(cost, num);
		}
		return num;
	}

	public void ClearBuffRecord()
	{
		_buffCostRecord.Clear();
	}

	public int GetMobilityCost_buff(GridVector pos, BaseUnitModel target)
	{
		int key = pos.ToInt();
		if (!_costDataBuff.ContainsKey(key))
		{
			return int.MaxValue;
		}
		List<BuffGridMobilityCostData> list = _costDataBuff.get_Item(key);
		if (list == null)
		{
			return int.MaxValue;
		}
		int result = int.MaxValue;
		for (int i = 0; i < list.Count; i++)
		{
			BuffGridMobilityCostData buffGridMobilityCostData = list.get_Item(i);
			int dynamicId = buffGridMobilityCostData.dynamicId;
			int cost = buffGridMobilityCostData.GetCost(target.unitForce, target.ArmyTypes.get_Item(0), isDebuff: false, target.dynamicId);
			if (cost != int.MaxValue)
			{
				if (!_buffCostRecord.ContainsKey(dynamicId))
				{
					result = cost;
					_buffCostRecord.Add(dynamicId, 1);
					break;
				}
				if (_buffCostRecord.get_Item(dynamicId) < 2)
				{
					result = cost;
					_buffCostRecord.get_Item(dynamicId)++;
					break;
				}
			}
		}
		return result;
	}
}
