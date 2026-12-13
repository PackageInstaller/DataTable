using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSelfBuildSect : GamePlayerCompSelfBuildSectBase, IGamePlayerCompSelfBuildSect, IGamePlayerCompSelfBuildSectBase, IGamePlayerComp, IGamePlayerSelfBuildSectBase, IGamePlayerSelfBuildSect
{
	private ISelfBuildSectDataContainer _0024KCb;

	private IGamePlayerCompBag _0024lCb;

	private IGamePlayerCompBattle _0024LCb;

	public GamePlayerCompSelfBuildSect(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024KCb = _0024kPB()._0024Dmd() as ISelfBuildSectDataContainer;
		_0024lCb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024LCb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		if (_0024KCb._0024JYe())
		{
			_0024wdc();
		}
		if (_0024KCb._0024AaD())
		{
			_0024dVd(_0024KCb._0024Hze(), _0024KCb._0024ize(), _0024KCb._0024Ize());
		}
		return true;
	}

	public bool _0024Uvd(int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		SBSectCharacterInfo sBSectCharacterInfo = _0024KCb._0024cze(_1);
		if (sBSectCharacterInfo == null)
		{
			return false;
		}
		_1 = sBSectCharacterInfo._0024glb();
		long[] soulStoneInstanceIds = sBSectCharacterInfo.SoulStoneInstanceIds;
		for (int i = 0; i < soulStoneInstanceIds.Length; i++)
		{
			if (soulStoneInstanceIds[i] > 0)
			{
				_1++;
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in sBSectCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value > 0)
			{
				_1++;
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (_1 < configDataConfigableConstInt || _1 < sBSectCharacterInfo.SoulStoneInstanceIds.Length || _1 < sBSectCharacterInfo.EquipInfos.Count)
		{
			return true;
		}
		return false;
	}

	public int _0024vvd(long _1)
	{
		return _0024Ydc(_1);
	}

	public int _0024Vvd(long _1)
	{
		return _0024xdc(_1);
	}

	public int _0024wvd()
	{
		return _0024qdc();
	}

	public void _0024Wvd(bool _1, List<SBSectCharacterInfo> _1)
	{
		m_sbsectActorCache.Clear();
		if (!_0024KCb._0024JYe() & _1)
		{
			_0024KCb._0024kYe();
			foreach (SBSectCharacterInfo item in _1)
			{
				_0024KCb._0024Bze(item);
			}
			_0024wdc();
			_0024Fdc();
		}
		else if (_0024KCb._0024JYe())
		{
			_0024gdc();
		}
	}

	public void _0024xvd()
	{
		m_sbsectActorCache.Clear();
	}

	public void _0024Xvd()
	{
		m_sbsectActorCache.Clear();
	}

	public void _0024yvd(int _1)
	{
		_0024Gdc(_1);
	}

	public void _0024Yvd(int _1)
	{
		_0024Hdc(_1);
	}

	public void _0024zvd(Dictionary<int, int> _1)
	{
		_0024Idc(_1);
	}

	public void _0024Zvd(int _1, int _1)
	{
		_0024jdc(_1, _1);
	}

	public void _0024aVd(int _1, int _1, bool _1, bool _1)
	{
		if (_0024ayD(_1) != null)
		{
			_0024kdc(_1, _1, _1, out var _);
		}
	}

	public void _0024AVd(int _1, int _1, bool _1, bool _1)
	{
		if (_0024ayD(_1) != null)
		{
			_0024Kdc(_1, _1, _1, out var _);
		}
	}

	public void _0024bVd(int _1, long _1)
	{
		if (_0024ayD(_1) != null && _0024hyD(_1, _1, out var _2))
		{
			_0024ldc(_1, _1, out _2);
		}
	}

	public void _0024BVd(int _1, CharacterEquipType _1)
	{
		if (_0024ayD(_1) != null && _0024HyD(_1, _1, out var _))
		{
			_0024Ldc(_1, _1);
		}
	}

	public void _0024cVd(int _1, long _1, int _1)
	{
		if (_0024ayD(_1) != null && _0024iyD(_1, _1, _1, out var _2))
		{
			_0024ndc(_1, _1, _1, out _2);
		}
	}

	public void _0024CVd(int _1, long _1)
	{
		if (_0024ayD(_1) != null && _0024IyD(_1, _1, out var _2))
		{
			_0024Ndc(_1, _1, out _2);
		}
	}

	public void _0024dVd(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024lPB("[SBSect] OnSelfBuildSectServerSeasonChange userId:{0} season:{1} force:{2}", m_compBasicCtxBase._0024PeD(), _1, _1);
		_0024KCb._0024fze(_1, _1);
		_0024BEc();
		_0024CEc(_1);
		_0024AEc();
		_0024bEc();
	}

	public void _0024DVd(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024cEc(_1, _1);
	}

	public void _0024eVd(int _1, SBSectSeasonStage _1)
	{
		_0024KCb._0024hze(_1, _1);
	}

	public void _0024EVd(int _1)
	{
		_0024CEc(_1);
	}

	public void _0024fVd(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1)
	{
		_0024lPB("[SBSect] OnSelfBuildSectBattleMatch instanceId:{0}", _1);
		_0024KCb._0024GZe(_1, _1, _1, _1, _1, 0uL);
	}

	public void _0024FVd(ulong _1, bool _1)
	{
		_0024pdc(_1, _1);
		if (_1)
		{
			_0024wDc();
		}
	}

	public void _0024gVd(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1)
	{
		_0024lPB("[SBSect] OnSelfBuildSectBattleRevenge instanceId:{0}", _1);
		_0024KCb._0024GZe(_1, _1, _1, _1, _1, _1);
	}

	public void _0024GVd(int _1, List<BagItem> _1)
	{
		_0024lCb._0024LOd(_1, GameFunctionType.GameFunctionType_SelfBuildSect);
		_0024KCb._0024Wze(_1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024hVd()
	{
		foreach (KeyValuePair<ulong, SBSectChallengeReportInfo> item in _0024ofe())
		{
			yield return item.Value;
		}
	}

	public void _0024HVd()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.Status == SBSectChallengeStatus.Challenging)
		{
			_0024mDc(SetChallengeEndType.SyncFromSystem);
		}
	}

	public IEnumerable<SBSectCityInfo> _0024iVd()
	{
		return _0024KCb._0024aaD();
	}

	public bool _0024IVd()
	{
		return _0024KCb._0024zze();
	}

	public void _0024jVd(List<BagItem> _1)
	{
		_0024lCb._0024LOd(_1);
		_0024bDc();
	}

	public SBSectDefenceInfo _0024JVd()
	{
		return _0024KCb._0024BZe();
	}

	public void _0024kVd(SBSectCityDefenceSimpleInfo _1)
	{
		_0024BDc(_1);
	}

	public void _0024KVd(int _1, int _1)
	{
		_0024cDc(_1);
		_0024LCb._0024Ifd(_1);
	}

	public void _0024lVd(int _1, SBSectAttackCityBattleResult _1, BattleRecord _1, out List<int> _1)
	{
		bool flag = false;
		bool flag2 = false;
		if (_1 != null)
		{
			flag = _1.IsWin;
			flag2 = _1.IsTimeout;
			if (_1.Rewards != null)
			{
				_0024lCb._0024LOd(_1.Rewards);
			}
		}
		List<int> list = null;
		List<int> list2 = null;
		List<int> list3 = null;
		BattleStatisticsInfo battleStatisticsInfo = null;
		BattleResultStatInfo battleResultStatInfo = _0024LCb._0024Kpd();
		if (battleResultStatInfo != null)
		{
			list = battleResultStatInfo.m_completedAchievementIds;
			list2 = battleResultStatInfo.m_deadAttackerCharIds;
			list3 = battleResultStatInfo.m_attackerKillEnemyList;
			battleStatisticsInfo = battleResultStatInfo._0024lEb();
		}
		int item = _0024oDc(flag);
		_0024ODc(_1, list3, out var _2, out var _3);
		_1 = new List<int> { item, _2, _3 };
		_0024CDc(_1, _1, list, list2, _1, battleStatisticsInfo, list3);
		if (flag2 && _0024BYD() != null)
		{
			_0024mDc(SetChallengeEndType.Timeout);
		}
	}

	public void _0024LVd()
	{
		_0024mDc(SetChallengeEndType.Quit);
	}

	public void _0024mVd(bool _1)
	{
		if (_1)
		{
			_0024mDc(SetChallengeEndType.Timeout);
		}
	}

	public bool _0024MVd(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		_1 = null;
		_1 = null;
		SBSectChallengeInfo sBSectChallengeInfo = _0024BYD();
		if (sBSectChallengeInfo == null)
		{
			return false;
		}
		if (sBSectChallengeInfo.DefenderInfo == null)
		{
			return false;
		}
		SBSectDefencePlayerInfo playerInfo = sBSectChallengeInfo.DefenderInfo.PlayerInfo;
		if (playerInfo == null)
		{
			return false;
		}
		_1 = new FormationPlayerInfo
		{
			UserId = playerInfo.UserId,
			Level = 1
		};
		SBSectDefencePlayerSummaryInfo defenderSummaryInfo = sBSectChallengeInfo.DefenderSummaryInfo;
		if (defenderSummaryInfo != null)
		{
			_1.Name = defenderSummaryInfo.Name;
			_1.Level = defenderSummaryInfo.Level;
			_1.HeadIcon = defenderSummaryInfo.HeadIcon;
			_1.EquipTitleId = defenderSummaryInfo.EquipTitleId;
			_1.BattleShowIcon = defenderSummaryInfo.BattleShowIcon;
		}
		int num = m_compBattleBase._0024Gfd(1);
		_1 = _0024tDc(num);
		return true;
	}

	public void _0024nVd(List<SBSectChallengeReportInfo> _1)
	{
		m_reports.Clear();
		foreach (SBSectChallengeReportInfo item in _1)
		{
			m_reports.set_Item(item.Id, item);
		}
	}

	public bool _0024NVd()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024KCb._0024mze();
		if (sBSectSeasonInfo == null)
		{
			return false;
		}
		if (sBSectSeasonInfo.ReportIds.Count != m_reports.Count)
		{
			return true;
		}
		foreach (ulong reportId in sBSectSeasonInfo.ReportIds)
		{
			if (!m_reports.ContainsKey(reportId))
			{
				return true;
			}
		}
		return false;
	}

	public DateTime _0024oVd()
	{
		return _0024KCb._0024mze()?.LastReportUpdateTime ?? DateTime.MinValue;
	}

	public void _0024OVd(int _1, int _1)
	{
		_0024DDc(_1);
		_0024LCb._0024Ifd(_1);
	}

	public void _0024pVd(int _1)
	{
		_0024eDc(_1);
	}

	public bool _0024PVd(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		_1 = null;
		_1 = null;
		SBSectDefenceInfo sBSectDefenceInfo = _0024KCb._0024BZe();
		if (sBSectDefenceInfo == null)
		{
			return false;
		}
		SBSectDefencePlayerInfo playerInfo = sBSectDefenceInfo.PlayerInfo;
		if (playerInfo == null)
		{
			return false;
		}
		_1 = new FormationPlayerInfo
		{
			UserId = playerInfo.UserId
		};
		int num = m_compBattleBase._0024Gfd(1);
		_1 = _0024TDc(num);
		return true;
	}

	protected override void _0024qVd(int _1, bool _1, bool _1, int _1, int _1, int _1, ulong _1, List<int> _1, List<int> _1, List<BagItem> _1)
	{
		base._0024qVd(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		if (_0024nDc())
		{
			_0024mDc(SetChallengeEndType.BattleFinish, _1);
		}
	}

	public void _0024QVd(long _1, List<ItemInfo> _1, int _1)
	{
		if (_1 != null)
		{
			_0024lCb._0024rcD(_1, GameFunctionType.GameFunctionType_None);
		}
		_0024eec(_1, _1);
	}

	public void _0024rVd(long _1, List<int> _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024RXD(_1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024TFe().GetEvolutionDataByEvolveTimes(_1);
			if (evolutionDataByEvolveTimes != null)
			{
				m_compBagBase._0024rcD(evolutionDataByEvolveTimes.NeedItem, GameFunctionType.GameFunctionType_None);
			}
			_0024Eec(_1, _1, _1, _1);
		}
	}

	public void _0024RVd(long _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		ConfigDataSBSectHuanShouCrystalTermSlotInfo configDataSBSectHuanShouCrystalTermSlotInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(_1);
		if (configDataSBSectHuanShouCrystalTermSlotInfo != null)
		{
			m_compBagBase._0024rcD(configDataSBSectHuanShouCrystalTermSlotInfo.ReforgeCost, GameFunctionType.GameFunctionType_None);
		}
		_0024fec(_1, _1, _1);
	}

	public void _0024sVd(long _1, bool _1)
	{
		_0024Fec(_1, _1);
	}

	public void _0024SVd(int _1, int _1, long _1)
	{
		_0024hec(_1, _1, _1);
	}

	public void _0024tVd(int _1, int _1)
	{
		_0024Hec(_1, _1);
	}

	public void _0024TVd(int _1, int _1)
	{
		_0024KCb._0024sZe(_1, _1);
		_0024Cec(_1);
	}

	public void _0024uVd(int _1, string _1)
	{
		_0024KCb._0024RZe(_1, _1);
	}

	public void _0024UVd(int _1)
	{
		_0024KCb._0024TZe(_1);
		_0024Cec(_1);
	}

	public void _0024vVd(int _1, int _1)
	{
		_0024KCb._0024PZe(_1, _1);
		_0024cec(_1);
	}

	public void _0024VVd(int _1, string _1)
	{
		_0024KCb._0024pZe(_1, _1);
	}

	public void _0024wVd(int _1, int _1)
	{
		_0024iec(_1, _1);
	}

	public void _0024WVd(int _1)
	{
		_0024KCb._0024rZe(_1);
		_0024cec(_1);
	}

	public void _0024xVd(int _1)
	{
		_0024gec(_1);
	}

	public void _0024XVd(List<long> _1)
	{
		foreach (long item in _1)
		{
			_0024Gec(item);
		}
	}

	public void _0024yVd(List<KeyValuePair<int, int>> _1)
	{
		_0024Iec(_1);
	}

	public void _0024YVd(Dictionary<int, DateTime> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<int, DateTime> item in _1)
		{
			_0024KCb._0024yZe(item.Key, item.Value);
		}
	}

	public void _0024zVd(int _1)
	{
		_0024KCb._0024zZe(_0024KCb._0024ZZe() - 1);
	}

	public int _0024ZVd(int _1)
	{
		if (!_0024YXD(_1))
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds);
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		DateTime dateTime2 = _0024KCb._0024YZe(_1);
		if (dateTime2 == DateTime.MinValue)
		{
			return 0;
		}
		double totalSeconds = (dateTime - dateTime2).TotalSeconds;
		double num = configDataConfigableConstInt * configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount;
		if (totalSeconds >= num)
		{
			return 0;
		}
		return (int)(totalSeconds / (double)configDataConfigableConstInt) * configDataConfigableConstInt + configDataConfigableConstInt - (int)totalSeconds;
	}

	public bool _0024awd(int _1)
	{
		if (!_0024YXD(_1))
		{
			return false;
		}
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		if (_0024FXD(_1) >= configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount)
		{
			return true;
		}
		return false;
	}

	public void _0024Awd(int _1)
	{
		_0024KCb._0024aaE(_1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024bwd()
	{
		int num = _0024KCb._0024AaE();
		PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem = _0024Bwd(num);
		if (huanShouItem != null)
		{
			return huanShouItem;
		}
		for (num = 0; num < m_prefabInstanceSlots.Count; num++)
		{
			huanShouItem = _0024Bwd(num);
			if (huanShouItem != null)
			{
				_0024Awd(num);
				return huanShouItem;
			}
		}
		return null;
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024Bwd(int _1)
	{
		if (_0024jec(_1))
		{
			SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(_1);
			if (sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024zEc())
			{
				return new PlayerTeamBattleFormationInfo.HuanShouItem
				{
					m_prefabIndex = _1,
					m_huanShouInstanceInfo = sBSectHuanShouPrefabInstance._0024xEc()
				};
			}
		}
		return null;
	}

	public int _0024cwd()
	{
		return _0024bwd()?.m_prefabIndex ?? (-1);
	}

	public List<SBSectHuanShouCrystalInstance> _0024Cwd()
	{
		IEnumerable<BagItem> enumerable = _0024lCb._0024LcD<BagItem>(ItemType.ItemType_HuanShouCrystal);
		List<SBSectHuanShouCrystalInstance> list = new List<SBSectHuanShouCrystalInstance>();
		foreach (BagItem item in enumerable)
		{
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Tfe(item.InstanceId);
			if (sBSectHuanShouCrystalInstance != null)
			{
				list.Add(sBSectHuanShouCrystalInstance);
			}
		}
		return list;
	}
}
