using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSelfBuildSect : GamePlayerCompSelfBuildSectBase, IGamePlayerCompSelfBuildSect, IGamePlayerCompSelfBuildSectBase, IGamePlayerComp, IGamePlayerSelfBuildSectBase, IGamePlayerSelfBuildSect
{
	private ISelfBuildSectDataContainer _0024hEb;

	private IGamePlayerCompBag _0024HEb;

	private IGamePlayerCompBattle _0024iEb;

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
		_0024hEb = _0024fQB()._0024GQd() as ISelfBuildSectDataContainer;
		_0024HEb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024iEb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		if (_0024hEb._0024sfE())
		{
			_0024VFc();
		}
		if (_0024hEb._0024yED())
		{
			_0024naD(_0024hEb._0024qFE(), _0024hEb._0024QFE(), _0024hEb._0024rFE());
		}
		return true;
	}

	public bool _0024EaD(int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		SBSectCharacterInfo sBSectCharacterInfo = _0024hEb._0024KFE(_1);
		if (sBSectCharacterInfo == null)
		{
			return false;
		}
		_1 = sBSectCharacterInfo._0024Jlb();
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

	public int _0024faD(long _1)
	{
		return _0024yFc(_1);
	}

	public int _0024FaD(long _1)
	{
		return _0024WFc(_1);
	}

	public int _0024gaD()
	{
		return _0024PFc();
	}

	public void _0024GaD(bool _1, List<SBSectCharacterInfo> _1)
	{
		m_sbsectActorCache.Clear();
		if (!_0024hEb._0024sfE() & _1)
		{
			_0024hEb._0024SfE();
			foreach (SBSectCharacterInfo item in _1)
			{
				_0024hEb._0024kFE(item);
			}
			_0024VFc();
			_0024fFc();
		}
		else if (_0024hEb._0024sfE())
		{
			_0024FFc();
		}
	}

	public void _0024haD()
	{
		m_sbsectActorCache.Clear();
	}

	public void _0024HaD()
	{
		m_sbsectActorCache.Clear();
	}

	public void _0024iaD(int _1)
	{
		_0024gFc(_1);
	}

	public void _0024IaD(int _1)
	{
		_0024hFc(_1);
	}

	public void _0024jaD(Dictionary<int, int> _1)
	{
		_0024iFc(_1);
	}

	public void _0024JaD(int _1, int _1)
	{
		_0024IFc(_1, _1);
	}

	public void _0024kaD(int _1, int _1, bool _1, bool _1)
	{
		if (_0024yde(_1) != null)
		{
			_0024JFc(_1, _1, _1, out var _);
		}
	}

	public void _0024KaD(int _1, int _1, bool _1, bool _1)
	{
		if (_0024yde(_1) != null)
		{
			_0024kFc(_1, _1, _1, out var _);
		}
	}

	public void _0024laD(int _1, long _1)
	{
		if (_0024yde(_1) != null && _0024fDe(_1, _1, out var _2))
		{
			_0024KFc(_1, _1, out _2);
		}
	}

	public void _0024LaD(int _1, CharacterEquipType _1)
	{
		if (_0024yde(_1) != null && _0024FDe(_1, _1, out var _))
		{
			_0024lFc(_1, _1);
		}
	}

	public void _0024maD(int _1, long _1, int _1)
	{
		if (_0024yde(_1) != null && _0024gDe(_1, _1, _1, out var _2))
		{
			_0024MFc(_1, _1, _1, out _2);
		}
	}

	public void _0024MaD(int _1, long _1)
	{
		if (_0024yde(_1) != null && _0024GDe(_1, _1, out var _2))
		{
			_0024nFc(_1, _1, out _2);
		}
	}

	public void _0024naD(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024gQB("[SBSect] OnSelfBuildSectServerSeasonChange userId:{0} season:{1} force:{2}", m_compBasicCtxBase._0024ojD(), _1, _1);
		_0024hEb._0024NFE(_1, _1);
		_0024bhc();
		_0024chc(_1);
		_0024ahc();
		_0024Ahc();
	}

	public void _0024NaD(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024Bhc(_1, _1);
	}

	public void _0024oaD(int _1, SBSectSeasonStage _1)
	{
		_0024hEb._0024PFE(_1, _1);
	}

	public void _0024OaD(int _1)
	{
		_0024chc(_1);
	}

	public void _0024paD(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1)
	{
		_0024gQB("[SBSect] OnSelfBuildSectBattleMatch instanceId:{0}", _1);
		_0024hEb._0024pgE(_1, _1, _1, _1, _1, 0uL);
	}

	public void _0024PaD(ulong _1, bool _1)
	{
		_0024OFc(_1, _1);
		if (_1)
		{
			_0024Vgc();
		}
	}

	public void _0024qaD(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1)
	{
		_0024gQB("[SBSect] OnSelfBuildSectBattleRevenge instanceId:{0}", _1);
		_0024hEb._0024pgE(_1, _1, _1, _1, _1, _1);
	}

	public void _0024QaD(int _1, List<BagItem> _1)
	{
		_0024HEb._0024Ptd(_1, GameFunctionType.GameFunctionType_SelfBuildSect);
		_0024hEb._0024fgE(_1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024raD()
	{
		foreach (KeyValuePair<ulong, SBSectChallengeReportInfo> item in _0024aLe())
		{
			yield return item.Value;
		}
	}

	public void _0024RaD()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.Status == SBSectChallengeStatus.Challenging)
		{
			_0024Lgc(SetChallengeEndType.SyncFromSystem);
		}
	}

	public IEnumerable<SBSectCityInfo> _0024saD()
	{
		return _0024hEb._0024XED();
	}

	public bool _0024SaD()
	{
		return _0024hEb._0024HgE();
	}

	public void _0024taD(List<BagItem> _1)
	{
		_0024HEb._0024Ptd(_1);
		_0024Agc();
	}

	public SBSectDefenceInfo _0024TaD()
	{
		return _0024hEb._0024kgE();
	}

	public void _0024uaD(SBSectCityDefenceSimpleInfo _1)
	{
		_0024bgc(_1);
	}

	public void _0024UaD(int _1, int _1)
	{
		_0024Bgc(_1);
		_0024iEb._0024KJd(_1);
	}

	public void _0024vaD(int _1, SBSectAttackCityBattleResult _1, BattleRecord _1, out List<int> _1)
	{
		bool flag = false;
		bool flag2 = false;
		if (_1 != null)
		{
			flag = _1.IsWin;
			flag2 = _1.IsTimeout;
			if (_1.Rewards != null)
			{
				_0024HEb._0024Ptd(_1.Rewards);
			}
		}
		List<int> list = null;
		List<int> list2 = null;
		List<int> list3 = null;
		BattleStatisticsInfo battleStatisticsInfo = null;
		BattleResultStatInfo battleResultStatInfo = _0024iEb._0024OTd();
		if (battleResultStatInfo != null)
		{
			list = battleResultStatInfo.m_completedAchievementIds;
			list2 = battleResultStatInfo.m_deadAttackerCharIds;
			list3 = battleResultStatInfo.m_attackerKillEnemyList;
			battleStatisticsInfo = battleResultStatInfo._0024MEb();
		}
		int item = _0024Ngc(flag);
		_0024ogc(_1, list3, out var _2, out var _3);
		_1 = new List<int> { item, _2, _3 };
		_0024cgc(_1, _1, list, list2, _1, battleStatisticsInfo, list3);
		if (flag2 && _0024ZDe() != null)
		{
			_0024Lgc(SetChallengeEndType.Timeout);
		}
	}

	public void _0024VaD()
	{
		_0024Lgc(SetChallengeEndType.Quit);
	}

	public void _0024waD(bool _1)
	{
		if (_1)
		{
			_0024Lgc(SetChallengeEndType.Timeout);
		}
	}

	public bool _0024WaD(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		_1 = null;
		_1 = null;
		SBSectChallengeInfo sBSectChallengeInfo = _0024ZDe();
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
		int num = m_compBattleBase._0024IJd(1);
		_1 = _0024Sgc(num);
		return true;
	}

	public void _0024xaD(List<SBSectChallengeReportInfo> _1)
	{
		m_reports.Clear();
		foreach (SBSectChallengeReportInfo item in _1)
		{
			m_reports.set_Item(item.Id, item);
		}
	}

	public bool _0024XaD()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024hEb._0024UFE();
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

	public DateTime _0024yaD()
	{
		return _0024hEb._0024UFE()?.LastReportUpdateTime ?? DateTime.MinValue;
	}

	public void _0024YaD(int _1, int _1)
	{
		_0024dgc(_1);
		_0024iEb._0024KJd(_1);
	}

	public void _0024zaD(int _1)
	{
		_0024Dgc(_1);
	}

	public bool _0024ZaD(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		_1 = null;
		_1 = null;
		SBSectDefenceInfo sBSectDefenceInfo = _0024hEb._0024kgE();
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
		int num = m_compBattleBase._0024IJd(1);
		_1 = _0024tgc(num);
		return true;
	}

	protected override void _0024aAD(int _1, bool _1, bool _1, int _1, int _1, int _1, ulong _1, List<int> _1, List<int> _1, List<BagItem> _1)
	{
		base._0024aAD(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		if (_0024Mgc())
		{
			_0024Lgc(SetChallengeEndType.BattleFinish, _1);
		}
	}

	public void _0024AAD(long _1, List<ItemInfo> _1, int _1)
	{
		if (_1 != null)
		{
			_0024HEb._0024PhD(_1, GameFunctionType.GameFunctionType_None);
		}
		_0024DGc(_1, _1);
	}

	public void _0024bAD(long _1, List<int> _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024Pde(_1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024Fme().GetEvolutionDataByEvolveTimes(_1);
			if (evolutionDataByEvolveTimes != null)
			{
				m_compBagBase._0024PhD(evolutionDataByEvolveTimes.NeedItem, GameFunctionType.GameFunctionType_None);
			}
			_0024eGc(_1, _1, _1, _1);
		}
	}

	public void _0024BAD(long _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		ConfigDataSBSectHuanShouCrystalTermSlotInfo configDataSBSectHuanShouCrystalTermSlotInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(_1);
		if (configDataSBSectHuanShouCrystalTermSlotInfo != null)
		{
			m_compBagBase._0024PhD(configDataSBSectHuanShouCrystalTermSlotInfo.ReforgeCost, GameFunctionType.GameFunctionType_None);
		}
		_0024EGc(_1, _1, _1);
	}

	public void _0024cAD(long _1, bool _1)
	{
		_0024fGc(_1, _1);
	}

	public void _0024CAD(int _1, int _1, long _1)
	{
		_0024GGc(_1, _1, _1);
	}

	public void _0024dAD(int _1, int _1)
	{
		_0024hGc(_1, _1);
	}

	public void _0024DAD(int _1, int _1)
	{
		_0024hEb._0024AGE(_1, _1);
		_0024cGc(_1);
	}

	public void _0024eAD(int _1, string _1)
	{
		_0024hEb._0024aGE(_1, _1);
	}

	public void _0024EAD(int _1)
	{
		_0024hEb._0024cGE(_1);
		_0024cGc(_1);
	}

	public void _0024fAD(int _1, int _1)
	{
		_0024hEb._0024ygE(_1, _1);
		_0024BGc(_1);
	}

	public void _0024FAD(int _1, string _1)
	{
		_0024hEb._0024XgE(_1, _1);
	}

	public void _0024gAD(int _1, int _1)
	{
		_0024HGc(_1, _1);
	}

	public void _0024GAD(int _1)
	{
		_0024hEb._0024ZgE(_1);
		_0024BGc(_1);
	}

	public void _0024hAD(int _1)
	{
		_0024FGc(_1);
	}

	public void _0024HAD(List<long> _1)
	{
		foreach (long item in _1)
		{
			_0024gGc(item);
		}
	}

	public void _0024iAD(List<KeyValuePair<int, int>> _1)
	{
		_0024iGc(_1);
	}

	public void _0024IAD(Dictionary<int, DateTime> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<int, DateTime> item in _1)
		{
			_0024hEb._0024GGE(item.Key, item.Value);
		}
	}

	public void _0024jAD(int _1)
	{
		_0024hEb._0024HGE(_0024hEb._0024iGE() - 1);
	}

	public int _0024JAD(int _1)
	{
		if (!_0024Wde(_1))
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds);
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		DateTime dateTime2 = _0024hEb._0024hGE(_1);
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

	public bool _0024kAD(int _1)
	{
		if (!_0024Wde(_1))
		{
			return false;
		}
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(_1);
		if (_0024Dde(_1) >= configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount)
		{
			return true;
		}
		return false;
	}

	public void _0024KAD(int _1)
	{
		_0024hEb._0024IGE(_1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024lAD()
	{
		int num = _0024hEb._0024jGE();
		PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem = _0024LAD(num);
		if (huanShouItem != null)
		{
			return huanShouItem;
		}
		for (num = 0; num < m_prefabInstanceSlots.Count; num++)
		{
			huanShouItem = _0024LAD(num);
			if (huanShouItem != null)
			{
				_0024KAD(num);
				return huanShouItem;
			}
		}
		return null;
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024LAD(int _1)
	{
		if (_0024IGc(_1))
		{
			SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(_1);
			if (sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024Yhc())
			{
				return new PlayerTeamBattleFormationInfo.HuanShouItem
				{
					m_prefabIndex = _1,
					m_huanShouInstanceInfo = sBSectHuanShouPrefabInstance._0024Whc()
				};
			}
		}
		return null;
	}

	public int _0024mAD()
	{
		return _0024lAD()?.m_prefabIndex ?? (-1);
	}

	public List<SBSectHuanShouCrystalInstance> _0024MAD()
	{
		IEnumerable<BagItem> enumerable = _0024HEb._0024khD<BagItem>(ItemType.ItemType_HuanShouCrystal);
		List<SBSectHuanShouCrystalInstance> list = new List<SBSectHuanShouCrystalInstance>();
		foreach (BagItem item in enumerable)
		{
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024FLe(item.InstanceId);
			if (sBSectHuanShouCrystalInstance != null)
			{
				list.Add(sBSectHuanShouCrystalInstance);
			}
		}
		return list;
	}
}
