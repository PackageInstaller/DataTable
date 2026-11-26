using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleGiftFurnitureInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(51);
	}

	public override void OnExecute()
	{
		AzurWorld.DialogueInteractMgr.AddTriggerForbidReason("HomeDormRoleGiftFurnitureInteract");
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
		AzurWorld.StoryMgr.Stop();
		LuaShitManager.L_ShopStore.DoAction<int, Action>("req_listShopItems", 210000, null);
	}

	public override string GetContentDesc()
	{
		return TDWordsTable.Get("dialogueInteract_homeDormRoleGiftFurniture");
	}

	private void OnPageClose(EUIStatus euiStatus, VarList varList)
	{
		if (!(varList.GetString(0) != "PageDialogueInteract"))
		{
			int num = AzurWorld.HomeDormMgr.OnGetCurRoleId();
			ulong guid = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(num).guid;
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("heroID", num);
			luaOptions.Set("heroGuid", guid);
			luaOptions.Set("bReddot", val: false);
			luaOptions.Set("bShowListOnInit", val: true);
			luaOptions.Set("showListIndexOnInit", 1);
			UIManager.Open("PageGiveGift", luaOptions);
			UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
			AzurWorld.DialogueInteractMgr.RemoveTriggerForbidReason("HomeDormRoleGiftFurnitureInteract");
		}
	}
}
