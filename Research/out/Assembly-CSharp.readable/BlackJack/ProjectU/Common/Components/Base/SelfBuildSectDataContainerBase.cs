using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelfBuildSectDataContainerBase : ISelfBuildSectDataContainerBase
{
	private bool _0024Etb;

	private SelfBuildSectDataSectionBase _0024ftb;

	public virtual void _0024AgD(SelfBuildSectDataSectionBase p1)
	{
		_0024ftb = p1;
	}

	public bool _0024IGE()
	{
		return _0024ftb.SBSectInited;
	}

	public void _0024jGE()
	{
		_0024ftb.SBSectInited = true;
		_0024ftb._0024wHd();
	}

	public void _0024JGE()
	{
		_0024ftb._0024wHd();
	}

	public int _0024kGE(int p1)
	{
		int value = 0;
		_0024ftb.TuDiInfos.TryGetValue(p1, out value);
		return value;
	}

	public int _0024KGE(int p1)
	{
		foreach (KeyValuePair<int, int> tuDiInfo in _0024ftb.TuDiInfos)
		{
			if (tuDiInfo.Value == p1)
			{
				return tuDiInfo.Key;
			}
		}
		return 0;
	}

	public int _0024lGE(int p1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ftb.ShiFuInfos)
		{
			if (shiFuInfo.Value == p1)
			{
				return shiFuInfo.Key;
			}
		}
		return 0;
	}

	public void _0024LGE(int p1)
	{
		int key = _0024KGE(p1);
		_0024ftb.TuDiInfos.Remove(key);
		_0024ftb._0024wHd();
	}

	public void _0024mGE(int p1, int p2)
	{
		_0024ftb.TuDiInfos.set_Item(p1, p2);
		_0024ftb._0024wHd();
	}

	public void _0024MGE(ref Dictionary<int, int> p1)
	{
		p1.Clear();
		foreach (KeyValuePair<int, int> tuDiInfo in _0024ftb.TuDiInfos)
		{
			p1.Add(tuDiInfo.Key, tuDiInfo.Value);
		}
	}

	public void _0024nGE(ref Dictionary<int, int> p1)
	{
		p1.Clear();
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ftb.ShiFuInfos)
		{
			p1.Add(shiFuInfo.Key, shiFuInfo.Value);
		}
	}

	public int _0024NGE(int p1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ftb.ShiFuInfos)
		{
			if (shiFuInfo.Key == p1)
			{
				return shiFuInfo.Value;
			}
		}
		return 0;
	}

	public bool _0024pGE(int p1)
	{
		if (!_0024ahE(p1))
		{
			return false;
		}
		if (!_0024PGE(p1))
		{
			return !_0024qGE(p1);
		}
		return false;
	}

	public bool _0024PGE(int p1)
	{
		foreach (KeyValuePair<int, int> shiFuInfo in _0024ftb.ShiFuInfos)
		{
			if (shiFuInfo.Value == p1)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024qGE(int p1)
	{
		foreach (KeyValuePair<int, int> tuDiInfo in _0024ftb.TuDiInfos)
		{
			if (tuDiInfo.Value == p1)
			{
				return true;
			}
		}
		return false;
	}

	public SBSectShiTuType _0024QGE(int p1)
	{
		int p2 = _0024KGE(p1);
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectTuDiInfo(p2)?.ShiFuType ?? SBSectShiTuType.SBSectShiTuType_SecondDisciple;
	}

	public SBSectShiTuType _0024oGE(int p1)
	{
		int p2 = _0024lGE(p1);
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectShiFuInfo(p2)?.ShiFuType ?? SBSectShiTuType.SBSectShiTuType_Elder;
	}

	public bool _0024OGE()
	{
		return _0024ftb.ShiTuRelationIsReady;
	}

	public void _0024rGE(SBSectCustomizedActorInfo p1, Dictionary<int, int> p2)
	{
		if (p1 == null)
		{
			return;
		}
		_0024ftb.ShiTuRelationIsReady = true;
		_0024ftb.CustomizedActorInfo = p1;
		_0024ftb.ShiFuInfos.Clear();
		foreach (KeyValuePair<int, int> item in p2)
		{
			_0024ftb.ShiFuInfos.Add(item.Key, item.Value);
		}
		_0024ftb._0024wHd();
	}

	public void _0024RGE(SBSectCustomizedActorInfo p1)
	{
		if (_0024OGE() && p1 != null)
		{
			_0024ftb.CustomizedActorInfo = p1;
			_0024ftb._0024wHd();
		}
	}

	public SBSectCustomizedActorInfo _0024sGE()
	{
		return _0024ftb.CustomizedActorInfo;
	}

	public int _0024SGE()
	{
		return _0024ftb.HomeStyleId;
	}

	public IEnumerable<int> _0024tGE()
	{
		return _0024ftb.HomeStyleIds;
	}

	public bool _0024TGE(int p1)
	{
		return _0024ftb.HomeStyleIds.Contains(p1);
	}

	public void _0024uGE(int p1)
	{
		if (!_0024TGE(p1))
		{
			_0024ftb.HomeStyleIds.Add(p1);
			_0024ftb._0024wHd();
		}
	}

	public void _0024UGE(int p1)
	{
		if (_0024ftb.HomeStyleIds.Remove(p1))
		{
			if (_0024ftb.HomeStyleId == p1)
			{
				_0024ftb.HomeStyleId = 0;
			}
			_0024ftb._0024wHd();
		}
	}

	public void _0024vGE(int p1)
	{
		_0024ftb.HomeStyleId = p1;
		_0024ftb._0024wHd();
	}

	public int _0024VGE()
	{
		return _0024ftb.PlaqueStyleId;
	}

	public IEnumerable<int> _0024yGE()
	{
		return _0024ftb.PlaqueStyleIds;
	}

	public bool _0024wGE(int p1)
	{
		return _0024ftb.PlaqueStyleIds.Contains(p1);
	}

	public void _0024WGE(int p1)
	{
		if (!_0024wGE(p1))
		{
			_0024ftb.PlaqueStyleIds.Add(p1);
			_0024ftb._0024wHd();
		}
	}

	public void _0024xGE(int p1)
	{
		if (_0024ftb.PlaqueStyleIds.Remove(p1))
		{
			if (_0024ftb.PlaqueStyleId == p1)
			{
				_0024ftb.PlaqueStyleId = 0;
			}
			_0024ftb._0024wHd();
		}
	}

	public void _0024XGE(int p1)
	{
		_0024ftb.PlaqueStyleId = p1;
		_0024ftb._0024wHd();
	}

	public void _0024YGE()
	{
		_0024ftb._0024OWc();
	}

	public int _0024zGE()
	{
		return _0024ftb._0024pWc();
	}

	public IEnumerable<SBSectCharacterInfo> _0024ZGE()
	{
		return _0024ftb._0024PWc();
	}

	public bool _0024ahE(int p1)
	{
		return _0024ftb._0024qWc(p1);
	}

	public void _0024AhE(SBSectCharacterInfo p1)
	{
		if (p1 != null)
		{
			_0024ftb._0024RWc(p1);
		}
	}

	public SBSectCharacterInfo _0024bhE(int p1)
	{
		return _0024ftb._0024QWc(p1);
	}

	public void _0024BhE(SBSectCharacterInfo p1)
	{
		if (p1 != null)
		{
			_0024ftb._0024sWc(p1);
		}
	}

	public void _0024chE(int p1, long p2)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024bhE(p1);
		if (sBSectCharacterInfo == null)
		{
			return;
		}
		for (int i = 0; i < sBSectCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (sBSectCharacterInfo.SoulStoneInstanceIds[i] == p2)
			{
				sBSectCharacterInfo.SoulStoneInstanceIds[i] = 0L;
				break;
			}
		}
		_0024ftb._0024wHd();
	}

	public void _0024ChE(int p1, long p2)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024bhE(p1);
		if (sBSectCharacterInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in sBSectCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value == p2)
			{
				sBSectCharacterInfo.EquipInfos.set_Item(equipInfo.Key, 0L);
				break;
			}
		}
		_0024ftb._0024wHd();
	}

	public void _0024dhE(int p1, long p2, int p3)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024bhE(p1);
		if (sBSectCharacterInfo != null && p3 >= 0 && p3 < sBSectCharacterInfo.SoulStoneInstanceIds.Length)
		{
			sBSectCharacterInfo.SoulStoneInstanceIds[p3] = p2;
			_0024ftb._0024wHd();
		}
	}

	public void _0024DhE(int p1, CharacterEquipType p2, long p3)
	{
		SBSectCharacterInfo sBSectCharacterInfo = _0024bhE(p1);
		if (sBSectCharacterInfo != null)
		{
			sBSectCharacterInfo.EquipInfos.set_Item(p2, p3);
			_0024ftb._0024wHd();
		}
	}

	public void _0024ehE(int p1, SBSectSeasonStage p2)
	{
		_0024ftb.ServerSeasonId = p1;
		_0024ftb.ServerSeasonStage = p2;
		_0024ftb.IsServerInited = true;
		_0024Etb = true;
	}

	public bool _0024EhE()
	{
		return _0024Etb;
	}

	public bool _0024fhE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return false;
		}
		if (_0024ftb.SeasonInfo.SeasonId != _0024ftb.ServerSeasonId)
		{
			return false;
		}
		return _0024ftb.SeasonInfo.IsJoinSeason;
	}

	public bool _0024FhE()
	{
		return _0024ftb.ServerSeasonId > 0;
	}

	public void _0024ghE(int p1, SBSectSeasonStage p2)
	{
		_0024ftb.ServerSeasonId = p1;
		_0024ftb.ServerSeasonStage = p2;
	}

	public int _0024GhE()
	{
		return _0024ftb.ServerSeasonId;
	}

	public SBSectSeasonStage _0024hhE()
	{
		return _0024ftb.ServerSeasonStage;
	}

	public int _0024HhE()
	{
		return _0024ftb.Force;
	}

	public void _0024ihE(int p1)
	{
		_0024ftb.Force = p1;
		_0024JGE();
	}

	public bool _0024IhE()
	{
		return _0024ftb.SeasonInfo != null;
	}

	public int _0024jhE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return -1;
		}
		return _0024ftb.SeasonInfo.SeasonId;
	}

	public SBSectSeasonInfo _0024JhE(int p1)
	{
		_0024ftb.SeasonInfo = SBSectSeasonInfo._0024QLb(p1);
		_0024ihE(0);
		return _0024ftb.SeasonInfo;
	}

	public void _0024khE(int p1, DateTime p2)
	{
		if (_0024ftb.SeasonInfo != null && _0024ftb.SeasonInfo.SeasonId == p1 && !_0024ftb.SeasonInfo.IsJoinSeason)
		{
			_0024ftb.SeasonInfo.IsJoinSeason = true;
			_0024ftb.SeasonInfo.JoinSeasonDate = p2;
			_0024ftb.SeasonInfo.CurChallengeNum = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeInit);
			_0024ftb.SeasonInfo.ChallengeRestoreDay = _0024nhE(p2);
			_0024ftb._0024wHd();
		}
	}

	public SBSectSeasonInfo _0024lhE()
	{
		return _0024ftb.SeasonInfo;
	}

	public void _0024KhE()
	{
		_0024ftb.SeasonInfo = null;
		_0024ftb._0024wHd();
	}

	public int _0024LhE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024ftb.SeasonInfo.CurChallengeNum;
	}

	public int _0024mhE(int p1)
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectChallengeMax);
		int curChallengeNum = _0024ftb.SeasonInfo.CurChallengeNum;
		curChallengeNum += p1;
		if (curChallengeNum < 0)
		{
			curChallengeNum = 0;
		}
		else if (curChallengeNum > configDataConfigableConstInt)
		{
			curChallengeNum = configDataConfigableConstInt;
		}
		_0024ftb.SeasonInfo.CurChallengeNum = curChallengeNum;
		_0024ftb._0024wHd();
		return curChallengeNum;
	}

	public DateTime _0024MhE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		return _0024ftb.SeasonInfo.ChallengeRestoreDay;
	}

	public void _0024NhE(DateTime p1, int p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			_0024ftb.SeasonInfo.ChallengeRestoreDay = p1;
			_0024ftb.SeasonInfo.CurChallengeNum = p2;
			_0024ftb._0024wHd();
		}
	}

	public DateTime _0024nhE(DateTime p1)
	{
		string s = ((p1.Hour < 5) ? p1.AddDays(-1.0).ToString("yyyy/MM/dd 05:00:00") : p1.ToString("yyyy/MM/dd 05:00:00"));
		if (!DateTime.TryParse(s, out var result))
		{
			return DateTime.MinValue;
		}
		return result;
	}

	public DateTime _0024ohE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		return _0024ftb.SeasonInfo.ChallengeCoolDownEnd;
	}

	public int _0024OhE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024ftb.SeasonInfo.GiveUpChallengeNum;
	}

	public void _0024phE(int p1, DateTime p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			_0024ftb.SeasonInfo.GiveUpChallengeNum = p1;
			_0024ftb.SeasonInfo.ChallengeCoolDownEnd = p2;
			_0024ftb._0024wHd();
		}
	}

	public void _0024PhE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.FirstMatch = false;
			_0024ftb._0024wHd();
		}
	}

	public void _0024qhE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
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
			_0024ftb._0024wHd();
		}
	}

	public void _0024QhE(string p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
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
		dictionary.set_Item(p1, configDataConfigableConstInt);
		sBSectSeasonInfo.RepeatBattleIgnore = dictionary;
		_0024ftb._0024wHd();
	}

	public IEnumerable<SBSectOrganSurgeryInfo> _0024rhE()
	{
		return _0024ftb.m_organSurgeryInfos;
	}

	public SBSectOrganSurgeryInfo _0024RhE(int p1)
	{
		return _0024ftb.m_organSurgeryInfos.Find((SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo) => sBSectOrganSurgeryInfo.Id == p1);
	}

	public void _0024shE(int p1, SBSectOrganSurgeryState p2)
	{
		SBSectOrganSurgeryInfo sBSectOrganSurgeryInfo = _0024RhE(p1);
		if (sBSectOrganSurgeryInfo == null)
		{
			sBSectOrganSurgeryInfo = new SBSectOrganSurgeryInfo
			{
				Id = p1
			};
			_0024ftb.m_organSurgeryInfos.Add(sBSectOrganSurgeryInfo);
		}
		sBSectOrganSurgeryInfo.State = p2;
		_0024ftb._0024wHd();
	}

	public void _0024ShE()
	{
		_0024ftb.m_organSurgeryInfos.Clear();
		_0024ftb._0024wHd();
	}

	public IEnumerable<SBSectOrganInfo> _0024thE()
	{
		return _0024ftb.m_organInfos;
	}

	public SBSectOrganInfo _0024ThE(int p1)
	{
		return _0024ftb.m_organInfos.Find((SBSectOrganInfo sBSectOrganInfo) => sBSectOrganInfo.Id == p1);
	}

	public void _0024uhE(int p1, int p2)
	{
		SBSectOrganInfo sBSectOrganInfo = _0024ThE(p1);
		if (sBSectOrganInfo == null)
		{
			sBSectOrganInfo = new SBSectOrganInfo
			{
				Id = p1
			};
			_0024ftb.m_organInfos.Add(sBSectOrganInfo);
		}
		sBSectOrganInfo.Level = p2;
		_0024ftb._0024wHd();
	}

	public void _0024UhE()
	{
		_0024ftb.m_organInfos.Clear();
		_0024ftb._0024wHd();
	}

	public int _0024vhE()
	{
		return _0024ftb.ReputationClaimedLevel;
	}

	public void _0024VhE(int p1)
	{
		if (_0024ftb.ReputationClaimedLevel != p1)
		{
			_0024ftb.ReputationClaimedLevel = p1;
			_0024ftb._0024wHd();
		}
	}

	public bool _0024whE(int p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo == null)
		{
			return false;
		}
		if (sBSectSeasonInfo.CityInfos.ContainsKey(p1))
		{
			return false;
		}
		SBSectCityInfo sBSectCityInfo = new SBSectCityInfo();
		sBSectCityInfo.Id = p1;
		sBSectCityInfo.Level = 1;
		sBSectSeasonInfo.CityInfos.Add(p1, sBSectCityInfo);
		_0024ftb._0024wHd();
		return true;
	}

	public void _0024WhE(int p1)
	{
		SBSectCityInfo sBSectCityInfo = _0024quc(p1);
		if (sBSectCityInfo != null)
		{
			sBSectCityInfo.Level++;
			_0024ftb._0024wHd();
		}
	}

	public void _0024xhE(int p1, int p2)
	{
		SBSectCityInfo sBSectCityInfo = _0024quc(p1);
		if (sBSectCityInfo != null)
		{
			sBSectCityInfo.Level = p2;
			_0024ftb._0024wHd();
		}
	}

	public int _0024XhE(int p1)
	{
		return _0024quc(p1)?.Level ?? (-1);
	}

	public bool _0024yhE()
	{
		return _0024lhE()?.HasGotDefenceReward ?? false;
	}

	public void _0024YhE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.HasGotDefenceReward = true;
			_0024ftb._0024wHd();
		}
	}

	public int _0024zhE(int p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo == null)
		{
			return -1;
		}
		if (!sBSectSeasonInfo.FormationCharacters.TryGetValue(p1, out var value))
		{
			return -1;
		}
		return value;
	}

	public void _0024ZhE(int p1, int p2)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.FormationCharacters.set_Item(p1, p2);
			_0024ftb._0024wHd();
		}
	}

	public void _0024aHE(int p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null && sBSectSeasonInfo.FormationCharacters.Remove(p1))
		{
			_0024ftb._0024wHd();
		}
	}

	public SBSectDefenceInfo _0024AHE()
	{
		return _0024lhE()?.DefenceInfo;
	}

	public void _0024bHE(SBSectDefencePlayerInfo p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null && sBSectSeasonInfo.DefenceInfo == null)
		{
			sBSectSeasonInfo.DefenceInfo = new SBSectDefenceInfo
			{
				PlayerInfo = p1
			};
			_0024ftb._0024wHd();
		}
	}

	public SBSectCityDefenceInfo _0024BHE(int p1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024AHE();
		if (sBSectDefenceInfo == null)
		{
			return null;
		}
		sBSectDefenceInfo.CityDefenceInfos.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024cHE(SBSectCityDefenceInfo p1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024AHE();
		if (sBSectDefenceInfo != null)
		{
			if (sBSectDefenceInfo.CityDefenceInfos.ContainsKey(p1.Id))
			{
				sBSectDefenceInfo.CityDefenceInfos.set_Item(p1.Id, p1);
			}
			else
			{
				sBSectDefenceInfo.CityDefenceInfos.Add(p1.Id, p1);
			}
			_0024ftb._0024wHd();
		}
	}

	public bool _0024CHE(int p1, int p2, bool p3)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024BHE(p1);
		if (sBSectCityDefenceInfo == null)
		{
			return false;
		}
		if (p3 && p2 <= sBSectCityDefenceInfo.Level)
		{
			return false;
		}
		sBSectCityDefenceInfo.Level = p2;
		_0024ftb._0024wHd();
		return true;
	}

	public void _0024dHE(int p1, CharInstanceInfo p2)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024BHE(p1);
		if (sBSectCityDefenceInfo != null)
		{
			SBSectDefenceCharInfo sBSectDefenceCharInfo = sBSectCityDefenceInfo.CharInfos.Find((SBSectDefenceCharInfo sBSectDefenceCharInfo2) => sBSectDefenceCharInfo2.InstanceInfo != null && sBSectDefenceCharInfo2.InstanceInfo.m_charId == p2.m_charId);
			if (sBSectDefenceCharInfo != null)
			{
				sBSectDefenceCharInfo.InstanceInfo = p2;
				_0024ftb._0024wHd();
			}
		}
	}

	public void _0024DHE(int p1, int p2)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024AHE();
		if (sBSectDefenceInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (SBSectCityDefenceInfo value in sBSectDefenceInfo.CityDefenceInfos.Values)
		{
			foreach (SBSectDefenceOrganInfo organInfo in value.OrganInfos)
			{
				if (organInfo.Id == p1)
				{
					organInfo.Level = p2;
					flag = true;
				}
			}
		}
		if (flag)
		{
			_0024ftb._0024wHd();
		}
	}

	public void _0024eHE(int p1, int p2)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024AHE();
		if (sBSectDefenceInfo != null)
		{
			sBSectDefenceInfo.PlayerInfo.HomeStyleId = p1;
			sBSectDefenceInfo.PlayerInfo.PlaqueStyleId = p2;
			_0024ftb._0024wHd();
		}
	}

	public void _0024EHE(IStaticActor p1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = _0024AHE();
		if (sBSectDefenceInfo != null && p1 != null)
		{
			sBSectDefenceInfo.PlayerInfo.ChiefId = p1._0024IJC();
			sBSectDefenceInfo.PlayerInfo.ChiefSkinId = p1._0024JJC();
			_0024ftb._0024wHd();
		}
	}

	public SBSectChallengeInfo _0024fHE()
	{
		return _0024lhE()?.ChallengeInfo;
	}

	public void _0024FHE(ulong p1, SBSectDefenceInfo p2, SBSectDefencePlayerSummaryInfo p3, DateTime p4, int p5, ulong p6)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ChallengeInfo = new SBSectChallengeInfo
			{
				InstanceId = p1,
				DefenderInfo = p2,
				DefenderSummaryInfo = p3,
				Status = SBSectChallengeStatus.WaitMatchConfirm,
				StatusTimeoutTime = p4,
				OtherForce = p5,
				FromRevengeId = p6
			};
			_0024ftb._0024wHd();
		}
	}

	public void _0024gHE()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ChallengeInfo = null;
			_0024ftb._0024wHd();
		}
	}

	public void _0024GHE()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024fHE();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.Status = SBSectChallengeStatus.End;
			sBSectChallengeInfo.StatusTimeoutTime = DateTime.MinValue;
			_0024ftb._0024wHd();
		}
	}

	public void _0024hHE(DateTime p1, int p2)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024fHE();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.Status = SBSectChallengeStatus.Challenging;
			sBSectChallengeInfo.StatusTimeoutTime = p1;
			sBSectChallengeInfo.MyForce = p2;
			_0024ftb._0024wHd();
		}
	}

	public bool _0024HHE(int p1, int p2)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024fHE();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (!sBSectChallengeInfo.CityChallengeInfos.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.GainAchievements.Contains(p2);
	}

	public void _0024iHE(int p1, SBSectCityChallengeStatus p2)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024fHE();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.CityChallengeInfos.TryGetValue(p1, out var value))
		{
			value.Status = p2;
			_0024ftb._0024wHd();
		}
	}

	public void _0024IHE(int p1, int p2, List<int> p3)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024fHE();
		if (sBSectChallengeInfo == null)
		{
			return;
		}
		if (!sBSectChallengeInfo.CityChallengeInfos.TryGetValue(p1, out var value))
		{
			value = new SBSectCityChallengeInfo
			{
				Id = p1,
				Status = SBSectCityChallengeStatus.Fail,
				Reputation = 0
			};
			sBSectChallengeInfo.CityChallengeInfos.Add(p1, value);
		}
		value.Reputation += p2;
		if (p3 != null)
		{
			foreach (int item in p3)
			{
				value.GainAchievements.Add(item);
			}
		}
		_0024ftb._0024wHd();
	}

	public void _0024jHE(int p1, int p2, List<int> p3, List<BagItem> p4)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024fHE();
		if (sBSectChallengeInfo == null)
		{
			return;
		}
		sBSectChallengeInfo.BattleTimes++;
		if (p1 > 0)
		{
			sBSectChallengeInfo.GetTotalMorale += p1;
		}
		if (p2 > 0)
		{
			sBSectChallengeInfo.GetTotalReputation += p2;
		}
		if (p3 != null && p3.Count > 0)
		{
			foreach (int item in p3)
			{
				sBSectChallengeInfo.DeadCharIds.Add(item);
			}
		}
		if (p4 != null && p4.Count > 0)
		{
			foreach (BagItem item2 in p4)
			{
				BagItemHelper._0024VmB(sBSectChallengeInfo.RewardRecords, item2);
			}
		}
		_0024ftb._0024wHd();
	}

	public void _0024JHE(int p1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024fHE();
		if (sBSectChallengeInfo != null)
		{
			sBSectChallengeInfo.BattleTimes = p1;
			_0024ftb._0024wHd();
		}
	}

	public void _0024kHE(int p1, int p2, bool p3 = false)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024BHE(p1);
		if (sBSectCityDefenceInfo != null)
		{
			if (p3)
			{
				sBSectCityDefenceInfo.AttackAssistsByOrganSurgery.Add(p2);
			}
			else
			{
				sBSectCityDefenceInfo.DefenceAssistsByOrganSurgery.Add(p2);
			}
			_0024ftb._0024wHd();
		}
	}

	public void _0024KHE(int p1, Grid2D p2, int p3)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024BHE(p1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectDefenceOrganInfo organInfo in sBSectCityDefenceInfo.OrganInfos)
		{
			if (Grid2D._0024hFb(organInfo.Position, p2))
			{
				organInfo.Bufs.Add(p3);
				_0024ftb._0024wHd();
				break;
			}
		}
	}

	public void _0024lHE(int p1, Grid2D p2, int p3)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024BHE(p1);
		if (sBSectCityDefenceInfo == null)
		{
			return;
		}
		foreach (SBSectDefenceCharInfo charInfo in sBSectCityDefenceInfo.CharInfos)
		{
			if (Grid2D._0024hFb(charInfo.Position, p2))
			{
				charInfo.Bufs.Add(p3);
				_0024ftb._0024wHd();
				break;
			}
		}
	}

	public void _0024LHE(ulong p1, DateTime p2)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ReportIds.Add(p1);
			sBSectSeasonInfo.LastReportUpdateTime = p2;
			_0024JGE();
		}
	}

	public void _0024mHE(int p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo != null)
		{
			sBSectSeasonInfo.ReportTodaySharedNum = p1;
			_0024JGE();
		}
	}

	private SBSectCityInfo _0024quc(int p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo == null)
		{
			return null;
		}
		sBSectSeasonInfo.CityInfos.TryGetValue(p1, out var value);
		return value;
	}

	public Dictionary<int, SBSectHuanShouPrefabInfo> _0024MHE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return null;
		}
		return _0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots;
	}

	public SBSectHuanShouPrefabInfo _0024nHE(int p1)
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return null;
		}
		if (_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(p1))
		{
			return _0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1);
		}
		return null;
	}

	public SBSectHuanShouCrystalPlanInfo _0024NHE(int p1)
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return null;
		}
		if (!_0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(p1))
		{
			return null;
		}
		return _0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(p1);
	}

	public void _0024oHE(int p1, string p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			if (!_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(p1))
			{
				_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(p1, new SBSectHuanShouPrefabInfo(p1));
			}
			if (!(_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1).PrefabName == p2))
			{
				_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1).PrefabName = p2;
				_0024ftb._0024wHd();
			}
		}
	}

	public void _0024OHE(int p1, int p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			if (!_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(p1))
			{
				_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(p1, new SBSectHuanShouPrefabInfo(p1));
			}
			if (_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1).HuanShouId != p2)
			{
				_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1).HuanShouId = p2;
				_0024ftb._0024wHd();
			}
		}
	}

	public void _0024pHE(int p1)
	{
		if (_0024ftb.SeasonInfo != null && _0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(p1))
		{
			_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1).IsSavedAsPrefab = true;
			_0024ftb._0024wHd();
		}
	}

	public void _0024PHE(int p1, int p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			if (!_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(p1))
			{
				_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(p1, new SBSectHuanShouPrefabInfo(p1));
			}
			if (_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1).CrystalPlanIdx != p2)
			{
				_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.get_Item(p1).CrystalPlanIdx = p2;
				_0024ftb._0024wHd();
			}
		}
	}

	public void _0024qHE(int p1)
	{
		if (_0024ftb.SeasonInfo != null && _0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.ContainsKey(p1))
		{
			_0024ftb.SeasonInfo.HuanShouSeasonInfo.HuanShouPrefabInfoSlots.Remove(p1);
			_0024ftb._0024wHd();
		}
	}

	public void _0024QHE(int p1, string p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024Quc(p1);
			if (!(sBSectHuanShouCrystalPlanInfo.Name == p2))
			{
				sBSectHuanShouCrystalPlanInfo.Name = p2;
				_0024ftb._0024wHd();
			}
		}
	}

	public void _0024rHE(int p1, int p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024Quc(p1);
			if (sBSectHuanShouCrystalPlanInfo.PlateId != p2)
			{
				sBSectHuanShouCrystalPlanInfo.PlateId = p2;
				_0024ftb._0024wHd();
			}
		}
	}

	public void _0024RHE(int p1, int p2, long p3)
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024Quc(p1);
		if (p2 >= sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count)
		{
			int num = p2 - sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count + 1;
			for (int i = 0; i < num; i++)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Add(0L);
			}
		}
		for (int j = 0; j < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count; j++)
		{
			if (sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.get_Item(j) == p3)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(j, 0L);
			}
		}
		sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(p2, p3);
		_0024ftb._0024wHd();
	}

	public void _0024sHE(int p1, int p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024Quc(p1);
			if (p2 < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(p2, 0L);
				_0024ftb._0024wHd();
			}
		}
	}

	public void _0024SHE(int p1)
	{
		if (_0024ftb.SeasonInfo != null && _0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(p1))
		{
			_0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.Remove(p1);
			_0024ftb._0024wHd();
		}
	}

	public void _0024tHE(int p1, long p2)
	{
		if (_0024ftb.SeasonInfo == null || p1 >= _0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.Count)
		{
			return;
		}
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = _0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(p1);
		for (int i = 0; i < sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.Count; i++)
		{
			if (sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.get_Item(i) == p2)
			{
				sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.set_Item(i, 0L);
			}
		}
		_0024ftb._0024wHd();
	}

	public bool _0024THE(int p1)
	{
		return _0024ftb.HuanShouCommonInfo.GainedFragRewardList.Contains(p1);
	}

	public void _0024uHE(int p1, bool p2)
	{
		if (!_0024ftb.HuanShouCommonInfo.GainedFragRewardList.Contains(p1))
		{
			_0024ftb.HuanShouCommonInfo.GainedFragRewardList.Add(p1);
			_0024ftb._0024wHd();
		}
	}

	public void _0024UHE()
	{
		_0024ftb.HuanShouCommonInfo.GainedFragRewardList.Clear();
		_0024ftb._0024wHd();
	}

	public void _0024vHE(int p1)
	{
		_0024ftb.HuanShouCommonInfo.InitFlag = p1;
		_0024ftb._0024wHd();
	}

	public int _0024VHE()
	{
		return _0024ftb.HuanShouCommonInfo.InitFlag;
	}

	public SBSectHuanShouSnapshotInfo _0024wHE(int p1)
	{
		if (p1 >= _0024ftb.HuanShouCommonInfo.SnapshotList.Count)
		{
			return null;
		}
		return _0024ftb.HuanShouCommonInfo.SnapshotList.get_Item(p1);
	}

	public void _0024WHE(SBSectHuanShouSnapshotInfo p1, int p2)
	{
		if (p2 >= _0024ftb.HuanShouCommonInfo.SnapshotList.Count)
		{
			int num = p2 - _0024ftb.HuanShouCommonInfo.SnapshotList.Count + 1;
			for (int i = 0; i < num; i++)
			{
				_0024ftb.HuanShouCommonInfo.SnapshotList.Add(null);
			}
		}
		_0024ftb.HuanShouCommonInfo.SnapshotList.set_Item(p2, p1);
		_0024ftb._0024wHd();
	}

	public void _0024xHE(int p1, DateTime p2)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			_0024ftb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.set_Item(p1, p2);
			_0024ftb._0024wHd();
		}
	}

	public DateTime _0024XHE(int p1)
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return DateTime.MinValue;
		}
		if (_0024ftb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.ContainsKey(p1))
		{
			return _0024ftb.SeasonInfo.HuanShouSeasonInfo.ResourcePointProduceStartTs.get_Item(p1);
		}
		return DateTime.MinValue;
	}

	public void _0024yHE(int p1)
	{
		if (_0024ftb.SeasonInfo != null)
		{
			_0024ftb.SeasonInfo.HuanShouSeasonInfo.DailyPrayTime = p1;
			_0024ftb._0024wHd();
		}
	}

	public int _0024YHE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return 0;
		}
		return _0024ftb.SeasonInfo.HuanShouSeasonInfo.DailyPrayTime;
	}

	public void _0024zHE(int p1)
	{
		if (_0024ftb.SeasonInfo != null && _0024ftb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex != p1)
		{
			_0024ftb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex = p1;
			_0024ftb._0024wHd();
		}
	}

	public int _0024ZHE()
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return -1;
		}
		return _0024ftb.SeasonInfo.HuanShouSeasonInfo.FormationPrefabIndex;
	}

	private SBSectHuanShouCrystalPlanInfo _0024Quc(int p1)
	{
		if (_0024ftb.SeasonInfo == null)
		{
			return null;
		}
		if (!_0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.ContainsKey(p1))
		{
			_0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.set_Item(p1, new SBSectHuanShouCrystalPlanInfo
			{
				PlanIdx = p1
			});
		}
		return _0024ftb.SeasonInfo.HuanShouSeasonInfo.CrystalPlanInfoSlots.get_Item(p1);
	}
}
