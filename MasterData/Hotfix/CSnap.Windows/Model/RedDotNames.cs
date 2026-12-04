namespace Model;

public static class RedDotNames
{
	public const string MAIN_ACCOUNT = "MAIN_ACCOUNT";

	public const string MAIN_ANNOUNCEMENT = "MAIN_ANNOUNCEMENT";

	public const string MAIN_EMAIL = "MAIN_EMAIL";

	public const string MAIN_SHOP = "MAIN_SHOP";

	public const string MAIN_SEASON = "MAIN_SEASON";

	public const string MAIN_ROLE = "MAIN_ROLE";

	public const string MAIN_BAG = "MAIN_BAG";

	public const string MAIN_FRIEND = "MAIN_FRIEND";

	public const string MAIN_TOWER = "MAIN_TOWER";

	public const string MAIN_BDCOMPENDIUM = "MAIN_BDCOMPENDIUM";

	public const string MAIN_ACTIVITY = "MAIN_ACTIVITY";

	public const string MAIN_LOTTERY = "MAIN_LOTTERY";

	public const string MAIN_SETTING = "MAIN_SETTING";

	public const string MAIN_CHAT = "MAIN_CHAT";

	public const string MAIN_ACCOUNT_HEAD = "MAIN_ACCOUNT/HEAD";

	public const string MAIN_ACCOUNT_HEAD_DECORATION = "MAIN_ACCOUNT/HEAD/DECORATION";

	public const string MAIN_ACCOUNT_LEVEL = "MAIN_ACCOUNT/LEVEL";

	public const string MAIN_SHOP_PAGE = "MAIN_SHOP/PAGE";

	public const string MAIN_ROLE_ROLE = "MAIN_ROLE/ROLE";

	public const string MAIN_ROLE_ROLE_MUL_ROLE = "MAIN_ROLE/ROLE/MUL_ROLE";

	public const string MAIN_ROLE_DECORATION = "MAIN_ROLE/DECORATION";

	public const string MAIN_ROLE_DECORATION_AVATARDECORATION = "MAIN_ROLE/DECORATION/AVATARDECORATION";

	public const string MAIN_ROLE_DECORATION_AVATARDECORATION_MUL_AVADECOR = "MAIN_ROLE/DECORATION/AVATARDECORATION/MUL_AVADECOR";

	public const string MAIN_ROLE_DECORATION_AVATARTRAILING = "MAIN_ROLE/DECORATION/AVATARTRAILING";

	public const string MAIN_BAG_MUL_TAG = "MAIN_BAG/MUL_TAG";

	public const string MAIN_FRIEND_APPLY = "MAIN_FRIEND/MAIN_FRIEND_APPLY";

	public const string MAIN_FRIEND_NEWFRIEND = "MAIN_FRIEND/MAIN_FRIEND_NEWFRIEND";

	public const string TOWER_DAILYREWARD = "MAIN_TOWER/TOWER_DAILY_REWAED";

	public const string TOWER_TOWERLIST_MUL_TYPE = "MAIN_TOWER/TOWER_TOWERLIST_MUL_TYPE";

	public const string MAIN_BDCOMPENDIUM_ROLE_MUL = "MAIN_BDCOMPENDIUM/ROLE_MUL";

	public const string MAIN_SETTING_PAGE_ACCOUNT = "MAIN_SETTING/PAGE_ACCOUNT";

	public const string MAIN_SETTING_SUB_PAGE_ACCOUNT = "MAIN_SETTING/PAGE_ACCOUNT/SUB_PAGE_ACCOUNT";

	public const string CUSTOMER_SERVICE_RED = "MAIN_SETTING/PAGE_ACCOUNT/SUB_PAGE_ACCOUNT/CUSTOMER_SERVICE_RED";

	public const string PLAYER_GUEST_RED = "MAIN_SETTING/PAGE_ACCOUNT/SUB_PAGE_ACCOUNT/PLAYER_GUEST_RED";

	public static string GetRedDotNameByFuncId(int funcId)
	{
		return funcId switch
		{
			1000 => "MAIN_ROLE", 
			1100 => "MAIN_SHOP", 
			1500 => "MAIN_BDCOMPENDIUM", 
			2100 => "MAIN_ACTIVITY", 
			2300 => "MAIN_SETTING", 
			2400 => "MAIN_ANNOUNCEMENT", 
			2700 => "MAIN_SEASON", 
			1700 => "MAIN_EMAIL", 
			1800 => "MAIN_FRIEND", 
			1600 => "MAIN_BAG", 
			_ => string.Empty, 
		};
	}
}
