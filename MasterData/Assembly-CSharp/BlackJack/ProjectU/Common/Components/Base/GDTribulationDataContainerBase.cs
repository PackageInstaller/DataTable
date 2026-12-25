using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GDTribulationDataContainerBase : IGDTribulationDataContainerBase
{
	private GDTribulationDataSectionBase _0024jSb;

	public virtual void _0024MFD(GDTribulationDataSectionBase p1)
	{
		_0024jSb = p1;
	}

	public List<GDTribulationEntryInfo> _0024kAE()
	{
		return _0024jSb.m_entryInfos.Values.ToList();
	}

	public void _0024KAE(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && !gDTribulationEntryInfo.ResidentConverted)
		{
			gDTribulationEntryInfo._0024Ejb();
			gDTribulationEntryInfo.ResidentConverted = true;
			_0024jSb._0024wHd();
		}
	}

	public GDTribulationEntryInfo _0024lAE(int p1)
	{
		if (_0024jSb.m_entryInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public GDTribulationEntryInfo _0024LAE(int p1, DateTime p2, int p3, List<int> p4, List<int> p5, bool p6)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo == null)
		{
			gDTribulationEntryInfo = new GDTribulationEntryInfo(p1);
			_0024jSb.m_entryInfos.set_Item(gDTribulationEntryInfo.Id, gDTribulationEntryInfo);
		}
		gDTribulationEntryInfo.ResidentConverted = p6;
		gDTribulationEntryInfo.StartTime = p2;
		gDTribulationEntryInfo.FaBaoPointLastFreshTime = DateTime.MinValue;
		gDTribulationEntryInfo.FaBaoPointTotal = 0;
		gDTribulationEntryInfo.FaBaoPointUsed = 0;
		gDTribulationEntryInfo.FaBaoLevel = p3;
		if (p4 != null)
		{
			gDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(p4);
		}
		if (p5 != null)
		{
			foreach (int item in p5)
			{
				GDTribulationSPCharInfo gDTribulationSPCharInfo = new GDTribulationSPCharInfo(item);
				gDTribulationEntryInfo.SPCharInfos.set_Item(gDTribulationSPCharInfo.CharId, gDTribulationSPCharInfo);
			}
		}
		_0024jSb._0024wHd();
		return gDTribulationEntryInfo;
	}

	public void _0024mAE(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && !gDTribulationEntryInfo.SPCharInfos.ContainsKey(p2))
		{
			GDTribulationSPCharInfo gDTribulationSPCharInfo = new GDTribulationSPCharInfo(p2);
			gDTribulationEntryInfo.SPCharInfos.set_Item(gDTribulationSPCharInfo.CharId, gDTribulationSPCharInfo);
			_0024jSb._0024wHd();
		}
	}

	public void _0024MAE(int p1, int p2, DateTime p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.FaBaoLevel += p2;
			gDTribulationEntryInfo.FaBaoPointGiveTimes++;
			gDTribulationEntryInfo.FaBaoPointLastFreshTime = p3;
			_0024jSb._0024wHd();
		}
	}

	public void _0024nAE(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && !gDTribulationEntryInfo.UnlockFaBaoSlotIds.Contains(p2))
		{
			gDTribulationEntryInfo.UnlockFaBaoSlotIds.Add(p2);
			_0024jSb._0024wHd();
		}
	}

	public void _0024NAE(int p1, int p2, int p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.StrengthLevelInfos.set_Item(p2, p3);
			_0024jSb._0024wHd();
		}
	}

	public void _0024oAE(int p1, List<int> p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.UnlockFaBaoSlotIds.Clear();
			if (p2 != null)
			{
				gDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(p2);
			}
			_0024jSb._0024wHd();
		}
	}

	public void _0024OAE(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.StrengthLevelInfos.Clear();
			_0024jSb._0024wHd();
		}
	}

	public void _0024pAE(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			value.UpInnerCosts++;
			_0024jSb._0024wHd();
		}
	}

	public void _0024PAE(int p1, int p2, int p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			value.UpInnerCosts -= p3;
			if (value.UpInnerCosts < 0)
			{
				value.UpInnerCosts = 0;
			}
			_0024jSb._0024wHd();
		}
	}

	public void _0024qAE(int p1, int p2, int p3, bool p4)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return;
		}
		if (p4)
		{
			if (!value.Study3CActiveSkillIds.Contains(p3))
			{
				value.Study3CActiveSkillIds.Add(p3);
			}
		}
		else if (!value.Study3CPassiveSkillIds.Contains(p3))
		{
			value.Study3CPassiveSkillIds.Add(p3);
		}
		_0024jSb._0024wHd();
	}

	public bool _0024QAE(int p1, int p2, int p3, bool p4)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		if (!gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return false;
		}
		if (p4)
		{
			if (!value.Study3CActiveSkillIds.Remove(p3))
			{
				return false;
			}
		}
		else if (!value.Study3CPassiveSkillIds.Remove(p3))
		{
			return false;
		}
		_0024jSb._0024wHd();
		return true;
	}

	public void _0024rAE(int p1, int p2, int p3, bool p4, List<int> p5)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return;
		}
		int key = 0;
		if (value.TreasureIdEquiped > 0)
		{
			key = p2;
		}
		int num = gDTribulationEntryInfo._0024Cjb(p3);
		if (p4)
		{
			if (num > 0 && gDTribulationEntryInfo.SPCharInfos.TryGetValue(num, out var value2))
			{
				value2.TreasureIdEquiped = 0;
			}
			value.TreasureIdEquiped = p3;
		}
		else
		{
			value.TreasureIdEquiped = 0;
		}
		if (p5 != null)
		{
			foreach (int item in p5)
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
		_0024jSb._0024wHd();
	}

	public void _0024RAE(int p1, int p2, List<int> p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo == null || !gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out var value))
		{
			return;
		}
		value.TreasureIdEquiped = 0;
		value.UpInnerCosts = 0;
		value.Study3CActiveSkillIds.Clear();
		value.Study3CPassiveSkillIds.Clear();
		if (p3 != null)
		{
			foreach (int item in p3)
			{
				if (!gDTribulationEntryInfo.LevelInfos.TryGetValue(item, out var value2))
				{
					continue;
				}
				List<GDTribulationBattleRecordInfo> list = new List<GDTribulationBattleRecordInfo>();
				foreach (GDTribulationBattleRecordInfo battleRecordInfo in value2.BattleRecordInfos)
				{
					if (battleRecordInfo.SPCharIds.ContainsKey(p2))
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
		_0024jSb._0024wHd();
	}

	public GDTribulationLevelInfo _0024sAE(int p1, int p2, bool p3 = false)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo == null)
		{
			return null;
		}
		GDTribulationLevelInfo value = null;
		if (!gDTribulationEntryInfo.LevelInfos.TryGetValue(p2, out value) && p3)
		{
			value = new GDTribulationLevelInfo(p2);
			gDTribulationEntryInfo.LevelInfos.set_Item(value.LevelID, value);
			_0024jSb._0024wHd();
		}
		return value;
	}

	public void _0024SAE(int p1, int p2)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024sAE(p1, p2, p3: true);
		if (gDTribulationLevelInfo != null)
		{
			gDTribulationLevelInfo.FirstPass = true;
			_0024jSb._0024wHd();
		}
	}

	public void _0024tAE(int p1, int p2, GDTribulationBattleRecordInfo p3)
	{
		if (p3 != null)
		{
			GDTribulationLevelInfo gDTribulationLevelInfo = _0024sAE(p1, p2, p3: true);
			if (gDTribulationLevelInfo != null)
			{
				gDTribulationLevelInfo.BattleRecordInfos.Add(p3);
				_0024jSb._0024wHd();
			}
		}
	}

	public void _0024TAE(int p1, int p2, int p3)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024sAE(p1, p2, p3: true);
		if (gDTribulationLevelInfo != null && p3 >= 0 && p3 < gDTribulationLevelInfo.BattleRecordInfos.Count)
		{
			gDTribulationLevelInfo.BattleRecordInfos.RemoveAt(p3);
			_0024jSb._0024wHd();
		}
	}

	public void _0024uAE(int p1, int p2, List<int> p3)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024sAE(p1, p2, p3: true);
		if (gDTribulationLevelInfo == null || p3 == null || p3.Count == 0)
		{
			return;
		}
		foreach (int item in p3)
		{
			if (!gDTribulationLevelInfo.LimitTreasureInfos.ContainsKey(item))
			{
				gDTribulationLevelInfo.LimitTreasureInfos.set_Item(item, false);
			}
		}
		_0024jSb._0024wHd();
	}

	public void _0024UAE(int p1, int p2, int p3)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024sAE(p1, p2, p3: true);
		if (gDTribulationLevelInfo != null)
		{
			bool value = false;
			if (!(!gDTribulationLevelInfo.LimitTreasureInfos.TryGetValue(p3, out value) | value))
			{
				gDTribulationLevelInfo.LimitTreasureInfos.set_Item(p3, true);
				_0024jSb._0024wHd();
			}
		}
	}

	public void _0024vAE(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && p2 > 0 && gDTribulationEntryInfo.BossBattleTotalScoreMax < p2)
		{
			gDTribulationEntryInfo.BossBattleTotalScoreMax = p2;
			_0024jSb._0024wHd();
		}
	}

	public void _0024VAE(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && p2 > 0 && p2 > gDTribulationEntryInfo.BossBattleGetCreditStage)
		{
			gDTribulationEntryInfo.BossBattleGetCreditStage = p2;
			_0024jSb._0024wHd();
		}
	}

	public void _0024wAE(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null && p2 > 0 && gDTribulationEntryInfo.LeaderCharId != p2)
		{
			gDTribulationEntryInfo.LeaderCharId = p2;
			_0024jSb._0024wHd();
		}
	}

	public int _0024WAE(int p1)
	{
		if (!_0024jSb.m_actInfos.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value.HisTurnCount;
	}

	public int _0024xAE(int p1, int p2)
	{
		if (p2 <= 0 || p2 == int.MaxValue)
		{
			return 0;
		}
		if (!_0024jSb.m_actInfos.TryGetValue(p1, out var value))
		{
			value = new GDTribulationChallengeActInfo();
			value.HisTurnCount = p2;
			_0024jSb.m_actInfos.set_Item(p1, value);
		}
		if (value.HisTurnCount <= 0)
		{
			value.HisTurnCount = p2;
		}
		else if (p2 < value.HisTurnCount)
		{
			value.HisTurnCount = p2;
		}
		_0024jSb._0024wHd();
		return value.HisTurnCount;
	}

	public GDTribulationChallengeActInfo _0024YAE(int p1, bool p2 = true)
	{
		if (!_0024jSb.m_actInfos.TryGetValue(p1, out var value) && p2)
		{
			value = new GDTribulationChallengeActInfo();
			_0024jSb.m_actInfos.set_Item(p1, value);
			_0024jSb._0024wHd();
		}
		return value;
	}

	public void _0024XAE(int p1, int p2)
	{
		_0024YAE(p1).RewardGet = p2;
		_0024jSb._0024wHd();
	}

	public void _0024yAE(int p1)
	{
		_0024YAE(p1).PassOne = true;
		_0024jSb._0024wHd();
	}

	public void _0024zAE(int p1, int p2)
	{
		GDTribulationLevelInfo gDTribulationLevelInfo = _0024sAE(p1, p2);
		if (gDTribulationLevelInfo != null && gDTribulationLevelInfo.BattleRecordInfos != null && gDTribulationLevelInfo.BattleRecordInfos.Count != 0 && p1 == 1)
		{
			for (int i = 1; i <= gDTribulationLevelInfo.BattleRecordInfos.Count; i++)
			{
				gDTribulationLevelInfo.BattleRecordInfos.get_Item(i - 1).Difficulty = i;
			}
			_0024jSb._0024wHd();
		}
	}

	public void _0024ZAE(int p1)
	{
		_0024jSb.m_entryInfos.Remove(p1);
		_0024jSb._0024wHd();
	}

	public void _0024abE(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo == null)
		{
			return;
		}
		if (p2 > 0)
		{
			gDTribulationEntryInfo.FaBaoPointTotal += p2;
		}
		else
		{
			gDTribulationEntryInfo.FaBaoPointTotal += p2;
			if (gDTribulationEntryInfo.FaBaoPointTotal < 0)
			{
				gDTribulationEntryInfo.FaBaoPointTotal = 0;
			}
			gDTribulationEntryInfo.FaBaoPointUsed += p2;
			if (gDTribulationEntryInfo.FaBaoPointUsed < 0)
			{
				gDTribulationEntryInfo.FaBaoPointUsed = 0;
			}
		}
		_0024jSb._0024wHd();
	}

	public void _0024AbE(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = _0024lAE(p1);
		if (gDTribulationEntryInfo != null)
		{
			gDTribulationEntryInfo.LevelInfos.Clear();
			_0024jSb._0024wHd();
		}
	}
}
