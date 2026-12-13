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

	public override void _0024Vrd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_WuDaoCup)
				{
					ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024WJe(iLBOperationalActivityBase._0024dCe());
					if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024EDE(configDataWuDaoCupEntryInfo.ID) == null)
					{
						m_dcBase._0024LDE(configDataWuDaoCupEntryInfo.ID);
						_0024EMc(configDataWuDaoCupEntryInfo.ID);
					}
				}
			};
		}
		base._0024Vrd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024smd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compBattleBase._0024gFd(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_WuDaoCup)
			{
				ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024WJe(iLBOperationalActivityBase._0024dCe());
				if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024EDE(configDataWuDaoCupEntryInfo.ID) == null)
				{
					m_dcBase._0024LDE(configDataWuDaoCupEntryInfo.ID);
					_0024EMc(configDataWuDaoCupEntryInfo.ID);
				}
			}
		};
		return true;
	}

	public bool _0024tJe(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_WuDaoCup, out _1))
		{
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			_1 = 15751;
			return false;
		}
		if (!m_compOperationalActivityBase._0024tvD(configDataWuDaoCupEntryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo2 = _0024WJe(configDataWuDaoCupEntryInfo.ActivityId);
		if (configDataWuDaoCupEntryInfo2 == null || configDataWuDaoCupEntryInfo2.ID != _1)
		{
			_1 = 15770;
			return false;
		}
		if (m_dcBase._0024EDE(_1) == null)
		{
			_1 = 15752;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024TJe(int _1, int _1, out int _1)
	{
		if (!_0024tJe(_1, out _1))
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
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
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
			if (_0024fMc(wuDaoCupEntryInfo, configDataWuDaoCupLevelInfo.SectId, configDataWuDaoCupLevelInfo.Difficulty))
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
			if (num3 != _0024dMc(configDataWuDaoCupEntryInfo.ProsperityIds))
			{
				_1 = 15759;
				return false;
			}
			if (configDataWuDaoCupSectInfo.PreSectIds != null)
			{
				foreach (int preSectId in configDataWuDaoCupSectInfo.PreSectIds)
				{
					if (!_0024fMc(wuDaoCupEntryInfo, preSectId, num))
					{
						_1 = 15760;
						return false;
					}
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	private int _0024dMc(List<int> _1)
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

	protected bool _0024DMc(int _1, ConfigDataWuDaoCupLevelInfo _1, ConfigDataWuDaoCupEntryInfo _1, ConfigDataWuDaoCupSectInfo _1, out int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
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
			if (_0024fMc(wuDaoCupEntryInfo, _1.SectId, _1.Difficulty))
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
			if (num3 != _0024dMc(_1.ProsperityIds))
			{
				_1 = 15759;
				return false;
			}
			if (_1.PreSectIds != null)
			{
				foreach (int preSectId in _1.PreSectIds)
				{
					if (!_0024fMc(wuDaoCupEntryInfo, preSectId, num))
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

	public bool _0024uJe(int _1, int _1, out int _1)
	{
		if (!_0024tJe(_1, out _1))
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
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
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
		if (_0024fMc(wuDaoCupEntryInfo, configDataWuDaoCupLevelInfo.SectId, configDataWuDaoCupLevelInfo.Difficulty))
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
		WuDaoCupSectPassRecord wuDaoCupSectPassRecord = m_dcBase._0024FDE(_1, configDataWuDaoCupLevelInfo.SectId);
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

	public bool _0024UJe(int _1, out int _1)
	{
		if (!_0024tJe(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024vJe(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024tJe(_1, out _1))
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
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
		if (wuDaoCupEntryInfo == null || !_0024fMc(wuDaoCupEntryInfo, _1, wuDaoCupEntryInfo.CurrentDifficulty))
		{
			_1 = 15764;
			return false;
		}
		if (_1 == 0)
		{
			return true;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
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
				if (configDataWuDaoCupChampionBuffInfo != null && configDataWuDaoCupChampionBuffInfo.Career != staticActor._0024ibC())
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

	public List<int> _0024VJe(int _1)
	{
		List<int> list = new List<int>();
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (wuDaoCupEntryInfo == null || configDataWuDaoCupEntryInfo == null)
		{
			return list;
		}
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			if (ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId) != null)
			{
				int num = m_dcBase._0024GDE(_1, sectId);
				if (num > 0 && !list.Contains(num))
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	public bool _0024wJe(int _1, int _1, int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
		return _0024fMc(wuDaoCupEntryInfo, _1, _1);
	}

	public ConfigDataWuDaoCupEntryInfo _0024WJe(int _1)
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

	public void _0024xJe(int _1)
	{
		m_dcBase._0024KDE(_1);
		m_dcBase._0024LDE(_1);
		_0024EMc(_1);
	}

	public void _0024XJe(int _1, int _1)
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
				if (allLevel.Difficulty == _1 && !m_dcBase._0024fDE(_1, allLevel.ID))
				{
					int num = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(allLevel.Prosperity)?.Level ?? 0;
					m_dcBase._0024jDE(_1, allLevel.ID, sectId, _1, num, num, null);
				}
			}
		}
	}

	private void _0024eMc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_WuDaoCup)
		{
			ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = _0024WJe(_1._0024dCe());
			if (configDataWuDaoCupEntryInfo != null && m_dcBase._0024EDE(configDataWuDaoCupEntryInfo.ID) == null)
			{
				m_dcBase._0024LDE(configDataWuDaoCupEntryInfo.ID);
				_0024EMc(configDataWuDaoCupEntryInfo.ID);
			}
		}
	}

	private void _0024EMc(int _1)
	{
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
		if (wuDaoCupEntryInfo == null || wuDaoCupEntryInfo.CurrentDifficulty > 0)
		{
			return;
		}
		int num = m_compBasicCtxBase._0024VdD();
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
			m_dcBase._0024iDE(_1, num2);
		}
	}

	protected bool _0024fMc(WuDaoCupEntryInfo _1, int _1, int _1)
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

	protected void _0024FMc(int _1, int _1)
	{
		ConfigDataWuDaoCupLevelInfo configDataWuDaoCupLevelInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupLevelInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_WuDaoCup, _1, configDataWuDaoCupLevelInfo.BattleSceneId, _1);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_WuDaoCup, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024gMc(int _1, int _1, ConfigDataWuDaoCupLevelInfo _1, ConfigDataWuDaoCupSectInfo _1, bool _1, List<RewardSlotKey> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			int num = m_dcBase._0024HDE(_1);
			int num2 = (_1.IsChallenge ? num : (num + 1));
			int num3 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(_1.Prosperity)?.Level ?? 1;
			m_dcBase._0024jDE(_1, _1, _1.SectId, _1.Difficulty, num3, num2, _1);
		}
		m_compBattleBase._0024nfd();
		if (_1)
		{
			m_compBattleBase._0024aFd(BattleType.BattleType_WuDaoCup, _1, _1);
		}
		Dictionary<object, object> dictionary = new Dictionary<object, object>();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (_1 != null && _1.m_playerFormationList != null)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_compBasicCtxBase._0024PeD());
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
					int num4 = m_dcBase._0024GDE(_1, sectId);
					if (num4 > 0 && list2.Contains(num4))
					{
						list.Add(num4);
					}
				}
			}
		}
		dictionary.set_Item((object)"champion", (object)list);
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_WuDaoCup, _0024HMc(_1), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1, null, null, text);
	}

	protected void _0024GMc(int _1, int _1, ConfigDataWuDaoCupLevelInfo _1, ConfigDataWuDaoCupSectInfo _1, List<RewardSlotKey> _1)
	{
		int num = m_dcBase._0024HDE(_1);
		int num2 = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(_1.Prosperity)?.Level ?? 1;
		int num3 = (_1.IsChallenge ? num : (num + 1));
		m_dcBase._0024jDE(_1, _1, _1.SectId, _1.Difficulty, num2, num3, _1);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_WuDaoCup, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	protected void _0024hMc(int _1)
	{
		m_dcBase._0024IDE(_1);
	}

	private BattleControlType _0024HMc(BattleRecord _1)
	{
		if (_1 != null && _1.m_controlTypes != null && _1.m_controlTypes.Count > 0)
		{
			return _1.m_controlTypes.get_Item(0);
		}
		return BattleControlType.BattleControlType_Manual;
	}

	protected bool _0024iMc(int _1, int _1)
	{
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		if (configDataWuDaoCupEntryInfo == null)
		{
			return false;
		}
		WuDaoCupEntryInfo wuDaoCupEntryInfo = m_dcBase._0024EDE(_1);
		foreach (int sectId in configDataWuDaoCupEntryInfo.SectIds)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(sectId);
			if (configDataWuDaoCupSectInfo != null && !configDataWuDaoCupSectInfo.IsChallenge && !_0024fMc(wuDaoCupEntryInfo, sectId, _1))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_WuDaoCup;
	}

	public bool _0024NFd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024oFd(BattleType _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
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
		foreach (IStaticActor item2 in m_compCharacterBase._0024AhD())
		{
			int num2 = item2._0024QeC();
			CareerType item = _0024IMc(num2);
			if (configDataWuDaoCupSectInfo.BannedCareers.Contains((int)item))
			{
				yield return num2;
			}
		}
	}

	public BattleBase _0024OFd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024pFd(BattleType _1)
	{
	}

	public void _0024PFd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024qFd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024QFd(BattleType _1)
	{
		return true;
	}

	public bool _0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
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
				CareerType item = _0024IMc(item2.m_charIntanceInfo.m_charId);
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
				int key = (int)_0024IMc(item3.m_charIntanceInfo.m_charId);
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

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	public void _0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
		int num2 = m_compBattleBase._0024Gfd(2);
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
			int num3 = m_dcBase._0024GDE(num2, sectId);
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

	public void _0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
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

	public IEnumerable<int> _0024TFd(BattleType _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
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

	protected CareerType _0024IMc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1)?.Career ?? ((CareerType)(-1));
	}
}
