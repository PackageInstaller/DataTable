using System;
using System.Collections.Generic;
using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class PlayerData
{
	public long pid;

	public string uid;

	public int guid;

	public string openId;

	public int roleCid;

	public long createTime;

	public string areaId;

	public string gameServerId;

	public string sdkName;

	public string channelNo;

	public int level;

	public int exp;

	public string playerName;

	public int avatar;

	public int avatarFrame;

	public string intro;

	public int title;

	public List<int> kanbanList;

	public int payPoint;

	public int sumPay;

	public int forewordProgress;

	public List<int> functionTypes;

	public Dictionary<int, int> playerParams;

	public SoulModuleData soul;

	public ItemModuleData item;

	public List<int> equipSkins;

	public HeroModuleData hero;

	public FormationModuleData formation;

	public QuestModuleData quest;

	public int newMailCount;

	public long portableItemId;

	public MallModuleData Mall;

	public PetModuleData pet;

	public int petIncubateFatigue;

	public FriendModuleData friend;

	public SettingModuleData setting;

	public MainCityData mainCityData;

	public GuideModuleData guide;

	public SkinModuleData skin;

	public List<int> unlockMusics;

	public List<int> favorMusics;

	public List<int> unlockCustomUIBG;

	public int phoneBackground;

	public int soulBackground;

	public List<LotteryData> lotterys;

	public Dictionary<int, int> lotteryInsureCount;

	public ChatModuleData chat;

	public List<int> unlockAvatars;

	public List<int> unlockAvatarFrames;

	public int chatFrame;

	public int birthday;

	public DateTime birthdayChangeTime;

	public bool allShowPet;

	public int todayGiveGiftCount;

	public Dictionary<int, int> basicItems;

	public int nextRecoveryEnergyTime;

	public DateTime lastLoginTime;

	public List<StoryPOD> curStory;

	public OperationsEventModuleData operationsEvent;

	public SignInModuleData signIn;

	public Dictionary<int, int> exchangeRecords;

	public TowerModuleData tower;

	public PetEggChallengeModuleData petEggChallenge;

	public HashSet<int> triggeredSmallTheaters;

	public int todayDatingCount;

	public List<int> finishedDatingList;

	public TerminologyArchiveModuleData terminologyArchive;

	public PlayerPhasingLayerData phasingLayer;

	public int currProfileCardTheme;

	public List<int> unlockProfileCardThemes;

	public Dictionary<int, int> profileShowHeroes;

	public int worldBossHighRank;

	public int worldBossHighRankType;

	public int lastChangeNameTime;

	public RoleGender gender => TableCenter.role.Get(roleCid).Gender;
}
