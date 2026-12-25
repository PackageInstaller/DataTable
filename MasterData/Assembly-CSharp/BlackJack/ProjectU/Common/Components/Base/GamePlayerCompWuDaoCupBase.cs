using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompWuDaoCupBase : GamePlayerCompBase, IGamePlayerCompWuDaoCupBase, IGamePlayerComp, IGamePlayerWuDaoCupBase, ICustomizedProviderForBattle
{
	protected IWuDaoCupDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompWuDaoCupBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "WuDaoCup";
	}

	public override void _0024Bxd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
			{
				if (p1._0024fke() == OperationalActivityType.OperationalActivityType_WuDaoCup)
				{
					ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024FRe(p1._0024eke());
					if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024MmE(configDataWuDaoCupEntryInfo.ID) == null)
					{
						m_dcBase._0024TmE(configDataWuDaoCupEntryInfo.ID);
						_0024Qrc(configDataWuDaoCupEntryInfo.ID);
					}
				}
			};
		}
		base._0024Bxd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024xRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compBattleBase._0024Kld(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_WuDaoCup)
			{
				ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024FRe(p1._0024eke());
				if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024MmE(configDataWuDaoCupEntryInfo.ID) == null)
				{
					m_dcBase._0024TmE(configDataWuDaoCupEntryInfo.ID);
					_0024Qrc(configDataWuDaoCupEntryInfo.ID);
				}
			}
		};
		return true;
	}

	public bool _0024cRe(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_WuDaoCup, out p2))
		{
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			p2 = 15751;
			return false;
		}
		if (!m_compOperationalActivityBase._0024MBe(configDataWuDaoCupEntryInfo.ActivityId, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo2 = _0024FRe(configDataWuDaoCupEntryInfo.ActivityId);
		if (configDataWuDaoCupEntryInfo2 == null || configDataWuDaoCupEntryInfo2.ID != p1)
		{
			p2 = 15770;
			return false;
		}
		if (m_dcBase._0024MmE(p1) == null)
		{
			p2 = 15752;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024CRe(int p1, int p2, out int p3)
	{
		if (!_0024cRe(p1, out p3))
		{
			return false;
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p2);
		if (configDataWuDaoCupLevelInfo == null)
		{
			p3 = 15753;
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (configDataWuDaoCupEntryInfo == null || !configDataWuDaoCupEntryInfo.HasSect(configDataWuDaoCupLevelInfo.SectId) || !configDataWuDaoCupEntryInfo.HasDifficulty(configDataWuDaoCupLevelInfo.Difficulty))
		{
			p3 = 15756;
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024MmE(p1);
		int num = wuDaoCupEntryInfo?.CurrentDifficulty ?? 0;
		int num2 = wuDaoCupEntryInfo?.ProsperityLevel ?? 1;
		if (configDataWuDaoCupLevelInfo.Difficulty != num)
		{
			p3 = 15757;
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null)
		{
			p3 = 15755;
			return false;
		}
		if (!configDataWuDaoCupSectInfo.IsChallenge)
		{
			if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.FinishedLevels.Contains(p2))
			{
				p3 = 15758;
				return false;
			}
			if (_0024rrc(wuDaoCupEntryInfo, configDataWuDaoCupLevelInfo.SectId, configDataWuDaoCupLevelInfo.Difficulty))
			{
				p3 = 15771;
				return false;
			}
		}
		int num3 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo.Prosperity)?.Level ?? 1;
		if (!configDataWuDaoCupSectInfo.IsChallenge)
		{
			if (num3 != num2)
			{
				p3 = 15759;
				return false;
			}
		}
		else
		{
			if (num3 != _0024prc(configDataWuDaoCupEntryInfo.ProsperityIds))
			{
				p3 = 15759;
				return false;
			}
			if (configDataWuDaoCupSectInfo.PreSectIds != null)
			{
				foreach (int preSectId in configDataWuDaoCupSectInfo.PreSectIds)
				{
					if (!_0024rrc(wuDaoCupEntryInfo, preSectId, num))
					{
						p3 = 15760;
						return false;
					}
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		p3 = 0;
		return true;
	}

	private int _0024prc(List<int> p1)
	{
		int num = 0;
		foreach (int item in p1)
		{
			ConfigDataWuDaoCupProsperityInfo configDataWuDaoCupProsperityInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(item);
			if (configDataWuDaoCupProsperityInfo != null && configDataWuDaoCupProsperityInfo.Level > num)
			{
				num = configDataWuDaoCupProsperityInfo.Level;
			}
		}
		return num;
	}

	protected bool _0024Prc(int p1, ConfigDataWuDaoCupLevelInfo p2, ConfigDataWuDaoCupEntryInfo p3, ConfigDataWuDaoCupSectInfo p4, out int p5)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024MmE(p1);
		int num = wuDaoCupEntryInfo?.CurrentDifficulty ?? 0;
		int num2 = wuDaoCupEntryInfo?.ProsperityLevel ?? 1;
		if (p2.Difficulty != num)
		{
			p5 = 15757;
			return false;
		}
		if (!p4.IsChallenge)
		{
			if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.FinishedLevels.Contains(p2.ID))
			{
				p5 = 15758;
				return false;
			}
			if (_0024rrc(wuDaoCupEntryInfo, p2.SectId, p2.Difficulty))
			{
				p5 = 15771;
				return false;
			}
		}
		int num3 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(p2.Prosperity)?.Level ?? 1;
		if (!p4.IsChallenge)
		{
			if (num3 != num2)
			{
				p5 = 15759;
				return false;
			}
		}
		else
		{
			if (num3 != _0024prc(p3.ProsperityIds))
			{
				p5 = 15759;
				return false;
			}
			if (p4.PreSectIds != null)
			{
				foreach (int preSectId in p4.PreSectIds)
				{
					if (!_0024rrc(wuDaoCupEntryInfo, preSectId, num))
					{
						p5 = 15760;
						return false;
					}
				}
			}
		}
		p5 = 0;
		return true;
	}

	public bool _0024dRe(int p1, int p2, out int p3)
	{
		if (!_0024cRe(p1, out p3))
		{
			return false;
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p2);
		if (configDataWuDaoCupLevelInfo == null)
		{
			p3 = 15753;
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null)
		{
			p3 = 15755;
			return false;
		}
		if (configDataWuDaoCupSectInfo.IsChallenge)
		{
			p3 = 15763;
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024MmE(p1);
		int num = wuDaoCupEntryInfo?.CurrentDifficulty ?? 0;
		if (configDataWuDaoCupLevelInfo.Difficulty != num)
		{
			p3 = 15757;
			return false;
		}
		if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.FinishedLevels.Contains(p2))
		{
			p3 = 15758;
			return false;
		}
		if (_0024rrc(wuDaoCupEntryInfo, configDataWuDaoCupLevelInfo.SectId, configDataWuDaoCupLevelInfo.Difficulty))
		{
			p3 = 15771;
			return false;
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo.Prosperity)?.Level ?? 1;
		if (num2 <= 0)
		{
			p3 = 15759;
			return false;
		}
		WuDaoCupSectPassRecord wuDaoCupSectPassRecord = m_dcBase._0024NmE(p1, configDataWuDaoCupLevelInfo.SectId);
		WuDaoCupSectPassRecord p4 = new WuDaoCupSectPassRecord
		{
			SectId = configDataWuDaoCupLevelInfo.SectId,
			Difficulty = configDataWuDaoCupLevelInfo.Difficulty,
			ProsperityLevel = num2
		};
		if (wuDaoCupSectPassRecord == null || wuDaoCupSectPassRecord.CompareTo(p4) < 0)
		{
			p3 = 15762;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024DRe(int p1, out int p2)
	{
		if (!_0024cRe(p1, out p2))
		{
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024eRe(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (!_0024cRe(p1, out p4))
		{
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(p2);
		if (configDataWuDaoCupSectInfo == null)
		{
			p4 = 15755;
			return false;
		}
		if (configDataWuDaoCupSectInfo.IsChallenge)
		{
			p4 = 15764;
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024MmE(p1);
		if (wuDaoCupEntryInfo == null || !_0024rrc(wuDaoCupEntryInfo, p2, wuDaoCupEntryInfo.CurrentDifficulty))
		{
			p4 = 15764;
			return false;
		}
		if (p3 == 0)
		{
			return true;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(p3);
		if (staticActor == null)
		{
			p4 = 15765;
			return false;
		}
		bool flag = false;
		if (configDataWuDaoCupSectInfo.ChampionBuffIds != null)
		{
			foreach (int championBuffId in configDataWuDaoCupSectInfo.ChampionBuffIds)
			{
				ConfigDataWuDaoCupChampionBuffInfo configDataWuDaoCupChampionBuffInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupChampionBuffInfo(championBuffId);
				if (configDataWuDaoCupChampionBuffInfo != null && configDataWuDaoCupChampionBuffInfo.Career != staticActor._0024ZgC())
				{
					p4 = 15767;
					return false;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			p4 = 15767;
			return false;
		}
		return true;
	}

	public List<int> _0024ERe(int p1)
	{
		List<int> list = new List<int>();
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024MmE(p1);
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (wuDaoCupEntryInfo == null || configDataWuDaoCupEntryInfo == null)
		{
			return list;
		}
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			if (ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId) != null)
			{
				int num = m_dcBase._0024OmE(p1, sectId);
				if (num > 0 && !list.Contains(num))
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	public bool _0024fRe(int p1, int p2, int p3)
	{
		WuDaoCupEntryInfo p4 = m_dcBase._0024MmE(p1);
		return _0024rrc(p4, p2, p3);
	}

	public ConfigDataWuDaoCupEntryInfo _0024FRe(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataWuDaoCupEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWuDaoCupEntryInfo())
		{
			if (item.Value.ActivityId == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void _0024gRe(int p1)
	{
		m_dcBase._0024SmE(p1);
		m_dcBase._0024TmE(p1);
		_0024Qrc(p1);
	}

	public void _0024GRe(int p1, int p2)
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (configDataWuDaoCupEntryInfo == null || !configDataWuDaoCupEntryInfo.HasDifficulty(p2))
		{
			return;
		}
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
			if (configDataWuDaoCupSectInfo == null)
			{
				continue;
			}
			foreach (ConfigDataWuDaoCupLevelInfo allLevel in configDataWuDaoCupSectInfo.GetAllLevels())
			{
				if (allLevel.Difficulty == p2 && !m_dcBase._0024nmE(p1, allLevel.ID))
				{
					int num = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(allLevel.Prosperity)?.Level ?? 0;
					m_dcBase._0024rmE(p1, allLevel.ID, sectId, p2, num, num, null);
				}
			}
		}
	}

	private void _0024qrc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_WuDaoCup)
		{
			ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024FRe(p1._0024eke());
			if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024MmE(configDataWuDaoCupEntryInfo.ID) == null)
			{
				m_dcBase._0024TmE(configDataWuDaoCupEntryInfo.ID);
				_0024Qrc(configDataWuDaoCupEntryInfo.ID);
			}
		}
	}

	private void _0024Qrc(int p1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024MmE(p1);
		if (wuDaoCupEntryInfo == null || wuDaoCupEntryInfo.CurrentDifficulty > 0)
		{
			return;
		}
		int num = m_compBasicCtxBase._0024wjD();
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (configDataWuDaoCupEntryInfo?.Difficulties == null || configDataWuDaoCupEntryInfo.Difficulties.Count == 0)
		{
			return;
		}
		int num2 = configDataWuDaoCupEntryInfo.Difficulties.get_Item(0);
		foreach (int difficulty in configDataWuDaoCupEntryInfo.Difficulties)
		{
			if (difficulty <= num && difficulty > num2)
			{
				num2 = difficulty;
			}
		}
		if (num2 > 0)
		{
			m_dcBase._0024qmE(p1, num2);
		}
	}

	protected bool _0024rrc(WuDaoCupEntryInfo p1, int p2, int p3)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (int finishedLevel in p1.FinishedLevels)
		{
			ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(finishedLevel);
			if (configDataWuDaoCupLevelInfo != null && configDataWuDaoCupLevelInfo.SectId == p2 && configDataWuDaoCupLevelInfo.Difficulty == p3)
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024Rrc(int p1, int p2)
	{
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p2);
		m_compBattleBase._0024LKd(BattleType.BattleType_WuDaoCup, p2, configDataWuDaoCupLevelInfo.BattleSceneId, p1);
		m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_WuDaoCup, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024src(int p1, int p2, ConfigDataWuDaoCupLevelInfo p3, ConfigDataWuDaoCupSectInfo p4, bool p5, List<RewardSlotKey> p6, BattleRecord p7, BattleStatisticsInfo p8)
	{
		if (p5)
		{
			int num = m_dcBase._0024PmE(p1);
			int p9 = (p4.IsChallenge ? num : (num + 1));
			int p10 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(p3.Prosperity)?.Level ?? 1;
			m_dcBase._0024rmE(p1, p2, p3.SectId, p3.Difficulty, p10, p9, p6);
		}
		m_compBattleBase._0024rKd();
		if (p5)
		{
			m_compBattleBase._0024Eld(BattleType.BattleType_WuDaoCup, p7, p8);
		}
		Dictionary<object, object> dictionary = new Dictionary<object, object>();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (p7 != null && p7.m_playerFormationList != null)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = p7.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024qkD());
			if (playerTeamBattleFormationInfo != null)
			{
				foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
				{
					list2.Add(member.m_charIntanceInfo.m_charId);
				}
			}
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (configDataWuDaoCupEntryInfo != null)
		{
			foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
			{
				ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
				if (configDataWuDaoCupSectInfo != null && !configDataWuDaoCupSectInfo.IsChallenge)
				{
					int num2 = m_dcBase._0024OmE(p1, sectId);
					if (num2 > 0 && list2.Contains(num2))
					{
						list.Add(num2);
					}
				}
			}
		}
		dictionary.set_Item((object)"champion", (object)list);
		string p11 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_WuDaoCup, _0024Trc(p7), p5 ? BattleResult.Win : BattleResult.Fail, p7, p8, null, null, p11);
	}

	protected void _0024Src(int p1, int p2, ConfigDataWuDaoCupLevelInfo p3, ConfigDataWuDaoCupSectInfo p4, List<RewardSlotKey> p5)
	{
		int num = m_dcBase._0024PmE(p1);
		int p6 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(p3.Prosperity)?.Level ?? 1;
		int p7 = (p4.IsChallenge ? num : (num + 1));
		m_dcBase._0024rmE(p1, p2, p3.SectId, p3.Difficulty, p6, p7, p5);
		m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_WuDaoCup, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	protected void _0024trc(int p1)
	{
		m_dcBase._0024QmE(p1);
	}

	private BattleControlType _0024Trc(BattleRecord p1)
	{
		if (p1 != null && p1.m_controlTypes != null && p1.m_controlTypes.Count > 0)
		{
			return p1.m_controlTypes.get_Item(0);
		}
		return BattleControlType.BattleControlType_Manual;
	}

	protected bool _0024urc(int p1, int p2)
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			return false;
		}
		WuDaoCupEntryInfo p3 = m_dcBase._0024MmE(p1);
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
			if (configDataWuDaoCupSectInfo != null && !configDataWuDaoCupSectInfo.IsChallenge && !_0024rrc(p3, sectId, p2))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_WuDaoCup;
	}

	public bool _0024sld(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Sld(BattleType p1)
	{
		int p2 = m_compBattleBase._0024KKd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p2);
		if (configDataWuDaoCupLevelInfo == null)
		{
			yield break;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null || configDataWuDaoCupSectInfo.IsChallenge || configDataWuDaoCupSectInfo.BannedCareers == null || configDataWuDaoCupSectInfo.BannedCareers.Count == 0 || m_compCharacterBase == null)
		{
			yield break;
		}
		foreach (IStaticActor item2 in m_compCharacterBase._0024SnD())
		{
			int num = item2._0024IJC();
			CareerType item = _0024Urc(num);
			if (configDataWuDaoCupSectInfo.BannedCareers.Contains((int)item))
			{
				yield return num;
			}
		}
	}

	public BattleBase _0024tld(BattleType p1, IPropertiesCalculaterPool p2 = null)
	{
		return new Battle4SinglePlayer(p2);
	}

	public void _0024Tld(BattleType p1)
	{
	}

	public void _0024uld(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	public BattleCamp _0024Uld(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024vld(BattleType p1)
	{
		return true;
	}

	public bool _0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		int p4 = m_compBattleBase._0024KKd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p4);
		if (configDataWuDaoCupLevelInfo == null)
		{
			p3 = 15753;
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null)
		{
			p3 = 15755;
			return false;
		}
		if (!configDataWuDaoCupSectInfo.IsChallenge && configDataWuDaoCupSectInfo.BannedCareers != null && configDataWuDaoCupSectInfo.BannedCareers.Count > 0)
		{
			foreach (PlayerTeamBattleFormationInfo.Item item2 in p2)
			{
				CareerType item = _0024Urc(item2.m_charIntanceInfo.m_charId);
				if (configDataWuDaoCupSectInfo.BannedCareers.Contains((int)item))
				{
					p3 = 15768;
					return false;
				}
			}
		}
		if (configDataWuDaoCupSectInfo.CareerActorMax > 0)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (PlayerTeamBattleFormationInfo.Item item3 in p2)
			{
				int key = (int)_0024Urc(item3.m_charIntanceInfo.m_charId);
				dictionary.TryGetValue(key, out var value);
				dictionary.set_Item(key, value + 1);
				if (dictionary.get_Item(key) > configDataWuDaoCupSectInfo.CareerActorMax)
				{
					p3 = 15769;
					return false;
				}
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	public void _0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	public void _0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	public void _0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		int p5 = m_compBattleBase._0024KKd(0);
		int p6 = m_compBattleBase._0024KKd(2);
		if (ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p5) == null)
		{
			return;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p6);
		if (configDataWuDaoCupEntryInfo == null)
		{
			return;
		}
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
			if (configDataWuDaoCupSectInfo == null || configDataWuDaoCupSectInfo.IsChallenge)
			{
				continue;
			}
			int num = m_dcBase._0024OmE(p6, sectId);
			if (num <= 0)
			{
				continue;
			}
			foreach (int championBuffId in configDataWuDaoCupSectInfo.ChampionBuffIds)
			{
				ConfigDataWuDaoCupChampionBuffInfo configDataWuDaoCupChampionBuffInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupChampionBuffInfo(championBuffId);
				if (configDataWuDaoCupChampionBuffInfo == null || configDataWuDaoCupChampionBuffInfo.ParticularBufId == null)
				{
					continue;
				}
				foreach (int item in configDataWuDaoCupChampionBuffInfo.ParticularBufId)
				{
					p3.Add(new ParticularBufInfo
					{
						CharId = num,
						BufSrcType = BufSrcType.WuDaoCup,
						BufId = item
					});
				}
			}
		}
	}

	public void _0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int p5 = m_compBattleBase._0024KKd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p5);
		if (configDataWuDaoCupLevelInfo == null)
		{
			return;
		}
		if (configDataWuDaoCupLevelInfo.AffixList != null)
		{
			foreach (int affix in configDataWuDaoCupLevelInfo.AffixList)
			{
				ConfigDataWuDaoCupAffixInfo configDataWuDaoCupAffixInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupAffixInfo(affix);
				if (configDataWuDaoCupAffixInfo != null && configDataWuDaoCupAffixInfo.Type == AffixType.AffixType_Buff)
				{
					switch (configDataWuDaoCupAffixInfo.EffectTarget)
					{
					case AffixEffectTarget.AffixEffectTarget_Side:
						p3.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Enemy:
						p4.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Both:
						p3.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						p4.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						break;
					}
				}
			}
		}
		ConfigDataWuDaoCupProsperityInfo configDataWuDaoCupProsperityInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo.Prosperity);
		if (configDataWuDaoCupProsperityInfo != null && configDataWuDaoCupProsperityInfo.AssistIds != null)
		{
			p4.AddRange(configDataWuDaoCupProsperityInfo.AssistIds);
		}
	}

	public IEnumerable<int> _0024yld(BattleType p1)
	{
		int p2 = m_compBattleBase._0024KKd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(p2);
		if (configDataWuDaoCupLevelInfo == null || configDataWuDaoCupLevelInfo.AffixList == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (int affix in configDataWuDaoCupLevelInfo.AffixList)
		{
			ConfigDataWuDaoCupAffixInfo configDataWuDaoCupAffixInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupAffixInfo(affix);
			if (configDataWuDaoCupAffixInfo != null && configDataWuDaoCupAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				list.AddRange(configDataWuDaoCupAffixInfo.ParamList);
			}
		}
		return list;
	}

	protected CareerType _0024Urc(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1)?.Career ?? ((CareerType)(-1));
	}
}
