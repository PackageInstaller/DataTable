using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.FunctionModuleForbid;

public static class FunctionModuleForbidHelper
{
	public static void AddDefaultFlyMsgForbidActionsToBuildingReason()
	{
		ForbidReasonBuilder reasonBuilder = AzurWorld.FunctionModuleForbidMgr.reasonBuilder;
		if (reasonBuilder.isBuilding)
		{
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.SpecialInteract, "notice_transform_08");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.OpenUI, "notice_common_cannotOpen");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.SwitchHero, "notice_transform_01");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Bag, "notice_transform_03");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Formation, "notice_transform_02");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.OpenHeroPage, "notice_transform_04");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Mount, "notice_transform_07");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Home, "notice_transform_05");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.MapTransfer, "notice_transform_06");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Photo, "notice_pagePhoto_04");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Pet, "notice_common_cannotOpen");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.PetCatch, "notice_pet_can_not_catch");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.MoneyShop, "notice_common_cannotOpen");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.KiboDuel, "notice_transform_09");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Dungeon, "notice_transform_09");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Rogue, "notice_transform_09");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.ChangeTaskTrack, "notice_common_cannot_set_trace_task");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.CustomizeCharacterImage, "notice_common_cannotOpen");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.OpenPlayerCardPage, "notice_common_cannotOpen");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.PamiMailBox, "notice_common_cannotOpen");
		}
	}

	public static void AddDefaultCloseUIActionToBuildingReason()
	{
		ForbidReasonBuilder reasonBuilder = AzurWorld.FunctionModuleForbidMgr.reasonBuilder;
		if (reasonBuilder.isBuilding)
		{
			reasonBuilder.AddCloseUIPageAction(EForbidModuleType.PamiMailBox, "pagePamiMailbox");
		}
	}
}
