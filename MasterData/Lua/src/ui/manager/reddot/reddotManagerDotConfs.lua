local this = {}
local DotDef = {
  Menu = "Menu",
  Chat = "Chat",
  Friend = "Friend",
  FriendPrivateChat = "FriendPrivateChat",
  FriendChannelChat = "FriendChannelChat",
  FriendChannelWorldChat = "FriendChannelWorldChat",
  FriendApplication = "FriendApplication",
  FriendChannelTeamChat = "FriendChannelTeamChat",
  FriendPrivateChat_Player = "FriendPrivateChat_%s",
  FriendChatTip = "FriendChatTip",
  FriendChatTipBubble = "FriendChatTipBubble",
  FriendChatTipBackground = "FriendChatTipBackground",
  Mail = "Mail",
  SpecialShop = "SpecialShop",
  Achieve = "Achieve",
  PlayerInfo = "PlayerInfo",
  Title = "Title_%s",
  TitlePre = "TitlePre",
  TitleSuf = "TitleSuf",
  PlayerHead = "PlayerHead",
  PlayerHead_head = "PlayerHead_head_%s",
  PlayerHead_frame = "PlayerHead_frame_%s",
  PlayerHeadItem = "PlayerHead_%s",
  Activity = "Activity",
  AllActivity = "AllActivity",
  DairyActivity = "DairyActivity",
  WeeklyActivity = "WeeklyActivity",
  NoviceTask = "NoviceTask",
  GuideTaskManual = "GuideTaskManual",
  DuelTaskManual = "DuelTaskManual",
  WorldExplore = "WorldExplore_%s",
  Pet = "Pet",
  PetNew = "PetNew_%s",
  PetGeneMutation = "PetGeneMutation_%s",
  PetStarSoul = "PetStarSoul_%s",
  PetBoxEvo = "PetBoxEvo_%s",
  PetBoxEvoClicked = "PetBoxEvoClicked_%s",
  PetTrain = "PetTrain_%s",
  PetTrainEnter = "PetTrainEnter",
  PetTrainPet = "PetTrainPet_%s",
  PetTrainPartner = "PetTrainPartner_%s",
  PetTrainPartnerClicked = "PetTrainPartnerClicked_%s",
  PetTrainAttr = "PetTrainAttr_%s",
  PetRankUp = "PetRankUp_%s",
  EntrustTask = "EntrustTask",
  EntrustTaskDifficulty = "EntrustTaskDifficulty_%s",
  EntrustTaskEnter = "EntrustTaskEnter",
  EntrustTrain = "EntrustTrain_%s",
  EntrustBattleTask = "EntrustBattleTask_%s",
  EntrustDoubleReward = "EntrustDoubleReward",
  EntrustStarReward = "EntrustStarReward",
  EntrustMultiTaskDifficulty = "EntrustMultiTaskDifficulty_%s",
  EntrustTrainEnter = "EntrustTrainEnter",
  EntrustGameActEnter = "EntrustGameActEnter",
  EntrustKiboDuelReward = "EntrustKiboDuelReward",
  CookNew = "CookNew_%s",
  Bag = "Bag",
  SpiritNew = "SpiritNew_%s",
  JewelNew = "JewelNew_%s",
  Home = "Home",
  HomeScience = "HomeScience",
  Announcement = "Announcement",
  AnnouncementActive = "Announcement_%s",
  MainCityHomeTechLevelShow = "MainCityHomeTechLevelShow",
  LevelUnlockHomeContent = "LevelUnlockHomeContent_%s",
  NewTask = "newTask_%s",
  NewTutorialGuide = "NewTutorialGuide_%s",
  NewTutorialActivityGuide = "NewTutorialActivityGuide_%s",
  NewEmoji = "NewEmoji_%s",
  NewEmojiType = "NewEmojiType_%s",
  Mount = "Mount",
  MountNew = "MountNew_%s",
  GameAct = "GameAct",
  GameAct_ActCenter = "GameAct_ActCenter",
  GameAct_New = "GameAct_New_%s",
  GameAct_Single_New = "GameAct_New_Single_%s",
  GameAct_Events = "GameAct_Events_%d",
  GameAct_EventsInCenter = "GameAct_EventsInCenter_%d",
  GameAct_Events_Reward = "GameAct_Events_Reward_%d",
  GameAct_Events_Battle = "GameAct_Events_Battle_%s",
  GameAct_Events_Submit = "GameAct_Events_Submit_%s",
  GameAct_Events_SubmitNew = "GameAct_Events_Submit",
  GameAct_Events_PtShop = "GameAct_Events_PtShop_%d",
  GameAct_Reward_Tab = "GameAct_Reward_Tab_%d",
  GameAct_Events_Group_Reward = "GameAct_Events_Reward_Group_%s",
  GameAct_Events_Kibo_Battle = "GameAct_Events_Kibo_Battle_%s",
  GameAct_Events_Kibo_Travel = "GameAct_Events_Kibo_Travel_%s",
  GameAct_Events_Survey_New = "GameAct_Events_Kibo_New_%s",
  GameAct_Events_Survey_Award = "GameAct_Events_Kibo_Award_%s",
  GameAct_Events_Redungeon = "GameAct_Events_Redungeon",
  GameAct_Scenario_PreTask = "GameAct_Scenario_PreTask_%s",
  PlayerDressItem = "PlayerDress_%s",
  PlayerDressEntrance = "PlayerDress",
  PlayerDressTab = "PlayerDressTab_%s",
  productionNew = "ProductionNew_%s",
  PetCatalog = "PetCatalog",
  Adventure = "Adventure",
  kiBoDuelAreaLevel = "kiBoDuelAreaLevel",
  Adventure_KiboDuelAreaLevel = "Adventure_KiboDuelAreaLevel",
  kiBoDuelAreaLevel_Reward = "kiBoDuelAreaLevel_Reward_%s",
  kiBoDuel_Skill = "kiBoDuel_Skill",
  kiBoDuel_Skill_New = "kiBoDuel_Skill_New_%s",
  KiboDuel_NPC_New = "KiboDuel_NPC_New_%s",
  SocialEmotion = "SocialEmotion",
  SocialEmotion_New = "SocialEmotion_New",
  JourneyTaskMainMenu = "JourneyTaskMainMenu",
  JourneyTask = "JourneyTask",
  JourneyTaskNew = "JourneyTask_New",
  JourneyTaskReward = "JourneyTaskReward",
  KiboDuel_LevelGroup_New = "KiboDuel_Group_New_%s",
  BattlePassLua = "BattlePass_Lua",
  BattlePassMainMenu = "BattlePassMainMenu",
  IllustratedSoulEssence_New = "IllustratedSoulEssence_New_%s",
  IllustratedSoulEssence_Enter = "IllustratedSoulEssence_Enter",
  HandBook = "HandBook",
  HandBook_Character_New = "HandBook_Character_New",
  HandBook_Character_New_Item = "HandBook_Character_New_Item_%s",
  Gacha = "Gacha",
  Rogue = "Rogue",
  Shop = "Shop",
  Abbys = "Abbys_Lua",
  Setting = "Setting"
}

