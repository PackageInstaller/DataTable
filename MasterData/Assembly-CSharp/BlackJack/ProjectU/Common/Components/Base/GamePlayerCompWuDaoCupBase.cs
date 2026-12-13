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

	protected GamePlayerCompWuDaoCupBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "WuDaoCup";
	}

	public override void _0024ZVd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_WuDaoCup)
				{
					ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024Qqe(iLBOperationalActivityBase._0024pIe());
					if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024vKE(configDataWuDaoCupEntryInfo.ID) == null)
					{
						m_dcBase._0024clE(configDataWuDaoCupEntryInfo.ID);
						_0024Wqc(configDataWuDaoCupEntryInfo.ID);
					}
				}
			};
		}
		base._0024ZVd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024vQd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compBattleBase._0024Ikd(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_WuDaoCup)
			{
				ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024Qqe(iLBOperationalActivityBase._0024pIe());
				if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024vKE(configDataWuDaoCupEntryInfo.ID) == null)
				{
					m_dcBase._0024clE(configDataWuDaoCupEntryInfo.ID);
					_0024Wqc(configDataWuDaoCupEntryInfo.ID);
				}
			}
		};
		return true;
	}

	public bool _0024nqe(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_WuDaoCup, out _1))
		{
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			_1 = 15751;
			return false;
		}
		if (!m_compOperationalActivityBase._0024KAe(configDataWuDaoCupEntryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo2 = _0024Qqe(configDataWuDaoCupEntryInfo.ActivityId);
		if (configDataWuDaoCupEntryInfo2 == null || configDataWuDaoCupEntryInfo2.ID != _1)
		{
			_1 = 15770;
			return false;
		}
		if (m_dcBase._0024vKE(_1) == null)
		{
			_1 = 15752;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Nqe(int _1, int _1, out int _1)
	{
		if (!_0024nqe(_1, out _1))
		{
			return false;
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		if (configDataWuDaoCupLevelInfo == null)
		{
			_1 = 15753;
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null || !configDataWuDaoCupEntryInfo.HasSect(configDataWuDaoCupLevelInfo.SectId) || !configDataWuDaoCupEntryInfo.HasDifficulty(configDataWuDaoCupLevelInfo.Difficulty))
		{
			_1 = 15756;
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		int num = wuDaoCupEntryInfo?.CurrentDifficulty ?? 0;
		int num2 = wuDaoCupEntryInfo?.ProsperityLevel ?? 1;
		if (configDataWuDaoCupLevelInfo.Difficulty != num)
		{
			_1 = 15757;
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null)
		{
			_1 = 15755;
			return false;
		}
		if (!configDataWuDaoCupSectInfo.IsChallenge)
		{
			if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.FinishedLevels.Contains(_1))
			{
				_1 = 15758;
				return false;
			}
			if (_0024xqc(wuDaoCupEntryInfo, configDataWuDaoCupLevelInfo.SectId, configDataWuDaoCupLevelInfo.Difficulty))
			{
				_1 = 15771;
				return false;
			}
		}
		int num3 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo.Prosperity)?.Level ?? 1;
		if (!configDataWuDaoCupSectInfo.IsChallenge)
		{
			if (num3 != num2)
			{
				_1 = 15759;
				return false;
			}
		}
		else
		{
			if (num3 != _0024vqc(configDataWuDaoCupEntryInfo.ProsperityIds))
			{
				_1 = 15759;
				return false;
			}
			if (configDataWuDaoCupSectInfo.PreSectIds != null)
			{
				foreach (int preSectId in configDataWuDaoCupSectInfo.PreSectIds)
				{
					if (!_0024xqc(wuDaoCupEntryInfo, preSectId, num))
					{
						_1 = 15760;
						return false;
					}
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	private int _0024vqc(List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			ConfigDataWuDaoCupProsperityInfo configDataWuDaoCupProsperityInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(item);
			if (configDataWuDaoCupProsperityInfo != null && configDataWuDaoCupProsperityInfo.Level > num)
			{
				num = configDataWuDaoCupProsperityInfo.Level;
			}
		}
		return num;
	}

	protected bool _0024Vqc(int _1, ConfigDataWuDaoCupLevelInfo _1, ConfigDataWuDaoCupEntryInfo _1, ConfigDataWuDaoCupSectInfo _1, out int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		int num = wuDaoCupEntryInfo?.CurrentDifficulty ?? 0;
		int num2 = wuDaoCupEntryInfo?.ProsperityLevel ?? 1;
		if (_1.Difficulty != num)
		{
			_1 = 15757;
			return false;
		}
		if (!_1.IsChallenge)
		{
			if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.FinishedLevels.Contains(_1.ID))
			{
				_1 = 15758;
				return false;
			}
			if (_0024xqc(wuDaoCupEntryInfo, _1.SectId, _1.Difficulty))
			{
				_1 = 15771;
				return false;
			}
		}
		int num3 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(_1.Prosperity)?.Level ?? 1;
		if (!_1.IsChallenge)
		{
			if (num3 != num2)
			{
				_1 = 15759;
				return false;
			}
		}
		else
		{
			if (num3 != _0024vqc(_1.ProsperityIds))
			{
				_1 = 15759;
				return false;
			}
			if (_1.PreSectIds != null)
			{
				foreach (int preSectId in _1.PreSectIds)
				{
					if (!_0024xqc(wuDaoCupEntryInfo, preSectId, num))
					{
						_1 = 15760;
						return false;
					}
				}
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024oqe(int _1, int _1, out int _1)
	{
		if (!_0024nqe(_1, out _1))
		{
			return false;
		}
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		if (configDataWuDaoCupLevelInfo == null)
		{
			_1 = 15753;
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null)
		{
			_1 = 15755;
			return false;
		}
		if (configDataWuDaoCupSectInfo.IsChallenge)
		{
			_1 = 15763;
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		int num = wuDaoCupEntryInfo?.CurrentDifficulty ?? 0;
		if (configDataWuDaoCupLevelInfo.Difficulty != num)
		{
			_1 = 15757;
			return false;
		}
		if (wuDaoCupEntryInfo != null && wuDaoCupEntryInfo.FinishedLevels.Contains(_1))
		{
			_1 = 15758;
			return false;
		}
		if (_0024xqc(wuDaoCupEntryInfo, configDataWuDaoCupLevelInfo.SectId, configDataWuDaoCupLevelInfo.Difficulty))
		{
			_1 = 15771;
			return false;
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo.Prosperity)?.Level ?? 1;
		if (num2 <= 0)
		{
			_1 = 15759;
			return false;
		}
		WuDaoCupSectPassRecord wuDaoCupSectPassRecord = m_dcBase._0024wKE(_1, configDataWuDaoCupLevelInfo.SectId);
		WuDaoCupSectPassRecord wuDaoCupSectPassRecord2 = new WuDaoCupSectPassRecord
		{
			SectId = configDataWuDaoCupLevelInfo.SectId,
			Difficulty = configDataWuDaoCupLevelInfo.Difficulty,
			ProsperityLevel = num2
		};
		if (wuDaoCupSectPassRecord == null || wuDaoCupSectPassRecord.CompareTo(wuDaoCupSectPassRecord2) < 0)
		{
			_1 = 15762;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Oqe(int _1, out int _1)
	{
		if (!_0024nqe(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024pqe(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024nqe(_1, out _1))
		{
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(_1);
		if (configDataWuDaoCupSectInfo == null)
		{
			_1 = 15755;
			return false;
		}
		if (configDataWuDaoCupSectInfo.IsChallenge)
		{
			_1 = 15764;
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		if (wuDaoCupEntryInfo == null || !_0024xqc(wuDaoCupEntryInfo, _1, wuDaoCupEntryInfo.CurrentDifficulty))
		{
			_1 = 15764;
			return false;
		}
		if (_1 == 0)
		{
			return true;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 15765;
			return false;
		}
		bool flag = false;
		if (configDataWuDaoCupSectInfo.ChampionBuffIds != null)
		{
			foreach (int championBuffId in configDataWuDaoCupSectInfo.ChampionBuffIds)
			{
				ConfigDataWuDaoCupChampionBuffInfo configDataWuDaoCupChampionBuffInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupChampionBuffInfo(championBuffId);
				if (configDataWuDaoCupChampionBuffInfo != null && configDataWuDaoCupChampionBuffInfo.Career != staticActor._0024eFC())
				{
					_1 = 15767;
					return false;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			_1 = 15767;
			return false;
		}
		return true;
	}

	public List<int> _0024Pqe(int _1)
	{
		List<int> list = new List<int>();
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (wuDaoCupEntryInfo == null || configDataWuDaoCupEntryInfo == null)
		{
			return list;
		}
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			if (ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId) != null)
			{
				int num = m_dcBase._0024xKE(_1, sectId);
				if (num > 0 && !list.Contains(num))
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	public bool _0024qqe(int _1, int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		return _0024xqc(wuDaoCupEntryInfo, _1, _1);
	}

	public ConfigDataWuDaoCupEntryInfo _0024Qqe(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataWuDaoCupEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWuDaoCupEntryInfo())
		{
			if (item.Value.ActivityId == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void _0024rqe(int _1)
	{
		m_dcBase._0024blE(_1);
		m_dcBase._0024clE(_1);
		_0024Wqc(_1);
	}

	public void _0024Rqe(int _1, int _1)
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null || !configDataWuDaoCupEntryInfo.HasDifficulty(_1))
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
				if (allLevel.Difficulty == _1 && !m_dcBase._0024VKE(_1, allLevel.ID))
				{
					int num = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(allLevel.Prosperity)?.Level ?? 0;
					m_dcBase._0024ZKE(_1, allLevel.ID, sectId, _1, num, num, null);
				}
			}
		}
	}

	private void _0024wqc(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_WuDaoCup)
		{
			ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024Qqe(_1._0024pIe());
			if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024vKE(configDataWuDaoCupEntryInfo.ID) == null)
			{
				m_dcBase._0024clE(configDataWuDaoCupEntryInfo.ID);
				_0024Wqc(configDataWuDaoCupEntryInfo.ID);
			}
		}
	}

	private void _0024Wqc(int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		if (wuDaoCupEntryInfo == null || wuDaoCupEntryInfo.CurrentDifficulty > 0)
		{
			return;
		}
		int num = m_compBasicCtxBase._0024uiD();
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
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
			m_dcBase._0024YKE(_1, num2);
		}
	}

	protected bool _0024xqc(WuDaoCupEntryInfo _1, int _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (int finishedLevel in _1.FinishedLevels)
		{
			ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(finishedLevel);
			if (configDataWuDaoCupLevelInfo != null && configDataWuDaoCupLevelInfo.SectId == _1 && configDataWuDaoCupLevelInfo.Difficulty == _1)
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024Xqc(int _1, int _1)
	{
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_WuDaoCup, _1, configDataWuDaoCupLevelInfo.BattleSceneId, _1);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_WuDaoCup, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024yqc(int _1, int _1, ConfigDataWuDaoCupLevelInfo _1, ConfigDataWuDaoCupSectInfo _1, bool _1, List<RewardSlotKey> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			int num = m_dcBase._0024yKE(_1);
			int num2 = (_1.IsChallenge ? num : (num + 1));
			int num3 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(_1.Prosperity)?.Level ?? 1;
			m_dcBase._0024ZKE(_1, _1, _1.SectId, _1.Difficulty, num3, num2, _1);
		}
		m_compBattleBase._0024pJd();
		if (_1)
		{
			m_compBattleBase._0024Ckd(BattleType.BattleType_WuDaoCup, _1, _1);
		}
		Dictionary<object, object> dictionary = new Dictionary<object, object>();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (_1 != null && _1.m_playerFormationList != null)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024ojD());
			if (playerTeamBattleFormationInfo != null)
			{
				foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
				{
					list2.Add(member.m_charIntanceInfo.m_charId);
				}
			}
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo != null)
		{
			foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
			{
				ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
				if (configDataWuDaoCupSectInfo != null && !configDataWuDaoCupSectInfo.IsChallenge)
				{
					int num4 = m_dcBase._0024xKE(_1, sectId);
					if (num4 > 0 && list2.Contains(num4))
					{
						list.Add(num4);
					}
				}
			}
		}
		dictionary.set_Item((object)"champion", (object)list);
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_WuDaoCup, _0024Zqc(_1), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1, null, null, text);
	}

	protected void _0024Yqc(int _1, int _1, ConfigDataWuDaoCupLevelInfo _1, ConfigDataWuDaoCupSectInfo _1, List<RewardSlotKey> _1)
	{
		int num = m_dcBase._0024yKE(_1);
		int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(_1.Prosperity)?.Level ?? 1;
		int num3 = (_1.IsChallenge ? num : (num + 1));
		m_dcBase._0024ZKE(_1, _1, _1.SectId, _1.Difficulty, num2, num3, _1);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_WuDaoCup, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	protected void _0024zqc(int _1)
	{
		m_dcBase._0024zKE(_1);
	}

	private BattleControlType _0024Zqc(BattleRecord _1)
	{
		if (_1 != null && _1.m_controlTypes != null && _1.m_controlTypes.Count > 0)
		{
			return _1.m_controlTypes.get_Item(0);
		}
		return BattleControlType.BattleControlType_Manual;
	}

	protected bool _0024aQc(int _1, int _1)
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024vKE(_1);
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
			if (configDataWuDaoCupSectInfo != null && !configDataWuDaoCupSectInfo.IsChallenge && !_0024xqc(wuDaoCupEntryInfo, sectId, _1))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_WuDaoCup;
	}

	public bool _0024qkd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Qkd(BattleType _1)
	{
		int num = m_compBattleBase._0024IJd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(num);
		if (configDataWuDaoCupLevelInfo == null)
		{
			yield break;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null || configDataWuDaoCupSectInfo.IsChallenge || configDataWuDaoCupSectInfo.BannedCareers == null || configDataWuDaoCupSectInfo.BannedCareers.Count == 0 || m_compCharacterBase == null)
		{
			yield break;
		}
		foreach (IStaticActor item2 in m_compCharacterBase._0024QmD())
		{
			int num2 = item2._0024MIC();
			CareerType item = _0024AQc(num2);
			if (configDataWuDaoCupSectInfo.BannedCareers.Contains((int)item))
			{
				yield return num2;
			}
		}
	}

	public BattleBase _0024rkd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024Rkd(BattleType _1)
	{
	}

	public void _0024skd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024Skd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024tkd(BattleType _1)
	{
		return true;
	}

	public bool _0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		int num = m_compBattleBase._0024IJd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(num);
		if (configDataWuDaoCupLevelInfo == null)
		{
			_1 = 15753;
			return false;
		}
		ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(configDataWuDaoCupLevelInfo.SectId);
		if (configDataWuDaoCupSectInfo == null)
		{
			_1 = 15755;
			return false;
		}
		if (!configDataWuDaoCupSectInfo.IsChallenge && configDataWuDaoCupSectInfo.BannedCareers != null && configDataWuDaoCupSectInfo.BannedCareers.Count > 0)
		{
			foreach (PlayerTeamBattleFormationInfo.Item item2 in _1)
			{
				CareerType item = _0024AQc(item2.m_charIntanceInfo.m_charId);
				if (configDataWuDaoCupSectInfo.BannedCareers.Contains((int)item))
				{
					_1 = 15768;
					return false;
				}
			}
		}
		if (configDataWuDaoCupSectInfo.CareerActorMax > 0)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (PlayerTeamBattleFormationInfo.Item item3 in _1)
			{
				int key = (int)_0024AQc(item3.m_charIntanceInfo.m_charId);
				dictionary.TryGetValue(key, out var value);
				dictionary.set_Item(key, value + 1);
				if (dictionary.get_Item(key) > configDataWuDaoCupSectInfo.CareerActorMax)
				{
					_1 = 15769;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	public void _0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		int num = m_compBattleBase._0024IJd(0);
		int num2 = m_compBattleBase._0024IJd(2);
		if (ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(num) == null)
		{
			return;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(num2);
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
			int num3 = m_dcBase._0024xKE(num2, sectId);
			if (num3 <= 0)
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
					_1.Add(new ParticularBufInfo
					{
						CharId = num3,
						BufSrcType = BufSrcType.WuDaoCup,
						BufId = item
					});
				}
			}
		}
	}

	public void _0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024IJd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(num);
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
						_1.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Enemy:
						_1.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Both:
						_1.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						_1.AddRange(configDataWuDaoCupAffixInfo.ParamList);
						break;
					}
				}
			}
		}
		ConfigDataWuDaoCupProsperityInfo configDataWuDaoCupProsperityInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(configDataWuDaoCupLevelInfo.Prosperity);
		if (configDataWuDaoCupProsperityInfo != null && configDataWuDaoCupProsperityInfo.AssistIds != null)
		{
			_1.AddRange(configDataWuDaoCupProsperityInfo.AssistIds);
		}
	}

	public IEnumerable<int> _0024wkd(BattleType _1)
	{
		int num = m_compBattleBase._0024IJd(0);
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(num);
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

	protected CareerType _0024AQc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1)?.Career ?? ((CareerType)(-1));
	}
}
