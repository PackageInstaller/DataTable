using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PetModuleData
{
	protected Dictionary<long, Pet> dicPet { get; private set; } = new Dictionary<long, Pet>(16);

	public int bagCapacity { get; private set; }

	public int petCount => dicPet.Count;

	public PetModuleData(int petBagCapacity)
	{
		bagCapacity = petBagCapacity;
		MsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, ItemChangeRedDot);
		MsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	public void Clear()
	{
		MsgDispatcher.RemoveListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, ItemChangeRedDot);
		MsgDispatcher.RemoveListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
		foreach (Pet value in dicPet.Values)
		{
			value.Put2Pool();
		}
		dicPet.Clear();
		bagCapacity = 0;
	}

	public bool TryGetValue(long id, out Pet outPet)
	{
		return dicPet.TryGetValue(id, out outPet);
	}

	public bool ContainsKey(long id)
	{
		return dicPet.ContainsKey(id);
	}

	public void Put(Pet pet)
	{
		dicPet.set_Item(pet.id, pet);
		RefreshPetRedDot();
		RefreshIncubateRedDot();
	}

	public bool Remove(long id)
	{
		bool result = dicPet.Remove(id);
		RefreshPetRedDot();
		RefreshIncubateRedDot();
		return result;
	}

	public void UpdateBagCapacity(int bagCapacity)
	{
		this.bagCapacity = bagCapacity;
	}

	public List<Pet> GetPetList()
	{
		List<Pet> list = new List<Pet>(petCount);
		list.AddRange(dicPet.Values);
		return list;
	}

	public List<Pet> GetSameTypePetList(Pet choosePet)
	{
		if (choosePet == null)
		{
			return GetPetList();
		}
		List<Pet> list = new List<Pet>();
		foreach (Pet value in dicPet.Values)
		{
			if (value.id != choosePet.id && value.cid == choosePet.cid)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void RefreshIncubateRedDot()
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10013))
		{
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.Incubation, 0);
			return;
		}
		int value = 0;
		int incubateRemainFatigue = Singleton<PetModule>.Instance.GetIncubateRemainFatigue();
		foreach (CfgPetIncubateRandomPool data in TableCenter.petIncubateRandomPool.DataList)
		{
			if (data.FatigueValue > 0 && incubateRemainFatigue >= data.FatigueValue && Singleton<ItemModule>.Instance.GetNum(data.Cost) > 0)
			{
				value = 1;
				break;
			}
		}
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.Incubation, value);
	}

	public void RefreshPetRedDot()
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10013))
		{
			return;
		}
		int num = 0;
		int petExpItemCid = TableCenter.global.PetExpItemCid;
		foreach (Pet value in dicPet.Values)
		{
			CfgPetLevel cfgLevel = value.cfgLevel;
			CfgPetLevel cfgMaxLevel = value.cfgMaxLevel;
			if (cfgLevel != cfgMaxLevel)
			{
				int num2 = cfgLevel.NextEXP - value.exp;
				if (Singleton<ItemModule>.Instance.GetNum(petExpItemCid) >= num2)
				{
					num++;
					break;
				}
			}
		}
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.Pet, num);
	}

	private void ItemChangeRedDot(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (itemData.cid == TableCenter.global.PetExpItemCid)
		{
			RefreshPetRedDot();
		}
		foreach (CfgPetIncubateRandomPool data in TableCenter.petIncubateRandomPool.DataList)
		{
			if (data.Cost == itemData.cid)
			{
				RefreshIncubateRedDot();
				break;
			}
		}
	}

	private void CheckFuncOpen(int functionType)
	{
		if (functionType == 10013)
		{
			RefreshPetRedDot();
			RefreshIncubateRedDot();
		}
	}
}
