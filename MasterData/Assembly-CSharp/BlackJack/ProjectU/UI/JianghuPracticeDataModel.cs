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
		m_cliqueChallenge = GameStaticVar.gamePlayer._0024wjD() as CliqueChallenge;
	}

	public void RefreshCliqueChallengeReference()
	{
		m_cliqueChallenge = GameStaticVar.gamePlayer._0024wjD() as CliqueChallenge;
		GameStaticVar.gamePlayer._0024vjD();
	}

	public List<int> ProvideAllSelectableActorsByType(CliqueChallengeCliqueType _1)
	{
		m_cliqueChallenge.GetCliqueChallengeBannedCharIds(_1);
		IEnumerable<CharacterInfo> enumerable = GameStaticVar.gamePlayer._0024ChD();
		List<int> list = new List<int>();
		foreach (CharacterInfo item in enumerable)
		{
			if (GameStaticVar.gamePlayer._0024ahD(item.CharId) != null)
			{
				list.Add(item.CharId);
			}
		}
		return list;
	}

	public HashSet<int> ProvideAllOccupiedActorsByType(CliqueChallengeCliqueType _1, int _1)
	{
		return m_cliqueChallenge.GetOccupiedCharIds(_1, new HashSet<int> { _1 });
	}

	public List<CliqueChallengeEventInfo> ProvideAllCopiedEventsByCliqueType(CliqueChallengeCliqueType _1)
	{
		List<CliqueChallengeEventInfo> list = new List<CliqueChallengeEventInfo>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in m_cliqueChallenge.LevelId2Events)
		{
			CliqueChallengeEventInfo cliqueChallengeEventInfo = m_cliqueChallenge.GetCliqueChallengeEventInfo(levelId2Event.Key);
			if (cliqueChallengeEventInfo != null && cliqueChallengeEventInfo.CliqueType == _1)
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

	public List<CliqueChallengeEventInfo> ProvideAllEventsByCliqueTypeOnlyRead(CliqueChallengeCliqueType _1)
	{
		List<CliqueChallengeEventInfo> list = new List<CliqueChallengeEventInfo>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in m_cliqueChallenge.LevelId2Events)
		{
			CliqueChallengeEventInfo cliqueChallengeEventInfo = m_cliqueChallenge.GetCliqueChallengeEventInfo(levelId2Event.Key);
			if (cliqueChallengeEventInfo != null && cliqueChallengeEventInfo.CliqueType == _1)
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

	public bool CanEventComplete(int _1, List<int> _1, out int _1)
	{
		return GameStaticVar.gamePlayer._0024rjD(_1, _1, out _1);
	}

	public bool CanCondComplete(int _1, List<int> _1, out int _1)
	{
		return GameStaticVar.gamePlayer._0024RjD(_1, _1, out _1);
	}

	public CliqueChallengeEventInfo GetEventInfo(int _1)
	{
		return m_cliqueChallenge.GetCliqueChallengeEventInfo(_1);
	}

	public bool IsSSRSelectedInActors(List<int> _1)
	{
		bool result = false;
		foreach (int item in _1)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(item);
			if (staticActor != null && staticActor._0024IbC() == Rarity.Rarity_SSR)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public int GetAllStarNumOfSSRinActors(List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(item);
			if (staticActor != null && staticActor._0024IbC() == Rarity.Rarity_SSR)
			{
				num += staticActor._0024FbC();
			}
		}
		return num;
	}

	public List<CommonPropertyInfo> GetBuffPropertiesByBattleAssist(int _1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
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

	public bool CanEventHaveBonusForDisplay(int _1, List<int> _1, out int _1)
	{
		int eventId = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1).EventId;
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(eventId);
		int starCount = ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId).First().StarCount;
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (int item in _1)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(item);
			if (staticActor == null)
			{
				_1 = 4145;
				return false;
			}
			list.Add(staticActor);
		}
		int num = 0;
		foreach (IStaticActor item2 in list)
		{
			if (item2._0024IbC() == Rarity.Rarity_SSR)
			{
				num += item2._0024FbC();
			}
		}
		if (num < starCount)
		{
			_1 = 12221;
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024rjD(_1, _1, out _1))
		{
			_1 = 12220;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool CanEventHasBonus(int _1, List<int> _1, out int _1)
	{
		return GameStaticVar.gamePlayer._0024ujD(_1, _1, out _1);
	}

	public int GetEventBonusAssistId(int _1)
	{
		return GameStaticVar.gamePlayer._0024TjD(_1);
	}

	public bool CheckEventCompletedConditions(int _1, int _1, out int _1)
	{
		ConfigDataCliqueChallengeEventCompleteInfo configDataCliqueChallengeEventCompleteInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(_1);
		if (configDataCliqueChallengeEventCompleteInfo == null)
		{
			_1 = int.MinValue;
			return false;
		}
		_1 = 0;
		switch (configDataCliqueChallengeEventCompleteInfo.CompleteType)
		{
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGenus:
			return GenusCheck(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndRarity:
			return RarityCheck(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterNotGenderAndCareerAndGenus:
			return CharacterNotGenderAndCareerAndGenusCheck(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareerAndGenus:
			return SsrCharacterAndCareerAndGenusCheck(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndCareer1OrCareer2:
			return Career1OrCareer2Check(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGender:
			return GenderCheck(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareer1OrCareer2:
			return CheckSsrCareer1OrCareer2(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		default:
			_1 = 12214;
			return false;
		}
	}

	private bool SsrCharacterAndCareerAndGenusCheck(int _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + _1);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		int num = paramList.get_Item(1);
		int num2 = paramList.Last();
		bool flag = true;
		ConfigDataCharacterInfo configDataCharacterInfo = staticActor._0024mGd();
		if (staticActor._0024IbC() != Rarity.Rarity_SSR)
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
			_1 = 0;
			return true;
		}
		_1 = 12228;
		return false;
	}

	private bool CharacterNotGenderAndCareerAndGenusCheck(int _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + _1);
		ConfigDataCharacterInfo configDataCharacterInfo = GameStaticVar.gamePlayer._0024ahD(_1)._0024mGd();
		bool flag = paramList.First() == -1 || configDataCharacterInfo.Gender != (ActorGender)paramList.First();
		bool flag2 = paramList.get_Item(1) == -1 || configDataCharacterInfo.ActorSign != (ActorSign)paramList.get_Item(1);
		bool flag3 = paramList.Last() == -1 || configDataCharacterInfo.Career != (CareerType)paramList.Last();
		if (!(flag & flag3 & flag2))
		{
			_1 = 12218;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool RarityCheck(int _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + _1);
		paramList.First();
		Rarity rarity = (Rarity)paramList.Last();
		if (GameStaticVar.gamePlayer._0024ahD(_1)._0024IbC() != rarity)
		{
			_1 = 12218;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool GenusCheck(int _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + _1);
		paramList.First();
		ActorSign actorSign = (ActorSign)paramList.Last();
		if (GameStaticVar.gamePlayer._0024ahD(_1)._0024mGd().ActorSign != actorSign)
		{
			_1 = 12217;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool Career1OrCareer2Check(int _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + _1);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		paramList.First();
		CareerType careerType = (CareerType)paramList.get_Item(1);
		CareerType careerType2 = (CareerType)paramList.Last();
		bool flag = staticActor._0024mGd().Career == careerType;
		bool flag2 = staticActor._0024mGd().Career == careerType2;
		if (flag | flag2)
		{
			_1 = 0;
			return true;
		}
		_1 = 12228;
		return false;
	}

	private bool GenderCheck(int _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + _1);
		paramList.First();
		ActorGender actorGender = (ActorGender)paramList.Last();
		if (GameStaticVar.gamePlayer._0024ahD(_1)._0024mGd().Gender != actorGender)
		{
			_1 = 12229;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool CheckSsrCareer1OrCareer2(int _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		CareerType careerType = (CareerType)paramList.get_Item(1);
		CareerType careerType2 = (CareerType)paramList.Last();
		bool flag = staticActor._0024mGd().Career == careerType;
		bool flag2 = staticActor._0024mGd().Career == careerType2;
		bool flag3 = staticActor._0024IbC() == Rarity.Rarity_SSR;
		if (!((flag | flag2) & flag3))
		{
			_1 = 12216;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int GetEventLevelBonusBattleAssistIdForDisplay(int _1, List<int> _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(item);
			if (staticActor._0024IbC() == Rarity.Rarity_SSR)
			{
				num += staticActor._0024FbC();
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

	public List<int> GetCliqueChallengeOccupiedHeros(List<CliqueChallengeEventInfo> _1, List<int> _1)
	{
		List<int> list = new List<int>();
		foreach (CliqueChallengeEventInfo item in _1)
		{
			if (!_1.Contains(item.LevelId))
			{
				list.AddRange(item.CharIds);
			}
		}
		return list;
	}
}
