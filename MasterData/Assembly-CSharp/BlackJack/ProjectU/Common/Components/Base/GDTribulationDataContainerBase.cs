using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GDTribulationDataContainerBase : IGDTribulationDataContainerBase
{
	private GDTribulationDataSectionBase _0024Msb;

	public virtual void _0024KED(GDTribulationDataSectionBase _1)
	{
		_0024Msb = _1;
	}

	public List<GDTribulationEntryInfo> _0024vze()
	{
		return _0024Msb.m_entryInfos.Values.ToList();
	}

	public void _0024Vze(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && !gDTribulationEntryInfo.ResidentConverted)
		{
			gDTribulationEntryInfo._0024Yib();
			gDTribulationEntryInfo.ResidentConverted = true;
			_0024Msb._0024uGd();
		}
	}

	public GDTribulationEntryInfo _0024wze(int _1)
	{
		if (_0024Msb.m_entryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public GDTribulationEntryInfo _0024Wze(int _1, DateTime _1, int _1, List<int> _1, List<int> _1, bool _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo == null)
		{
			gDTribulationEntryInfo = new GDTribulationEntryInfo(_1);
			_0024Msb.m_entryInfos.set_Item(gDTribulationEntryInfo.Id, gDTribulationEntryInfo);
		}
		gDTribulationEntryInfo.ResidentConverted = _1;
		gDTribulationEntryInfo.StartTime = _1;
		gDTribulationEntryInfo.FaBaoPointLastFreshTime = DateTime.MinValue;
		gDTribulationEntryInfo.FaBaoPointTotal = 0;
		gDTribulationEntryInfo.FaBaoPointUsed = 0;
		gDTribulationEntryInfo.FaBaoLevel = _1;
		if (_1 != null)
		{
			gDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(_1);
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				GDTribulationSPCharInfo gDTribulationSPCharInfo = new GDTribulationSPCharInfo(item);
				gDTribulationEntryInfo.SPCharInfos.set_Item(gDTribulationSPCharInfo.CharId, gDTribulationSPCharInfo);
			}
		}
		_0024Msb._0024uGd();
		return gDTribulationEntryInfo;
	}

	public void _0024xze(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && !gDTribulationEntryInfo.SPCharInfos.ContainsKey(_1))
		{
			GDTribulationSPCharInfo gDTribulationSPCharInfo = new GDTribulationSPCharInfo(_1);
			gDTribulationEntryInfo.SPCharInfos.set_Item(gDTribulationSPCharInfo.CharId, gDTribulationSPCharInfo);
			_0024Msb._0024uGd();
		}
	}

	public void _0024Xze(int _1, int _1, DateTime _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.FaBaoLevel += _1;
			gDTribulationEntryInfo.FaBaoPointGiveTimes++;
			gDTribulationEntryInfo.FaBaoPointLastFreshTime = _1;
			_0024Msb._0024uGd();
		}
	}

	public void _0024yze(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && !gDTribulationEntryInfo.UnlockFaBaoSlotIds.Contains(_1))
		{
			gDTribulationEntryInfo.UnlockFaBaoSlotIds.Add(_1);
			_0024Msb._0024uGd();
		}
	}

	public void _0024Yze(int _1, int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.StrengthLevelInfos.set_Item(_1, _1);
			_0024Msb._0024uGd();
		}
	}

	public void _0024zze(int _1, List<int> _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.UnlockFaBaoSlotIds.Clear();
			if (_1 != null)
			{
				gDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(_1);
			}
			_0024Msb._0024uGd();
		}
	}

	public void _0024Zze(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.StrengthLevelInfos.Clear();
			_0024Msb._0024uGd();
		}
	}

	public void _0024aZe(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			value.UpInnerCosts++;
			_0024Msb._0024uGd();
		}
	}

	public void _0024AZe(int _1, int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			value.UpInnerCosts -= _1;
			if (value.UpInnerCosts < 0)
			{
				value.UpInnerCosts = 0;
			}
			_0024Msb._0024uGd();
		}
	}

	public void _0024bZe(int _1, int _1, int _1, bool _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		if (_1)
		{
			if (!value.Study3CActiveSkillIds.Contains(_1))
			{
				value.Study3CActiveSkillIds.Add(_1);
			}
		}
		else if (!value.Study3CPassiveSkillIds.Contains(_1))
		{
			value.Study3CPassiveSkillIds.Add(_1);
		}
		_0024Msb._0024uGd();
	}

	public bool _0024BZe(int _1, int _1, int _1, bool _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		if (_1)
		{
			if (!value.Study3CActiveSkillIds.Remove(_1))
			{
				return false;
			}
		}
		else if (!value.Study3CPassiveSkillIds.Remove(_1))
		{
			return false;
		}
		_0024Msb._0024uGd();
		return true;
	}

	public void _0024cZe(int _1, int _1, int _1, bool _1, List<int> _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		int key = 0;
		if (value.TreasureIdEquiped > 0)
		{
			key = _1;
		}
		int num = gDTribulationEntryInfo._0024Wib(_1);
		if (_1)
		{
			if (num > 0 && gDTribulationEntryInfo.SPCharInfos.TryGetValue(num, out var value2))
			{
				value2.TreasureIdEquiped = 0;
			}
			value.TreasureIdEquiped = _1;
		}
		else
		{
			value.TreasureIdEquiped = 0;
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (!gDTribulationEntryInfo.LevelInfos.TryGetValue(item, out var value3))
				{
					continue;
				}
				List<GDTribulationBattleRecordInfo> list = new List<GDTribulationBattleRecordInfo>();
				foreach (GDTribulationBattleRecordInfo battleRecordInfo in value3.BattleRecordInfos)
				{
					if (battleRecordInfo.SPCharIds.ContainsKey(num) || battleRecordInfo.SPCharIds.ContainsKey(key))
					{
						list.Add(battleRecordInfo);
					}
				}
				foreach (GDTribulationBattleRecordInfo item2 in list)
				{
					value3.BattleRecordInfos.Remove(item2);
				}
			}
		}
		_0024Msb._0024uGd();
	}

	public void _0024CZe(int _1, int _1, List<int> _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		value.TreasureIdEquiped = 0;
		value.UpInnerCosts = 0;
		value.Study3CActiveSkillIds.Clear();
		value.Study3CPassiveSkillIds.Clear();
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (!gDTribulationEntryInfo.LevelInfos.TryGetValue(item, out var value2))
				{
					continue;
				}
				List<GDTribulationBattleRecordInfo> list = new List<GDTribulationBattleRecordInfo>();
				foreach (GDTribulationBattleRecordInfo battleRecordInfo in value2.BattleRecordInfos)
				{
					if (battleRecordInfo.SPCharIds.ContainsKey(_1))
					{
						list.Add(battleRecordInfo);
					}
				}
				foreach (GDTribulationBattleRecordInfo item2 in list)
				{
					value2.BattleRecordInfos.Remove(item2);
				}
			}
		}
		_0024Msb._0024uGd();
	}

	public GDTribulationLevelInfo _0024dZe(int _1, int _1, bool _1 = false)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo == null)
		{
			return null;
		}
		GDTribulationLevelInfo value = null;
		if (!gDTribulationEntryInfo.LevelInfos.TryGetValue(_1, out value) && _1)
		{
			value = new GDTribulationLevelInfo(_1);
			gDTribulationEntryInfo.LevelInfos.set_Item(value.LevelID, value);
			_0024Msb._0024uGd();
		}
		return value;
	}

	public void _0024DZe(int _1, int _1)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024dZe(_1, _1, _1: true);
		if (gDTribulationLevelInfo != null)
		{
			gDTribulationLevelInfo.FirstPass = true;
			_0024Msb._0024uGd();
		}
	}

	public void _0024eZe(int _1, int _1, GDTribulationBattleRecordInfo _1)
	{
		if (_1 != null)
		{
			GDTribulationLevelInfo gDTribulationLevelInfo = _0024dZe(_1, _1, _1: true);
			if (gDTribulationLevelInfo != null)
			{
				gDTribulationLevelInfo.BattleRecordInfos.Add(_1);
				_0024Msb._0024uGd();
			}
		}
	}

	public void _0024EZe(int _1, int _1, int _1)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024dZe(_1, _1, _1: true);
		if (gDTribulationLevelInfo != null && _1 >= 0 && _1 < gDTribulationLevelInfo.BattleRecordInfos.Count)
		{
			gDTribulationLevelInfo.BattleRecordInfos.RemoveAt(_1);
			_0024Msb._0024uGd();
		}
	}

	public void _0024fZe(int _1, int _1, List<int> _1)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024dZe(_1, _1, _1: true);
		if (gDTribulationLevelInfo == null || _1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (int item in _1)
		{
			if (!gDTribulationLevelInfo.LimitTreasureInfos.ContainsKey(item))
			{
				gDTribulationLevelInfo.LimitTreasureInfos.set_Item(item, false);
			}
		}
		_0024Msb._0024uGd();
	}

	public void _0024FZe(int _1, int _1, int _1)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024dZe(_1, _1, _1: true);
		if (gDTribulationLevelInfo != null)
		{
			bool value = false;
			if (!(!gDTribulationLevelInfo.LimitTreasureInfos.TryGetValue(_1, out value) | value))
			{
				gDTribulationLevelInfo.LimitTreasureInfos.set_Item(_1, true);
				_0024Msb._0024uGd();
			}
		}
	}

	public void _0024gZe(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && _1 > 0 && gDTribulationEntryInfo.BossBattleTotalScoreMax < _1)
		{
			gDTribulationEntryInfo.BossBattleTotalScoreMax = _1;
			_0024Msb._0024uGd();
		}
	}

	public void _0024GZe(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && _1 > 0 && _1 > gDTribulationEntryInfo.BossBattleGetCreditStage)
		{
			gDTribulationEntryInfo.BossBattleGetCreditStage = _1;
			_0024Msb._0024uGd();
		}
	}

	public void _0024hZe(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null && _1 > 0 && gDTribulationEntryInfo.LeaderCharId != _1)
		{
			gDTribulationEntryInfo.LeaderCharId = _1;
			_0024Msb._0024uGd();
		}
	}

	public int _0024HZe(int _1)
	{
		if (!_0024Msb.m_actInfos.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.HisTurnCount;
	}

	public int _0024iZe(int _1, int _1)
	{
		if (_1 <= 0 || _1 == int.MaxValue)
		{
			return 0;
		}
		if (!_0024Msb.m_actInfos.TryGetValue(_1, out var value))
		{
			value = new GDTribulationChallengeActInfo();
			value.HisTurnCount = _1;
			_0024Msb.m_actInfos.set_Item(_1, value);
		}
		if (value.HisTurnCount <= 0)
		{
			value.HisTurnCount = _1;
		}
		else if (_1 < value.HisTurnCount)
		{
			value.HisTurnCount = _1;
		}
		_0024Msb._0024uGd();
		return value.HisTurnCount;
	}

	public GDTribulationChallengeActInfo _0024JZe(int _1, bool _1 = true)
	{
		if (!_0024Msb.m_actInfos.TryGetValue(_1, out var value) && _1)
		{
			value = new GDTribulationChallengeActInfo();
			_0024Msb.m_actInfos.set_Item(_1, value);
			_0024Msb._0024uGd();
		}
		return value;
	}

	public void _0024IZe(int _1, int _1)
	{
		_0024JZe(_1).RewardGet = _1;
		_0024Msb._0024uGd();
	}

	public void _0024jZe(int _1)
	{
		_0024JZe(_1).PassOne = true;
		_0024Msb._0024uGd();
	}

	public void _0024kZe(int _1, int _1)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024dZe(_1, _1);
		if (gDTribulationLevelInfo != null && gDTribulationLevelInfo.BattleRecordInfos != null && gDTribulationLevelInfo.BattleRecordInfos.Count != 0 && _1 == 1)
		{
			for (int i = 1; i <= gDTribulationLevelInfo.BattleRecordInfos.Count; i++)
			{
				gDTribulationLevelInfo.BattleRecordInfos.get_Item(i - 1).Difficulty = i;
			}
			_0024Msb._0024uGd();
		}
	}

	public void _0024KZe(int _1)
	{
		_0024Msb.m_entryInfos.Remove(_1);
		_0024Msb._0024uGd();
	}

	public void _0024lZe(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo == null)
		{
			return;
		}
		if (_1 > 0)
		{
			gDTribulationEntryInfo.FaBaoPointTotal += _1;
		}
		else
		{
			gDTribulationEntryInfo.FaBaoPointTotal += _1;
			if (gDTribulationEntryInfo.FaBaoPointTotal < 0)
			{
				gDTribulationEntryInfo.FaBaoPointTotal = 0;
			}
			gDTribulationEntryInfo.FaBaoPointUsed += _1;
			if (gDTribulationEntryInfo.FaBaoPointUsed < 0)
			{
				gDTribulationEntryInfo.FaBaoPointUsed = 0;
			}
		}
		_0024Msb._0024uGd();
	}

	public void _0024LZe(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024wze(_1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.LevelInfos.Clear();
			_0024Msb._0024uGd();
		}
	}
}
