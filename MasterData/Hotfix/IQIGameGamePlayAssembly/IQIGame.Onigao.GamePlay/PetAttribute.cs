using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PetAttribute : IReusableClass
{
	public long id { get; private set; }

	public int attrId { get; set; }

	public int attrBaseValue { get; set; }

	public int attrAddVlue => GetAddAttrValue();

	public int attrValue => attrBaseValue + attrAddVlue;

	public int randomAttrPoolId { get; set; }

	public uint MaxStore => 1u;

	public void Sync(long id, int attrId, int attrBaseValue, int randomAttrPoolId)
	{
		this.id = id;
		this.attrId = attrId;
		this.attrBaseValue = attrBaseValue;
		this.randomAttrPoolId = randomAttrPoolId;
	}

	public float GetPetAttributeBarPercent(out int tier)
	{
		CfgPetRandomAttrPool cfgPetRandomAttrPool = TableCenter.petRandomAttrPool.Get(randomAttrPoolId);
		int num;
		int num2;
		if (attrBaseValue <= cfgPetRandomAttrPool.FisrtValueRange.get_Item(1))
		{
			tier = 1;
			num = cfgPetRandomAttrPool.FisrtValueRange.get_Item(0);
			num2 = cfgPetRandomAttrPool.FisrtValueRange.get_Item(1);
		}
		else if (attrBaseValue <= cfgPetRandomAttrPool.SecondValueRange.get_Item(1))
		{
			tier = 2;
			num = cfgPetRandomAttrPool.SecondValueRange.get_Item(0);
			num2 = cfgPetRandomAttrPool.SecondValueRange.get_Item(1);
		}
		else
		{
			tier = 3;
			num = cfgPetRandomAttrPool.SecondValueRange.get_Item(1) + 1;
			num2 = cfgPetRandomAttrPool.AttrValueRangeMax;
		}
		return Mathf.InverseLerp(num, num2, attrBaseValue);
	}

	private int GetAddAttrValue()
	{
		if (GameDataCenter.PlayerData.pet.TryGetValue(id, out var outPet))
		{
			CfgPetLevel cfgLevel = outPet.cfgLevel;
			if (cfgLevel != null)
			{
				return (int)Mathf.Round((float)(cfgLevel.attrPercentUp * attrBaseValue) / 10000f);
			}
		}
		return 0;
	}

	public void OnReset()
	{
		id = 0L;
		attrId = 0;
		attrBaseValue = 0;
		randomAttrPoolId = 0;
	}
}
