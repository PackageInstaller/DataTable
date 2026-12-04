using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ITEM_TYPE
{
	[OriginalName("I_T_None")]
	ITNone = 0,
	[OriginalName("I_T_GOLD")]
	ITGold = 1,
	[OriginalName("I_T_DIAMOND")]
	ITDiamond = 2,
	[OriginalName("I_T_Exp")]
	ITExp = 3,
	[OriginalName("I_T_Export_Coin")]
	ITExportCoin = 5,
	[OriginalName("I_T_RESURGENCE_COIN")]
	ITResurgenceCoin = 99,
	[OriginalName("I_T_Role")]
	ITRole = 100,
	[OriginalName("I_T_Role_fragment")]
	ITRoleFragment = 101,
	[OriginalName("I_T_Decoration_Head")]
	ITDecorationHead = 102,
	[OriginalName("I_T_Decoration_Frame")]
	ITDecorationFrame = 103,
	[OriginalName("I_T_Time_Treasure_Chest")]
	ITTimeTreasureChest = 104,
	[OriginalName("I_T_Role_Skin")]
	ITRoleSkin = 105,
	[OriginalName("I_T_Weapon_Skin")]
	ITWeaponSkin = 106,
	[OriginalName("I_T_Password_Book")]
	ITPasswordBook = 107,
	[OriginalName("I_T_DS_Box")]
	ITDsBox = 108,
	[OriginalName("I_T_DS_Box_Key")]
	ITDsBoxKey = 109,
	[OriginalName("I_T_Weapon_Skin_Variant")]
	ITWeaponSkinVariant = 110,
	[OriginalName("I_T_Role_Bd")]
	ITRoleBd = 111,
	[OriginalName("I_T_Skin_Piece")]
	ITSkinPiece = 112,
	[OriginalName("I_T_Ammo_Box")]
	ITAmmoBox = 113,
	[OriginalName("I_T_Activity_Score")]
	ITActivityScore = 114,
	[OriginalName("I_T_Lottery_Table_Ticket")]
	ITLotteryTableTicket = 115,
	[OriginalName("I_T_BP_Exp")]
	ITBpExp = 116,
	[OriginalName("I_T_Treasure_Chest_Quicken")]
	ITTreasureChestQuicken = 117,
	[OriginalName("I_T_Skin_Card")]
	ITSkinCard = 118,
	[OriginalName("I_T_Avatar_Decoration")]
	ITAvatarDecoration = 119,
	[OriginalName("I_T_ResourcePack")]
	ITResourcePack = 905,
	[OriginalName("I_T_ChooseBox")]
	ITChooseBox = 906,
	[OriginalName("I_T_Normal")]
	ITNormal = 907,
	[OriginalName("I_T_Autogrow_Normal")]
	ITAutogrowNormal = 908,
	[OriginalName("I_T_Resource")]
	ITResource = 909
}
