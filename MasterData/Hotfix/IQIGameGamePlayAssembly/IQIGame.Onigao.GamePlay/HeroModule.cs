using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HeroModule : Singleton<HeroModule>, CNetHero, INetClientModule
{
	public enum HeroPropUpdateType
	{
		None,
		Equip,
		Pet
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendWearEquip_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int heroCid;

		public int pos;

		public long equipId;

		private UniTask<CNetHero.WearEquipResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				UniTask<CNetHero.WearEquipResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_wearEquip(heroCid, pos, equipId).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetHero.WearEquipResultData result = awaiter.GetResult();
				if (result.IsSuccess)
				{
					Singleton<HeroModule>.Instance.UpHeroByPOD(result.heroPOD, HeroPropUpdateType.Equip);
					Singleton<EquipmentModule>.Instance.RefreshEquipmentRedDot();
					result2 = true;
				}
				else
				{
					result2 = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendWearPet_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int heroCid;

		public long petId;

		private UniTask<CNetHero.WearPetResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				UniTask<CNetHero.WearPetResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_wearPet(heroCid, petId).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetHero.WearPetResultData result = awaiter.GetResult();
				if (result.IsSuccess)
				{
					Singleton<HeroModule>.Instance.UpHeroByPOD(result.heroPOD, HeroPropUpdateType.Pet);
					result2 = true;
				}
				else
				{
					result2 = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendClearHeroWearEquipsAndPet_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int heroCid;

		private UniTask<CNetHero.ClearEquipResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				UniTask<CNetHero.ClearEquipResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_clearEquip(heroCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetHero.ClearEquipResultData result = awaiter.GetResult();
				if (result.IsSuccess)
				{
					Singleton<HeroModule>.Instance.UpHeroByPOD(result.heroPOD, (HeroPropUpdateType)3);
					result2 = true;
				}
				else
				{
					result2 = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private HeroModuleData heroModuleData => GameDataCenter.PlayerData?.hero;

	public int ownHeroCount
	{
		get
		{
			HeroModuleData heroModuleData = this.heroModuleData;
			if (heroModuleData == null)
			{
				return 0;
			}
			return Enumerable.Count(heroModuleData.dicCidHero.Values, (HeroData hero) => !hero.cfgData.IsHide && hero.isGeted);
		}
	}

	public int openHeroCount { get; private set; }

	public static CNetHero NetCore => Singleton<HeroModule>.Instance;

	private HeroModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		HeroModuleData heroModuleData = new HeroModuleData();
		GameDataCenter.PlayerData.hero = heroModuleData;
		List<HeroPOD> heros = playerPOD.heros;
		foreach (HeroPOD item in heros)
		{
			heroModuleData.AddHero(item);
			InitHeroItemRedDot(item.cid);
		}
		foreach (HeroData value2 in heroModuleData.dicCidHero.Values)
		{
			if (playerPOD.settingData.TryGetValue(value2.cid.ToString(), out var value))
			{
				value2.showPet = value == "1";
			}
			else
			{
				value2.showPet = true;
			}
		}
		heros.Clear();
		foreach (CfgHero data in TableCenter.hero.DataList)
		{
			if (!heroModuleData.HeroExisted(data.Id))
			{
				heroModuleData.AddHero(data);
			}
			if (!data.IsHide)
			{
				openHeroCount++;
			}
		}
		RefreshRedDot();
		MsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, ItemChangeRedDot);
		MsgDispatcher.AddListener<Pet>(MsgEventType.PetUpdate, OnpPetUpdate);
		MsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
	}

	public void ClearModule()
	{
		MsgDispatcher.RemoveListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, ItemChangeRedDot);
		MsgDispatcher.RemoveListener<Pet>(MsgEventType.PetUpdate, OnpPetUpdate);
		MsgDispatcher.RemoveListener<int>(MsgEventType.FunctionOpen, CheckFuncOpen);
		HeroModuleData hero = GameDataCenter.PlayerData.hero;
		GameDataCenter.PlayerData.hero = null;
		hero?.Clear();
		openHeroCount = 0;
	}

	[AsyncStateMachine(typeof(_003CSendWearEquip_003Ed__14))]
	public UniTask<bool> SendWearEquip(int heroCid, long equipId, int pos)
	{
		_003CSendWearEquip_003Ed__14 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.heroCid = heroCid;
		stateMachine.equipId = equipId;
		stateMachine.pos = pos;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendWearPet_003Ed__15))]
	public UniTask<bool> SendWearPet(int heroCid, long petId)
	{
		_003CSendWearPet_003Ed__15 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.heroCid = heroCid;
		stateMachine.petId = petId;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendClearHeroWearEquipsAndPet_003Ed__16))]
	public UniTask<bool> SendClearHeroWearEquipsAndPet(int heroCid)
	{
		_003CSendClearHeroWearEquipsAndPet_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.heroCid = heroCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void UpdateSkin(int heroCid, int skinCid)
	{
		if (heroModuleData.FindHeroDataByCid(heroCid, out var heroData))
		{
			heroData.skinCid = skinCid;
			MsgDispatcher.Broadcast(MsgEventType.Hero_SkinChanged, heroCid);
		}
	}

	void CNetHero.SC_notifyHeroActive(ISession session, HeroPOD heroPOD)
	{
		UpHeroByPOD(heroPOD);
	}

	void CNetHero.SC_notifyHeroAttrs(ISession session, HeroPOD heroPOD)
	{
		UpHeroByPOD(heroPOD);
	}

	ISession CNetHero.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	protected void ChangeData(HeroPOD pod)
	{
		HeroData heroData;
		if (TableCenter.hero.Get(pod.cid) == null)
		{
			LogGame.LogError($"Not Has CfgHero，The id is ={pod.id}");
		}
		else if (heroModuleData.FindHeroDataByCid(pod.cid, out heroData))
		{
			if (!heroData.isGeted)
			{
				InitHeroItemRedDot(pod.cid);
			}
			heroData.Sync(pod);
			MsgDispatcher.Broadcast(MsgEventType.OneHeroChanged, pod.cid);
			RefreshOneHeroRedDot(heroData);
		}
	}

	public void GetHeros(HeroClassType classType, List<HeroData> list)
	{
		foreach (KeyValuePair<int, HeroData> item in heroModuleData.dicCidHero)
		{
			CfgHero cfgData = item.Value.cfgData;
			if (!cfgData.IsHide && cfgData.HeroType == 1 && (classType == HeroClassType.None || classType == cfgData.HeroClass))
			{
				list.Add(item.Value);
			}
		}
	}

	public void GetOwnHeros(HeroClassType classType, List<HeroData> list)
	{
		foreach (KeyValuePair<int, HeroData> item in heroModuleData.dicCidHero)
		{
			CfgHero cfgData = item.Value.cfgData;
			if (!cfgData.IsHide && item.Value.isGeted && (classType == HeroClassType.None || classType == cfgData.HeroClass))
			{
				list.Add(item.Value);
			}
		}
	}

	public HeroData GetHero(int cid)
	{
		if (!heroModuleData.FindHeroDataByCid(cid, out var heroData))
		{
			return null;
		}
		return heroData;
	}

	public string GetHeroName(HeroData data)
	{
		if (data.cfgSoul.Type == 0)
		{
			return GameDataCenter.PlayerData.playerName;
		}
		return data.cfgData.Name;
	}

	public string GetSoulName(HeroData data)
	{
		CfgSoul cfgSoul = data.cfgSoul;
		if (cfgSoul.Type == 0 || cfgSoul.DefaultHero == data.cid)
		{
			return "";
		}
		return cfgSoul.Name;
	}

	public int GetNextExp(int heroLev)
	{
		return TableCenter.heroLevel.Get(heroLev)?.NextEXP ?? 0;
	}

	public List<UD_HereFeature> GetHeroFeatureCfgStars(int heroCid, int heroStar)
	{
		List<UD_HereFeature> list = new List<UD_HereFeature>();
		if (TableCenter.heroStar.heroIdStarMap.TryGetValue(heroCid, out var value))
		{
			CfgHeroStar cfgHeroStar = TableCenter.heroStar.Get(value.get_Item(heroStar));
			int count = value.Count;
			CfgHeroStar cfgHeroStar2 = null;
			for (int i = 0; i < count; i++)
			{
				cfgHeroStar2 = TableCenter.heroStar.Get(value.get_Item(i));
				if (cfgHeroStar2 != null && cfgHeroStar2.IsShowFeature)
				{
					UD_HereFeature uD_HereFeature = UD_HereFeature.NewFromPool();
					uD_HereFeature.Sync(cfgHeroStar.BigStar, cfgHeroStar2.Id);
					list.Add(uD_HereFeature);
				}
			}
		}
		return list;
	}

	public void UpHeroByPOD(HeroPOD pod)
	{
		ChangeData(pod);
		PODPool<HeroPOD>.Put(pod);
		RefreshRedDot();
	}

	public void UpHeroByPOD(HeroPOD pod, HeroPropUpdateType changeType)
	{
		UpHeroByPOD(pod);
		if ((changeType & HeroPropUpdateType.Pet) != 0)
		{
			MsgDispatcher.Broadcast(MsgEventType.PetChanged);
		}
		if ((changeType & HeroPropUpdateType.Equip) != 0)
		{
			MsgDispatcher.Broadcast(MsgEventType.EquipChanged);
		}
	}

	public void OnPetShowChange(HeroData heroData, bool isOn)
	{
		if (heroData != null)
		{
			heroData.showPet = isOn;
			PlayerModule.NetCore.CS_saveSettingData(heroData.cid.ToString(), isOn ? "1" : "0").Forget();
			MsgDispatcher.Broadcast(MsgEventType.PetModelShowChange);
		}
	}

	void CNetHero.SC_notifyUnWearAccessory(ISession session, int heroCid, int cid)
	{
		UnWearAccessory(heroCid, cid);
	}

	public void WearAccessory(int heroCid, int accCid)
	{
		if (heroModuleData.FindHeroDataByCid(heroCid, out var heroData))
		{
			heroData.accessories.Add(accCid);
			MsgDispatcher.Broadcast(MsgEventType.Hero_SkinChanged, heroCid);
		}
	}

	public void UnWearAccessory(int heroCid, int accCid)
	{
		if (heroModuleData.FindHeroDataByCid(heroCid, out var heroData))
		{
			heroData.accessories.Remove(accCid);
			MsgDispatcher.Broadcast(MsgEventType.Hero_SkinChanged, heroCid);
		}
	}

	public bool CheckHeroEquipmentRedDot(HeroData heroData)
	{
		int num = APIUIHeroInfo.LimitLvUnlockHeroEquipColumns.get_Item(0);
		if (heroData.level >= num && !heroData.IsWearEquip())
		{
			foreach (ItemEquipmentData value in GameDataCenter.PlayerData.item.equips.Values)
			{
				if (value.cfgData.WearableHeroClass.Contains(heroData.cfgData.HeroClass) && value.currWearer == null)
				{
					return true;
				}
			}
		}
		num = APIUIHeroInfo.LimitLvUnlockHeroPetColumn;
		if (heroData.level < num)
		{
			return false;
		}
		if (!heroData.IsWearPet())
		{
			List<Pet> petList = GameDataCenter.PlayerData.pet.GetPetList();
			for (int i = 0; i < petList.Count; i++)
			{
				if (petList.get_Item(i).currWearer == null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckHeroUpdateRedDot(HeroData heroData)
	{
		if (heroData.isMaxLvCanAwaken)
		{
			CfgHeroAwaken cfgHeroAwaken = heroData.GetCfgHeroAwaken(heroData.awakenLevel);
			if (cfgHeroAwaken.GoldCost.Count < 2)
			{
				return false;
			}
			int cid = cfgHeroAwaken.GoldCost.get_Item(0);
			int num = cfgHeroAwaken.GoldCost.get_Item(1);
			if (Singleton<ItemModule>.Instance.GetNum(cid) < num)
			{
				return false;
			}
			if (cfgHeroAwaken.Cost.Count < 2)
			{
				return false;
			}
			return Singleton<ItemModule>.Instance.GetNum(cfgHeroAwaken.Cost.get_Item(0)) >= cfgHeroAwaken.Cost.get_Item(1);
		}
		if (heroData.level >= heroData.maxLv)
		{
			return false;
		}
		int num2 = 0;
		num2 = TableCenter.heroLevel.Get(heroData.level).NextEXP;
		num2 -= heroData.exp;
		int num3 = APIUIHeroInfo.UpLvCostMoney.get_Item(1) * num2;
		if (Singleton<ItemModule>.Instance.GetNum(APIUIHeroInfo.UpLvCostMoney.get_Item(0)) < num3)
		{
			return false;
		}
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = num2;
		int num8 = 0;
		for (int i = 1; i < APIUIHeroInfo.UpLvCostItems.Count; i += APIUIHeroInfo.OneUpHeroLvCostCount)
		{
			num4 = APIUIHeroInfo.UpLvCostItems.get_Item(num8);
			num5 = APIUIHeroInfo.UpLvCostItems.get_Item(i);
			num6 = Singleton<ItemModule>.Instance.GetNum(num4);
			if (num6 > 0)
			{
				int num9 = Mathf.CeilToInt((float)num2 * 1f / (float)num5);
				if (num6 >= num9)
				{
					int num10 = (num7 + num9 * num5 - num2) * APIUIHeroInfo.UpLvCostMoney.get_Item(1);
					if (Singleton<ItemModule>.Instance.GetNum(APIUIHeroInfo.UpLvCostMoney.get_Item(0)) < num10)
					{
						return false;
					}
					return true;
				}
				num2 -= num6 * num5;
			}
			num8 += APIUIHeroInfo.OneUpHeroLvCostCount;
		}
		return false;
	}

	public bool CheckHeroEvolutionRedDot(HeroData heroData)
	{
		if (!heroData.isGeted)
		{
			return false;
		}
		CfgHeroStar cfgHeroStar = TableCenter.heroStar.MaxCfg(heroData.cid);
		if (cfgHeroStar != null && heroData.star >= cfgHeroStar.Star)
		{
			return false;
		}
		CfgHeroStar cfgStar = heroData.cfgStar;
		if (cfgStar.GoldCost.Count > 0 && Singleton<ItemModule>.Instance.GetNum(cfgStar.GoldCost.get_Item(0)) < cfgStar.GoldCost.get_Item(1))
		{
			return false;
		}
		if (cfgStar.Cost.Count > 0)
		{
			for (int i = 0; i < cfgStar.Cost.Count; i += 2)
			{
				int cid = cfgStar.Cost.get_Item(i);
				int num = cfgStar.Cost.get_Item(i + 1);
				if (Singleton<ItemModule>.Instance.GetNum(cid) < num)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckFateTrajectoryRedDot(HeroData heroData)
	{
		CfgHeroFateTrajectory nextCfgHeroFateTrajectory = heroData.NextCfgHeroFateTrajectory;
		if (nextCfgHeroFateTrajectory == null)
		{
			return false;
		}
		if (heroData.level < nextCfgHeroFateTrajectory.NeedHeroLevel)
		{
			return false;
		}
		if (nextCfgHeroFateTrajectory.GoldCost.Count > 0 && Singleton<ItemModule>.Instance.GetNum(nextCfgHeroFateTrajectory.GoldCost.get_Item(0)) < nextCfgHeroFateTrajectory.GoldCost.get_Item(1))
		{
			return false;
		}
		for (int i = 0; i < nextCfgHeroFateTrajectory.Cost.Count; i += 2)
		{
			int cid = nextCfgHeroFateTrajectory.Cost.get_Item(i);
			int num = nextCfgHeroFateTrajectory.Cost.get_Item(i + 1);
			if (Singleton<ItemModule>.Instance.GetNum(cid) < num)
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshOneHeroRedDot(HeroData hero)
	{
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.HeroEquipment, hero.cid, CheckHeroEquipmentRedDot(hero) ? 1 : 0);
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.HeroUpdate, hero.cid, CheckHeroUpdateRedDot(hero) ? 1 : 0);
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.HeroEvolution, hero.cid, CheckHeroEvolutionRedDot(hero) ? 1 : 0);
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.HeroTrajectory, hero.cid, CheckFateTrajectoryRedDot(hero) ? 1 : 0);
	}

	public void RefreshRedDot()
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10004))
		{
			return;
		}
		foreach (HeroData value in heroModuleData.dicCidHero.Values)
		{
			if (value.isGeted)
			{
				RefreshOneHeroRedDot(value);
			}
		}
	}

	public void ItemChangeRedDot(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (TableCenter.heroStar.DataList.get_Item(0).GoldCost.Count > 0 && itemData.cid == TableCenter.heroStar.DataList.get_Item(0).GoldCost.get_Item(0))
		{
			RefreshRedDot();
			return;
		}
		if (TableCenter.heroFateTrajectory.DataList.get_Item(0).GoldCost.Count > 0 && itemData.cid == TableCenter.heroFateTrajectory.DataList.get_Item(0).GoldCost.get_Item(0))
		{
			RefreshRedDot();
			return;
		}
		for (int i = 0; i < APIUIHeroInfo.UpLvCostItems.Count; i += APIUIHeroInfo.OneUpHeroLvCostCount)
		{
			if (itemData.cid == APIUIHeroInfo.UpLvCostItems.get_Item(i))
			{
				RefreshRedDot();
				return;
			}
		}
		CfgItem cfgData = itemData.cfgData;
		if (cfgData.Type == ItemType.Equip)
		{
			RefreshRedDot();
		}
		else if (cfgData.Type == ItemType.Basic && (cfgData.SubType == 1 || cfgData.SubType == 2 || cfgData.SubType == 3))
		{
			RefreshRedDot();
		}
	}

	private void OnpPetUpdate(Pet pet)
	{
		RefreshRedDot();
	}

	private void CheckFuncOpen(int functionType)
	{
		if (functionType == 10004)
		{
			RefreshRedDot();
		}
	}

	private void InitHeroItemRedDot(int heroCid)
	{
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.HeroItem, heroCid, 0L);
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.HeroEquipment, heroCid, heroCid);
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.HeroUpdate, heroCid, heroCid);
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.HeroEvolution, heroCid, heroCid);
		Singleton<RedDotManager>.Instance.AddNode(RedDotId.HeroTrajectory, heroCid, heroCid);
	}
}
