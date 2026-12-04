namespace CSnap.Client;

public static class CommandConst
{
	public enum CommandPriority
	{
		ChangeName = 500,
		TutorialScene = 490,
		CRBoxShow = 230,
		CRBoxTemp = 220,
		PlayerLevelUp = 160,
		NewRoleShow = 150,
		FunctionOpen = 140,
		Guide = 130,
		VIPCardShow = 120,
		BattleSeasonResult = 115,
		TrearureChest = 110,
		FacePicture = 100,
		ActivityFuncOpen = 90,
		PopupGift = 85,
		FirstRecharge = 80,
		ItemExpire = 50,
		Announcement = 30,
		StoreScore = 25,
		TrialCardExpired = 20,
		Normal = 10,
		UserCredit = 5,
		Activity = 0
	}

	public enum CommandGroupType
	{
		Lobby = 0,
		Default = 99
	}
}
