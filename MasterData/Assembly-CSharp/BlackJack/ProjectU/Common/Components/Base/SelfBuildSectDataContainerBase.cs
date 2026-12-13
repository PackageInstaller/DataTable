using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelfBuildSectDataContainerBase : ISelfBuildSectDataContainerBase
{
	private bool _0024LPb;

	private SelfBuildSectDataSectionBase _0024mPb;

	public virtual void _0024baD(SelfBuildSectDataSectionBase _1)
	{
		_0024mPb = _1;
	}

	public bool _0024JYe()
	{
		return _0024mPb.SBSectInited;
	}

	public void _0024kYe()
	{
		_0024mPb.SBSectInited = true;
		_0024mPb._0024scd();
	}

	public void _0024KYe()
	{
		_0024mPb._0024scd();
	}

	public int _0024lYe(int _1)
	{
		int value = 0;
		_0024mPb.TuDiInfos.TryGetValue(_1, out value);
		return value;
	}

	public int _0024LYe(int _1)
	{
		foreach (KeyValuePair<int, int> tuDiInfo in _0024mPb.TuDiInfos)
		{
			if (tuDiInfo.Value == _1)
			{
				return tuDiInfo.Key;
			}
		}
		return 0;
	}

	public int _0024mYe(int _1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024mPb.ShiFuInfos)
		{
			if (shiFuInfo.Value == _1)
			{
				return shiFuInfo.Key;
			}
		}
		return 0;
	}

	public void _0024MYe(int _1)
	{
		int key = _0024LYe(_1);
		_0024mPb.TuDiInfos.Remove(key);
		_0024mPb._0024scd();
	}

	public void _0024nYe(int _1, int _1)
	{
		_0024mPb.TuDiInfos.set_Item(_1, _1);
		_0024mPb._0024scd();
	}

	public void _0024NYe(ref Dictionary<int, int> _1)
	{
		_1.Clear();
		foreach (KeyValuePair<int, int> tuDiInfo in _0024mPb.TuDiInfos)
		{
			_1.Add(tuDiInfo.Key, tuDiInfo.Value);
		}
	}

	public void _0024oYe(ref Dictionary<int, int> _1)
	{
		_1.Clear();
		foreach (KeyValuePair<int, int> shiFuInfo in _0024mPb.ShiFuInfos)
		{
			_1.Add(shiFuInfo.Key, shiFuInfo.Value);
		}
	}

	public int _0024OYe(int _1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024mPb.ShiFuInfos)
		{
			if (shiFuInfo.Key == _1)
			{
				return shiFuInfo.Value;
			}
		}
		return 0;
	}

	public bool _0024qYe(int _1)
	{
		if (!_0024bze(_1))
		{
			return false;
		}
		if (!_0024QYe(_1))
		{
			return !_0024rYe(_1);
		}
		return false;
	}

	public bool _0024QYe(int _1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024mPb.ShiFuInfos)
		{
			if (shiFuInfo.Value == _1)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024rYe(int _1)
	{
		foreach (KeyValuePair<int, int> tuDiInfo in _0024mPb.TuDiInfos)
		{
			if (tuDiInfo.Value == _1)
			{
				return true;
			}
		}
		return false;
	}

	public SBSectShiTuType _0024RYe(int _1)
	{
		int num = _0024LYe(_1);
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(num)?.ShiFuType ?? SBSectShiTuType.SBSectShiTuType_SecondDisciple;
	}

	public SBSectShiTuType _0024pYe(int _1)
	{
		int num = _0024mYe(_1);
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectShiFuInfo(num)?.ShiFuType ?? SBSectShiTuType.SBSectShiTuType_Elder;
	}

	public bool _0024PYe()
	{
		return _0024mPb.ShiTuRelationIsReady;
	}

	public void _0024sYe(SBSectCustomizedActorInfo _1, Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_0024mPb.ShiTuRelationIsReady = true;
		_0024mPb.CustomizedActorInfo = _1;
		_0024mPb.ShiFuInfos.Clear();
		foreach (KeyValuePair<int, int> item in _1)
		{
			_0024mPb.ShiFuInfos.Add(item.Key, item.Value);
		}
		_0024mPb._0024scd();
	}

	public void _0024SYe(SBSectCustomizedActorInfo _1)
	{
		if (_0024PYe() && _1 != null)
		{
			_0024mPb.CustomizedActorInfo = _1;
			_0024mPb._0024scd();
		}
	}

	public SBSectCustomizedActorInfo _0024tYe()
	{
		return _0024mPb.CustomizedActorInfo;
	}

	public int _0024TYe()
	{
		return _0024mPb.HomeStyleId;
	}

	public IEnumerable<int> _0024uYe()
	{
		return _0024mPb.HomeStyleIds;
	}

	public bool _0024UYe(int _1)
	{
		return _0024mPb.HomeStyleIds.Contains(_1);
	}

	public void _0024vYe(int _1)
	{
		if (!_0024UYe(_1))
		{
			_0024mPb.HomeStyleIds.Add(_1);
			_0024mPb._0024scd();
		}
	}

	public void _0024VYe(int _1)
	{
		if (_0024mPb.HomeStyleIds.Remove(_1))
		{
			if (_0024mPb.HomeStyleId == _1)
			{
				_0024mPb.HomeStyleId = 0;
			}
			_0024mPb._0024scd();
		}
	}

	public void _0024wYe(int _1)
	{
		_0024mPb.HomeStyleId = _1;
		_0024mPb._0024scd();
	}

	public int _0024WYe()
	{
		return _0024mPb.PlaqueStyleId;
	}

	public IEnumerable<int> _0024zYe()
	{
		return _0024mPb.PlaqueStyleIds;
	}

	public bool _0024xYe(int _1)
	{
		return _0024mPb.PlaqueStyleIds.Contains(_1);
	}

	public void _0024XYe(int _1)
	{
		if (!_0024xYe(_1))
		{
			_0024mPb.PlaqueStyleIds.Add(_1);
			_0024mPb._0024scd();
		}
	}

	public void _0024yYe(int _1)
	{
		if (_0024mPb.PlaqueStyleIds.Remove(_1))
		{
			if (_0024mPb.PlaqueStyleId == _1)
			{
				_0024mPb.PlaqueStyleId = 0;
			}
			_0024mPb._0024scd();
		}
	}

	public void _0024YYe(int _1)
	{
		_0024mPb.PlaqueStyleId = _1;
		_0024mPb._0024scd();
	}

	public void _0024ZYe()
	{
		_0024mPb._0024Yrc();
	}

	public int _0024aze()
	{
		return _0024mPb._0024zrc();
	}

	public IEnumerable<SBSectCharacterInfo> _0024Aze()
	{
		return _0024mPb._0024Zrc();
	}

	public bool _0024bze(int _1)
	{
		return _0024mPb._0024aRc(_1);
	}

	public void _0024Bze(SBSectCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024mPb._0024BRc(_1);
		}
	}

	public SBSectCharacterInfo _0024cze(int _1)
	{
		return _0024mPb._0024ARc(_1);
	}

	public void _0024Cze(SBSectCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024mPb._0024cRc(_1);
		}
	}

	public void _0024dze(int _1, long _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024cze(_1);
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
		_0024mPb._0024scd();
	}

	public void _0024Dze(int _1, long _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024cze(_1);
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
		_0024mPb._0024scd();
	}

	public void _0024eze(int _1, long _1, int _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024cze(_1);
		if (sBSectCharacterInfo != null && _1 >= 0 && _1 < sBSectCharacterInfo.SoulStoneInstanceIds.Length)
		{
			sBSectCharacterInfo.SoulStoneInstanceIds[_1] = _1;
			_0024mPb._0024scd();
		}
	}

	public void _0024Eze(int _1, CharacterEquipType _1, long _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024cze(_1);
		if (sBSectCharacterInfo != null)
		{
			sBSectCharacterInfo.EquipInfos.set_Item(_1, _1);
			_0024mPb._0024scd();
		}
	}

	public void _0024fze(int _1, SBSectSeasonStage _1)
	{
		_0024mPb.ServerSeasonId = _1;
		_0024mPb.ServerSeasonStage = _1;
		_0024mPb.IsServerInited = true;
		_0024LPb = true;
	}

	public bool _0024Fze()
	{
		return _0024LPb;
	}

	public bool _0024gze()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return false;
		}
		if (_0024mPb.SeasonInfo.SeasonId != _0024mPb.ServerSeasonId)
		{
			return false;
		}
		return _0024mPb.SeasonInfo.IsJoinSeason;
	}

	public bool _0024Gze()
	{
		return _0024mPb.ServerSeasonId > 0;
	}

	public void _0024hze(int _1, SBSectSeasonStage _1)
	{
		_0024mPb.ServerSeasonId = _1;
		_0024mPb.ServerSeasonStage = _1;
	}

	public int _0024Hze()
	{
		return _0024mPb.ServerSeasonId;
	}

	public SBSectSeasonStage _0024ize()
	{
		return _0024mPb.ServerSeasonStage;
	}

	public int _0024Ize()
	{
		return _0024mPb.Force;
	}

	public void _0024jze(int _1)
	{
		_0024mPb.Force = _1;
		_0024KYe();
	}

	public bool _0024Jze()
	{
		return _0024mPb.SeasonInfo != null;
	}

	public int _0024kze()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return -1;
		}
		return _0024mPb.SeasonInfo.SeasonId;
	}

	public SBSectSeasonInfo _0024Kze(int _1)
	{
		_0024mPb.SeasonInfo = SBSectSeasonInfo._0024hlb(_1);
		_0024jze(0);
		return _0024mPb.SeasonInfo;
	}

	public void _0024lze(int _1, DateTime _1)
	{
		if (_0024mPb.SeasonInfo != null && _0024mPb.SeasonInfo.SeasonId == _1 && !_0024mPb.SeasonInfo.IsJoinSeason)
		{
			_0024mPb.SeasonInfo.IsJoinSeason = true;
			_0024mPb.SeasonInfo.JoinSeasonDate = _1;
			_0024mPb.SeasonInfo.CurChallengeNum = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeInit);
			_0024mPb.SeasonInfo.ChallengeRestoreDay = _0024oze(_1);
			_0024mPb._0024scd();
		}
	}

	public SBSectSeasonInfo _0024mze()
	{
		return _0024mPb.SeasonInfo;
	}

	public void _0024Lze()
	{
		_0024mPb.SeasonInfo = null;
		_0024mPb._0024scd();
	}

	public int _0024Mze()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024mPb.SeasonInfo.CurChallengeNum;
	}

	public int _0024nze(int _1)
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
		int curChallengeNum = _0024mPb.SeasonInfo.CurChallengeNum;
		curChallengeNum += _1;
		if (curChallengeNum < 0)
		{
			curChallengeNum = 0;
		}
		else if (curChallengeNum > configDataConfigableConstInt)
		{
			curChallengeNum = configDataConfigableConstInt;
		}
		_0024mPb.SeasonInfo.CurChallengeNum = curChallengeNum;
		_0024mPb._0024scd();
		return curChallengeNum;
	}

	public DateTime _0024Nze()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		return _0024mPb.SeasonInfo.ChallengeRestoreDay;
	}

	public void _0024Oze(DateTime _1, int _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			_0024mPb.SeasonInfo.ChallengeRestoreDay = _1;
			_0024mPb.SeasonInfo.CurChallengeNum = _1;
			_0024mPb._0024scd();
		}
	}

	public DateTime _0024oze(DateTime _1)
	{
		string s = ((_1.Hour < 5) ? _1.AddDays(-1.0).ToString("yyyy/MM/dd 05:00:00") : _1.ToString("yyyy/MM/dd 05:00:00"));
		if (!DateTime.TryParse(s, out var result))
		{
			return DateTime.MinValue;
		}
		return result;
	}

	public DateTime _0024pze()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		return _0024mPb.SeasonInfo.ChallengeCoolDownEnd;
	}

	public int _0024Pze()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024mPb.SeasonInfo.GiveUpChallengeNum;
	}

	public void _0024qze(int _1, DateTime _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			_0024mPb.SeasonInfo.GiveUpChallengeNum = _1;
			_0024mPb.SeasonInfo.ChallengeCoolDownEnd = _1;
			_0024mPb._0024scd();
		}
	}

	public void _0024Qze()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.FirstMatch = false;
			_0024mPb._0024scd();
		}
	}

	public void _0024rze()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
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
			_0024mPb._0024scd();
		}
	}

	public void _0024Rze(string _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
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
		_0024mPb._0024scd();
	}

	public IEnumerable<SBSectOrganSurgeryInfo> _0024sze()
	{
		return _0024mPb.m_organSurgeryInfos;
	}

	public SBSectOrganSurgeryInfo _0024Sze(int _1)
	{
		return _0024mPb.m_organSurgeryInfos.Find((SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo) => sBSectOrganSurgeryInfo.Id == _1);
	}

	public void _0024tze(int _1, SBSectOrganSurgeryState _1)
	{
		SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo = _0024Sze(_1);
		if (sBSectOrganSurgeryInfo == null)
		{
			sBSectOrganSurgeryInfo = new SBSectOrganSurgeryInfo
			{
				Id = _1
			};
			_0024mPb.m_organSurgeryInfos.Add(sBSectOrganSurgeryInfo);
		}
		sBSectOrganSurgeryInfo.State = _1;
		_0024mPb._0024scd();
	}

	public void _0024Tze()
	{
		_0024mPb.m_organSurgeryInfos.Clear();
		_0024mPb._0024scd();
	}

	public IEnumerable<SBSectOrganInfo> _0024uze()
	{
		return _0024mPb.m_organInfos;
	}

	public SBSectOrganInfo _0024Uze(int _1)
	{
		return _0024mPb.m_organInfos.Find((SBSectOrganInfo sBSectOrganInfo) => sBSectOrganInfo.Id == _1);
	}

	public void _0024vze(int _1, int _1)
	{
		SBSectOrganInfo sBSectOrganInfo = _0024Uze(_1);
		if (sBSectOrganInfo == null)
		{
			sBSectOrganInfo = new SBSectOrganInfo
			{
				Id = _1
			};
			_0024mPb.m_organInfos.Add(sBSectOrganInfo);
		}
		sBSectOrganInfo.Level = _1;
		_0024mPb._0024scd();
	}

	public void _0024Vze()
	{
		_0024mPb.m_organInfos.Clear();
		_0024mPb._0024scd();
	}

	public int _0024wze()
	{
		return _0024mPb.ReputationClaimedLevel;
	}

	public void _0024Wze(int _1)
	{
		if (_0024mPb.ReputationClaimedLevel != _1)
		{
			_0024mPb.ReputationClaimedLevel = _1;
			_0024mPb._0024scd();
		}
	}

	public bool _0024xze(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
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
		_0024mPb._0024scd();
		return true;
	}

	public void _0024Xze(int _1)
	{
		SBSectCityInfo sBSectCityInfo = _0024BPc(_1);
		if (sBSectCityInfo != null)
		{
			sBSectCityInfo.Level++;
			_0024mPb._0024scd();
		}
	}

	public void _0024yze(int _1, int _1)
	{
		SBSectCityInfo sBSectCityInfo = _0024BPc(_1);
		if (sBSectCityInfo != null)
		{
			sBSectCityInfo.Level = _1;
			_0024mPb._0024scd();
		}
	}

	public int _0024Yze(int _1)
	{
		return _0024BPc(_1)?.Level ?? (-1);
	}

	public bool _0024zze()
	{
		return _0024mze()?.HasGotDefenceReward ?? false;
	}

	public void _0024Zze()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.HasGotDefenceReward = true;
			_0024mPb._0024scd();
		}
	}

	public int _0024aZe(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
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

	public void _0024AZe(int _1, int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.FormationCharacters.set_Item(_1, _1);
			_0024mPb._0024scd();
		}
	}

	public void _0024bZe(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null && sBSectSeasonInfo.FormationCharacters.Remove(_1))
		{
			_0024mPb._0024scd();
		}
	}

	public SBSectDefenceInfo _0024BZe()
	{
		return _0024mze()?.DefenceInfo;
	}

	public void _0024cZe(SBSectDefencePlayerInfo _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null && sBSectSeasonInfo.DefenceInfo == null)
		{
			sBSectSeasonInfo.DefenceInfo = new SBSectDefenceInfo
			{
				PlayerInfo = _1
			};
			_0024mPb._0024scd();
		}
	}

	public SBSectCityDefenceInfo _0024CZe(int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024BZe();
		if (sBSectDefenceInfo == null)
		{
			return null;
		}
		sBSectDefenceInfo.CityDefenceInfos.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024dZe(SBSectCityDefenceInfo _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024BZe();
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
			_0024mPb._0024scd();
		}
	}

	public bool _0024DZe(int _1, int _1, bool _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024CZe(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return false;
		}
		if (_1 && _1 <= sBSectCityDefenceInfo.Level)
		{
			return false;
		}
		sBSectCityDefenceInfo.Level = _1;
		_0024mPb._0024scd();
		return true;
	}

	public void _0024eZe(int _1, CharInstanceInfo _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024CZe(_1);
		if (sBSectCityDefenceInfo != null)
		{
			SBSectDefenceCharInfo sBSectDefenceCharInfo = sBSectCityDefenceInfo.CharInfos.Find((SBSectDefenceCharInfo sBSectDefenceCharInfo2) => sBSectDefenceCharInfo2.InstanceInfo != null && sBSectDefenceCharInfo2.InstanceInfo.m_charId == _1.m_charId);
			if (sBSectDefenceCharInfo != null)
			{
				sBSectDefenceCharInfo.InstanceInfo = _1;
				_0024mPb._0024scd();
			}
		}
	}

	public void _0024EZe(int _1, int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024BZe();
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
			_0024mPb._0024scd();
		}
	}

	public void _0024fZe(int _1, int _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024BZe();
		if (sBSectDefenceInfo != null)
		{
			sBSectDefenceInfo.PlayerInfo.HomeStyleId = _1;
			sBSectDefenceInfo.PlayerInfo.PlaqueStyleId = _1;
			_0024mPb._0024scd();
		}
	}

	public void _0024FZe(IStaticActor _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024BZe();
		if (sBSectDefenceInfo != null && _1 != null)
		{
			sBSectDefenceInfo.PlayerInfo.ChiefId = _1._0024QeC();
			sBSectDefenceInfo.PlayerInfo.ChiefSkinId = _1._0024ReC();
			_0024mPb._0024scd();
		}
	}

	public SBSectChallengeInfo _0024gZe()
	{
		return _0024mze()?.ChallengeInfo;
	}

	public void _0024GZe(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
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
			_0024mPb._0024scd();
		}
	}

	public void _0024hZe()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ChallengeInfo = null;
			_0024mPb._0024scd();
		}
	}

	public void _0024HZe()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024gZe();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.Status = SBSectChallengeStatus.End;
			sBSectChallengeInfo.StatusTimeoutTime = DateTime.MinValue;
			_0024mPb._0024scd();
		}
	}

	public void _0024iZe(DateTime _1, int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024gZe();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.Status = SBSectChallengeStatus.Challenging;
			sBSectChallengeInfo.StatusTimeoutTime = _1;
			sBSectChallengeInfo.MyForce = _1;
			_0024mPb._0024scd();
		}
	}

	public bool _0024IZe(int _1, int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024gZe();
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

	public void _0024jZe(int _1, SBSectCityChallengeStatus _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024gZe();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.CityChallengeInfos.TryGetValue(_1, out var value))
		{
			value.Status = _1;
			_0024mPb._0024scd();
		}
	}

	public void _0024JZe(int _1, int _1, List<int> _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024gZe();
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
		_0024mPb._0024scd();
	}

	public void _0024kZe(int _1, int _1, List<int> _1, List<BagItem> _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024gZe();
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
				BagItemHelper._0024oKB(sBSectChallengeInfo.RewardRecords, item2);
			}
		}
		_0024mPb._0024scd();
	}

	public void _0024KZe(int _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024gZe();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.BattleTimes = _1;
			_0024mPb._0024scd();
		}
	}

	public void _0024lZe(int _1, int _1, bool _1 = false)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024CZe(_1);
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
			_0024mPb._0024scd();
		}
	}

	public void _0024LZe(int _1, Grid2D _1, int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024CZe(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
		{
			if (Grid2D._0024ZEb(organInfo.Position, _1))
			{
				organInfo.Bufs.Add(_1);
				_0024mPb._0024scd();
				break;
			}
		}
	}

	public void _0024mZe(int _1, Grid2D _1, int _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024CZe(_1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
		{
			if (Grid2D._0024ZEb(charInfo.Position, _1))
			{
				charInfo.Bufs.Add(_1);
				_0024mPb._0024scd();
				break;
			}
		}
	}

	public void _0024MZe(ulong _1, DateTime _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ReportIds.Add(_1);
			sBSectSeasonInfo.LastReportUpdateTime = _1;
			_0024KYe();
		}
	}

	public void _0024nZe(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ReportTodaySharedNum = _1;
			_0024KYe();
		}
	}

	private SBSectCityInfo _0024BPc(int _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo == null)
		{
			return null;
		}
		sBSectSeasonInfo.CityInfos.TryGetValue(_1, out var value);
		return value;
	}

	public Dictionary<int, SBSectHuanShouPrefabInfo> _0024NZe()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return null;
		}
		return _0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots;
	}

	public SBSectHuanShouPrefabInfo _0024oZe(int _1)
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return null;
		}
		if (_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
		{
			return _0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1);
		}
		return null;
	}

	public SBSectHuanShouCrystalPlanInfo _0024OZe(int _1)
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return null;
		}
		if (!_0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(_1))
		{
			return null;
		}
		return _0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(_1);
	}

	public void _0024pZe(int _1, string _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			if (!_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
			{
				_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(_1, new SBSectHuanShouPrefabInfo(_1));
			}
			if (!(_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).PrefabName == _1))
			{
				_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).PrefabName = _1;
				_0024mPb._0024scd();
			}
		}
	}

	public void _0024PZe(int _1, int _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			if (!_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
			{
				_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(_1, new SBSectHuanShouPrefabInfo(_1));
			}
			if (_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).HuanShouId != _1)
			{
				_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).HuanShouId = _1;
				_0024mPb._0024scd();
			}
		}
	}

	public void _0024qZe(int _1)
	{
		if (_0024mPb.SeasonInfo != null && _0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
		{
			_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).IsSavedAsPrefab = true;
			_0024mPb._0024scd();
		}
	}

	public void _0024QZe(int _1, int _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			if (!_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
			{
				_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(_1, new SBSectHuanShouPrefabInfo(_1));
			}
			if (_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).CrystalPlanIdx != _1)
			{
				_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(_1).CrystalPlanIdx = _1;
				_0024mPb._0024scd();
			}
		}
	}

	public void _0024rZe(int _1)
	{
		if (_0024mPb.SeasonInfo != null && _0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(_1))
		{
			_0024mPb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.Remove(_1);
			_0024mPb._0024scd();
		}
	}

	public void _0024RZe(int _1, string _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024cPc(_1);
			if (!(sBSectHuanShouCrystalPlanInfo.Name == _1))
			{
				sBSectHuanShouCrystalPlanInfo.Name = _1;
				_0024mPb._0024scd();
			}
		}
	}

	public void _0024sZe(int _1, int _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024cPc(_1);
			if (sBSectHuanShouCrystalPlanInfo.PlateId != _1)
			{
				sBSectHuanShouCrystalPlanInfo.PlateId = _1;
				_0024mPb._0024scd();
			}
		}
	}

	public void _0024SZe(int _1, int _1, long _1)
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024cPc(_1);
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
		_0024mPb._0024scd();
	}

	public void _0024tZe(int _1, int _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024cPc(_1);
			if (_1 < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(_1, 0L);
				_0024mPb._0024scd();
			}
		}
	}

	public void _0024TZe(int _1)
	{
		if (_0024mPb.SeasonInfo != null && _0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(_1))
		{
			_0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.Remove(_1);
			_0024mPb._0024scd();
		}
	}

	public void _0024uZe(int _1, long _1)
	{
		if (_0024mPb.SeasonInfo == null || _1 >= _0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.Count)
		{
			return;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(_1);
		for (int i = 0; i < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count; i++)
		{
			if (sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.get_Item(i) == _1)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(i, 0L);
			}
		}
		_0024mPb._0024scd();
	}

	public bool _0024UZe(int _1)
	{
		return _0024mPb.HuanShouCommonInfo.GainedFragRewardList.Contains(_1);
	}

	public void _0024vZe(int _1, bool _1)
	{
		if (!_0024mPb.HuanShouCommonInfo.GainedFragRewardList.Contains(_1))
		{
			_0024mPb.HuanShouCommonInfo.GainedFragRewardList.Add(_1);
			_0024mPb._0024scd();
		}
	}

	public void _0024VZe()
	{
		_0024mPb.HuanShouCommonInfo.GainedFragRewardList.Clear();
		_0024mPb._0024scd();
	}

	public void _0024wZe(int _1)
	{
		_0024mPb.HuanShouCommonInfo.InitFlag = _1;
		_0024mPb._0024scd();
	}

	public int _0024WZe()
	{
		return _0024mPb.HuanShouCommonInfo.InitFlag;
	}

	public SBSectHuanShouSnapshotInfo _0024xZe(int _1)
	{
		if (_1 >= _0024mPb.HuanShouCommonInfo.SnapshotList.Count)
		{
			return null;
		}
		return _0024mPb.HuanShouCommonInfo.SnapshotList.get_Item(_1);
	}

	public void _0024XZe(SBSectHuanShouSnapshotInfo _1, int _1)
	{
		if (_1 >= _0024mPb.HuanShouCommonInfo.SnapshotList.Count)
		{
			int num = _1 - _0024mPb.HuanShouCommonInfo.SnapshotList.Count + 1;
			for (int i = 0; i < num; i++)
			{
				_0024mPb.HuanShouCommonInfo.SnapshotList.Add(null);
			}
		}
		_0024mPb.HuanShouCommonInfo.SnapshotList.set_Item(_1, _1);
		_0024mPb._0024scd();
	}

	public void _0024yZe(int _1, DateTime _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			_0024mPb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.set_Item(_1, _1);
			_0024mPb._0024scd();
		}
	}

	public DateTime _0024YZe(int _1)
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		if (_0024mPb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.ContainsKey(_1))
		{
			return _0024mPb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.get_Item(_1);
		}
		return DateTime.MinValue;
	}

	public void _0024zZe(int _1)
	{
		if (_0024mPb.SeasonInfo != null)
		{
			_0024mPb.SeasonInfo.HuanShouSeasonInfo.DailyPrayTime = _1;
			_0024mPb._0024scd();
		}
	}

	public int _0024ZZe()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024mPb.SeasonInfo.HuanShouSeasonInfo.DailyPrayTime;
	}

	public void _0024aaE(int _1)
	{
		if (_0024mPb.SeasonInfo != null && _0024mPb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex != _1)
		{
			_0024mPb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex = _1;
			_0024mPb._0024scd();
		}
	}

	public int _0024AaE()
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return -1;
		}
		return _0024mPb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex;
	}

	private SBSectHuanShouCrystalPlanInfo _0024cPc(int _1)
	{
		if (_0024mPb.SeasonInfo == null)
		{
			return null;
		}
		if (!_0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(_1))
		{
			_0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.set_Item(_1, new SBSectHuanShouCrystalPlanInfo
			{
				PlanIdx = _1
			});
		}
		return _0024mPb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(_1);
	}
}
