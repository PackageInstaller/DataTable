using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PetModule : Singleton<PetModule>, CNetPet, INetClientModule
{
	private float lastUpdateTime;

	private PetModuleData petData => GameDataCenter.PlayerData?.pet;

	public static CNetPet NetCore => Singleton<PetModule>.Instance;

	private PetModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.petIncubateFatigue = Mathf.Max(0, playerPOD.petIncubateFatigue);
		PetModuleData pet = new PetModuleData(playerPOD.petBagCapacity);
		GameDataCenter.PlayerData.pet = pet;
		foreach (PetPOD pet2 in playerPOD.pets)
		{
			UpdateOrNewPet(pet2);
		}
		petData.RefreshPetRedDot();
		petData.RefreshIncubateRedDot();
		AddMsgListener();
	}

	public void ClearModule()
	{
		RemoveMsgListener();
		PetModuleData pet = GameDataCenter.PlayerData.pet;
		GameDataCenter.PlayerData.pet = null;
		pet?.Clear();
	}

	private void AddMsgListener()
	{
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		MsgDispatcher.AddListener<DailyResetPOD>(MsgEventType.DailyReset, ResetPetIncubateFatigue);
	}

	private void RemoveMsgListener()
	{
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		MsgDispatcher.RemoveListener<DailyResetPOD>(MsgEventType.DailyReset, ResetPetIncubateFatigue);
	}

	private void ResetPetIncubateFatigue(DailyResetPOD dailyResetPod)
	{
		UpdateIncubateFatigue(0);
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (!(Time.time - lastUpdateTime < 1f))
		{
			lastUpdateTime = Time.time;
			petData?.RefreshIncubateRedDot();
		}
	}

	public int GetIncubateRemainCount(int fatigueValue)
	{
		return Mathf.Max(0, TableCenter.global.PetIncubateMaxCount - GameDataCenter.PlayerData.petIncubateFatigue) / fatigueValue;
	}

	public int GetIncubateRemainFatigue()
	{
		return Mathf.Max(0, TableCenter.global.PetIncubateMaxCount - GameDataCenter.PlayerData.petIncubateFatigue);
	}

	public void UpdateIncubateFatigue(int fatigue)
	{
		GameDataCenter.PlayerData.petIncubateFatigue = Mathf.Max(0, fatigue);
		petData.RefreshIncubateRedDot();
	}

	ISession CNetPet.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetPet.SC_notifyPetActive(ISession session, PetPOD petPOD)
	{
		UpdateOrNewPet(petPOD);
	}

	void CNetPet.SC_notifyPetBagCapacity(ISession session, int capacity)
	{
		petData.UpdateBagCapacity(capacity);
	}

	void CNetPet.SC_notifyPetRemove(ISession session, List<long> removeList)
	{
		foreach (long remove in removeList)
		{
			petData.Remove(remove);
		}
	}

	void CNetPet.SC_notifyPetUpdate(ISession session, PetPOD pet)
	{
		UpdateOrNewPet(pet);
	}

	public void UpdateOrNewPet(PetPOD pod)
	{
		if (petData.TryGetValue(pod.id, out var outPet))
		{
			outPet.Sync(pod);
			petData.RefreshPetRedDot();
		}
		else
		{
			outPet = Pet.ConvertBy(pod);
			petData.Put(outPet);
		}
		PODPool<PetPOD>.Put(pod);
		MsgDispatcher.Broadcast(MsgEventType.PetUpdate, outPet);
	}

	public List<Pet> LeachList(List<Pet> orgList, PetFilter filter, List<Pet> destList = null)
	{
		if (destList == null)
		{
			destList = new List<Pet>(16);
		}
		bool flag = filter == PetFilter.Default;
		foreach (Pet org in orgList)
		{
			if (flag || IsCanAddData(org, filter))
			{
				destList.Add(org);
			}
		}
		return destList;
	}

	private bool IsCanAddData(Pet pet, PetFilter filter)
	{
		if (IsCanAddTypeState(pet, filter) && IsCanAddLockState(pet, filter) && IsCanAddWearState(pet, filter))
		{
			return IsCanAddAffixState(pet, filter);
		}
		return false;
	}

	private bool IsCanAddAffixState(Pet pet, PetFilter filter)
	{
		if (IsCanAddAffix(pet, 0, filter.affix1AttrMask) && IsCanAddAffix(pet, 1, filter.affix2AttrMask))
		{
			return IsCanAddAffix(pet, 2, filter.affix3AttrMask);
		}
		return false;
	}

	private bool IsCanAddAffix(Pet pet, int slot, int attrMask)
	{
		if (attrMask == 0)
		{
			return true;
		}
		if (slot >= pet.randomAttr.Count)
		{
			return false;
		}
		IReadOnlyList<int> readOnlyList = slot switch
		{
			0 => TableCenter.global.PetAttrPool1, 
			1 => TableCenter.global.PetAttrPool2, 
			_ => TableCenter.global.PetAttrPool3, 
		};
		int attrId = pet.randomAttr.get_Item(slot).attrId;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i) == attrId)
			{
				return (attrMask & (1 << i)) != 0;
			}
		}
		return false;
	}

	private bool IsCanAddTypeState(Pet pet, PetFilter filter)
	{
		if (filter.orgTypeMask == 0)
		{
			return true;
		}
		int num = (int)(pet.cfgData.Type - 1);
		if (num >= 0)
		{
			return (filter.orgTypeMask & (1 << num)) != 0;
		}
		return false;
	}

	private bool IsCanAddLockState(Pet pet, PetFilter filter)
	{
		if (filter.lockState == 0)
		{
			return true;
		}
		if (filter.lockState == 1)
		{
			return pet.isLock;
		}
		return !pet.isLock;
	}

	private bool IsCanAddWearState(Pet pet, PetFilter filter)
	{
		if (filter.wearState == 0)
		{
			return true;
		}
		bool flag = filter.wearState == 1;
		HeroData currWearer = pet.currWearer;
		if (flag)
		{
			return currWearer != null;
		}
		return currWearer == null;
	}

	public void ReorderList(List<Pet> list, PetSort sort, Func<Pet, Pet, int> funcOutSort = null)
	{
		if ((list?.Count ?? 0) > 1)
		{
			Comparison<Pet> comparison = MakeSortFunc(sort, funcOutSort);
			list.Sort(comparison);
		}
	}

	private Comparison<Pet> MakeSortFunc(PetSort sort, Func<Pet, Pet, int> funcOutSort = null)
	{
		return (Pet a, Pet b) =>
		{
			if (funcOutSort != null)
			{
				int num = funcOutSort(a, b);
				if (num != 0)
				{
					return num;
				}
			}
			long num2 = 0L;
			long num3 = 0L;
			switch ((PetSortType)sort.sortType)
			{
			case PetSortType.CreateTime:
				num2 = a.createTime;
				num3 = b.createTime;
				break;
			case PetSortType.Type:
				num2 = (long)a.cfgData.Type;
				num3 = (long)b.cfgData.Type;
				break;
			default:
				num2 = a.level;
				num3 = b.level;
				break;
			}
			if (num2 == num3)
			{
				num2 = a.cfgData.Id;
				num3 = b.cfgData.Id;
				if (num2 == num3)
				{
					num2 = a.id;
					num3 = b.id;
				}
			}
			int num4 = ((!sort.isDesc) ? 1 : (-1));
			return (num2 <= num3) ? (-1 * num4) : num4;
		};
	}
}
