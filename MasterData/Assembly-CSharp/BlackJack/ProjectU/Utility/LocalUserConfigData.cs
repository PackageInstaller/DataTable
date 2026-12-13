using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Utility;

public class LocalUserConfigData
{
	public int CombatAniMode;

	public int CombatSpeed = 1;

	public int CombatPredict = 1;

	public int SpeedUp;

	public int m_isAscend = 1;

	public int m_characterSortType;

	public int DelegateMission = 1;

	public int GuildExpedition = 1;

	public int GrilledFish = 1;

	public int DailyEnergy = 1;

	public bool CaveRaidSppedUp;

	public int AchievementBattleSceneId;

	public int[] ComposeEnhantReceiptIds;

	public int[] ComposeEnhantReceiptSelectIds;

	public int[] ComposeWeaponGradeIds;

	public bool ScreenRecordOn;

	public DateTime NewYearEnterTime = new DateTime(1970, 1, 1);

	public DateTime MailEnterTime = new DateTime(1970, 1, 1);

	public string[] CharacterStarUpIds;

	public string[] CharacterInnerIds;

	public string[] CharacterWeaponIds;

	public string[] CharacterEquipIds;

	public string[] CharacterWeaponSoulIds;

	public string[] CharacterEquipEnhanceIds;

	public string[] CharacterArtifactIds;

	public List<int> CharacterRedPointAllBtnIgnoreIds;

	public List<int> CharacterRedPointCollectNoRedIds;

	public bool CharacterRedPointAllBtnClose;

	public List<DelegateMissionRecordConfig> DelegateMissionRecordList = new List<DelegateMissionRecordConfig>();

	public DateTime ChatSafetyWarningTime = new DateTime(1970, 1, 1);

	public bool IsShowBattleDangerRange;

	public bool HasShowDivineWeapon;

	public int FestivalValueId;

	public bool HasPlayHomeTimeLine;

	public int TianDiZhanJiChallengeSelectedLevel;

	public bool ShowQuickEquipChange = true;

	public int[] DunHuangEnteredMuralAreaIds;

	public int SoulSelectType;

	public bool StarCrystalCondenseAutoChooseBatch;

	public bool StarCrystalCondenseResultSkipAnim;

	public int[] FishLevelIds;

	public int[] FaBaoFuMoNewOpenSlots;

	public bool m_flopSkipDialgue;

	public string m_hallTime;

	public int[] m_appointIdsList;

	public int m_appointRound;

	public int XiYouEnter;

	public bool XiYouFirstEnter = true;

	public string[] m_appointChrIdsList;

	public List<string> m_characterSearchKeyList;

	public int m_homeSettingIndex;

	public int m_ulrDefaultId;

	public bool IsShowFaBaoLimitOpenRedPoint = true;

	public bool ULRActivityComp;

	public int ULRActivityPVPlayId;

	public int CombatSpecialAniMode;

	public Dictionary<int, List<CrosswordAnswerInfo>> CrosswordAnswerNodeInfoDic;

	public int CombatKeZhi;

	public int UnrealSeaShenMoPVPlayId;

	public SoulMergeSuHunPanelData SuHunData;

	public SoulFilterPlanUIData SuHunFilterData;

	public Dictionary<int, int> GDTFaBaoItemReadInfo = new Dictionary<int, int>();

	public KeyValuePair<int, int> RelicBattleDifficulty;

	public int CTriditionalStyleStoryPVPlayId;

	public bool PeakArenaMultiSelectOpen;

	public List<int> PVPLobbyRoomForbidChars;

	public Dictionary<int, Dictionary<int, int>> GDTCharSpPointInfo = new Dictionary<int, Dictionary<int, int>>();

	public Dictionary<int, List<ChallengeNewHardFormationRecord>> ChallengeNewHardFormationRecord = new Dictionary<int, List<ChallengeNewHardFormationRecord>>();

	public BotGameAssistLogRecord BotGameAssistLogRecord;
}
