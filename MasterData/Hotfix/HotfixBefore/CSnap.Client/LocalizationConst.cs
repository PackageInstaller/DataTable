namespace CSnap.Client;

public static class LocalizationConst
{
	public enum LANGUAGE_ID_MESSAGE_TIPS
	{
		ResourceBarTenThousand = 295,
		RoleGradeItemError = 7200,
		InputUserName = 9038,
		InvaildRoomId = 9042,
		TickOutRoom = 9043,
		InputRoomName = 9044,
		SelectMap = 9045,
		SelectMode = 9046,
		ComingSoon = 9047,
		NoCaptain = 9048,
		CannotJoinRoom = 9037,
		NotAllPrepare = 9068,
		TroopInBattle = 9049,
		ChangeBattleTroop = 9050,
		AgressService = 765,
		BadRoom_InTeam = 18128
	}

	public enum LANGUAGE_ID_MESSAGE_BOX
	{
		HttpDisconnect = 9040,
		TCPDisconnect = 9041,
		SCLogout = 9110,
		SCRejectLogin = 9152,
		TCPReconnect = 9111,
		NoneUser = 9039,
		ForceReConnect = 994
	}

	public enum LANGUAGE_ID_ITEM_QUALITY
	{
		White = 194274,
		Common = 69,
		Rare = 8271,
		Legendary = 8272,
		Epic = 110168
	}

	public enum PLAYER_ACTIVITY_STATE
	{
		Online = 368,
		Matching = 672,
		InGame = 981,
		InBattle = 369,
		InTeamNoNum = 301,
		InRoomNoNum = 110238,
		InTeam = 982,
		InRoom = 983,
		BanPick = Matching
	}

	public enum LANGUAGE_ID_NUM_UNIT
	{
		Million = 110003,
		Billion
	}

	public const ulong K_LANGUAGE_250 = 250uL;
}
