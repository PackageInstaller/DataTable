using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class PlayerPOD : IPOD
{
	public static readonly Func<PlayerPOD> FACTORY = () => new PlayerPOD();

	public static Func<PlayerPOD> DynamicFactory = FACTORY;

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

	private List<int> m_kanban;

	public int payPoint;

	public int sumPay;

	private List<int> m_functionTypes;

	private Dictionary<int, int> m_playerParams;

	private Dictionary<string, string> m_settingData;

	private Dictionary<int, int> m_basicItems;

	private List<ItemPOD> m_items;

	private Dictionary<int, long> m_itemCdInfo;

	private Dictionary<int, int> m_itemDebts;

	private Dictionary<int, int> m_exchangeRecords;

	private List<SoulPOD> m_souls;

	private List<HeroPOD> m_heros;

	public int defFormId;

	private List<FormationPOD> m_forms;

	private List<QuestPOD> m_quests;

	private List<int> m_committedQuestList;

	private List<int> m_givenUpQuestList;

	private List<int> m_trackQuestCids;

	public int newMailCount;

	private List<int> m_equipSkins;

	public long portableItemId;

	private Dictionary<int, int> m_mallBuyCountRecords;

	private Dictionary<int, int> m_mallStartSellTime;

	private Dictionary<int, int> m_payCount;

	private Dictionary<int, int> m_monthCard;

	private List<PetPOD> m_pets;

	public int petBagCapacity;

	public int petIncubateFatigue;

	public MainCityPOD mainCityPOD;

	private List<LevelRecordPOD> m_levelRecords;

	private List<FriendPOD> m_friends;

	private Dictionary<int, int> m_currentGuide;

	private Dictionary<int, int> m_finishGuide;

	public bool disableGuide;

	public int forewordProgress;

	private List<StoryPOD> m_currStory;

	private List<SkinPOD> m_skins;

	private List<int> m_unlockCustomUIBG;

	public int phoneBackground;

	private List<int> m_unlockMusics;

	private List<int> m_favorMusics;

	private List<int> m_finishedChallengeLevels;

	private List<LotteryPOD> m_lotterys;

	public int nextRecoveryEnergyTime;

	private List<int> m_unlockChatEmojiGroup;

	private List<int> m_unlockChatFrames;

	private List<int> m_unlockAvatars;

	private List<int> m_unlockAvatarFrames;

	private List<int> m_unlockTitle;

	public ChatRoomPOD chatRoom;

	public int chatFrame;

	public int messagesCount;

	public int soulBackgroud;

	public int lastLoginTime;

	public int birthday;

	public int birthdayChangeTime;

	private List<int> m_unlockedAccessory;

	public int todayGiveGiftCount;

	private Dictionary<int, OperationEventInfoPOD> m_opEventsInfos;

	private Dictionary<int, OperationEventDataPOD> m_opEventsDatas;

	public int signInfo;

	public int signInTotalCount;

	public int tmp1;

	public int tmp2;

	private Dictionary<int, int> m_towerFloor;

	public int lastChallengePetEggTime;

	private List<int> m_triggeredSmallTheaters;

	private List<SMSPOD> m_smsList;

	private List<int> m_finishedSMSList;

	public int todayDatingCount;

	private List<int> m_finishedDatingList;

	private Dictionary<int, bool> m_keywords;

	private Dictionary<int, int> m_lotteryInsureCount;

	public int currProfileCardTheme;

	private List<int> m_unlockProfileCardThemes;

	private Dictionary<int, int> m_profileShowHeroes;

	public int worldBossHighRankType;

	public int worldBossHighRank;

	public int lastChangeNameTime;

	public List<int> kanban
	{
		get
		{
			if (m_kanban == null)
			{
				m_kanban = new List<int>();
			}
			return m_kanban;
		}
		private set
		{
			m_kanban = value;
		}
	}

	public List<int> unsafe_kanban
	{
		get
		{
			return m_kanban;
		}
		set
		{
			m_kanban = value;
		}
	}

	public List<int> functionTypes
	{
		get
		{
			if (m_functionTypes == null)
			{
				m_functionTypes = new List<int>();
			}
			return m_functionTypes;
		}
		private set
		{
			m_functionTypes = value;
		}
	}

	public List<int> unsafe_functionTypes
	{
		get
		{
			return m_functionTypes;
		}
		set
		{
			m_functionTypes = value;
		}
	}

	public Dictionary<int, int> playerParams
	{
		get
		{
			if (m_playerParams == null)
			{
				m_playerParams = new Dictionary<int, int>();
			}
			return m_playerParams;
		}
		private set
		{
			m_playerParams = value;
		}
	}

	public Dictionary<int, int> unsafe_playerParams
	{
		get
		{
			return m_playerParams;
		}
		set
		{
			m_playerParams = value;
		}
	}

	public Dictionary<string, string> settingData
	{
		get
		{
			if (m_settingData == null)
			{
				m_settingData = new Dictionary<string, string>();
			}
			return m_settingData;
		}
		private set
		{
			m_settingData = value;
		}
	}

	public Dictionary<string, string> unsafe_settingData
	{
		get
		{
			return m_settingData;
		}
		set
		{
			m_settingData = value;
		}
	}

	public Dictionary<int, int> basicItems
	{
		get
		{
			if (m_basicItems == null)
			{
				m_basicItems = new Dictionary<int, int>();
			}
			return m_basicItems;
		}
		private set
		{
			m_basicItems = value;
		}
	}

	public Dictionary<int, int> unsafe_basicItems
	{
		get
		{
			return m_basicItems;
		}
		set
		{
			m_basicItems = value;
		}
	}

	public List<ItemPOD> items
	{
		get
		{
			if (m_items == null)
			{
				m_items = new List<ItemPOD>();
			}
			return m_items;
		}
		private set
		{
			m_items = value;
		}
	}

	public List<ItemPOD> unsafe_items
	{
		get
		{
			return m_items;
		}
		set
		{
			m_items = value;
		}
	}

	public Dictionary<int, long> itemCdInfo
	{
		get
		{
			if (m_itemCdInfo == null)
			{
				m_itemCdInfo = new Dictionary<int, long>();
			}
			return m_itemCdInfo;
		}
		private set
		{
			m_itemCdInfo = value;
		}
	}

	public Dictionary<int, long> unsafe_itemCdInfo
	{
		get
		{
			return m_itemCdInfo;
		}
		set
		{
			m_itemCdInfo = value;
		}
	}

	public Dictionary<int, int> itemDebts
	{
		get
		{
			if (m_itemDebts == null)
			{
				m_itemDebts = new Dictionary<int, int>();
			}
			return m_itemDebts;
		}
		private set
		{
			m_itemDebts = value;
		}
	}

	public Dictionary<int, int> unsafe_itemDebts
	{
		get
		{
			return m_itemDebts;
		}
		set
		{
			m_itemDebts = value;
		}
	}

	public Dictionary<int, int> exchangeRecords
	{
		get
		{
			if (m_exchangeRecords == null)
			{
				m_exchangeRecords = new Dictionary<int, int>();
			}
			return m_exchangeRecords;
		}
		private set
		{
			m_exchangeRecords = value;
		}
	}

	public Dictionary<int, int> unsafe_exchangeRecords
	{
		get
		{
			return m_exchangeRecords;
		}
		set
		{
			m_exchangeRecords = value;
		}
	}

	public List<SoulPOD> souls
	{
		get
		{
			if (m_souls == null)
			{
				m_souls = new List<SoulPOD>();
			}
			return m_souls;
		}
		private set
		{
			m_souls = value;
		}
	}

	public List<SoulPOD> unsafe_souls
	{
		get
		{
			return m_souls;
		}
		set
		{
			m_souls = value;
		}
	}

	public List<HeroPOD> heros
	{
		get
		{
			if (m_heros == null)
			{
				m_heros = new List<HeroPOD>();
			}
			return m_heros;
		}
		private set
		{
			m_heros = value;
		}
	}

	public List<HeroPOD> unsafe_heros
	{
		get
		{
			return m_heros;
		}
		set
		{
			m_heros = value;
		}
	}

	public List<FormationPOD> forms
	{
		get
		{
			if (m_forms == null)
			{
				m_forms = new List<FormationPOD>();
			}
			return m_forms;
		}
		private set
		{
			m_forms = value;
		}
	}

	public List<FormationPOD> unsafe_forms
	{
		get
		{
			return m_forms;
		}
		set
		{
			m_forms = value;
		}
	}

	public List<QuestPOD> quests
	{
		get
		{
			if (m_quests == null)
			{
				m_quests = new List<QuestPOD>();
			}
			return m_quests;
		}
		private set
		{
			m_quests = value;
		}
	}

	public List<QuestPOD> unsafe_quests
	{
		get
		{
			return m_quests;
		}
		set
		{
			m_quests = value;
		}
	}

	public List<int> committedQuestList
	{
		get
		{
			if (m_committedQuestList == null)
			{
				m_committedQuestList = new List<int>();
			}
			return m_committedQuestList;
		}
		private set
		{
			m_committedQuestList = value;
		}
	}

	public List<int> unsafe_committedQuestList
	{
		get
		{
			return m_committedQuestList;
		}
		set
		{
			m_committedQuestList = value;
		}
	}

	public List<int> givenUpQuestList
	{
		get
		{
			if (m_givenUpQuestList == null)
			{
				m_givenUpQuestList = new List<int>();
			}
			return m_givenUpQuestList;
		}
		private set
		{
			m_givenUpQuestList = value;
		}
	}

	public List<int> unsafe_givenUpQuestList
	{
		get
		{
			return m_givenUpQuestList;
		}
		set
		{
			m_givenUpQuestList = value;
		}
	}

	public List<int> trackQuestCids
	{
		get
		{
			if (m_trackQuestCids == null)
			{
				m_trackQuestCids = new List<int>();
			}
			return m_trackQuestCids;
		}
		private set
		{
			m_trackQuestCids = value;
		}
	}

	public List<int> unsafe_trackQuestCids
	{
		get
		{
			return m_trackQuestCids;
		}
		set
		{
			m_trackQuestCids = value;
		}
	}

	public List<int> equipSkins
	{
		get
		{
			if (m_equipSkins == null)
			{
				m_equipSkins = new List<int>();
			}
			return m_equipSkins;
		}
		private set
		{
			m_equipSkins = value;
		}
	}

	public List<int> unsafe_equipSkins
	{
		get
		{
			return m_equipSkins;
		}
		set
		{
			m_equipSkins = value;
		}
	}

	public Dictionary<int, int> mallBuyCountRecords
	{
		get
		{
			if (m_mallBuyCountRecords == null)
			{
				m_mallBuyCountRecords = new Dictionary<int, int>();
			}
			return m_mallBuyCountRecords;
		}
		private set
		{
			m_mallBuyCountRecords = value;
		}
	}

	public Dictionary<int, int> unsafe_mallBuyCountRecords
	{
		get
		{
			return m_mallBuyCountRecords;
		}
		set
		{
			m_mallBuyCountRecords = value;
		}
	}

	public Dictionary<int, int> mallStartSellTime
	{
		get
		{
			if (m_mallStartSellTime == null)
			{
				m_mallStartSellTime = new Dictionary<int, int>();
			}
			return m_mallStartSellTime;
		}
		private set
		{
			m_mallStartSellTime = value;
		}
	}

	public Dictionary<int, int> unsafe_mallStartSellTime
	{
		get
		{
			return m_mallStartSellTime;
		}
		set
		{
			m_mallStartSellTime = value;
		}
	}

	public Dictionary<int, int> payCount
	{
		get
		{
			if (m_payCount == null)
			{
				m_payCount = new Dictionary<int, int>();
			}
			return m_payCount;
		}
		private set
		{
			m_payCount = value;
		}
	}

	public Dictionary<int, int> unsafe_payCount
	{
		get
		{
			return m_payCount;
		}
		set
		{
			m_payCount = value;
		}
	}

	public Dictionary<int, int> monthCard
	{
		get
		{
			if (m_monthCard == null)
			{
				m_monthCard = new Dictionary<int, int>();
			}
			return m_monthCard;
		}
		private set
		{
			m_monthCard = value;
		}
	}

	public Dictionary<int, int> unsafe_monthCard
	{
		get
		{
			return m_monthCard;
		}
		set
		{
			m_monthCard = value;
		}
	}

	public List<PetPOD> pets
	{
		get
		{
			if (m_pets == null)
			{
				m_pets = new List<PetPOD>();
			}
			return m_pets;
		}
		private set
		{
			m_pets = value;
		}
	}

	public List<PetPOD> unsafe_pets
	{
		get
		{
			return m_pets;
		}
		set
		{
			m_pets = value;
		}
	}

	public List<LevelRecordPOD> levelRecords
	{
		get
		{
			if (m_levelRecords == null)
			{
				m_levelRecords = new List<LevelRecordPOD>();
			}
			return m_levelRecords;
		}
		private set
		{
			m_levelRecords = value;
		}
	}

	public List<LevelRecordPOD> unsafe_levelRecords
	{
		get
		{
			return m_levelRecords;
		}
		set
		{
			m_levelRecords = value;
		}
	}

	public List<FriendPOD> friends
	{
		get
		{
			if (m_friends == null)
			{
				m_friends = new List<FriendPOD>();
			}
			return m_friends;
		}
		private set
		{
			m_friends = value;
		}
	}

	public List<FriendPOD> unsafe_friends
	{
		get
		{
			return m_friends;
		}
		set
		{
			m_friends = value;
		}
	}

	public Dictionary<int, int> currentGuide
	{
		get
		{
			if (m_currentGuide == null)
			{
				m_currentGuide = new Dictionary<int, int>();
			}
			return m_currentGuide;
		}
		private set
		{
			m_currentGuide = value;
		}
	}

	public Dictionary<int, int> unsafe_currentGuide
	{
		get
		{
			return m_currentGuide;
		}
		set
		{
			m_currentGuide = value;
		}
	}

	public Dictionary<int, int> finishGuide
	{
		get
		{
			if (m_finishGuide == null)
			{
				m_finishGuide = new Dictionary<int, int>();
			}
			return m_finishGuide;
		}
		private set
		{
			m_finishGuide = value;
		}
	}

	public Dictionary<int, int> unsafe_finishGuide
	{
		get
		{
			return m_finishGuide;
		}
		set
		{
			m_finishGuide = value;
		}
	}

	public List<StoryPOD> currStory
	{
		get
		{
			if (m_currStory == null)
			{
				m_currStory = new List<StoryPOD>();
			}
			return m_currStory;
		}
		private set
		{
			m_currStory = value;
		}
	}

	public List<StoryPOD> unsafe_currStory
	{
		get
		{
			return m_currStory;
		}
		set
		{
			m_currStory = value;
		}
	}

	public List<SkinPOD> skins
	{
		get
		{
			if (m_skins == null)
			{
				m_skins = new List<SkinPOD>();
			}
			return m_skins;
		}
		private set
		{
			m_skins = value;
		}
	}

	public List<SkinPOD> unsafe_skins
	{
		get
		{
			return m_skins;
		}
		set
		{
			m_skins = value;
		}
	}

	public List<int> unlockCustomUIBG
	{
		get
		{
			if (m_unlockCustomUIBG == null)
			{
				m_unlockCustomUIBG = new List<int>();
			}
			return m_unlockCustomUIBG;
		}
		private set
		{
			m_unlockCustomUIBG = value;
		}
	}

	public List<int> unsafe_unlockCustomUIBG
	{
		get
		{
			return m_unlockCustomUIBG;
		}
		set
		{
			m_unlockCustomUIBG = value;
		}
	}

	public List<int> unlockMusics
	{
		get
		{
			if (m_unlockMusics == null)
			{
				m_unlockMusics = new List<int>();
			}
			return m_unlockMusics;
		}
		private set
		{
			m_unlockMusics = value;
		}
	}

	public List<int> unsafe_unlockMusics
	{
		get
		{
			return m_unlockMusics;
		}
		set
		{
			m_unlockMusics = value;
		}
	}

	public List<int> favorMusics
	{
		get
		{
			if (m_favorMusics == null)
			{
				m_favorMusics = new List<int>();
			}
			return m_favorMusics;
		}
		private set
		{
			m_favorMusics = value;
		}
	}

	public List<int> unsafe_favorMusics
	{
		get
		{
			return m_favorMusics;
		}
		set
		{
			m_favorMusics = value;
		}
	}

	public List<int> finishedChallengeLevels
	{
		get
		{
			if (m_finishedChallengeLevels == null)
			{
				m_finishedChallengeLevels = new List<int>();
			}
			return m_finishedChallengeLevels;
		}
		private set
		{
			m_finishedChallengeLevels = value;
		}
	}

	public List<int> unsafe_finishedChallengeLevels
	{
		get
		{
			return m_finishedChallengeLevels;
		}
		set
		{
			m_finishedChallengeLevels = value;
		}
	}

	public List<LotteryPOD> lotterys
	{
		get
		{
			if (m_lotterys == null)
			{
				m_lotterys = new List<LotteryPOD>();
			}
			return m_lotterys;
		}
		private set
		{
			m_lotterys = value;
		}
	}

	public List<LotteryPOD> unsafe_lotterys
	{
		get
		{
			return m_lotterys;
		}
		set
		{
			m_lotterys = value;
		}
	}

	public List<int> unlockChatEmojiGroup
	{
		get
		{
			if (m_unlockChatEmojiGroup == null)
			{
				m_unlockChatEmojiGroup = new List<int>();
			}
			return m_unlockChatEmojiGroup;
		}
		private set
		{
			m_unlockChatEmojiGroup = value;
		}
	}

	public List<int> unsafe_unlockChatEmojiGroup
	{
		get
		{
			return m_unlockChatEmojiGroup;
		}
		set
		{
			m_unlockChatEmojiGroup = value;
		}
	}

	public List<int> unlockChatFrames
	{
		get
		{
			if (m_unlockChatFrames == null)
			{
				m_unlockChatFrames = new List<int>();
			}
			return m_unlockChatFrames;
		}
		private set
		{
			m_unlockChatFrames = value;
		}
	}

	public List<int> unsafe_unlockChatFrames
	{
		get
		{
			return m_unlockChatFrames;
		}
		set
		{
			m_unlockChatFrames = value;
		}
	}

	public List<int> unlockAvatars
	{
		get
		{
			if (m_unlockAvatars == null)
			{
				m_unlockAvatars = new List<int>();
			}
			return m_unlockAvatars;
		}
		private set
		{
			m_unlockAvatars = value;
		}
	}

	public List<int> unsafe_unlockAvatars
	{
		get
		{
			return m_unlockAvatars;
		}
		set
		{
			m_unlockAvatars = value;
		}
	}

	public List<int> unlockAvatarFrames
	{
		get
		{
			if (m_unlockAvatarFrames == null)
			{
				m_unlockAvatarFrames = new List<int>();
			}
			return m_unlockAvatarFrames;
		}
		private set
		{
			m_unlockAvatarFrames = value;
		}
	}

	public List<int> unsafe_unlockAvatarFrames
	{
		get
		{
			return m_unlockAvatarFrames;
		}
		set
		{
			m_unlockAvatarFrames = value;
		}
	}

	public List<int> unlockTitle
	{
		get
		{
			if (m_unlockTitle == null)
			{
				m_unlockTitle = new List<int>();
			}
			return m_unlockTitle;
		}
		private set
		{
			m_unlockTitle = value;
		}
	}

	public List<int> unsafe_unlockTitle
	{
		get
		{
			return m_unlockTitle;
		}
		set
		{
			m_unlockTitle = value;
		}
	}

	public List<int> unlockedAccessory
	{
		get
		{
			if (m_unlockedAccessory == null)
			{
				m_unlockedAccessory = new List<int>();
			}
			return m_unlockedAccessory;
		}
		private set
		{
			m_unlockedAccessory = value;
		}
	}

	public List<int> unsafe_unlockedAccessory
	{
		get
		{
			return m_unlockedAccessory;
		}
		set
		{
			m_unlockedAccessory = value;
		}
	}

	public Dictionary<int, OperationEventInfoPOD> opEventsInfos
	{
		get
		{
			if (m_opEventsInfos == null)
			{
				m_opEventsInfos = new Dictionary<int, OperationEventInfoPOD>();
			}
			return m_opEventsInfos;
		}
		private set
		{
			m_opEventsInfos = value;
		}
	}

	public Dictionary<int, OperationEventInfoPOD> unsafe_opEventsInfos
	{
		get
		{
			return m_opEventsInfos;
		}
		set
		{
			m_opEventsInfos = value;
		}
	}

	public Dictionary<int, OperationEventDataPOD> opEventsDatas
	{
		get
		{
			if (m_opEventsDatas == null)
			{
				m_opEventsDatas = new Dictionary<int, OperationEventDataPOD>();
			}
			return m_opEventsDatas;
		}
		private set
		{
			m_opEventsDatas = value;
		}
	}

	public Dictionary<int, OperationEventDataPOD> unsafe_opEventsDatas
	{
		get
		{
			return m_opEventsDatas;
		}
		set
		{
			m_opEventsDatas = value;
		}
	}

	public Dictionary<int, int> towerFloor
	{
		get
		{
			if (m_towerFloor == null)
			{
				m_towerFloor = new Dictionary<int, int>();
			}
			return m_towerFloor;
		}
		private set
		{
			m_towerFloor = value;
		}
	}

	public Dictionary<int, int> unsafe_towerFloor
	{
		get
		{
			return m_towerFloor;
		}
		set
		{
			m_towerFloor = value;
		}
	}

	public List<int> triggeredSmallTheaters
	{
		get
		{
			if (m_triggeredSmallTheaters == null)
			{
				m_triggeredSmallTheaters = new List<int>();
			}
			return m_triggeredSmallTheaters;
		}
		private set
		{
			m_triggeredSmallTheaters = value;
		}
	}

	public List<int> unsafe_triggeredSmallTheaters
	{
		get
		{
			return m_triggeredSmallTheaters;
		}
		set
		{
			m_triggeredSmallTheaters = value;
		}
	}

	public List<SMSPOD> smsList
	{
		get
		{
			if (m_smsList == null)
			{
				m_smsList = new List<SMSPOD>();
			}
			return m_smsList;
		}
		private set
		{
			m_smsList = value;
		}
	}

	public List<SMSPOD> unsafe_smsList
	{
		get
		{
			return m_smsList;
		}
		set
		{
			m_smsList = value;
		}
	}

	public List<int> finishedSMSList
	{
		get
		{
			if (m_finishedSMSList == null)
			{
				m_finishedSMSList = new List<int>();
			}
			return m_finishedSMSList;
		}
		private set
		{
			m_finishedSMSList = value;
		}
	}

	public List<int> unsafe_finishedSMSList
	{
		get
		{
			return m_finishedSMSList;
		}
		set
		{
			m_finishedSMSList = value;
		}
	}

	public List<int> finishedDatingList
	{
		get
		{
			if (m_finishedDatingList == null)
			{
				m_finishedDatingList = new List<int>();
			}
			return m_finishedDatingList;
		}
		private set
		{
			m_finishedDatingList = value;
		}
	}

	public List<int> unsafe_finishedDatingList
	{
		get
		{
			return m_finishedDatingList;
		}
		set
		{
			m_finishedDatingList = value;
		}
	}

	public Dictionary<int, bool> keywords
	{
		get
		{
			if (m_keywords == null)
			{
				m_keywords = new Dictionary<int, bool>();
			}
			return m_keywords;
		}
		private set
		{
			m_keywords = value;
		}
	}

	public Dictionary<int, bool> unsafe_keywords
	{
		get
		{
			return m_keywords;
		}
		set
		{
			m_keywords = value;
		}
	}

	public Dictionary<int, int> lotteryInsureCount
	{
		get
		{
			if (m_lotteryInsureCount == null)
			{
				m_lotteryInsureCount = new Dictionary<int, int>();
			}
			return m_lotteryInsureCount;
		}
		private set
		{
			m_lotteryInsureCount = value;
		}
	}

	public Dictionary<int, int> unsafe_lotteryInsureCount
	{
		get
		{
			return m_lotteryInsureCount;
		}
		set
		{
			m_lotteryInsureCount = value;
		}
	}

	public List<int> unlockProfileCardThemes
	{
		get
		{
			if (m_unlockProfileCardThemes == null)
			{
				m_unlockProfileCardThemes = new List<int>();
			}
			return m_unlockProfileCardThemes;
		}
		private set
		{
			m_unlockProfileCardThemes = value;
		}
	}

	public List<int> unsafe_unlockProfileCardThemes
	{
		get
		{
			return m_unlockProfileCardThemes;
		}
		set
		{
			m_unlockProfileCardThemes = value;
		}
	}

	public Dictionary<int, int> profileShowHeroes
	{
		get
		{
			if (m_profileShowHeroes == null)
			{
				m_profileShowHeroes = new Dictionary<int, int>();
			}
			return m_profileShowHeroes;
		}
		private set
		{
			m_profileShowHeroes = value;
		}
	}

	public Dictionary<int, int> unsafe_profileShowHeroes
	{
		get
		{
			return m_profileShowHeroes;
		}
		set
		{
			m_profileShowHeroes = value;
		}
	}

	public PlayerPOD()
	{
	}

	public PlayerPOD(long pid, string uid, int guid, string openId, int roleCid, long createTime, string areaId, string gameServerId, string sdkName, string channelNo, int level, int exp, string playerName, int avatar, int avatarFrame, string intro, int title, List<int> kanban, int payPoint, int sumPay, List<int> functionTypes, Dictionary<int, int> playerParams, Dictionary<string, string> settingData, Dictionary<int, int> basicItems, List<ItemPOD> items, Dictionary<int, long> itemCdInfo, Dictionary<int, int> itemDebts, Dictionary<int, int> exchangeRecords, List<SoulPOD> souls, List<HeroPOD> heros, int defFormId, List<FormationPOD> forms, List<QuestPOD> quests, List<int> committedQuestList, List<int> givenUpQuestList, List<int> trackQuestCids, int newMailCount, List<int> equipSkins, long portableItemId, Dictionary<int, int> mallBuyCountRecords, Dictionary<int, int> mallStartSellTime, Dictionary<int, int> payCount, Dictionary<int, int> monthCard, List<PetPOD> pets, int petBagCapacity, int petIncubateFatigue, MainCityPOD mainCityPOD, List<LevelRecordPOD> levelRecords, List<FriendPOD> friends, Dictionary<int, int> currentGuide, Dictionary<int, int> finishGuide, bool disableGuide, int forewordProgress, List<StoryPOD> currStory, List<SkinPOD> skins, List<int> unlockCustomUIBG, int phoneBackground, List<int> unlockMusics, List<int> favorMusics, List<int> finishedChallengeLevels, List<LotteryPOD> lotterys, int nextRecoveryEnergyTime, List<int> unlockChatEmojiGroup, List<int> unlockChatFrames, List<int> unlockAvatars, List<int> unlockAvatarFrames, List<int> unlockTitle, ChatRoomPOD chatRoom, int chatFrame, int messagesCount, int soulBackgroud, int lastLoginTime, int birthday, int birthdayChangeTime, List<int> unlockedAccessory, int todayGiveGiftCount, Dictionary<int, OperationEventInfoPOD> opEventsInfos, Dictionary<int, OperationEventDataPOD> opEventsDatas, int signInfo, int signInTotalCount, int tmp1, int tmp2, Dictionary<int, int> towerFloor, int lastChallengePetEggTime, List<int> triggeredSmallTheaters, List<SMSPOD> smsList, List<int> finishedSMSList, int todayDatingCount, List<int> finishedDatingList, Dictionary<int, bool> keywords, Dictionary<int, int> lotteryInsureCount, int currProfileCardTheme, List<int> unlockProfileCardThemes, Dictionary<int, int> profileShowHeroes, int worldBossHighRankType, int worldBossHighRank, int lastChangeNameTime)
	{
		this.pid = pid;
		this.uid = uid;
		this.guid = guid;
		this.openId = openId;
		this.roleCid = roleCid;
		this.createTime = createTime;
		this.areaId = areaId;
		this.gameServerId = gameServerId;
		this.sdkName = sdkName;
		this.channelNo = channelNo;
		this.level = level;
		this.exp = exp;
		this.playerName = playerName;
		this.avatar = avatar;
		this.avatarFrame = avatarFrame;
		this.intro = intro;
		this.title = title;
		m_kanban = kanban;
		this.payPoint = payPoint;
		this.sumPay = sumPay;
		m_functionTypes = functionTypes;
		m_playerParams = playerParams;
		m_settingData = settingData;
		m_basicItems = basicItems;
		m_items = items;
		m_itemCdInfo = itemCdInfo;
		m_itemDebts = itemDebts;
		m_exchangeRecords = exchangeRecords;
		m_souls = souls;
		m_heros = heros;
		this.defFormId = defFormId;
		m_forms = forms;
		m_quests = quests;
		m_committedQuestList = committedQuestList;
		m_givenUpQuestList = givenUpQuestList;
		m_trackQuestCids = trackQuestCids;
		this.newMailCount = newMailCount;
		m_equipSkins = equipSkins;
		this.portableItemId = portableItemId;
		m_mallBuyCountRecords = mallBuyCountRecords;
		m_mallStartSellTime = mallStartSellTime;
		m_payCount = payCount;
		m_monthCard = monthCard;
		m_pets = pets;
		this.petBagCapacity = petBagCapacity;
		this.petIncubateFatigue = petIncubateFatigue;
		this.mainCityPOD = mainCityPOD;
		m_levelRecords = levelRecords;
		m_friends = friends;
		m_currentGuide = currentGuide;
		m_finishGuide = finishGuide;
		this.disableGuide = disableGuide;
		this.forewordProgress = forewordProgress;
		m_currStory = currStory;
		m_skins = skins;
		m_unlockCustomUIBG = unlockCustomUIBG;
		this.phoneBackground = phoneBackground;
		m_unlockMusics = unlockMusics;
		m_favorMusics = favorMusics;
		m_finishedChallengeLevels = finishedChallengeLevels;
		m_lotterys = lotterys;
		this.nextRecoveryEnergyTime = nextRecoveryEnergyTime;
		m_unlockChatEmojiGroup = unlockChatEmojiGroup;
		m_unlockChatFrames = unlockChatFrames;
		m_unlockAvatars = unlockAvatars;
		m_unlockAvatarFrames = unlockAvatarFrames;
		m_unlockTitle = unlockTitle;
		this.chatRoom = chatRoom;
		this.chatFrame = chatFrame;
		this.messagesCount = messagesCount;
		this.soulBackgroud = soulBackgroud;
		this.lastLoginTime = lastLoginTime;
		this.birthday = birthday;
		this.birthdayChangeTime = birthdayChangeTime;
		m_unlockedAccessory = unlockedAccessory;
		this.todayGiveGiftCount = todayGiveGiftCount;
		m_opEventsInfos = opEventsInfos;
		m_opEventsDatas = opEventsDatas;
		this.signInfo = signInfo;
		this.signInTotalCount = signInTotalCount;
		this.tmp1 = tmp1;
		this.tmp2 = tmp2;
		m_towerFloor = towerFloor;
		this.lastChallengePetEggTime = lastChallengePetEggTime;
		m_triggeredSmallTheaters = triggeredSmallTheaters;
		m_smsList = smsList;
		m_finishedSMSList = finishedSMSList;
		this.todayDatingCount = todayDatingCount;
		m_finishedDatingList = finishedDatingList;
		m_keywords = keywords;
		m_lotteryInsureCount = lotteryInsureCount;
		this.currProfileCardTheme = currProfileCardTheme;
		m_unlockProfileCardThemes = unlockProfileCardThemes;
		m_profileShowHeroes = profileShowHeroes;
		this.worldBossHighRankType = worldBossHighRankType;
		this.worldBossHighRank = worldBossHighRank;
		this.lastChangeNameTime = lastChangeNameTime;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(pid);
		_out.Write_string(uid);
		_out.Write_int(guid);
		_out.Write_string(openId);
		_out.Write_int(roleCid);
		_out.Write_long(createTime);
		_out.Write_string(areaId);
		_out.Write_string(gameServerId);
		_out.Write_string(sdkName);
		_out.Write_string(channelNo);
		_out.Write_int(level);
		_out.Write_int(exp);
		_out.Write_string(playerName);
		_out.Write_int(avatar);
		_out.Write_int(avatarFrame);
		_out.Write_string(intro);
		_out.Write_int(title);
		_out.Write_list_int(m_kanban);
		_out.Write_int(payPoint);
		_out.Write_int(sumPay);
		_out.Write_list_int(m_functionTypes);
		_out.Write_map_int_int(m_playerParams);
		_out.Write_map_string_string(m_settingData);
		_out.Write_map_int_int(m_basicItems);
		_out.Write_list_pod(m_items);
		_out.Write_map_int_long(m_itemCdInfo);
		_out.Write_map_int_int(m_itemDebts);
		_out.Write_map_int_int(m_exchangeRecords);
		_out.Write_list_pod(m_souls);
		_out.Write_list_pod(m_heros);
		_out.Write_int(defFormId);
		_out.Write_list_pod(m_forms);
		_out.Write_list_pod(m_quests);
		_out.Write_list_int(m_committedQuestList);
		_out.Write_list_int(m_givenUpQuestList);
		_out.Write_list_int(m_trackQuestCids);
		_out.Write_int(newMailCount);
		_out.Write_list_int(m_equipSkins);
		_out.Write_long(portableItemId);
		_out.Write_map_int_int(m_mallBuyCountRecords);
		_out.Write_map_int_int(m_mallStartSellTime);
		_out.Write_map_int_int(m_payCount);
		_out.Write_map_int_int(m_monthCard);
		_out.Write_list_pod(m_pets);
		_out.Write_int(petBagCapacity);
		_out.Write_int(petIncubateFatigue);
		_out.Write_pod(mainCityPOD);
		_out.Write_list_pod(m_levelRecords);
		_out.Write_list_pod(m_friends);
		_out.Write_map_int_int(m_currentGuide);
		_out.Write_map_int_int(m_finishGuide);
		_out.Write_boolean(disableGuide);
		_out.Write_int(forewordProgress);
		_out.Write_list_pod(m_currStory);
		_out.Write_list_pod(m_skins);
		_out.Write_list_int(m_unlockCustomUIBG);
		_out.Write_int(phoneBackground);
		_out.Write_list_int(m_unlockMusics);
		_out.Write_list_int(m_favorMusics);
		_out.Write_list_int(m_finishedChallengeLevels);
		_out.Write_list_pod(m_lotterys);
		_out.Write_int(nextRecoveryEnergyTime);
		_out.Write_list_int(m_unlockChatEmojiGroup);
		_out.Write_list_int(m_unlockChatFrames);
		_out.Write_list_int(m_unlockAvatars);
		_out.Write_list_int(m_unlockAvatarFrames);
		_out.Write_list_int(m_unlockTitle);
		_out.Write_pod(chatRoom);
		_out.Write_int(chatFrame);
		_out.Write_int(messagesCount);
		_out.Write_int(soulBackgroud);
		_out.Write_int(lastLoginTime);
		_out.Write_int(birthday);
		_out.Write_int(birthdayChangeTime);
		_out.Write_list_int(m_unlockedAccessory);
		_out.Write_int(todayGiveGiftCount);
		_out.Write_map_int_pod(m_opEventsInfos);
		_out.Write_map_int_pod(m_opEventsDatas);
		_out.Write_int(signInfo);
		_out.Write_int(signInTotalCount);
		_out.Write_int(tmp1);
		_out.Write_int(tmp2);
		_out.Write_map_int_int(m_towerFloor);
		_out.Write_int(lastChallengePetEggTime);
		_out.Write_list_int(m_triggeredSmallTheaters);
		_out.Write_list_pod(m_smsList);
		_out.Write_list_int(m_finishedSMSList);
		_out.Write_int(todayDatingCount);
		_out.Write_list_int(m_finishedDatingList);
		_out.Write_map_int_boolean(m_keywords);
		_out.Write_map_int_int(m_lotteryInsureCount);
		_out.Write_int(currProfileCardTheme);
		_out.Write_list_int(m_unlockProfileCardThemes);
		_out.Write_map_int_int(m_profileShowHeroes);
		_out.Write_int(worldBossHighRankType);
		_out.Write_int(worldBossHighRank);
		_out.Write_int(lastChangeNameTime);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		pid = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		uid = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		guid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		openId = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		roleCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		createTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		areaId = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		gameServerId = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		sdkName = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		channelNo = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		level = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		exp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		playerName = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatar = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		avatarFrame = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		intro = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		title = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_kanban = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		payPoint = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		sumPay = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_functionTypes = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_playerParams = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_settingData = _in.Read_map_string_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_basicItems = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_items = _in.Read_list_pod(ItemPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_itemCdInfo = _in.Read_map_int_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_itemDebts = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_exchangeRecords = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_souls = _in.Read_list_pod(SoulPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_heros = _in.Read_list_pod(HeroPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		defFormId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_forms = _in.Read_list_pod(FormationPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_quests = _in.Read_list_pod(QuestPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_committedQuestList = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_givenUpQuestList = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_trackQuestCids = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		newMailCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_equipSkins = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		portableItemId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_mallBuyCountRecords = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_mallStartSellTime = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_payCount = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_monthCard = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_pets = _in.Read_list_pod(PetPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		petBagCapacity = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		petIncubateFatigue = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		mainCityPOD = _in.Read_pod(MainCityPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_levelRecords = _in.Read_list_pod(LevelRecordPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_friends = _in.Read_list_pod(FriendPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_currentGuide = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_finishGuide = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		disableGuide = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		forewordProgress = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_currStory = _in.Read_list_pod(StoryPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_skins = _in.Read_list_pod(SkinPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockCustomUIBG = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		phoneBackground = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockMusics = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_favorMusics = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_finishedChallengeLevels = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_lotterys = _in.Read_list_pod(LotteryPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		nextRecoveryEnergyTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockChatEmojiGroup = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockChatFrames = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockAvatars = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockAvatarFrames = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockTitle = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		chatRoom = _in.Read_pod(ChatRoomPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		chatFrame = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		messagesCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		soulBackgroud = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		lastLoginTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		birthday = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		birthdayChangeTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockedAccessory = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		todayGiveGiftCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_opEventsInfos = _in.Read_map_int_pod(OperationEventInfoPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_opEventsDatas = _in.Read_map_int_pod(OperationEventDataPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		signInfo = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		signInTotalCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		tmp1 = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		tmp2 = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_towerFloor = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		lastChallengePetEggTime = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_triggeredSmallTheaters = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_smsList = _in.Read_list_pod(SMSPOD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_finishedSMSList = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		todayDatingCount = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_finishedDatingList = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_keywords = _in.Read_map_int_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_lotteryInsureCount = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		currProfileCardTheme = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_unlockProfileCardThemes = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_profileShowHeroes = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		worldBossHighRankType = _in.Read_int();
		if (_in.HasRemaining())
		{
			worldBossHighRank = _in.Read_int();
			if (_in.HasRemaining())
			{
				lastChangeNameTime = _in.Read_int();
			}
		}
	}

	public PlayerPOD Clone()
	{
		PlayerPOD o = DynamicFactory();
		o.pid = pid;
		o.uid = uid;
		o.guid = guid;
		o.openId = openId;
		o.roleCid = roleCid;
		o.createTime = createTime;
		o.areaId = areaId;
		o.gameServerId = gameServerId;
		o.sdkName = sdkName;
		o.channelNo = channelNo;
		o.level = level;
		o.exp = exp;
		o.playerName = playerName;
		o.avatar = avatar;
		o.avatarFrame = avatarFrame;
		o.intro = intro;
		o.title = title;
		if (m_kanban != null)
		{
			o.m_kanban = new List<int>(m_kanban);
		}
		o.payPoint = payPoint;
		o.sumPay = sumPay;
		if (m_functionTypes != null)
		{
			o.m_functionTypes = new List<int>(m_functionTypes);
		}
		if (m_playerParams != null)
		{
			o.m_playerParams = new Dictionary<int, int>(m_playerParams);
		}
		if (m_settingData != null)
		{
			o.m_settingData = new Dictionary<string, string>(m_settingData);
		}
		if (m_basicItems != null)
		{
			o.m_basicItems = new Dictionary<int, int>(m_basicItems);
		}
		if (m_items != null)
		{
			o.m_items = m_items.ConvertAll((ItemPOD itemPOD) => itemPOD?.Clone());
		}
		if (m_itemCdInfo != null)
		{
			o.m_itemCdInfo = new Dictionary<int, long>(m_itemCdInfo);
		}
		if (m_itemDebts != null)
		{
			o.m_itemDebts = new Dictionary<int, int>(m_itemDebts);
		}
		if (m_exchangeRecords != null)
		{
			o.m_exchangeRecords = new Dictionary<int, int>(m_exchangeRecords);
		}
		if (m_souls != null)
		{
			o.m_souls = m_souls.ConvertAll((SoulPOD soulPOD) => soulPOD?.Clone());
		}
		if (m_heros != null)
		{
			o.m_heros = m_heros.ConvertAll((HeroPOD heroPOD) => heroPOD?.Clone());
		}
		o.defFormId = defFormId;
		if (m_forms != null)
		{
			o.m_forms = m_forms.ConvertAll((FormationPOD formationPOD) => formationPOD?.Clone());
		}
		if (m_quests != null)
		{
			o.m_quests = m_quests.ConvertAll((QuestPOD questPOD) => questPOD?.Clone());
		}
		if (m_committedQuestList != null)
		{
			o.m_committedQuestList = new List<int>(m_committedQuestList);
		}
		if (m_givenUpQuestList != null)
		{
			o.m_givenUpQuestList = new List<int>(m_givenUpQuestList);
		}
		if (m_trackQuestCids != null)
		{
			o.m_trackQuestCids = new List<int>(m_trackQuestCids);
		}
		o.newMailCount = newMailCount;
		if (m_equipSkins != null)
		{
			o.m_equipSkins = new List<int>(m_equipSkins);
		}
		o.portableItemId = portableItemId;
		if (m_mallBuyCountRecords != null)
		{
			o.m_mallBuyCountRecords = new Dictionary<int, int>(m_mallBuyCountRecords);
		}
		if (m_mallStartSellTime != null)
		{
			o.m_mallStartSellTime = new Dictionary<int, int>(m_mallStartSellTime);
		}
		if (m_payCount != null)
		{
			o.m_payCount = new Dictionary<int, int>(m_payCount);
		}
		if (m_monthCard != null)
		{
			o.m_monthCard = new Dictionary<int, int>(m_monthCard);
		}
		if (m_pets != null)
		{
			o.m_pets = m_pets.ConvertAll((PetPOD petPOD) => petPOD?.Clone());
		}
		o.petBagCapacity = petBagCapacity;
		o.petIncubateFatigue = petIncubateFatigue;
		if (mainCityPOD != null)
		{
			o.mainCityPOD = mainCityPOD.Clone();
		}
		if (m_levelRecords != null)
		{
			o.m_levelRecords = m_levelRecords.ConvertAll((LevelRecordPOD levelRecordPOD) => levelRecordPOD?.Clone());
		}
		if (m_friends != null)
		{
			o.m_friends = m_friends.ConvertAll((FriendPOD friendPOD) => friendPOD?.Clone());
		}
		if (m_currentGuide != null)
		{
			o.m_currentGuide = new Dictionary<int, int>(m_currentGuide);
		}
		if (m_finishGuide != null)
		{
			o.m_finishGuide = new Dictionary<int, int>(m_finishGuide);
		}
		o.disableGuide = disableGuide;
		o.forewordProgress = forewordProgress;
		if (m_currStory != null)
		{
			o.m_currStory = m_currStory.ConvertAll((StoryPOD storyPOD) => storyPOD?.Clone());
		}
		if (m_skins != null)
		{
			o.m_skins = m_skins.ConvertAll((SkinPOD skinPOD) => skinPOD?.Clone());
		}
		if (m_unlockCustomUIBG != null)
		{
			o.m_unlockCustomUIBG = new List<int>(m_unlockCustomUIBG);
		}
		o.phoneBackground = phoneBackground;
		if (m_unlockMusics != null)
		{
			o.m_unlockMusics = new List<int>(m_unlockMusics);
		}
		if (m_favorMusics != null)
		{
			o.m_favorMusics = new List<int>(m_favorMusics);
		}
		if (m_finishedChallengeLevels != null)
		{
			o.m_finishedChallengeLevels = new List<int>(m_finishedChallengeLevels);
		}
		if (m_lotterys != null)
		{
			o.m_lotterys = m_lotterys.ConvertAll((LotteryPOD lotteryPOD) => lotteryPOD?.Clone());
		}
		o.nextRecoveryEnergyTime = nextRecoveryEnergyTime;
		if (m_unlockChatEmojiGroup != null)
		{
			o.m_unlockChatEmojiGroup = new List<int>(m_unlockChatEmojiGroup);
		}
		if (m_unlockChatFrames != null)
		{
			o.m_unlockChatFrames = new List<int>(m_unlockChatFrames);
		}
		if (m_unlockAvatars != null)
		{
			o.m_unlockAvatars = new List<int>(m_unlockAvatars);
		}
		if (m_unlockAvatarFrames != null)
		{
			o.m_unlockAvatarFrames = new List<int>(m_unlockAvatarFrames);
		}
		if (m_unlockTitle != null)
		{
			o.m_unlockTitle = new List<int>(m_unlockTitle);
		}
		if (chatRoom != null)
		{
			o.chatRoom = chatRoom.Clone();
		}
		o.chatFrame = chatFrame;
		o.messagesCount = messagesCount;
		o.soulBackgroud = soulBackgroud;
		o.lastLoginTime = lastLoginTime;
		o.birthday = birthday;
		o.birthdayChangeTime = birthdayChangeTime;
		if (m_unlockedAccessory != null)
		{
			o.m_unlockedAccessory = new List<int>(m_unlockedAccessory);
		}
		o.todayGiveGiftCount = todayGiveGiftCount;
		if (m_opEventsInfos != null)
		{
			o.m_opEventsInfos = new Dictionary<int, OperationEventInfoPOD>();
			m_opEventsInfos.ToList().ForEach((KeyValuePair<int, OperationEventInfoPOD> kv) =>
			{
				o.m_opEventsInfos.Add(kv.Key, kv.Value?.Clone());
			});
		}
		if (m_opEventsDatas != null)
		{
			o.m_opEventsDatas = new Dictionary<int, OperationEventDataPOD>();
			m_opEventsDatas.ToList().ForEach((KeyValuePair<int, OperationEventDataPOD> kv) =>
			{
				o.m_opEventsDatas.Add(kv.Key, kv.Value?.Clone());
			});
		}
		o.signInfo = signInfo;
		o.signInTotalCount = signInTotalCount;
		o.tmp1 = tmp1;
		o.tmp2 = tmp2;
		if (m_towerFloor != null)
		{
			o.m_towerFloor = new Dictionary<int, int>(m_towerFloor);
		}
		o.lastChallengePetEggTime = lastChallengePetEggTime;
		if (m_triggeredSmallTheaters != null)
		{
			o.m_triggeredSmallTheaters = new List<int>(m_triggeredSmallTheaters);
		}
		if (m_smsList != null)
		{
			o.m_smsList = m_smsList.ConvertAll((SMSPOD sMSPOD) => sMSPOD?.Clone());
		}
		if (m_finishedSMSList != null)
		{
			o.m_finishedSMSList = new List<int>(m_finishedSMSList);
		}
		o.todayDatingCount = todayDatingCount;
		if (m_finishedDatingList != null)
		{
			o.m_finishedDatingList = new List<int>(m_finishedDatingList);
		}
		if (m_keywords != null)
		{
			o.m_keywords = new Dictionary<int, bool>(m_keywords);
		}
		if (m_lotteryInsureCount != null)
		{
			o.m_lotteryInsureCount = new Dictionary<int, int>(m_lotteryInsureCount);
		}
		o.currProfileCardTheme = currProfileCardTheme;
		if (m_unlockProfileCardThemes != null)
		{
			o.m_unlockProfileCardThemes = new List<int>(m_unlockProfileCardThemes);
		}
		if (m_profileShowHeroes != null)
		{
			o.m_profileShowHeroes = new Dictionary<int, int>(m_profileShowHeroes);
		}
		o.worldBossHighRankType = worldBossHighRankType;
		o.worldBossHighRank = worldBossHighRank;
		o.lastChangeNameTime = lastChangeNameTime;
		return o;
	}

	public void Clear()
	{
		pid = 0L;
		uid = null;
		guid = 0;
		openId = null;
		roleCid = 0;
		createTime = 0L;
		areaId = null;
		gameServerId = null;
		sdkName = null;
		channelNo = null;
		level = 0;
		exp = 0;
		playerName = null;
		avatar = 0;
		avatarFrame = 0;
		intro = null;
		title = 0;
		m_kanban = null;
		payPoint = 0;
		sumPay = 0;
		m_functionTypes = null;
		m_playerParams = null;
		m_settingData = null;
		m_basicItems = null;
		m_items = null;
		m_itemCdInfo = null;
		m_itemDebts = null;
		m_exchangeRecords = null;
		m_souls = null;
		m_heros = null;
		defFormId = 0;
		m_forms = null;
		m_quests = null;
		m_committedQuestList = null;
		m_givenUpQuestList = null;
		m_trackQuestCids = null;
		newMailCount = 0;
		m_equipSkins = null;
		portableItemId = 0L;
		m_mallBuyCountRecords = null;
		m_mallStartSellTime = null;
		m_payCount = null;
		m_monthCard = null;
		m_pets = null;
		petBagCapacity = 0;
		petIncubateFatigue = 0;
		mainCityPOD = null;
		m_levelRecords = null;
		m_friends = null;
		m_currentGuide = null;
		m_finishGuide = null;
		disableGuide = false;
		forewordProgress = 0;
		m_currStory = null;
		m_skins = null;
		m_unlockCustomUIBG = null;
		phoneBackground = 0;
		m_unlockMusics = null;
		m_favorMusics = null;
		m_finishedChallengeLevels = null;
		m_lotterys = null;
		nextRecoveryEnergyTime = 0;
		m_unlockChatEmojiGroup = null;
		m_unlockChatFrames = null;
		m_unlockAvatars = null;
		m_unlockAvatarFrames = null;
		m_unlockTitle = null;
		chatRoom = null;
		chatFrame = 0;
		messagesCount = 0;
		soulBackgroud = 0;
		lastLoginTime = 0;
		birthday = 0;
		birthdayChangeTime = 0;
		m_unlockedAccessory = null;
		todayGiveGiftCount = 0;
		m_opEventsInfos = null;
		m_opEventsDatas = null;
		signInfo = 0;
		signInTotalCount = 0;
		tmp1 = 0;
		tmp2 = 0;
		m_towerFloor = null;
		lastChallengePetEggTime = 0;
		m_triggeredSmallTheaters = null;
		m_smsList = null;
		m_finishedSMSList = null;
		todayDatingCount = 0;
		m_finishedDatingList = null;
		m_keywords = null;
		m_lotteryInsureCount = null;
		currProfileCardTheme = 0;
		m_unlockProfileCardThemes = null;
		m_profileShowHeroes = null;
		worldBossHighRankType = 0;
		worldBossHighRank = 0;
		lastChangeNameTime = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPOD [");
		stringBuilder.Append("pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", uid=");
		stringBuilder.Append(uid);
		stringBuilder.Append(", guid=");
		stringBuilder.Append(guid);
		stringBuilder.Append(", openId=");
		stringBuilder.Append(openId);
		stringBuilder.Append(", roleCid=");
		stringBuilder.Append(roleCid);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", areaId=");
		stringBuilder.Append(areaId);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", sdkName=");
		stringBuilder.Append(sdkName);
		stringBuilder.Append(", channelNo=");
		stringBuilder.Append(channelNo);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", playerName=");
		stringBuilder.Append(playerName);
		stringBuilder.Append(", avatar=");
		stringBuilder.Append(avatar);
		stringBuilder.Append(", avatarFrame=");
		stringBuilder.Append(avatarFrame);
		stringBuilder.Append(", intro=");
		stringBuilder.Append(intro);
		stringBuilder.Append(", title=");
		stringBuilder.Append(title);
		stringBuilder.Append(", kanban=");
		stringBuilder.Append(ListExtensions.ToString(m_kanban));
		stringBuilder.Append(", payPoint=");
		stringBuilder.Append(payPoint);
		stringBuilder.Append(", sumPay=");
		stringBuilder.Append(sumPay);
		stringBuilder.Append(", functionTypes=");
		stringBuilder.Append(ListExtensions.ToString(m_functionTypes));
		stringBuilder.Append(", playerParams=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_playerParams));
		stringBuilder.Append(", settingData=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_settingData));
		stringBuilder.Append(", basicItems=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_basicItems));
		stringBuilder.Append(", items=");
		stringBuilder.Append(ListExtensions.ToString(m_items));
		stringBuilder.Append(", itemCdInfo=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_itemCdInfo));
		stringBuilder.Append(", itemDebts=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_itemDebts));
		stringBuilder.Append(", exchangeRecords=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_exchangeRecords));
		stringBuilder.Append(", souls=");
		stringBuilder.Append(ListExtensions.ToString(m_souls));
		stringBuilder.Append(", heros=");
		stringBuilder.Append(ListExtensions.ToString(m_heros));
		stringBuilder.Append(", defFormId=");
		stringBuilder.Append(defFormId);
		stringBuilder.Append(", forms=");
		stringBuilder.Append(ListExtensions.ToString(m_forms));
		stringBuilder.Append(", quests=");
		stringBuilder.Append(ListExtensions.ToString(m_quests));
		stringBuilder.Append(", committedQuestList=");
		stringBuilder.Append(ListExtensions.ToString(m_committedQuestList));
		stringBuilder.Append(", givenUpQuestList=");
		stringBuilder.Append(ListExtensions.ToString(m_givenUpQuestList));
		stringBuilder.Append(", trackQuestCids=");
		stringBuilder.Append(ListExtensions.ToString(m_trackQuestCids));
		stringBuilder.Append(", newMailCount=");
		stringBuilder.Append(newMailCount);
		stringBuilder.Append(", equipSkins=");
		stringBuilder.Append(ListExtensions.ToString(m_equipSkins));
		stringBuilder.Append(", portableItemId=");
		stringBuilder.Append(portableItemId);
		stringBuilder.Append(", mallBuyCountRecords=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_mallBuyCountRecords));
		stringBuilder.Append(", mallStartSellTime=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_mallStartSellTime));
		stringBuilder.Append(", payCount=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_payCount));
		stringBuilder.Append(", monthCard=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_monthCard));
		stringBuilder.Append(", pets=");
		stringBuilder.Append(ListExtensions.ToString(m_pets));
		stringBuilder.Append(", petBagCapacity=");
		stringBuilder.Append(petBagCapacity);
		stringBuilder.Append(", petIncubateFatigue=");
		stringBuilder.Append(petIncubateFatigue);
		stringBuilder.Append(", mainCityPOD=");
		stringBuilder.Append(mainCityPOD);
		stringBuilder.Append(", levelRecords=");
		stringBuilder.Append(ListExtensions.ToString(m_levelRecords));
		stringBuilder.Append(", friends=");
		stringBuilder.Append(ListExtensions.ToString(m_friends));
		stringBuilder.Append(", currentGuide=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_currentGuide));
		stringBuilder.Append(", finishGuide=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_finishGuide));
		stringBuilder.Append(", disableGuide=");
		stringBuilder.Append(disableGuide);
		stringBuilder.Append(", forewordProgress=");
		stringBuilder.Append(forewordProgress);
		stringBuilder.Append(", currStory=");
		stringBuilder.Append(ListExtensions.ToString(m_currStory));
		stringBuilder.Append(", skins=");
		stringBuilder.Append(ListExtensions.ToString(m_skins));
		stringBuilder.Append(", unlockCustomUIBG=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockCustomUIBG));
		stringBuilder.Append(", phoneBackground=");
		stringBuilder.Append(phoneBackground);
		stringBuilder.Append(", unlockMusics=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockMusics));
		stringBuilder.Append(", favorMusics=");
		stringBuilder.Append(ListExtensions.ToString(m_favorMusics));
		stringBuilder.Append(", finishedChallengeLevels=");
		stringBuilder.Append(ListExtensions.ToString(m_finishedChallengeLevels));
		stringBuilder.Append(", lotterys=");
		stringBuilder.Append(ListExtensions.ToString(m_lotterys));
		stringBuilder.Append(", nextRecoveryEnergyTime=");
		stringBuilder.Append(nextRecoveryEnergyTime);
		stringBuilder.Append(", unlockChatEmojiGroup=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockChatEmojiGroup));
		stringBuilder.Append(", unlockChatFrames=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockChatFrames));
		stringBuilder.Append(", unlockAvatars=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockAvatars));
		stringBuilder.Append(", unlockAvatarFrames=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockAvatarFrames));
		stringBuilder.Append(", unlockTitle=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockTitle));
		stringBuilder.Append(", chatRoom=");
		stringBuilder.Append(chatRoom);
		stringBuilder.Append(", chatFrame=");
		stringBuilder.Append(chatFrame);
		stringBuilder.Append(", messagesCount=");
		stringBuilder.Append(messagesCount);
		stringBuilder.Append(", soulBackgroud=");
		stringBuilder.Append(soulBackgroud);
		stringBuilder.Append(", lastLoginTime=");
		stringBuilder.Append(lastLoginTime);
		stringBuilder.Append(", birthday=");
		stringBuilder.Append(birthday);
		stringBuilder.Append(", birthdayChangeTime=");
		stringBuilder.Append(birthdayChangeTime);
		stringBuilder.Append(", unlockedAccessory=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockedAccessory));
		stringBuilder.Append(", todayGiveGiftCount=");
		stringBuilder.Append(todayGiveGiftCount);
		stringBuilder.Append(", opEventsInfos=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_opEventsInfos));
		stringBuilder.Append(", opEventsDatas=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_opEventsDatas));
		stringBuilder.Append(", signInfo=");
		stringBuilder.Append(signInfo);
		stringBuilder.Append(", signInTotalCount=");
		stringBuilder.Append(signInTotalCount);
		stringBuilder.Append(", tmp1=");
		stringBuilder.Append(tmp1);
		stringBuilder.Append(", tmp2=");
		stringBuilder.Append(tmp2);
		stringBuilder.Append(", towerFloor=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_towerFloor));
		stringBuilder.Append(", lastChallengePetEggTime=");
		stringBuilder.Append(lastChallengePetEggTime);
		stringBuilder.Append(", triggeredSmallTheaters=");
		stringBuilder.Append(ListExtensions.ToString(m_triggeredSmallTheaters));
		stringBuilder.Append(", smsList=");
		stringBuilder.Append(ListExtensions.ToString(m_smsList));
		stringBuilder.Append(", finishedSMSList=");
		stringBuilder.Append(ListExtensions.ToString(m_finishedSMSList));
		stringBuilder.Append(", todayDatingCount=");
		stringBuilder.Append(todayDatingCount);
		stringBuilder.Append(", finishedDatingList=");
		stringBuilder.Append(ListExtensions.ToString(m_finishedDatingList));
		stringBuilder.Append(", keywords=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_keywords));
		stringBuilder.Append(", lotteryInsureCount=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_lotteryInsureCount));
		stringBuilder.Append(", currProfileCardTheme=");
		stringBuilder.Append(currProfileCardTheme);
		stringBuilder.Append(", unlockProfileCardThemes=");
		stringBuilder.Append(ListExtensions.ToString(m_unlockProfileCardThemes));
		stringBuilder.Append(", profileShowHeroes=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_profileShowHeroes));
		stringBuilder.Append(", worldBossHighRankType=");
		stringBuilder.Append(worldBossHighRankType);
		stringBuilder.Append(", worldBossHighRank=");
		stringBuilder.Append(worldBossHighRank);
		stringBuilder.Append(", lastChangeNameTime=");
		stringBuilder.Append(lastChangeNameTime);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
