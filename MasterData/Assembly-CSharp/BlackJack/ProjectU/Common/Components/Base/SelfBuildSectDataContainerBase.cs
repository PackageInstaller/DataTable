using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelfBuildSectDataContainerBase : ISelfBuildSectDataContainerBase
{
	private bool _0024iSb;

	private SelfBuildSectDataSectionBase _0024ISb;

	public virtual void _0024YED(SelfBuildSectDataSectionBase _1)
	{
		_0024ISb = _1;
	}

	public bool _0024sfE()
	{
		return _0024ISb.SBSectInited;
	}

	public void _0024SfE()
	{
		_0024ISb.SBSectInited = true;
		_0024ISb._0024uGd();
	}

	public void _0024tfE()
	{
		_0024ISb._0024uGd();
	}

	public int _0024TfE(int _1)
	{
		int value = 0;
		_0024ISb.TuDiInfos.TryGetValue(_1, out value);
		return value;
	}

	public int _0024ufE(int _1)
	{
		foreach (KeyValuePair<int, int> tuDiInfo in _0024ISb.TuDiInfos)
		{
			if (tuDiInfo.Value == _1)
			{
				return tuDiInfo.Key;
			}
		}
		return 0;
	}

	public int _0024UfE(int _1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ISb.ShiFuInfos)
		{
			if (shiFuInfo.Value == _1)
			{
				return shiFuInfo.Key;
			}
		}
		return 0;
	}

	public void _0024vfE(int _1)
	{
		int key = _0024ufE(_1);
		_0024ISb.TuDiInfos.Remove(key);
		_0024ISb._0024uGd();
	}

	public void _0024VfE(int _1, int _1)
	{
		_0024ISb.TuDiInfos.set_Item(_1, _1);
		_0024ISb._0024uGd();
	}

	public void _0024wfE(ref Dictionary<int, int> _1)
	{
		_1.Clear();
		foreach (KeyValuePair<int, int> tuDiInfo in _0024ISb.TuDiInfos)
		{
			_1.Add(tuDiInfo.Key, tuDiInfo.Value);
		}
	}

	public void _0024WfE(ref Dictionary<int, int> _1)
	{
		_1.Clear();
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ISb.ShiFuInfos)
		{
			_1.Add(shiFuInfo.Key, shiFuInfo.Value);
		}
	}

	public int _0024xfE(int _1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ISb.ShiFuInfos)
		{
			if (shiFuInfo.Key == _1)
			{
				return shiFuInfo.Value;
			}
		}
		return 0;
	}

	public bool _0024YfE(int _1)
	{
		if (!_0024JFE(_1))
		{
			return false;
		}
		if (!_0024zfE(_1))
		{
			return !_0024ZfE(_1);
		}
		return false;
	}

	public bool _0024zfE(int _1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ISb.ShiFuInfos)
		{
			if (shiFuInfo.Value == _1)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024ZfE(int _1)
	{
		foreach (KeyValuePair<int, int> tuDiInfo in _0024ISb.TuDiInfos)
		{
			if (tuDiInfo.Value == _1)
			{
				return true;
			}
		}
		return false;
	}

	public SBSectShiTuType _0024aFE(int _1)
	{
		int num = _0024ufE(_1);
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(num)?.ShiFuType ?? SBSectShiTuType.SBSectShiTuType_SecondDisciple;
	}

	public SBSectShiTuType _0024XfE(int _1)
	{
		int num = _0024UfE(_1);
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectShiFuInfo(num)?.ShiFuType ?? SBSectShiTuType.SBSectShiTuType_Elder;
	}

	public bool _0024yfE()
	{
		return _0024ISb.ShiTuRelationIsReady;
	}

	public void _0024AFE(SBSectCustomizedActorInfo _1, Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_0024ISb.ShiTuRelationIsReady = true;
		_0024ISb.CustomizedActorInfo = _1;
		_0024ISb.ShiFuInfos.Clear();
		foreach (KeyValuePair<int, int> item in _1)
		{
			_0024ISb.ShiFuInfos.Add(item.Key, item.Value);
		}
		_0024ISb._0024uGd();
	}

	public void _0024bFE(SBSectCustomizedActorInfo _1)
	{
		if (_0024yfE() && _1 != null)
		{
			_0024ISb.CustomizedActorInfo = _1;
			_0024ISb._0024uGd();
		}
	}

	public SBSectCustomizedActorInfo _0024BFE()
	{
		return _0024ISb.CustomizedActorInfo;
	}

	public int _0024cFE()
	{
		return _0024ISb.HomeStyleId;
	}

	public IEnumerable<int> _0024CFE()
	{
		return _0024ISb.HomeStyleIds;
	}

	public bool _0024dFE(int _1)
	{
		return _0024ISb.HomeStyleIds.Contains(_1);
	}

	public void _0024DFE(int _1)
	{
		if (!_0024dFE(_1))
		{
			_0024ISb.HomeStyleIds.Add(_1);
			_0024ISb._0024uGd();
		}
	}

	public void _0024eFE(int _1)
	{
		if (_0024ISb.HomeStyleIds.Remove(_1))
		{
			if (_0024ISb.HomeStyleId == _1)
			{
				_0024ISb.HomeStyleId = 0;
			}
			_0024ISb._0024uGd();
		}
	}

	public void _0024EFE(int _1)
	{
		_0024ISb.HomeStyleId = _1;
		_0024ISb._0024uGd();
	}

	public int _0024fFE()
	{
		return _0024ISb.PlaqueStyleId;
	}

	public IEnumerable<int> _0024HFE()
	{
		return _0024ISb.PlaqueStyleIds;
	}

	public bool _0024FFE(int _1)
	{
		return _0024ISb.PlaqueStyleIds.Contains(_1);
	}

	public void _0024gFE(int _1)
	{
		if (!_0024FFE(_1))
		{
			_0024ISb.PlaqueStyleIds.Add(_1);
			_0024ISb._0024uGd();
		}
	}

	public void _0024GFE(int _1)
	{
		if (_0024ISb.PlaqueStyleIds.Remove(_1))
		{
			if (_0024ISb.PlaqueStyleId == _1)
			{
				_0024ISb.PlaqueStyleId = 0;
			}
			_0024ISb._0024uGd();
		}
	}

	public void _0024hFE(int _1)
	{
		_0024ISb.PlaqueStyleId = _1;
		_0024ISb._0024uGd();
	}

	public void _0024iFE()
	{
		_0024ISb._0024TVc();
	}

	public int _0024IFE()
	{
		return _0024ISb._0024uVc();
	}

	public IEnumerable<SBSectCharacterInfo> _0024jFE()
	{
		return _0024ISb._0024UVc();
	}

	public bool _0024JFE(int _1)
	{
		return _0024ISb._0024vVc(_1);
	}

	public void _0024kFE(SBSectCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024ISb._0024WVc(_1);
		}
	}

	public SBSectCharacterInfo _0024KFE(int _1)
	{
		return _0024ISb._0024VVc(_1);
	}

	public void _0024lFE(SBSectCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024ISb._0024xVc(_1);
		}
	}

	public void _0024LFE(int _1, long _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024KFE(_1);
		if (sBSectCharacterInfo == null)
		{
			return;
		}
		for (int i = 0; i < sBSectCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (sBSectCharacterInfo.SoulStoneInstanceIds[i] == _1)
			{
				sBSectCharacterInfo.SoulStoneInstanceIds[i] = 0L;
				break;
			}
		}
		_0024ISb._0024uGd();
	}

	public void _0024mFE(int _1, long _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024KFE(_1);
		if (sBSectCharacterInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in sBSectCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value == _1)
			{
				sBSectCharacterInfo.EquipInfos.set_Item(equipInfo.Key, 0L);
				break;
			}
		}
		_0024ISb._0024uGd();
	}

	public void _0024MFE(int _1, long _1, int _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024KFE(_1);
		if (sBSectCharacterInfo != null && _1 >= 0 && _1 < sBSectCharacterInfo.SoulStoneInstanceIds.Length)
		{
			sBSectCharacterInfo.SoulStoneInstanceIds[_1] = _1;
			_0024ISb._0024uGd();
		}
	}

	public void _0024nFE(int _1, CharacterEquipType _1, long _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024KFE(_1);
		if (sBSectCharacterInfo != null)
		{
			sBSectCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024ISb._0024uGd();
		}
	}

	public void _0024NFE(int _1, SBSectSeasonStage _1)
	{
		_0024ISb.ServerSeasonId = _1;
		_0024ISb.ServerSeasonStage = _1;
		_0024ISb.IsServerInited = true;
		_0024iSb = true;
	}

	public bool _0024oFE()
	{
		return _0024iSb;
	}

	public bool _0024OFE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return false;
		}
		if (_0024ISb.SeasonInfo.SeasonId != _0024ISb.ServerSeasonId)
		{
			return false;
		}
		return _0024ISb.SeasonInfo.IsJoinSeason;
	}

	public bool _0024pFE()
	{
		return _0024ISb.ServerSeasonId > 0;
	}

	public void _0024PFE(int _1, SBSectSeasonStage _1)
	{
		_0024ISb.ServerSeasonId = _1;
		_0024ISb.ServerSeasonStage = _1;
	}

	public int _0024qFE()
	{
		return _0024ISb.ServerSeasonId;
	}

	public SBSectSeasonStage _0024QFE()
	{
		return _0024ISb.ServerSeasonStage;
	}

	public int _0024rFE()
	{
		return _0024ISb.Force;
	}

	public void _0024RFE(int _1)
	{
		_0024ISb.Force = _1;
		_0024tfE();
	}

	public bool _0024sFE()
	{
		return _0024ISb.SeasonInfo != null;
	}

	public int _0024SFE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return -1;
		}
		return _0024ISb.SeasonInfo.SeasonId;
	}

	public SBSectSeasonInfo _0024tFE(int _1)
	{
		_0024ISb.SeasonInfo = SBSectSeasonInfo._0024Klb(_1);
		_0024RFE(0);
		return _0024ISb.SeasonInfo;
	}

	public void _0024TFE(int _1, DateTime _1)
	{
		if (_0024ISb.SeasonInfo != null && _0024ISb.SeasonInfo.SeasonId == _1 && !_0024ISb.SeasonInfo.IsJoinSeason)
		{
			_0024ISb.SeasonInfo.IsJoinSeason = true;
			_0024ISb.SeasonInfo.JoinSeasonDate = _1;
			_0024ISb.SeasonInfo.CurChallengeNum = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeInit);
			_0024ISb.SeasonInfo.ChallengeRestoreDay = _0024WFE(_1);
			_0024ISb._0024uGd();
		}
	}

	public SBSectSeasonInfo _0024UFE()
	{
		return _0024ISb.SeasonInfo;
	}

	public void _0024uFE()
	{
		_0024ISb.SeasonInfo = null;
		_0024ISb._0024uGd();
	}

	public int _0024vFE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024ISb.SeasonInfo.CurChallengeNum;
	}

	public int _0024VFE(int _1)
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
		int curChallengeNum = _0024ISb.SeasonInfo.CurChallengeNum;
		curChallengeNum += _1;
		if (curChallengeNum < 0)
		{
			curChallengeNum = 0;
		}
		else if (curChallengeNum > configDataConfigableConstInt)
		{
			curChallengeNum = configDataConfigableConstInt;
		}
		_0024ISb.SeasonInfo.CurChallengeNum = curChallengeNum;
		_0024ISb._0024uGd();
		return curChallengeNum;
	}

	public DateTime _0024wFE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		return _0024ISb.SeasonInfo.ChallengeRestoreDay;
	}

	public void _0024xFE(DateTime _1, int _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			_0024ISb.SeasonInfo.ChallengeRestoreDay = _1;
			_0024ISb.SeasonInfo.CurChallengeNum = _1;
			_0024ISb._0024uGd();
		}
	}

	public DateTime _0024WFE(DateTime _1)
	{
		string s = ((_1.Hour < 5) ? _1.AddDays(-1.0).ToString("yyyy/MM/dd 05:00:00") : _1.ToString("yyyy/MM/dd 05:00:00"));
		if (!DateTime.TryParse(s, out var result))
		{
			return DateTime.MinValue;
		}
		return result;
	}

	public DateTime _0024XFE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		return _0024ISb.SeasonInfo.ChallengeCoolDownEnd;
	}

	public int _0024yFE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024ISb.SeasonInfo.GiveUpChallengeNum;
	}

	public void _0024YFE(int _1, DateTime _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			_0024ISb.SeasonInfo.GiveUpChallengeNum = _1;
			_0024ISb.SeasonInfo.ChallengeCoolDownEnd = _1;
			_0024ISb._0024uGd();
		}
	}

	public void _0024zFE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.FirstMatch = false;
			_0024ISb._0024uGd();
		}
	}

	public void _0024ZFE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			if (sBSectSeasonInfo.ForceReachMatchRobotNum > 0)
			{
				sBSectSeasonInfo.ForceReachMatchRobotNum--;
			}
			else if (sBSectSeasonInfo.ForceBattleFailRobotNum > 0)
			{
				sBSectSeasonInfo.ForceBattleFailRobotNum--;
			}
			_0024ISb._0024uGd();
		}
	}

	public void _0024agE(string _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo == null)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<string, int> item in sBSectSeasonInfo.RepeatBattleIgnore)
		{
			string key = item.Key;
			int value = item.Value;
			value--;
			if (value > 0)
			{
				dictionary.set_Item(key, value);
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectRepeatBattleIgnoreTimes);
		dictionary.set_Item(_1, configDataConfigableConstInt);
		sBSectSeasonInfo.RepeatBattleIgnore = dictionary;
		_0024ISb._0024uGd();
	}

	public IEnumerable<SBSectOrganSurgeryInfo> _0024AgE()
	{
		return _0024ISb.m_organSurgeryInfos;
	}

	public SBSectOrganSurgeryInfo _0024bgE(int _1)
	{
		return _0024ISb.m_organSurgeryInfos.Find((SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo) => sBSectOrganSurgeryInfo.Id == _1);
	}

	public void _0024BgE(int _1, SBSectOrganSurgeryState _1)
	{
		SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo = _0024bgE(_1);
		if (sBSectOrganSurgeryInfo == null)
		{
			sBSectOrganSurgeryInfo = new SBSectOrganSurgeryInfo
			{
				Id = _1
			};
			_0024ISb.m_organSurgeryInfos.Add(sBSectOrganSurgeryInfo);
		}
		sBSectOrganSurgeryInfo.State = _1;
		_0024ISb._0024uGd();
	}

	public void _0024cgE()
	{
		_0024ISb.m_organSurgeryInfos.Clear();
		_0024ISb._0024uGd();
	}

	public IEnumerable<SBSectOrganInfo> _0024CgE()
	{
		return _0024ISb.m_organInfos;
	}

	public SBSectOrganInfo _0024dgE(int _1)
	{
		return _0024ISb.m_organInfos.Find((SBSectOrganInfo sBSectOrganInfo) => sBSectOrganInfo.Id == _1);
	}

	public void _0024DgE(int _1, int _1)
	{
		SBSectOrganInfo sBSectOrganInfo = _0024dgE(_1);
		if (sBSectOrganInfo == null)
		{
			sBSectOrganInfo = new SBSectOrganInfo
			{
				Id = _1
			};
			_0024ISb.m_organInfos.Add(sBSectOrganInfo);
		}
		sBSectOrganInfo.Level = _1;
		_0024ISb._0024uGd();
	}

	public void _0024egE()
	{
		_0024ISb.m_organInfos.Clear();
		_0024ISb._0024uGd();
	}

	public int _0024EgE()
	{
		return _0024ISb.ReputationClaimedLevel;
	}

	public void _0024fgE(int _1)
	{
		if (_0024ISb.ReputationClaimedLevel != _1)
		{
			_0024ISb.ReputationClaimedLevel = _1;
			_0024ISb._0024uGd();
		}
	}

	public bool _0024FgE(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo == null)
		{
			return false;
		}
		if (sBSectSeasonInfo.CityInfos.ContainsKey(_1))
		{
			return false;
		}
		SBSectCityInfo sBSectCityInfo = new SBSectCityInfo();
		sBSectCityInfo.Id = _1;
		sBSectCityInfo.Level = 1;
		sBSectSeasonInfo.CityInfos.Add(_1, sBSectCityInfo);
		_0024ISb._0024uGd();
		return true;
	}

	public void _0024ggE(int _1)
	{
		SBSectCityInfo sBSectCityInfo = _0024Vtc(_1);
		if (sBSectCityInfo != null)
		{
			sBSectCityInfo.Level++;
			_0024ISb._0024uGd();
		}
	}

	public void _0024GgE(int _1, int _1)
	{
		SBSectCityInfo sBSectCityInfo = _0024Vtc(_1);
		if (sBSectCityInfo != null)
		{
			sBSectCityInfo.Level = _1;
			_0024ISb._0024uGd();
		}
	}

	public int _0024hgE(int _1)
	{
		return _0024Vtc(_1)?.Level ?? (-1);
	}

	public bool _0024HgE()
	{
		return _0024UFE()?.HasGotDefenceReward ?? false;
	}

	public void _0024igE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.HasGotDefenceReward = true;
			_0024ISb._0024uGd();
		}
	}

	public int _0024IgE(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo == null)
		{
			return -1;
		}
		if (!sBSectSeasonInfo.FormationCharacters.TryGetValue(_1, out var value))
		{
			return -1;
		}
		return value;
	}

	public void _0024jgE(int _1, int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.FormationCharacters.set_Item(_1, _1);
			_0024ISb._0024uGd();
		}
	}

	public void _0024JgE(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null && sBSectSeasonInfo.FormationCharacters.Remove(_1))
		{
			_0024ISb._0024uGd();
		}
	}

	public SBSectDefenceInfo _0024kgE()
	{
		return _0024UFE()?.DefenceInfo;
	}

	public void _0024KgE(SBSectDefencePlayerInfo _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null && sBSectSeasonInfo.DefenceInfo == null)
		{
			sBSectSeasonInfo.DefenceInfo = new SBSectDefenceInfo
			{
				PlayerInfo = _1
			};
			_0024ISb._0024uGd();
		}
	}

	public SBSectCityDefenceInfo _0024lgE(int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024kgE();
		if (sBSectDefenceInfo == null)
		{
			return null;
		}
		sBSectDefenceInfo.CityDefenceInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024LgE(SBSectCityDefenceInfo _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024kgE();
		if (sBSectDefenceInfo != null)
		{
			if (sBSectDefenceInfo.CityDefenceInfos.ContainsKey(_1.Id))
			{
				sBSectDefenceInfo.CityDefenceInfos.set_Item(_1.Id, _1);
			}
			else
			{
				sBSectDefenceInfo.CityDefenceInfos.Add(_1.Id, _1);
			}
			_0024ISb._0024uGd();
		}
	}

	public bool _0024mgE(int _1, int _1, bool _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024lgE(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return false;
		}
		if (_1 && _1 <= sBSectCityDefenceInfo.Level)
		{
			return false;
		}
		sBSectCityDefenceInfo.Level = _1;
		_0024ISb._0024uGd();
		return true;
	}

	public void _0024MgE(int _1, CharInstanceInfo _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024lgE(_1);
		if (sBSectCityDefenceInfo != null)
		{
			SBSectDefenceCharInfo sBSectDefenceCharInfo = sBSectCityDefenceInfo.CharInfos.Find((SBSectDefenceCharInfo sBSectDefenceCharInfo2) => sBSectDefenceCharInfo2.InstanceInfo != null && sBSectDefenceCharInfo2.InstanceInfo.m_charId == _1.m_charId);
			if (sBSectDefenceCharInfo != null)
			{
				sBSectDefenceCharInfo.InstanceInfo = _1;
				_0024ISb._0024uGd();
			}
		}
	}

	public void _0024ngE(int _1, int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024kgE();
		if (sBSectDefenceInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (SBSectCityDefenceInfo value in sBSectDefenceInfo.CityDefenceInfos.Values)
		{
			foreach (SBSectDefenceOrganInfo organInfo in value.OrganInfos)
			{
				if (organInfo.Id == _1)
				{
					organInfo.Level = _1;
					flag = true;
				}
			}
		}
		if (flag)
		{
			_0024ISb._0024uGd();
		}
	}

	public void _0024NgE(int _1, int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024kgE();
		if (sBSectDefenceInfo != null)
		{
			sBSectDefenceInfo.PlayerInfo.HomeStyleId = _1;
			sBSectDefenceInfo.PlayerInfo.PlaqueStyleId = _1;
			_0024ISb._0024uGd();
		}
	}

	public void _0024ogE(IStaticActor _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024kgE();
		if (sBSectDefenceInfo != null && _1 != null)
		{
			sBSectDefenceInfo.PlayerInfo.ChiefId = _1._0024MIC();
			sBSectDefenceInfo.PlayerInfo.ChiefSkinId = _1._0024NIC();
			_0024ISb._0024uGd();
		}
	}

	public SBSectChallengeInfo _0024OgE()
	{
		return _0024UFE()?.ChallengeInfo;
	}

	public void _0024pgE(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ChallengeInfo = new SBSectChallengeInfo
			{
				InstanceId = _1,
				DefenderInfo = _1,
				DefenderSummaryInfo = _1,
				Status = SBSectChallengeStatus.WaitMatchConfirm,
				StatusTimeoutTime = _1,
				OtherForce = _1,
				FromRevengeId = _1
			};
			_0024ISb._0024uGd();
		}
	}

	public void _0024PgE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ChallengeInfo = null;
			_0024ISb._0024uGd();
		}
	}

	public void _0024qgE()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024OgE();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.Status = SBSectChallengeStatus.End;
			sBSectChallengeInfo.StatusTimeoutTime = DateTime.MinValue;
			_0024ISb._0024uGd();
		}
	}

	public void _0024QgE(DateTime _1, int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024OgE();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.Status = SBSectChallengeStatus.Challenging;
			sBSectChallengeInfo.StatusTimeoutTime = _1;
			sBSectChallengeInfo.MyForce = _1;
			_0024ISb._0024uGd();
		}
	}

	public bool _0024rgE(int _1, int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024OgE();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (!sBSectChallengeInfo.CityChallengeInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.GainAchievements.Contains(_1);
	}

	public void _0024RgE(int _1, SBSectCityChallengeStatus _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024OgE();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.CityChallengeInfos.TryGetValue(_1, out var value))
		{
			value.Status = _1;
			_0024ISb._0024uGd();
		}
	}

	public void _0024sgE(int _1, int _1, List<int> _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024OgE();
		if (sBSectChallengeInfo == null)
		{
			return;
		}
		if (!sBSectChallengeInfo.CityChallengeInfos.TryGetValue(_1, out var value))
		{
			value = new SBSectCityChallengeInfo
			{
				Id = _1,
				Status = SBSectCityChallengeStatus.Fail,
				Reputation = 0
			};
			sBSectChallengeInfo.CityChallengeInfos.Add(_1, value);
		}
		value.Reputation += _1;
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				value.GainAchievements.Add(item);
			}
		}
		_0024ISb._0024uGd();
	}

	public void _0024SgE(int _1, int _1, List<int> _1, List<BagItem> _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024OgE();
		if (sBSectChallengeInfo == null)
		{
			return;
		}
		sBSectChallengeInfo.BattleTimes++;
		if (_1 > 0)
		{
			sBSectChallengeInfo.GetTotalMorale += _1;
		}
		if (_1 > 0)
		{
			sBSectChallengeInfo.GetTotalReputation += _1;
		}
		if (_1 != null && _1.Count > 0)
		{
			foreach (int item in _1)
			{
				sBSectChallengeInfo.DeadCharIds.Add(item);
			}
		}
		if (_1 != null && _1.Count > 0)
		{
			foreach (BagItem item2 in _1)
			{
				BagItemHelper._0024nLB(sBSectChallengeInfo.RewardRecords, item2);
			}
		}
		_0024ISb._0024uGd();
	}

	public void _0024tgE(int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024OgE();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.BattleTimes = _1;
			_0024ISb._0024uGd();
		}
	}

	public void _0024TgE(int _1, int _1, bool _1 = false)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024lgE(_1);
		if (sBSectCityDefenceInfo != null)
		{
			if (_1)
			{
				sBSectCityDefenceInfo.AttackAssistsByOrganSurgery.Add(_1);
			}
			else
			{
				sBSectCityDefenceInfo.DefenceAssistsByOrganSurgery.Add(_1);
			}
			_0024ISb._0024uGd();
		}
	}

	public void _0024ugE(int _1, Grid2D _1, int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024lgE(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
		{
			if (Grid2D._0024bfb(organInfo.Position, _1))
			{
				organInfo.Bufs.Add(_1);
				_0024ISb._0024uGd();
				break;
			}
		}
	}

	public void _0024UgE(int _1, Grid2D _1, int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024lgE(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
		{
			if (Grid2D._0024bfb(charInfo.Position, _1))
			{
				charInfo.Bufs.Add(_1);
				_0024ISb._0024uGd();
				break;
			}
		}
	}

	public void _0024vgE(ulong _1, DateTime _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ReportIds.Add(_1);
			sBSectSeasonInfo.LastReportUpdateTime = _1;
			_0024tfE();
		}
	}

	public void _0024VgE(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ReportTodaySharedNum = _1;
			_0024tfE();
		}
	}

	private SBSectCityInfo _0024Vtc(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo == null)
		{
			return null;
		}
		sBSectSeasonInfo.CityInfos.TryGetValue(_1, out var value);
		return value;
	}

	public Dictionary<int, SBSectHuanShouPrefabInfo> _0024wgE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return null;
		}
		return _0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots;
	}

	public SBSectHuanShouPrefabInfo _0024WgE(int _1)
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return null;
		}
		if (_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
		{
			return _0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1);
		}
		return null;
	}

	public SBSectHuanShouCrystalPlanInfo _0024xgE(int _1)
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return null;
		}
		if (!_0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(_1))
		{
			return null;
		}
		return _0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(_1);
	}

	public void _0024XgE(int _1, string _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			if (!_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
			{
				_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(_1, new SBSectHuanShouPrefabInfo(_1));
			}
			if (!(_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).PrefabName == _1))
			{
				_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).PrefabName = _1;
				_0024ISb._0024uGd();
			}
		}
	}

	public void _0024ygE(int _1, int _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			if (!_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
			{
				_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(_1, new SBSectHuanShouPrefabInfo(_1));
			}
			if (_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).HuanShouId != _1)
			{
				_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).HuanShouId = _1;
				_0024ISb._0024uGd();
			}
		}
	}

	public void _0024YgE(int _1)
	{
		if (_0024ISb.SeasonInfo != null && _0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
		{
			_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).IsSavedAsPrefab = true;
			_0024ISb._0024uGd();
		}
	}

	public void _0024zgE(int _1, int _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			if (!_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
			{
				_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(_1, new SBSectHuanShouPrefabInfo(_1));
			}
			if (_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).CrystalPlanIdx != _1)
			{
				_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).CrystalPlanIdx = _1;
				_0024ISb._0024uGd();
			}
		}
	}

	public void _0024ZgE(int _1)
	{
		if (_0024ISb.SeasonInfo != null && _0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
		{
			_0024ISb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.Remove(_1);
			_0024ISb._0024uGd();
		}
	}

	public void _0024aGE(int _1, string _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024wtc(_1);
			if (!(sBSectHuanShouCrystalPlanInfo.Name == _1))
			{
				sBSectHuanShouCrystalPlanInfo.Name = _1;
				_0024ISb._0024uGd();
			}
		}
	}

	public void _0024AGE(int _1, int _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024wtc(_1);
			if (sBSectHuanShouCrystalPlanInfo.PlateId != _1)
			{
				sBSectHuanShouCrystalPlanInfo.PlateId = _1;
				_0024ISb._0024uGd();
			}
		}
	}

	public void _0024bGE(int _1, int _1, long _1)
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024wtc(_1);
		if (_1 >= sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count)
		{
			int num = _1 - sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count + 1;
			for (int i = 0; i < num; i++)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Add(0L);
			}
		}
		for (int j = 0; j < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count; j++)
		{
			if (sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.get_Item(j) == _1)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(j, 0L);
			}
		}
		sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(_1, _1);
		_0024ISb._0024uGd();
	}

	public void _0024BGE(int _1, int _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024wtc(_1);
			if (_1 < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(_1, 0L);
				_0024ISb._0024uGd();
			}
		}
	}

	public void _0024cGE(int _1)
	{
		if (_0024ISb.SeasonInfo != null && _0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(_1))
		{
			_0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.Remove(_1);
			_0024ISb._0024uGd();
		}
	}

	public void _0024CGE(int _1, long _1)
	{
		if (_0024ISb.SeasonInfo == null || _1 >= _0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.Count)
		{
			return;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(_1);
		for (int i = 0; i < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count; i++)
		{
			if (sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.get_Item(i) == _1)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(i, 0L);
			}
		}
		_0024ISb._0024uGd();
	}

	public bool _0024dGE(int _1)
	{
		return _0024ISb.HuanShouCommonInfo.GainedFragRewardList.Contains(_1);
	}

	public void _0024DGE(int _1, bool _1)
	{
		if (!_0024ISb.HuanShouCommonInfo.GainedFragRewardList.Contains(_1))
		{
			_0024ISb.HuanShouCommonInfo.GainedFragRewardList.Add(_1);
			_0024ISb._0024uGd();
		}
	}

	public void _0024eGE()
	{
		_0024ISb.HuanShouCommonInfo.GainedFragRewardList.Clear();
		_0024ISb._0024uGd();
	}

	public void _0024EGE(int _1)
	{
		_0024ISb.HuanShouCommonInfo.InitFlag = _1;
		_0024ISb._0024uGd();
	}

	public int _0024fGE()
	{
		return _0024ISb.HuanShouCommonInfo.InitFlag;
	}

	public SBSectHuanShouSnapshotInfo _0024FGE(int _1)
	{
		if (_1 >= _0024ISb.HuanShouCommonInfo.SnapshotList.Count)
		{
			return null;
		}
		return _0024ISb.HuanShouCommonInfo.SnapshotList.get_Item(_1);
	}

	public void _0024gGE(SBSectHuanShouSnapshotInfo _1, int _1)
	{
		if (_1 >= _0024ISb.HuanShouCommonInfo.SnapshotList.Count)
		{
			int num = _1 - _0024ISb.HuanShouCommonInfo.SnapshotList.Count + 1;
			for (int i = 0; i < num; i++)
			{
				_0024ISb.HuanShouCommonInfo.SnapshotList.Add(null);
			}
		}
		_0024ISb.HuanShouCommonInfo.SnapshotList.set_Item(_1, _1);
		_0024ISb._0024uGd();
	}

	public void _0024GGE(int _1, DateTime _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			_0024ISb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.set_Item(_1, _1);
			_0024ISb._0024uGd();
		}
	}

	public DateTime _0024hGE(int _1)
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		if (_0024ISb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.ContainsKey(_1))
		{
			return _0024ISb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.get_Item(_1);
		}
		return DateTime.MinValue;
	}

	public void _0024HGE(int _1)
	{
		if (_0024ISb.SeasonInfo != null)
		{
			_0024ISb.SeasonInfo.HuanShouSeasonInfo.DailyPrayTime = _1;
			_0024ISb._0024uGd();
		}
	}

	public int _0024iGE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024ISb.SeasonInfo.HuanShouSeasonInfo.DailyPrayTime;
	}

	public void _0024IGE(int _1)
	{
		if (_0024ISb.SeasonInfo != null && _0024ISb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex != _1)
		{
			_0024ISb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex = _1;
			_0024ISb._0024uGd();
		}
	}

	public int _0024jGE()
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return -1;
		}
		return _0024ISb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex;
	}

	private SBSectHuanShouCrystalPlanInfo _0024wtc(int _1)
	{
		if (_0024ISb.SeasonInfo == null)
		{
			return null;
		}
		if (!_0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(_1))
		{
			_0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.set_Item(_1, new SBSectHuanShouCrystalPlanInfo
			{
				PlanIdx = _1
			});
		}
		return _0024ISb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(_1);
	}
}
