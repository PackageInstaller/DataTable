using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.PlayerModule;

public class GiftManager : BasePlay<EHeroEvent>
{
	protected override void OnCreate()
	{
		base.OnCreate();
		RegisterNetListener();
		RegisterReddot();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		OnUnregisterEvents();
	}

	public void RegisterNetListener()
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroNumChange, OnHeroNumChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroFurnitureChange, OnHeroFurnitureChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroFavorRewardChange, OnHeroFavorRewardChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
	}

	public void OnUnregisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroNumChange, OnHeroNumChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroFurnitureChange, OnHeroFurnitureChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroFavorRewardChange, OnHeroFavorRewardChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
	}

	public void RegisterReddot()
	{
		foreach (KeyValuePair<ulong, HeroData> item in AzurWorld.heroMgr.GetNormalHero())
		{
			AddRedot(item.Value);
		}
	}

	public void AddRedot(HeroData heroData)
	{
		if (AzurWorld.RedDotMgr.GetRedDot($"Gift_{heroData.guid}") == null)
		{
			AzurWorld.RedDotMgr.RegistRedDot($"Gift_{heroData.guid}");
			AzurWorld.RedDotMgr.RegistRedDot($"GiftNormalPresent_{heroData.guid}", CheckCanSendGift, isRefresh: true);
			AzurWorld.RedDotMgr.RegistRedDot($"Favor_{heroData.guid}", CheckFavor, isRefresh: true);
		}
	}

	private void OnHeroNumChange(EWorldEvent id, VarList args)
	{
		ulong num = args.GetUlong(0);
		if (AzurWorld.RedDotMgr.GetRedDot($"Gift_{num}") == null)
		{
			AddRedot(AzurWorld.heroMgr.GetHero(num));
		}
	}

	public void OnHeroFurnitureChange(EWorldEvent worldEvent, VarList args)
	{
		ulong num = args.GetUlong(0);
		AzurWorld.RedDotMgr.MarkDirtyTree($"Gift_{num}");
	}

	public void onEvent_refreshBag(EBagEvent bagChange, VarList args)
	{
		foreach (KeyValuePair<ulong, HeroData> item in AzurWorld.heroMgr.GetNormalHero())
		{
			AzurWorld.RedDotMgr.MarkDirtyTree($"Gift_{item.Key}");
		}
	}

	public bool CheckCanSendGift(RedDotNode node)
	{
		ulong heroGuid = ulong.Parse(node.name.Split('_')[1]);
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		int num = TDGameExtend.intVal(TDGameTable.GetData("HERO_FAVORABILITY_GIFT_NUM"));
		List<int> allDataKeys = TDHeroFavorabilityGiftTable.getAllDataKeys();
		if (allDataKeys == null)
		{
			return false;
		}
		for (int i = 0; i < allDataKeys.Count; i++)
		{
			if (AzurWorld.BagMgr.getItemNumByItemId(allDataKeys.get_Item(i)) > 0 && hero.dailyGiftNum < num)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCanSendFurniture(RedDotNode node)
	{
		ulong heroGuid = ulong.Parse(node.name.Split('_')[1]);
		int num = int.Parse(node.name.Split('_')[2]);
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (AzurWorld.BagMgr.getItemNumByItemId(num) > 0 && (hero.furnitures == null || !hero.furnitures.Contains(num)))
		{
			return true;
		}
		return false;
	}

	private bool CheckFavor(RedDotNode node)
	{
		ulong heroGuid = ulong.Parse(node.name.Split('_')[1]);
		return AzurWorld.heroMgr.GetHero(heroGuid).storeFavorRewards.Count > 0;
	}

	public void OnHeroFavorRewardChange(EWorldEvent worldEvent, VarList args)
	{
		ulong num = args.GetUlong(0);
		AzurWorld.RedDotMgr.MarkDirtyTree($"Favor_{num}");
	}

	public void reqSendgift(CSSendHeroGift data)
	{
		HeroData hero = AzurWorld.heroMgr.GetHeroByConfigId((int)data.heroId);
		int beforeFavorLv = hero.favorabilityLevel;
		bool isMaxLevel = beforeFavorLv >= TDHeroFavorabilityExpTable.getMaxFavorabilityLevel();
		int beforeExp = TDHeroFavorabilityExpTable.getFavorabilityTotalExp(beforeFavorLv - 1) + hero.favorabilityExp;
		NetManager.SendMessage(CSProtoIDType.CSProtoSendHeroGift, data, (int errcode, object obj) =>
		{
			SCSendHeroGift sCSendHeroGift = obj as SCSendHeroGift;
			bool flag = sCSendHeroGift.itemType == 110;
			bool value = false;
			if (flag)
			{
				value = TDHeroFavorabilityGiftTable.isFavor((int)sCSendHeroGift.itemId, (int)sCSendHeroGift.heroId);
			}
			int value2 = -1;
			if (!isMaxLevel)
			{
				value2 = TDHeroFavorabilityExpTable.getFavorabilityTotalExp(hero.favorabilityLevel - 1) + hero.favorabilityExp - beforeExp;
			}
			EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.OnPresentChange, VarList.Get().AddBool(flag).AddBool(value)
				.AddInt((int)sCSendHeroGift.heroId)
				.AddInt(value2)
				.AddInt(beforeFavorLv));
		});
	}
}
