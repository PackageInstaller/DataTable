using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeDataModel : Singleton<JianghuPracticeDataModel>
{
	private CliqueChallenge m_cliqueChallenge;

	protected override void Init()
	{
		m_cliqueChallenge = GameStaticVar.gamePlayer._0024oPD() as CliqueChallenge;
	}

	public void RefreshCliqueChallengeReference()
	{
		m_cliqueChallenge = GameStaticVar.gamePlayer._0024oPD() as CliqueChallenge;
		GameStaticVar.gamePlayer._0024nPD();
	}

	public List<int> ProvideAllSelectableActorsByType(CliqueChallengeCliqueType p1)
	{
		m_cliqueChallenge.GetCliqueChallengeBannedCharIds(p1);
		IEnumerable<CharacterInfo> enumerable = GameStaticVar.gamePlayer._0024UnD();
		List<int> list = new List<int>();
		foreach (CharacterInfo item in enumerable)
		{
			if (GameStaticVar.gamePlayer._0024snD(item.CharId) != null)
			{
				list.Add(item.CharId);
			}
		}
		return list;
	}

	public HashSet<int> ProvideAllOccupiedActorsByType(CliqueChallengeCliqueType p1, int p2)
	{
		return m_cliqueChallenge.GetOccupiedCharIds(p1, new HashSet<int> { p2 });
	}

	public List<CliqueChallengeEventInfo> ProvideAllCopiedEventsByCliqueType(CliqueChallengeCliqueType p1)
	{
		List<CliqueChallengeEventInfo> list = new List<CliqueChallengeEventInfo>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in m_cliqueChallenge.LevelId2Events)
		{
			CliqueChallengeEventInfo cliqueChallengeEventInfo = m_cliqueChallenge.GetCliqueChallengeEventInfo(levelId2Event.Key);
			if (cliqueChallengeEventInfo != null && cliqueChallengeEventInfo.CliqueType == p1)
			{
				CliqueChallengeEventInfo cliqueChallengeEventInfo2 = new CliqueChallengeEventInfo();
				cliqueChallengeEventInfo2.CliqueType = cliqueChallengeEventInfo.CliqueType;
				cliqueChallengeEventInfo2.LevelId = cliqueChallengeEventInfo.LevelId;
				cliqueChallengeEventInfo2.CharIds = new List<int>(cliqueChallengeEventInfo.CharIds);
				cliqueChallengeEventInfo2.IsComplete = cliqueChallengeEventInfo.IsComplete;
				list.Add(cliqueChallengeEventInfo2);
			}
		}
		return list;
	}

	public List<CliqueChallengeEventInfo> ProvideAllEventsByCliqueTypeOnlyRead(CliqueChallengeCliqueType p1)
	{
		List<CliqueChallengeEventInfo> list = new List<CliqueChallengeEventInfo>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in m_cliqueChallenge.LevelId2Events)
		{
			CliqueChallengeEventInfo cliqueChallengeEventInfo = m_cliqueChallenge.GetCliqueChallengeEventInfo(levelId2Event.Key);
			if (cliqueChallengeEventInfo != null && cliqueChallengeEventInfo.CliqueType == p1)
			{
				list.Add(cliqueChallengeEventInfo);
			}
		}
		return list;
	}

	public int GetCouldEditCount()
	{
		return m_cliqueChallenge.GetCurWeekLeftEventEditTimes();
	}

	public int GetMaxEditCount()
	{
		return m_cliqueChallenge.GetEventEditTimesWeeklyLimitCount();
	}

	public bool CanEventComplete(int p1, List<int> p2, out int p3)
	{
		return GameStaticVar.gamePlayer._0024jPD(p1, p2, out p3);
	}

	public bool CanCondComplete(int p1, List<int> p2, out int p3)
	{
		return GameStaticVar.gamePlayer._0024JPD(p1, p2, out p3);
	}

	public CliqueChallengeEventInfo GetEventInfo(int p1)
	{
		return m_cliqueChallenge.GetCliqueChallengeEventInfo(p1);
	}

	public bool IsSSRSelectedInActors(List<int> p1)
	{
		bool result = false;
		foreach (int item in p1)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(item);
			if (staticActor != null && staticActor._0024aGC() == Rarity.Rarity_SSR)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int GetAllStarNumOfSSRinActors(List<int> p1)
	{
		int num = 0;
		foreach (int item in p1)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(item);
			if (staticActor != null && staticActor._0024aGC() == Rarity.Rarity_SSR)
			{
				num += staticActor._0024xgC();
			}
		}
		return num;
	}

	public List<CommonPropertyInfo> GetBuffPropertiesByBattleAssist(int p1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		if (configDataBattleAssistInfo == null)
		{
			return null;
		}
		if (configDataBattleAssistInfo.AssistEffect.Count == 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataActorBufInfo(configDataBattleAssistInfo.AssistEffect.get_Item(0).BuffId).PropertiesList;
	}

	public bool CanEventHaveBonusForDisplay(int p1, List<int> p2, out int p3)
	{
		int eventId = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1).EventId;
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(eventId);
		int starCount = ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId).First().StarCount;
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (int item in p2)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(item);
			if (staticActor == null)
			{
				p3 = 4145;
				return false;
			}
			list.Add(staticActor);
		}
		int num = 0;
		foreach (IStaticActor item2 in list)
		{
			if (item2._0024aGC() == Rarity.Rarity_SSR)
			{
				num += item2._0024xgC();
			}
		}
		if (num < starCount)
		{
			p3 = 12221;
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024jPD(p1, p2, out p3))
		{
			p3 = 12220;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool CanEventHasBonus(int p1, List<int> p2, out int p3)
	{
		return GameStaticVar.gamePlayer._0024mPD(p1, p2, out p3);
	}

	public int GetEventBonusAssistId(int p1)
	{
		return GameStaticVar.gamePlayer._0024LPD(p1);
	}

	public bool CheckEventCompletedConditions(int p1, int p2, out int p3)
	{
		ConfigDataCliqueChallengeEventCompleteInfo configDataCliqueChallengeEventCompleteInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(p1);
		if (configDataCliqueChallengeEventCompleteInfo == null)
		{
			p3 = int.MinValue;
			return false;
		}
		p3 = 0;
		switch (configDataCliqueChallengeEventCompleteInfo.CompleteType)
		{
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGenus:
			return GenusCheck(p2, p1, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndRarity:
			return RarityCheck(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterNotGenderAndCareerAndGenus:
			return CharacterNotGenderAndCareerAndGenusCheck(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareerAndGenus:
			return SsrCharacterAndCareerAndGenusCheck(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndCareer1OrCareer2:
			return Career1OrCareer2Check(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGender:
			return GenderCheck(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareer1OrCareer2:
			return CheckSsrCareer1OrCareer2(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		default:
			p3 = 12214;
			return false;
		}
	}

	private bool SsrCharacterAndCareerAndGenusCheck(int p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + p1);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		int num = paramList.get_Item(1);
		int num2 = paramList.Last();
		bool flag = true;
		ConfigDataCharacterInfo configDataCharacterInfo = staticActor._0024Qmd();
		if (staticActor._0024aGC() != Rarity.Rarity_SSR)
		{
			flag = false;
		}
		bool flag2 = true;
		if (num2 != -1 && configDataCharacterInfo.Career != (CareerType)num2)
		{
			flag2 = false;
		}
		bool flag3 = true;
		if (num != -1 && configDataCharacterInfo.ActorSign != (ActorSign)num)
		{
			flag3 = false;
		}
		if (flag & flag2 & flag3)
		{
			p3 = 0;
			return true;
		}
		p3 = 12228;
		return false;
	}

	private bool CharacterNotGenderAndCareerAndGenusCheck(int p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + p1);
		ConfigDataCharacterInfo configDataCharacterInfo = GameStaticVar.gamePlayer._0024snD(p2)._0024Qmd();
		bool flag = paramList.First() == -1 || configDataCharacterInfo.Gender != (ActorGender)paramList.First();
		bool flag2 = paramList.get_Item(1) == -1 || configDataCharacterInfo.ActorSign != (ActorSign)paramList.get_Item(1);
		bool flag3 = paramList.Last() == -1 || configDataCharacterInfo.Career != (CareerType)paramList.Last();
		if (!(flag & flag3 & flag2))
		{
			p3 = 12218;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool RarityCheck(int p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + p1);
		paramList.First();
		Rarity rarity = (Rarity)paramList.Last();
		if (GameStaticVar.gamePlayer._0024snD(p2)._0024aGC() != rarity)
		{
			p3 = 12218;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool GenusCheck(int p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + p2);
		paramList.First();
		ActorSign actorSign = (ActorSign)paramList.Last();
		if (GameStaticVar.gamePlayer._0024snD(p1)._0024Qmd().ActorSign != actorSign)
		{
			p3 = 12217;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool Career1OrCareer2Check(int p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + p1);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		paramList.First();
		CareerType careerType = (CareerType)paramList.get_Item(1);
		CareerType careerType2 = (CareerType)paramList.Last();
		bool flag = staticActor._0024Qmd().Career == careerType;
		bool flag2 = staticActor._0024Qmd().Career == careerType2;
		if (flag | flag2)
		{
			p3 = 0;
			return true;
		}
		p3 = 12228;
		return false;
	}

	private bool GenderCheck(int p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + p1);
		paramList.First();
		ActorGender actorGender = (ActorGender)paramList.Last();
		if (GameStaticVar.gamePlayer._0024snD(p2)._0024Qmd().Gender != actorGender)
		{
			p3 = 12229;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool CheckSsrCareer1OrCareer2(int p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		CareerType careerType = (CareerType)paramList.get_Item(1);
		CareerType careerType2 = (CareerType)paramList.Last();
		bool flag = staticActor._0024Qmd().Career == careerType;
		bool flag2 = staticActor._0024Qmd().Career == careerType2;
		bool flag3 = staticActor._0024aGC() == Rarity.Rarity_SSR;
		if (!((flag | flag2) & flag3))
		{
			p3 = 12216;
			return false;
		}
		p3 = 0;
		return true;
	}

	public int GetEventLevelBonusBattleAssistIdForDisplay(int p1, List<int> p2)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in p2)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(item);
			if (staticActor._0024aGC() == Rarity.Rarity_SSR)
			{
				num += staticActor._0024xgC();
			}
		}
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
		IList<ConfigDataCliqueChallengeStarBonusInfo> cliqueChallengeAscSortedStarBonusInfosByGroupId = ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId);
		ConfigDataCliqueChallengeStarBonusInfo configDataCliqueChallengeStarBonusInfo = cliqueChallengeAscSortedStarBonusInfosByGroupId.First();
		foreach (ConfigDataCliqueChallengeStarBonusInfo item2 in cliqueChallengeAscSortedStarBonusInfosByGroupId)
		{
			if (num >= item2.StarCount)
			{
				configDataCliqueChallengeStarBonusInfo = item2;
			}
		}
		return configDataCliqueChallengeStarBonusInfo.BattleAssistId;
	}

	public List<int> GetCliqueChallengeOccupiedHeros(List<CliqueChallengeEventInfo> p1, List<int> p2)
	{
		List<int> list = new List<int>();
		foreach (CliqueChallengeEventInfo item in p1)
		{
			if (!p2.Contains(item.LevelId))
			{
				list.AddRange(item.CharIds);
			}
		}
		return list;
	}
}
