using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSelfBuildSect : GamePlayerCompSelfBuildSectBase, IGamePlayerCompSelfBuildSect, IGamePlayerCompSelfBuildSectBase, IGamePlayerComp, IGamePlayerSelfBuildSectBase, IGamePlayerSelfBuildSect
{
	private ISelfBuildSectDataContainer _0024Efb;

	private IGamePlayerCompBag _0024ffb;

	private IGamePlayerCompBattle _0024Ffb;

	public GamePlayerCompSelfBuildSect(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Efb = _0024NrB()._0024IRd() as ISelfBuildSectDataContainer;
		_0024ffb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024Ffb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		if (_0024Efb._0024IGE())
		{
			_0024JGc();
		}
		if (_0024Efb._0024agD())
		{
			_0024pbD(_0024Efb._0024GhE(), _0024Efb._0024hhE(), _0024Efb._0024HhE());
		}
		return true;
	}

	public bool _0024GbD(int p1, out int p2, out int p3, out int p4)
	{
		p2 = 0;
		p3 = 0;
		p4 = 0;
		SBSectCharacterInfo sBSectCharacterInfo = _0024Efb._0024bhE(p1);
		if (sBSectCharacterInfo == null)
		{
			return false;
		}
		p2 = sBSectCharacterInfo._0024PLb();
		long[] soulStoneInstanceIds = sBSectCharacterInfo.SoulStoneInstanceIds;
		for (int i = 0; i < soulStoneInstanceIds.Length; i++)
		{
			if (soulStoneInstanceIds[i] > 0)
			{
				p3++;
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in sBSectCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value > 0)
			{
				p4++;
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (p2 < configDataConfigableConstInt || p3 < sBSectCharacterInfo.SoulStoneInstanceIds.Length || p4 < sBSectCharacterInfo.EquipInfos.Count)
		{
			return true;
		}
		return false;
	}

	public int _0024hbD(long p1)
	{
		return _0024mGc(p1);
	}

	public int _0024HbD(long p1)
	{
		return _0024KGc(p1);
	}

	public int _0024ibD()
	{
		return _0024DGc();
	}

	public void _0024IbD(bool p1, List<SBSectCharacterInfo> p2)
	{
		m_sbsectActorCache.Clear();
		if (!_0024Efb._0024IGE() & p1)
		{
			_0024Efb._0024jGE();
			foreach (SBSectCharacterInfo item in p2)
			{
				_0024Efb._0024AhE(item);
			}
			_0024JGc();
			_0024tgc();
		}
		else if (_0024Efb._0024IGE())
		{
			_0024Tgc();
		}
	}

	public void _0024jbD()
	{
		m_sbsectActorCache.Clear();
	}

	public void _0024JbD()
	{
		m_sbsectActorCache.Clear();
	}

	public void _0024kbD(int p1)
	{
		_0024ugc(p1);
	}

	public void _0024KbD(int p1)
	{
		_0024vgc(p1);
	}

	public void _0024lbD(Dictionary<int, int> p1)
	{
		_0024wgc(p1);
	}

	public void _0024LbD(int p1, int p2)
	{
		_0024Wgc(p1, p2);
	}

	public void _0024mbD(int p1, int p2, bool p3, bool p4)
	{
		if (_0024GEe(p1) != null)
		{
			_0024Xgc(p1, p2, p3, out var _);
		}
	}

	public void _0024MbD(int p1, int p2, bool p3, bool p4)
	{
		if (_0024GEe(p1) != null)
		{
			_0024ygc(p1, p2, p3, out var _);
		}
	}

	public void _0024nbD(int p1, long p2)
	{
		if (_0024GEe(p1) != null && _0024NEe(p1, p2, out var p3))
		{
			_0024Ygc(p1, p2, out p3);
		}
	}

	public void _0024NbD(int p1, CharacterEquipType p2)
	{
		if (_0024GEe(p1) != null && _0024oEe(p1, p2, out var _))
		{
			_0024zgc(p1, p2);
		}
	}

	public void _0024obD(int p1, long p2, int p3)
	{
		if (_0024GEe(p1) != null && _0024OEe(p1, p2, p3, out var p4))
		{
			_0024AGc(p1, p2, p3, out p4);
		}
	}

	public void _0024ObD(int p1, long p2)
	{
		if (_0024GEe(p1) != null && _0024pEe(p1, p2, out var p3))
		{
			_0024bGc(p1, p2, out p3);
		}
	}

	public void _0024pbD(int p1, SBSectSeasonStage p2, int p3)
	{
		_0024OrB("[SBSect] OnSelfBuildSectServerSeasonChange userId:{0} season:{1} force:{2}", m_compBasicCtxBase._0024qkD(), p1, p3);
		_0024Efb._0024ehE(p1, p2);
		_0024pHc();
		_0024qHc(p3);
		_0024oHc();
		_0024OHc();
	}

	public void _0024PbD(int p1, SBSectSeasonStage p2, int p3)
	{
		_0024PHc(p1, p3);
	}

	public void _0024qbD(int p1, SBSectSeasonStage p2)
	{
		_0024Efb._0024ghE(p1, p2);
	}

	public void _0024QbD(int p1)
	{
		_0024qHc(p1);
	}

	public void _0024rbD(ulong p1, SBSectDefenceInfo p2, SBSectDefencePlayerSummaryInfo p3, DateTime p4, int p5)
	{
		_0024OrB("[SBSect] OnSelfBuildSectBattleMatch instanceId:{0}", p1);
		_0024Efb._0024FHE(p1, p2, p3, p4, p5, 0uL);
	}

	public void _0024RbD(ulong p1, bool p2)
	{
		_0024CGc(p1, p2);
		if (p2)
		{
			_0024Jhc();
		}
	}

	public void _0024sbD(ulong p1, SBSectDefenceInfo p2, SBSectDefencePlayerSummaryInfo p3, DateTime p4, int p5, ulong p6)
	{
		_0024OrB("[SBSect] OnSelfBuildSectBattleRevenge instanceId:{0}", p1);
		_0024Efb._0024FHE(p1, p2, p3, p4, p5, p6);
	}

	public void _0024SbD(int p1, List<BagItem> p2)
	{
		_0024ffb._0024Rud(p2, GameFunctionType.GameFunctionType_SelfBuildSect);
		_0024Efb._0024VhE(p1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024tbD()
	{
		foreach (KeyValuePair<ulong, SBSectChallengeReportInfo> item in _0024pMe())
		{
			yield return item.Value;
		}
	}

	public void _0024TbD()
	{
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.Status == SBSectChallengeStatus.Challenging)
		{
			_0024ZGc(SetChallengeEndType.SyncFromSystem);
		}
	}

	public IEnumerable<SBSectCityInfo> _0024ubD()
	{
		return _0024Efb._0024ZFD();
	}

	public bool _0024UbD()
	{
		return _0024Efb._0024yhE();
	}

	public void _0024vbD(List<BagItem> p1)
	{
		_0024ffb._0024Rud(p1);
		_0024OGc();
	}

	public SBSectDefenceInfo _0024VbD()
	{
		return _0024Efb._0024AHE();
	}

	public void _0024wbD(SBSectCityDefenceSimpleInfo p1)
	{
		_0024pGc(p1);
	}

	public void _0024WbD(int p1, int p2)
	{
		_0024PGc(p1);
		_0024Ffb._0024MKd(p2);
	}

	public void _0024xbD(int p1, SBSectAttackCityBattleResult p2, BattleRecord p3, out List<int> p4)
	{
		bool p5 = false;
		bool flag = false;
		if (p2 != null)
		{
			p5 = p2.IsWin;
			flag = p2.IsTimeout;
			if (p2.Rewards != null)
			{
				_0024ffb._0024Rud(p2.Rewards);
			}
		}
		List<int> p6 = null;
		List<int> p7 = null;
		List<int> list = null;
		BattleStatisticsInfo p8 = null;
		BattleResultStatInfo battleResultStatInfo = _0024Ffb._0024QUd();
		if (battleResultStatInfo != null)
		{
			p6 = battleResultStatInfo.m_completedAchievementIds;
			p7 = battleResultStatInfo.m_deadAttackerCharIds;
			list = battleResultStatInfo.m_attackerKillEnemyList;
			p8 = battleResultStatInfo._0024Sfb();
		}
		int item = _0024Bhc(p5);
		_0024chc(p1, list, out var p9, out var p10);
		p4 = new List<int> { item, p9, p10 };
		_0024qGc(p1, p2, p6, p7, p3, p8, list);
		if (flag && _0024ife() != null)
		{
			_0024ZGc(SetChallengeEndType.Timeout);
		}
	}

	public void _0024XbD()
	{
		_0024ZGc(SetChallengeEndType.Quit);
	}

	public void _0024ybD(bool p1)
	{
		if (p1)
		{
			_0024ZGc(SetChallengeEndType.Timeout);
		}
	}

	public bool _0024YbD(out FormationPlayerInfo p1, out List<PlayerTeamBattleFormationInfo.Item> p2)
	{
		p1 = null;
		p2 = null;
		SBSectChallengeInfo sBSectChallengeInfo = _0024ife();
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
		p1 = new FormationPlayerInfo
		{
			UserId = playerInfo.UserId,
			Level = 1
		};
		SBSectDefencePlayerSummaryInfo defenderSummaryInfo = sBSectChallengeInfo.DefenderSummaryInfo;
		if (defenderSummaryInfo != null)
		{
			p1.Name = defenderSummaryInfo.Name;
			p1.Level = defenderSummaryInfo.Level;
			p1.HeadIcon = defenderSummaryInfo.HeadIcon;
			p1.EquipTitleId = defenderSummaryInfo.EquipTitleId;
			p1.BattleShowIcon = defenderSummaryInfo.BattleShowIcon;
		}
		int p3 = m_compBattleBase._0024KKd(1);
		p2 = _0024Ghc(p3);
		return true;
	}

	public void _0024zbD(List<SBSectChallengeReportInfo> p1)
	{
		m_reports.Clear();
		foreach (SBSectChallengeReportInfo item in p1)
		{
			m_reports.set_Item(item.Id, item);
		}
	}

	public bool _0024ZbD()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024Efb._0024lhE();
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

	public DateTime _0024aBD()
	{
		return _0024Efb._0024lhE()?.LastReportUpdateTime ?? DateTime.MinValue;
	}

	public void _0024ABD(int p1, int p2)
	{
		_0024rGc(p1);
		_0024Ffb._0024MKd(p2);
	}

	public void _0024bBD(int p1)
	{
		_0024RGc(p1);
	}

	public bool _0024BBD(out FormationPlayerInfo p1, out List<PlayerTeamBattleFormationInfo.Item> p2)
	{
		p1 = null;
		p2 = null;
		SBSectDefenceInfo sBSectDefenceInfo = _0024Efb._0024AHE();
		if (sBSectDefenceInfo == null)
		{
			return false;
		}
		SBSectDefencePlayerInfo playerInfo = sBSectDefenceInfo.PlayerInfo;
		if (playerInfo == null)
		{
			return false;
		}
		p1 = new FormationPlayerInfo
		{
			UserId = playerInfo.UserId
		};
		int p3 = m_compBattleBase._0024KKd(1);
		p2 = _0024hhc(p3);
		return true;
	}

	protected override void _0024cBD(int p1, bool p2, bool p3, int p4, int p5, int p6, ulong p7, List<int> p8, List<int> p9, List<BagItem> p10)
	{
		base._0024cBD(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10);
		if (_0024Ahc())
		{
			_0024ZGc(SetChallengeEndType.BattleFinish, p3);
		}
	}

	public void _0024CBD(long p1, List<ItemInfo> p2, int p3)
	{
		if (p2 != null)
		{
			_0024ffb._0024RiD(p2, GameFunctionType.GameFunctionType_None);
		}
		_0024Rhc(p1, p3);
	}

	public void _0024dBD(long p1, List<int> p2, int p3, SBSectHuanShouCrystalTermInfo p4)
	{
		SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024yee(p1);
		if (sBSectHuanShouCrystalInstance != null)
		{
			ConfigDataSBSectHuanShouCrystalEvolutionInfo evolutionDataByEvolveTimes = sBSectHuanShouCrystalInstance._0024Une().GetEvolutionDataByEvolveTimes(p3);
			if (evolutionDataByEvolveTimes != null)
			{
				m_compBagBase._0024RiD(evolutionDataByEvolveTimes.NeedItem, GameFunctionType.GameFunctionType_None);
			}
			_0024shc(p1, p3, p2, p4);
		}
	}

	public void _0024DBD(long p1, int p2, SBSectHuanShouCrystalTermInfo p3)
	{
		ConfigDataSBSectHuanShouCrystalTermSlotInfo configDataSBSectHuanShouCrystalTermSlotInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(p2);
		if (configDataSBSectHuanShouCrystalTermSlotInfo != null)
		{
			m_compBagBase._0024RiD(configDataSBSectHuanShouCrystalTermSlotInfo.ReforgeCost, GameFunctionType.GameFunctionType_None);
		}
		_0024Shc(p1, p2, p3);
	}

	public void _0024eBD(long p1, bool p2)
	{
		_0024thc(p1, p2);
	}

	public void _0024EBD(int p1, int p2, long p3)
	{
		_0024Uhc(p1, p2, p3);
	}

	public void _0024fBD(int p1, int p2)
	{
		_0024vhc(p1, p2);
	}

	public void _0024FBD(int p1, int p2)
	{
		_0024Efb._0024rHE(p1, p2);
		_0024qhc(p1);
	}

	public void _0024gBD(int p1, string p2)
	{
		_0024Efb._0024QHE(p1, p2);
	}

	public void _0024GBD(int p1)
	{
		_0024Efb._0024SHE(p1);
		_0024qhc(p1);
	}

	public void _0024hBD(int p1, int p2)
	{
		_0024Efb._0024OHE(p1, p2);
		_0024Phc(p1);
	}

	public void _0024HBD(int p1, string p2)
	{
		_0024Efb._0024oHE(p1, p2);
	}

	public void _0024iBD(int p1, int p2)
	{
		_0024Vhc(p1, p2);
	}

	public void _0024IBD(int p1)
	{
		_0024Efb._0024qHE(p1);
		_0024Phc(p1);
	}

	public void _0024jBD(int p1)
	{
		_0024Thc(p1);
	}

	public void _0024JBD(List<long> p1)
	{
		foreach (long item in p1)
		{
			_0024uhc(item);
		}
	}

	public void _0024kBD(List<KeyValuePair<int, int>> p1)
	{
		_0024whc(p1);
	}

	public void _0024KBD(Dictionary<int, DateTime> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (KeyValuePair<int, DateTime> item in p1)
		{
			_0024Efb._0024xHE(item.Key, item.Value);
		}
	}

	public void _0024lBD(int p1)
	{
		_0024Efb._0024yHE(_0024Efb._0024YHE() - 1);
	}

	public int _0024LBD(int p1)
	{
		if (!_0024fEe(p1))
		{
			return 0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouResourceProduceSeconds);
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(p1);
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		DateTime dateTime2 = _0024Efb._0024XHE(p1);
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

	public bool _0024mBD(int p1)
	{
		if (!_0024fEe(p1))
		{
			return false;
		}
		ConfigDataSBSectHuanShouResourcePointInfo configDataSBSectHuanShouResourcePointInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointInfo(p1);
		if (_0024mee(p1) >= configDataSBSectHuanShouResourcePointInfo.MaxStoreAmount)
		{
			return true;
		}
		return false;
	}

	public void _0024MBD(int p1)
	{
		_0024Efb._0024zHE(p1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024nBD()
	{
		int p = _0024Efb._0024ZHE();
		PlayerTeamBattleFormationInfo.HuanShouItem huanShouItem = _0024NBD(p);
		if (huanShouItem != null)
		{
			return huanShouItem;
		}
		for (p = 0; p < m_prefabInstanceSlots.Count; p++)
		{
			huanShouItem = _0024NBD(p);
			if (huanShouItem != null)
			{
				_0024MBD(p);
				return huanShouItem;
			}
		}
		return null;
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024NBD(int p1)
	{
		if (_0024Whc(p1))
		{
			SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance = m_prefabInstanceSlots.get_Item(p1);
			if (sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024Mic())
			{
				return new PlayerTeamBattleFormationInfo.HuanShouItem
				{
					m_prefabIndex = p1,
					m_huanShouInstanceInfo = sBSectHuanShouPrefabInstance._0024Kic()
				};
			}
		}
		return null;
	}

	public int _0024oBD()
	{
		return _0024nBD()?.m_prefabIndex ?? (-1);
	}

	public List<SBSectHuanShouCrystalInstance> _0024OBD()
	{
		IEnumerable<BagItem> enumerable = _0024ffb._0024miD<BagItem>(ItemType.ItemType_HuanShouCrystal);
		List<SBSectHuanShouCrystalInstance> list = new List<SBSectHuanShouCrystalInstance>();
		foreach (BagItem item in enumerable)
		{
			SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance = _0024UMe(item.InstanceId);
			if (sBSectHuanShouCrystalInstance != null)
			{
				list.Add(sBSectHuanShouCrystalInstance);
			}
		}
		return list;
	}
}