function this:initReddotConfs()
  local DotConf = {
    [DotDef.Menu] = {
      subNodes = {
        DotDef.Mail,
        DotDef.Setting,
        DotDef.PlayerInfo,
        DotDef.Pet,
        DotDef.Bag,
        DotDef.Home,
        DotDef.EntrustTaskEnter,
        DotDef.PetCatalog,
        DotDef.Achieve,
        DotDef.JourneyTaskMainMenu,
        DotDef.BattlePassMainMenu,
        DotDef.Adventure,
        DotDef.kiBoDuelAreaLevel,
        DotDef.CookNew
      }
    },
    [DotDef.Adventure] = {
      subNodes = {
        DotDef.Adventure_KiboDuelAreaLevel
      }
    },
    [DotDef.Chat] = {
      subNodes = {
        DotDef.Friend,
        DotDef.FriendPrivateChat,
        DotDef.FriendChannelChat,
        DotDef.FriendChatTip
      }
    },
    [DotDef.Friend] = {
      subNodes = {
        DotDef.FriendApplication,
        DotDef.FriendPrivateChat_Player
      }
    },
    [DotDef.FriendPrivateChat] = {
      subNodes = {
        DotDef.FriendPrivateChat_Player
      }
    },
    [DotDef.FriendChannelChat] = {
      subNodes = {
        DotDef.FriendChannelTeamChat
      }
    },
    [DotDef.FriendChatTip] = {
      subNodes = {
        DotDef.FriendChatTipBubble,
        DotDef.FriendChatTipBackground
      }
    },
    [DotDef.SocialEmotion] = {
      subNodes = {
        DotDef.SocialEmotion_New
      }
    },
    [DotDef.FriendApplication] = {
      getFunc = "getDotFriendApplication",
      unlock = L_SystemConst.enum.friend
    },
    [DotDef.FriendPrivateChat_Player] = {
      listFunc = "getDotFriendPrivateChat",
      unlock = L_SystemConst.enum.chat
    },
    [DotDef.FriendChannelTeamChat] = {
      getFunc = "getDotTeamChat",
      unlock = L_SystemConst.enum.chat
    },
    [DotDef.Mail] = {bindNodeName = "Mail"},
    [DotDef.Achieve] = {
      getFunc = "getDotAchieve",
      unlock = L_SystemConst.enum.achievement
    },
    [DotDef.PlayerInfo] = {
      subNodes = {
        DotDef.Title,
        DotDef.PlayerHead
      }
    },
    [DotDef.Title] = {
      listFunc = "getDotTitle",
      unlock = L_SystemConst.enum.playerCard
    },
    [DotDef.TitlePre] = {
      getFunc = "getDotTitlePre"
    },
    [DotDef.TitleSuf] = {
      getFunc = "getDotTitleSuf"
    },
    [DotDef.PlayerHead] = {
      subNodes = {
        DotDef.PlayerHeadItem
      },
      unlock = L_SystemConst.enum.playerCardHead
    },
    [DotDef.PlayerHead_head] = {
      getFunc = "getDotPlayerHeadMain"
    },
    [DotDef.PlayerHead_frame] = {
      getFunc = "getDotPlayerHeadFrame"
    },
    [DotDef.PlayerHeadItem] = {
      listFunc = "getDotPlayerHead",
      unlock = L_SystemConst.enum.playerCard
    },
    [DotDef.Activity] = {
      subNodes = {
        DotDef.AllActivity
      }
    },
    [DotDef.AllActivity] = {
      subNodes = {
        DotDef.DairyActivity,
        DotDef.WeeklyActivity
      }
    },
    [DotDef.DairyActivity] = {
      getFunc = "getDairyDotActivity",
      unlock = L_SystemConst.enum.activation
    },
    [DotDef.WeeklyActivity] = {
      getFunc = "getWeeklyDotActivity",
      unlock = L_SystemConst.enum.activation
    },
    [DotDef.WorldExplore] = {
      listFunc = "getDotWorldExplore"
    },
    [DotDef.Pet] = {
      subNodes = {
        DotDef.PetGeneMutation,
        DotDef.PetStarSoul,
        DotDef.PetBoxEvo,
        DotDef.PetTrainEnter
      }
    },
    [DotDef.PetNew] = {
      listFunc = "getDotPetNew",
      unlock = L_SystemConst.enum.pet
    },
    [DotDef.PetGeneMutation] = {
      listFunc = "getDotPetGeneMutation",
      unlock = L_SystemConst.enum.petGeneMutation
    },
    [DotDef.PetStarSoul] = {
      listFunc = "getDotPetStarSoul",
      unlock = L_SystemConst.enum.petFruitStrengthen
    },
    [DotDef.PetBoxEvo] = {
      listFunc = "getDotPetBoxEvo",
      unlock = L_SystemConst.enum.petRankUp
    },
    [DotDef.PetTrain] = {
      listFunc = "getDotPetTrain",
      unlock = L_SystemConst.enum.petTrain
    },
    [DotDef.PetTrainEnter] = {
      subNodes = {
        DotDef.PetTrain
      }
    },
    [DotDef.PetTrainPet] = {
      listFunc = "getDotPetTrainPet",
      unlock = L_SystemConst.enum.petTrain
    },
    [DotDef.PetTrainPartner] = {
      listFunc = "getDotPetTrainPartner",
      unlock = L_SystemConst.enum.petTrain
    },
    [DotDef.PetTrainAttr] = {
      listFunc = "getDotPetTrainAttr",
      unlock = L_SystemConst.enum.petTrain
    },
    [DotDef.PetRankUp] = {
      listFunc = "getPetRankUp",
      unlock = L_SystemConst.enum.petRankUp
    },
    [DotDef.EntrustTrainEnter] = {
      subNodes = {
        DotDef.EntrustTrain
      }
    },
    [DotDef.EntrustTask] = {
      subNodes = {
        DotDef.EntrustTaskDifficulty
      }
    },
    [DotDef.EntrustTaskEnter] = {
      bindNodeName = "DungeonEntrustEntrance",
      subNodes = {
        DotDef.Abbys
      }
    },
    [DotDef.EntrustTaskDifficulty] = {
      listFunc = "getDotEntrustTaskDifficulty",
      unlock = L_SystemConst.enum.entrustTask
    },
    [DotDef.EntrustTrain] = {
      listFunc = "getDotEntrustTrain",
      unlock = L_SystemConst.enum.entrustTask
    },
    [DotDef.EntrustBattleTask] = {
      listFunc = "getDotEntrustBattleTask",
      unlock = L_SystemConst.enum.entrustTask
    },
    [DotDef.EntrustDoubleReward] = {
      getFunc = "getDotEntrustDoubleReward",
      unlock = L_SystemConst.enum.entrustTask
    },
    [DotDef.EntrustStarReward] = {
      getFunc = "getDotEntrustStarReward",
      unlock = L_SystemConst.enum.entrustTask
    },
    [DotDef.EntrustKiboDuelReward] = {
      getFunc = "getDotEntrustKiboDuelReward",
      unlock = L_SystemConst.enum.petDuelTask
    },
    [DotDef.EntrustMultiTaskDifficulty] = {
      listFunc = "getDotEntrustMultiTaskDifficulty",
      unlock = L_SystemConst.enum.multiTeamDungeon
    },
    [DotDef.Bag] = {
      subNodes = {},
      unlock = L_SystemConst.enum.bag
    },
    [DotDef.SpiritNew] = {
      listFunc = "getDotSpiritNew"
    },
    [DotDef.JewelNew] = {
      listFunc = "getDotJewelNew"
    },
    [DotDef.NewTutorialGuide] = {
      listFunc = "getDotNewTutorialGuide"
    },
    [DotDef.Home] = {
      subNodes = {
        DotDef.HomeScience
      }
    },
    [DotDef.HomeScience] = {
      bindNodeName = "HomeTechnology"
    },
    [DotDef.Announcement] = {
      subNodes = {
        DotDef.AnnouncementActive
      }
    },
    [DotDef.AnnouncementActive] = {
      listFunc = "getDotAnnouncementActive",
      unlock = L_SystemConst.enum.announcemenet
    },
    [DotDef.MainCityHomeTechLevelShow] = {
      subNodes = {
        DotDef.LevelUnlockHomeContent
      }
    },
    [DotDef.LevelUnlockHomeContent] = {
      listFunc = "getDotHomeLevelNew"
    },
    [DotDef.NewEmoji] = {
      listFunc = "getDotNewEmoji",
      unlock = L_SystemConst.enum.chat
    },
    [DotDef.NewEmojiType] = {
      listFunc = "getDotNewEmojiType",
      unlock = L_SystemConst.enum.chat
    },
    [DotDef.Mount] = {
      subNodes = {
        DotDef.MountNew
      }
    },
    [DotDef.MountNew] = {
      listFunc = "getDotMountNew",
      unlock = L_SystemConst.enum.mount
    },
    [DotDef.GameAct_ActCenter] = {
      subNodes = {
        DotDef.GameAct_New,
        DotDef.GameAct_EventsInCenter,
        DotDef.GameAct_Single_New,
        DotDef.GameAct_Events_Kibo_Travel,
        DotDef.GameAct_Events_Survey_New,
        DotDef.GameAct_Events_Survey_Award,
        DotDef.GameAct_Events_Redungeon,
        DotDef.GameAct_Events_PtShop,
        DotDef.GameAct_Scenario_PreTask
      }
    },
    [DotDef.GameAct_New] = {
      listFunc = "getDotGameActNew",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Single_New] = {
      listFunc = "getDotGameSingleActNew",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Reward] = {
      listFunc = "GetDotGameActEventsReward",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_EventsInCenter] = {
      listFunc = "getDotGameActEventsInCenter",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Battle] = {
      listFunc = "getDotGameActEventsBattle",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Reward_Tab] = {
      listFunc = "getDotGameActRewardTab",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Submit] = {
      listFunc = "getDotGameActRewardTab",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_SubmitNew] = {
      getFunc = "getGameEventCommit",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_PtShop] = {
      listFunc = "GetDotGameActEventsPtShop",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Group_Reward] = {
      listFunc = "getDotGameActRewardTabGroup",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Kibo_Battle] = {
      listFunc = "getDotGameActKiboBattle",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Kibo_Travel] = {
      listFunc = "getDotGameActKiboTravel",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Survey_New] = {
      listFunc = "getDotGameActSurveyNew",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Survey_Award] = {
      listFunc = "getDotGameActSurveyAward",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Events_Redungeon] = {
      getFunc = "getDotGameActRedungeon",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.GameAct_Scenario_PreTask] = {
      listFunc = "getDotGameActScenarioPreTask",
      unlock = L_SystemConst.enum.gameAct
    },
    [DotDef.productionNew] = {
      listFunc = "getDotAllProduction",
      unlock = L_SystemConst.enum.product
    },
    [DotDef.kiBoDuelAreaLevel_Reward] = {
      listFunc = "getkiBoDuelAreaLevelReward",
      unlock = L_SystemConst.enum.kiboDuelAreaLevel
    },
    [DotDef.kiBoDuelAreaLevel] = {
      getFunc = "getkiBoDuelAreaLevel",
      unlock = L_SystemConst.enum.kiboDuelAreaLevel
    },
    [DotDef.Adventure_KiboDuelAreaLevel] = {
      getFunc = "getkiBoDuelAreaLevel",
      unlock = L_SystemConst.enum.kiboDuelAreaLevel
    },
    [DotDef.kiBoDuel_Skill] = {
      subNodes = {
        DotDef.kiBoDuel_Skill_New
      }
    },
    [DotDef.kiBoDuel_Skill_New] = {
      listFunc = "getkiBoDuelUnlockSkill"
    },
    [DotDef.KiboDuel_NPC_New] = {
      listFunc = "getKiboDuelNewNpc"
    },
    [DotDef.PetCatalog] = {
      getFunc = "getPetCatalogDot",
      unlock = L_SystemConst.enum.petCatalog
    },
    [DotDef.JourneyTaskMainMenu] = {
      subNodes = {
        DotDef.JourneyTask,
        DotDef.JourneyTaskReward
      }
    },
    [DotDef.JourneyTask] = {
      getFunc = "getJourneyTaskDot",
      unlock = L_SystemConst.enum.journeyTask
    },
    [DotDef.JourneyTaskNew] = {
      getFunc = "getJourneyNewTaskDot",
      unlock = L_SystemConst.enum.journeyTask
    },
    [DotDef.JourneyTaskReward] = {
      getFunc = "getJourneyTaskRewardDot",
      unlock = L_SystemConst.enum.journeyTask
    },
    [DotDef.FriendChatTipBubble] = {
      bindNodeName = "FriendChatTipBubble"
    },
    [DotDef.FriendChatTipBackground] = {
      bindNodeName = "FriendChatTipBackground"
    },
    [DotDef.KiboDuel_LevelGroup_New] = {
      listFunc = "getKiboDuelGroupNew",
      unlock = L_SystemConst.enum.petDuelTask
    },
    [DotDef.BattlePassLua] = {bindNodeName = "BattlePass"},
    [DotDef.BattlePassMainMenu] = {
      subNodes = {
        DotDef.BattlePassLua
      }
    },
    [DotDef.HandBook] = {
      subNodes = {}
    },
    [DotDef.HandBook_Character_New] = {
      getFunc = "getHandBookCharacterNew"
    },
    [DotDef.HandBook_Character_New_Item] = {
      listFunc = "getHandBookCharacterNewItem"
    },
    [DotDef.IllustratedSoulEssence_Enter] = {
      subNodes = {
        DotDef.IllustratedSoulEssence_New
      }
    },
    [DotDef.IllustratedSoulEssence_New] = {
      listFunc = "getDotIllustratedSoulEssenceNew",
      unlock = L_SystemConst.enum.handbook
    },
    [DotDef.Gacha] = {
      bindNodeName = DotDef.Gacha
    },
    [DotDef.Rogue] = {bindNodeName = "RogueEntry"},
    [DotDef.Shop] = {
      getFunc = "getShopRed",
      unlock = L_SystemConst.enum.shop
    },
    [DotDef.Abbys] = {bindNodeName = "Abbys"},
    [DotDef.Setting] = {bindNodeName = "Setting"}
  }
  local EventConf = {
    {
      key = DotDef.FriendApplication,
      store = L_FriendStore,
      event = L_FriendStore.event.refreshIdList
    },
    {
      key = DotDef.WeeklyActivity,
      store = L_ActivityTaskStore,
      event = L_ActivityTaskStore.event.refreshActivityReddot
    },
    {
      key = DotDef.DairyActivity,
      store = L_ActivityTaskStore,
      event = L_ActivityTaskStore.event.refreshActivityReddot
    },
    {
      key = DotDef.PetNew,
      store = L_PetStore,
      event = L_PetStore.event.refreshNewPet
    },
    {
      key = DotDef.PetGeneMutation,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetGeneMutation,
      store = L_FormationStore,
      event = L_FormationStore.event.formationTeamRefresh
    },
    {
      key = DotDef.PetStarSoul,
      store = L_PetStore,
      event = L_PetStore.event.refreshStarSoul
    },
    {
      key = DotDef.PetStarSoul,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetStarSoul,
      store = L_ReddotStore,
      event = L_ReddotStore.event.refreshBag
    },
    {
      key = DotDef.PetStarSoul,
      store = L_FormationStore,
      event = L_FormationStore.event.formationTeamRefresh
    },
    {
      key = DotDef.PetBoxEvo,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetBoxEvo,
      store = L_ReddotStore,
      event = L_ReddotStore.event.refreshBag
    },
    {
      key = DotDef.PetBoxEvo,
      store = L_PetStore,
      event = L_PetStore.event.refreshPetBoxReddot
    },
    {
      key = DotDef.PetNew,
      store = L_PetStore,
      event = L_PetStore.event.removePet
    },
    {
      key = DotDef.PetGeneMutation,
      store = L_PetStore,
      event = L_PetStore.event.removePet
    },
    {
      key = DotDef.PetStarSoul,
      store = L_PetStore,
      event = L_PetStore.event.removePet
    },
    {
      key = DotDef.EntrustTaskDifficulty,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustInfoRefresh
    },
    {
      key = DotDef.EntrustTaskDifficulty,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustRewardRefresh
    },
    {
      key = DotDef.EntrustTrain,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustTrainRefresh
    },
    {
      key = DotDef.EntrustStarReward,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustInfoRefresh
    },
    {
      key = DotDef.EntrustStarReward,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustRewardRefresh
    },
    {
      key = DotDef.EntrustMultiTaskDifficulty,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustInfoRefresh
    },
    {
      key = DotDef.EntrustMultiTaskDifficulty,
      store = L_MultiDungeonStore,
      event = L_MultiDungeonStore.event.syncMultiDungeonInfo
    },
    {
      key = DotDef.EntrustDoubleReward,
      store = L_GameEventStore,
      event = L_GameEventStore.event.gameEventSync
    },
    {
      key = DotDef.EntrustKiboDuelReward,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustKiboInfoRefresh
    },
    {
      key = DotDef.EntrustKiboDuelReward,
      store = C_EntrustStore.GetStore(),
      event = C_EntrustStore.Event.entrustRewardRefresh
    },
    {
      key = DotDef.PetRankUp,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetRankUp,
      store = L_ReddotStore,
      event = L_ReddotStore.event.refreshBag
    },
    {
      key = DotDef.PetRankUp,
      store = L_PlayerStore,
      event = L_PlayerStore.event.refreshAttr
    },
    {
      key = DotDef.PetTrain,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetTrain,
      store = L_PetStore,
      event = L_PetStore.event.refreshPetDatas
    },
    {
      key = DotDef.PetTrain,
      store = L_PetStore,
      event = L_PetStore.event.petComprehensionLvUp
    },
    {
      key = DotDef.PetTrain,
      store = L_PetStore,
      event = L_PetStore.event.removePet
    },
    {
      key = DotDef.PetTrain,
      store = L_PetStore,
      event = L_PetStore.event.refreshBuildingPet
    },
    {
      key = DotDef.PetTrain,
      store = L_FormationStore,
      event = L_FormationStore.event.formationTeamRefresh
    },
    {
      key = DotDef.PetTrain,
      store = L_ReddotStore,
      event = L_ReddotStore.event.refreshBag
    },
    {
      key = DotDef.PetTrainPet,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetTrainPet,
      store = L_PetStore,
      event = L_PetStore.event.refreshPetDatas
    },
    {
      key = DotDef.PetTrainPet,
      store = L_PetStore,
      event = L_PetStore.event.petComprehensionLvUp
    },
    {
      key = DotDef.PetTrainPet,
      store = L_PetStore,
      event = L_PetStore.event.removePet
    },
    {
      key = DotDef.PetTrainPet,
      store = L_PetStore,
      event = L_PetStore.event.refreshBuildingPet
    },
    {
      key = DotDef.PetTrainPet,
      store = L_FormationStore,
      event = L_FormationStore.event.formationTeamRefresh
    },
    {
      key = DotDef.PetTrainPet,
      store = L_ReddotStore,
      event = L_ReddotStore.event.refreshBag
    },
    {
      key = DotDef.PetTrainPartner,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetTrainPartner,
      store = L_PetStore,
      event = L_PetStore.event.refreshPetDatas
    },
    {
      key = DotDef.PetTrainPartner,
      store = L_PetStore,
      event = L_PetStore.event.petComprehensionLvUp
    },
    {
      key = DotDef.PetTrainPartner,
      store = L_PetStore,
      event = L_PetStore.event.removePet
    },
    {
      key = DotDef.PetTrainPartner,
      store = L_PetStore,
      event = L_PetStore.event.refreshBuildingPet
    },
    {
      key = DotDef.PetTrainPartner,
      store = L_FormationStore,
      event = L_FormationStore.event.formationTeamRefresh
    },
    {
      key = DotDef.PetTrainPartner,
      store = L_ReddotStore,
      event = L_ReddotStore.event.refreshBag
    },
    {
      key = DotDef.PetTrainAttr,
      store = L_PetStore,
      event = L_PetStore.event.refreshPet
    },
    {
      key = DotDef.PetTrainAttr,
      store = L_PetStore,
      event = L_PetStore.event.refreshPetDatas
    },
    {
      key = DotDef.PetTrainAttr,
      store = L_PetStore,
      event = L_PetStore.event.petComprehensionLvUp
    },
    {
      key = DotDef.PetTrainAttr,
      store = L_PetStore,
      event = L_PetStore.event.removePet
    },
    {
      key = DotDef.PetTrainAttr,
      store = L_PetStore,
      event = L_PetStore.event.refreshBuildingPet
    },
    {
      key = DotDef.PetTrainAttr,
      store = L_FormationStore,
      event = L_FormationStore.event.formationTeamRefresh
    },
    {
      key = DotDef.PetTrainAttr,
      store = L_ReddotStore,
      event = L_ReddotStore.event.refreshBag
    },
    {
      key = DotDef.Mail,
      store = L_MailStore,
      event = L_MailStore.event.refreshMailRedInfo
    },
    {
      key = DotDef.WorldExplore,
      store = L_ReddotStore,
      event = L_ReddotStore.event.reddotUpdate
    },
    {
      key = DotDef.AnnouncementActive,
      store = L_AnnouncementStore,
      event = L_AnnouncementStore.event.refreshAnnouncementRedDot
    },
    {
      key = DotDef.LevelUnlockHomeContent,
      store = L_PlayerStore,
      event = L_PlayerStore.event.refreshBaseInfo
    },
    {
      key = DotDef.NewTutorialGuide,
      store = L_GuideStore,
      event = L_GuideStore.event.onUpdate
    },
    {
      key = DotDef.NewEmoji,
      store = L_ChatStore,
      event = L_ChatStore.event.refreshEmojiInfo
    },
    {
      key = DotDef.NewEmoji,
      store = L_ChatStore,
      event = L_ChatStore.event.refreshEmojiRedDot
    },
    {
      key = DotDef.NewEmojiType,
      store = L_ChatStore,
      event = L_ChatStore.event.refreshEmojiInfo
    },
    {
      key = DotDef.NewEmojiType,
      store = L_ChatStore,
      event = L_ChatStore.event.refreshEmojiRedDot
    },
    {
      key = DotDef.MountNew,
      store = L_MountStore,
      event = L_MountStore.event.unlockMountRide
    },
    {
      key = DotDef.GameAct_New,
      store = L_GameEventStore,
      event = L_GameEventStore.event.gameEventSync
    },
    {
      key = DotDef.GameAct_EventsInCenter,
      store = L_GameEventStore,
      event = L_GameEventStore.event.gameEventSync
    },
    {
      key = DotDef.GameAct_Single_New,
      store = L_GameEventStore,
      event = L_GameEventStore.event.gameEventRedDot
    },
    {
      key = DotDef.GameAct_Scenario_PreTask,
      store = L_GameEventStore,
      event = L_GameEventStore.event.gameEventSync
    },
    {
      key = DotDef.PlayerHead_head,
      store = L_PlayerDisplayStore,
      event = L_PlayerDisplayStore.event.dressItemSync
    },
    {
      key = DotDef.PlayerHead_frame,
      store = L_PlayerDisplayStore,
      event = L_PlayerDisplayStore.event.dressItemSync
    },
    {
      key = DotDef.kiBoDuelAreaLevel_Reward,
      store = L_PetDuelStore,
      event = L_PetDuelStore.event.refresh_areaInfo
    },
    {
      key = DotDef.kiBoDuelAreaLevel,
      store = L_PetDuelStore,
      event = L_PetDuelStore.event.refresh_areaInfo
    },
    {
      key = DotDef.Adventure_KiboDuelAreaLevel,
      store = L_PetDuelStore,
      event = L_PetDuelStore.event.refresh_areaInfo
    },
    {
      key = DotDef.kiBoDuel_Skill_New,
      store = L_PetDuelStore,
      event = L_PetDuelStore.event.refresh_unlockSkill
    },
    {
      key = DotDef.KiboDuel_NPC_New,
      store = L_PetDuelStore,
      event = L_PetDuelStore.event.areaLevel_changed
    },
    {
      key = DotDef.IllustratedSoulEssence_New,
      store = L_ReddotStore,
      event = L_ReddotStore.event.soulessenceUpdate
    },
    {
      key = DotDef.Shop,
      store = L_PlayerStore,
      event = L_PlayerStore.event.refreshAttr
    }
  }
  self.DotConf = DotConf
  self.EventConf = EventConf
end

this.DotDef = DotDef
return this
