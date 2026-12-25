using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class Battle4MajorBattleField : Battle4SinglePlayer
{
	private int _0024TV;

	private int _0024uV;

	private int _0024UV;

	private int _0024vV;

	private int _0024VV;

	private readonly List<BattleNpcInitInfo> _0024wV = new List<BattleNpcInitInfo>();

	private int _0024WV;

	private readonly HashSet<int> _0024xV = new HashSet<int>();

	private readonly HashSet<int> _0024XV = new HashSet<int>();

	public int CurrentSupply => _0024UV;

	public Battle4MajorBattleField(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	public Battle4MajorBattleField(BattleRecordExtraInfo p1, IPropertiesCalculaterPool p2 = null)
		: base(p2)
	{
		if (p1 is BattleRecordMajorBattleFieldExtraInfo battleRecordMajorBattleFieldExtraInfo)
		{
			_0024TV = battleRecordMajorBattleFieldExtraInfo.m_entryId;
			_0024uV = battleRecordMajorBattleFieldExtraInfo.m_initialSupply;
			_0024UV = _0024uV;
			_0024vV = battleRecordMajorBattleFieldExtraInfo.m_deputyCount;
			_0024VV = battleRecordMajorBattleFieldExtraInfo.m_battleTurnSupplyCostDelta;
		}
	}

	public override BattleResultStatInfo _0024iDd()
	{
		BattleResultStatInfo battleResultStatInfo = base._0024iDd();
		battleResultStatInfo.m_majorBattleFieldRemainingSupply = _0024UV;
		return battleResultStatInfo;
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4MajorBattleField(this, m_playerTeamInputTimeout);
	}

	protected override bool _0024eDd()
	{
		if (!base._0024eDd())
		{
			return false;
		}
		if (!_0024qzA())
		{
			return false;
		}
		_0024rzA();
		return true;
	}

	private bool _0024qzA()
	{
		if (_0024wV.Count == 0)
		{
			return true;
		}
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(_0024TV);
		if (configDataMajorBattleFieldEntryInfo == null || configDataMajorBattleFieldEntryInfo.BattleDefendNpcActorIdBase < 0 || configDataMajorBattleFieldEntryInfo.BattleDefendNpcActorIdBase >= int.MaxValue - _0024wV.Count)
		{
			DebugUtility._0024WDb("MajorBattleField has invalid defend NPC ActorId base, entry:{0}, scene:{1}, base:{2}, count:{3}", _0024TV, m_battleSceneInfo.ID, configDataMajorBattleFieldEntryInfo?.BattleDefendNpcActorIdBase ?? (-1), _0024wV.Count);
			return false;
		}
		IBattleCompActorContainer battleCompActorContainer = _0024tDd();
		int num = 0;
		for (int i = 0; i < _0024wV.Count; i++)
		{
			BattleNpcInitInfo battleNpcInitInfo = _0024wV.get_Item(i);
			int num2 = configDataMajorBattleFieldEntryInfo.BattleDefendNpcActorIdBase + i + 1;
			Grid2D? grid2D = null;
			while (num < m_battleSceneInfo.DefendTeamFormationGrids.Count)
			{
				ConfActorPose confActorPose = m_battleSceneInfo.DefendTeamFormationGrids.get_Item(num++);
				BattleGrid battleGrid = m_compMap._0024VEC(confActorPose.X, confActorPose.Y);
				if (battleGrid != null && battleGrid._0024JH() == null)
				{
					grid2D = new Grid2D(confActorPose.X, confActorPose.Y);
					break;
				}
			}
			if (!grid2D.HasValue)
			{
				DebugUtility._0024WDb("MajorBattleField has insufficient defend spawn grids, entry:{0}, scene:{1}, char:{2}, level:{3}", _0024TV, m_battleSceneInfo.ID, battleNpcInitInfo.CharId, battleNpcInitInfo.Level);
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(battleNpcInitInfo.CharId);
			CharInstanceInfo p = new CharInstanceInfo(battleNpcInitInfo.CharId)
			{
				m_level = battleNpcInitInfo.Level,
				m_star = configDataCharacterInfo.InitStar,
				m_currentSkin = configDataCharacterInfo.CharacterShowId
			};
			if (battleCompActorContainer._0024cwC(BattleActorSourceType.Init, BattleTeamType.TeamBNpc, 0, p, 10000, grid2D.Value, num2) == null)
			{
				DebugUtility._0024WDb("MajorBattleField failed to create defend NPC, entry:{0}, scene:{1}, actor:{2}, char:{3}, level:{4}, grid:{5}", _0024TV, m_battleSceneInfo.ID, num2, battleNpcInitInfo.CharId, battleNpcInitInfo.Level, grid2D.Value);
				return false;
			}
			battleCompActorContainer._0024HwC(num2);
		}
		return true;
	}

	public void _0024xzA(int p1, bool p2)
	{
		int val = _0024szA(p1);
		int num = _0024UV - Math.Min(_0024UV, val);
		if (num != _0024UV)
		{
			_0024UV = num;
			m_compProcessQueue._0024jbb(_0024UV);
			if (p2)
			{
				_0024rzA();
				m_compFight._0024Yad();
			}
		}
	}

	private void _0024rzA()
	{
		ConfigDataMajorBattleFieldSupplyBattleEffectInfo configDataMajorBattleFieldSupplyBattleEffectInfo = (from p1 in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldSupplyBattleEffectInfo()
			select p1.Value into p1
			where p1.EffectSupply >= 0 && p1.EffectSupply <= _0024UV
			orderby p1.EffectSupply descending, p1.ID
			select p1).FirstOrDefault();
		int num = configDataMajorBattleFieldSupplyBattleEffectInfo?.ID ?? 0;
		if (_0024WV == num)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		if (configDataMajorBattleFieldSupplyBattleEffectInfo != null)
		{
			foreach (int effectId in configDataMajorBattleFieldSupplyBattleEffectInfo.EffectIds)
			{
				ConfigDataCommonEffectInfo configDataCommonEffectInfo = ConfigDataLoader.Instance.GetConfigDataCommonEffectInfo(effectId);
				if (configDataCommonEffectInfo == null || configDataCommonEffectInfo.Type != AffixType.AffixType_Buff)
				{
					continue;
				}
				foreach (int param in configDataCommonEffectInfo.ParamList)
				{
					if (configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Side || configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Both)
					{
						hashSet.Add(param);
					}
					if (configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Enemy || configDataCommonEffectInfo.EffectTarget == AffixEffectTarget.AffixEffectTarget_Both)
					{
						hashSet2.Add(param);
					}
				}
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _0024tDd()._0024rVC(p1: true))
		{
			if (!item._0024Di() || item.IsHpMaxRefreshPaused)
			{
				continue;
			}
			BattleTeamBase battleTeamBase = item._0024cGC();
			if (battleTeamBase != null)
			{
				BattleCamp battleCamp = battleTeamBase._0024ciA();
				if (battleCamp == BattleCamp.Attack || battleCamp == BattleCamp.Defend)
				{
					list.Add(item);
					item.IsHpMaxRefreshPaused = true;
				}
			}
		}
		try
		{
			_0024RzA(BattleCamp.Attack, _0024xV, hashSet);
			_0024RzA(BattleCamp.Defend, _0024XV, hashSet2);
		}
		finally
		{
			foreach (BattleActorChar item2 in list)
			{
				item2.IsHpMaxRefreshPaused = false;
			}
			foreach (BattleActorChar item3 in list)
			{
				if (item3._0024MgC())
				{
					m_compProcessQueue._0024vAb(item3, item3._0024UGC(), item3.GetCurrHp());
				}
			}
		}
		_0024WV = num;
	}

	private void _0024RzA(BattleCamp p1, HashSet<int> p2, HashSet<int> p3)
	{
		foreach (int item in (from result in p2
			where !p3.Contains(result)
			orderby result
			select result).ToList())
		{
			m_compAssist._0024wdd(p1, item);
			p2.Remove(item);
		}
		foreach (int item2 in p3.OrderBy((int result) => result))
		{
			if (!p2.Contains(item2) && m_compAssist._0024Vdd(p1, item2))
			{
				p2.Add(item2);
			}
		}
	}

	public int _0024szA(int p1)
	{
		Fix64 p2 = new Fix64(_0024SzA(p1)) + new Fix64(_0024VV);
		return (int)(long)Fix64.Min(new Fix64(int.MaxValue), Fix64.Max(Fix64.Zero, p2));
	}

	private int _0024SzA(int p1)
	{
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(_0024TV);
		if (configDataMajorBattleFieldEntryInfo == null || p1 <= 0 || configDataMajorBattleFieldEntryInfo.BattleSupplyBaseCost < 0)
		{
			return 0;
		}
		SupplyTurnCostItem supplyTurnCostItem = (from supplyTurnCostItem2 in configDataMajorBattleFieldEntryInfo.BattleSupplyTurnCost
			where supplyTurnCostItem2.Turn > 0 && supplyTurnCostItem2.Turn <= p1
			orderby supplyTurnCostItem2.Turn descending
			select supplyTurnCostItem2).FirstOrDefault();
		if (supplyTurnCostItem == null || supplyTurnCostItem.Coef <= 0)
		{
			return 0;
		}
		int deputyCountDelta = _0024vV - configDataMajorBattleFieldEntryInfo.MinDeputyCount;
		SupplyExtraCostItem supplyExtraCostItem = configDataMajorBattleFieldEntryInfo.BattleSupplyExtraCost.FirstOrDefault((SupplyExtraCostItem supplyExtraCostItem2) => supplyExtraCostItem2.Count == deputyCountDelta);
		if (deputyCountDelta < 0 || (supplyExtraCostItem != null && supplyExtraCostItem.Cost < 0))
		{
			return 0;
		}
		Fix64 fix = new Fix64(configDataMajorBattleFieldEntryInfo.BattleSupplyBaseCost);
		Fix64 fix2 = new Fix64(supplyExtraCostItem?.Cost ?? 0);
		Fix64 fix3 = new Fix64(supplyTurnCostItem.Coef) * (fix + fix2);
		if (fix3 == Fix64.MaxValue)
		{
			return 0;
		}
		return (int)(long)Fix64.Ceiling(fix3 / Formula.Fix64_10000);
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (p1.m_battleParams.Count > 0)
		{
			_0024TV = p1.m_battleParams.get_Item(0);
		}
		if (p1.m_battleParams.Count > 1)
		{
			_0024uV = p1.m_battleParams.get_Item(1);
			_0024UV = _0024uV;
		}
		if (p1.m_battleParams.Count > 2)
		{
			_0024vV = p1.m_battleParams.get_Item(2);
		}
		if (p1.m_battleParams.Count > 3)
		{
			_0024VV = p1.m_battleParams.get_Item(3);
		}
		if (_0024uV < 0 || _0024vV < 0)
		{
			return false;
		}
		if (p1.m_defendNpcInfos == null || p1.m_defendNpcInfos.Any((BattleNpcInitInfo battleNpcInitInfo) => battleNpcInitInfo == null || battleNpcInitInfo.Level <= 0 || ConfigDataLoader.Instance.GetConfigDataCharacterInfo(battleNpcInitInfo.CharId) == null))
		{
			DebugUtility._0024WDb("MajorBattleField has invalid defend NPC input, entry:{0}", _0024TV);
			return false;
		}
		_0024wV.AddRange(p1.m_defendNpcInfos.Select((BattleNpcInitInfo battleNpcInitInfo) => battleNpcInitInfo._0024tEb()));
		if (!base._0024dDd(p1))
		{
			return false;
		}
		_0024tzA();
		return true;
	}

	private void _0024tzA()
	{
		if (m_compRecord._0024YBd().m_extraInfo == null)
		{
			m_compRecord._0024YBd().m_extraInfo = new BattleRecordMajorBattleFieldExtraInfo
			{
				m_entryId = _0024TV,
				m_initialSupply = _0024uV,
				m_deputyCount = _0024vV,
				m_battleTurnSupplyCostDelta = _0024VV,
				m_defendNpcInfos = _0024wV.Select((BattleNpcInitInfo p1) => p1._0024tEb()).ToList()
			};
		}
	}
}
