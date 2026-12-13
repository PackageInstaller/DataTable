using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSixXuanXuBase : GamePlayerCompBase, IGamePlayerCompSixXuanXuBase, IGamePlayerComp, IGamePlayerSixXuanXuBase, ICustomizedProviderForBattle
{
	protected ISixXuanXuDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompSixXuanXuBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "SixXuanXu";
	}

	public override void _0024ZVd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase != null)
				{
					ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = _0024Oee(iLBOperationalActivityBase._0024pIe());
					_0024qic(configDataSixXuanXuEntryInfo);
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
		m_dcBase = _0024fQB()._0024VQd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compBattleBase._0024Ikd(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase != null)
			{
				ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = _0024Oee(iLBOperationalActivityBase._0024pIe());
				_0024qic(configDataSixXuanXuEntryInfo);
			}
		};
		return true;
	}

	public bool _0024mee(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SixXuanXu, out _1))
		{
			return false;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo == null)
		{
			_1 = 16106;
			return false;
		}
		if (!configDataSixXuanXuEntryInfo.IsResident)
		{
			if (!m_compOperationalActivityBase._0024KAe(configDataSixXuanXuEntryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
			{
				return false;
			}
			ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo2 = _0024Oee(configDataSixXuanXuEntryInfo.ActivityId);
			if (configDataSixXuanXuEntryInfo2 == null || configDataSixXuanXuEntryInfo2.ID != _1)
			{
				_1 = 16107;
				return false;
			}
		}
		if (m_dcBase._0024whE(_1) == null)
		{
			_1 = 16108;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Mee(int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024mee(_1, out _1))
		{
			return false;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = m_dcBase._0024whE(_1);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		List<int> list = ((_1 == null) ? new List<int>() : new List<int>(_1));
		int num = _0024Nic(_1, configDataSixXuanXuEntryInfo);
		if (list.Count > num)
		{
			_1 = 16109;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool flag = false;
		foreach (int item in list)
		{
			ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(item);
			if (configDataSixXuanXuTalismanInfo == null)
			{
				_1 = 16110;
				return false;
			}
			if (configDataSixXuanXuTalismanInfo.IsDeriveTalisman)
			{
				_1 = 16112;
				return false;
			}
			if (configDataSixXuanXuTalismanInfo.GroupId != configDataSixXuanXuEntryInfo.TalismanGroupId)
			{
				_1 = 16111;
				return false;
			}
			if (!sixXuanXuEntryInfo.UnlockedTalismanIds.Contains(item))
			{
				_1 = 16112;
				return false;
			}
			if (!hashSet.Add(item))
			{
				_1 = 16113;
				return false;
			}
			if (configDataSixXuanXuTalismanInfo.DisableOthers)
			{
				flag = true;
			}
		}
		if (flag && list.Count > 1)
		{
			_1 = 16114;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024nee(int _1, int _1, out int _1)
	{
		if (!_0024mee(_1, out _1))
		{
			return false;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		if (configDataSixXuanXuLevelInfo == null)
		{
			_1 = 16101;
			return false;
		}
		if (configDataSixXuanXuLevelInfo.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId)
		{
			_1 = 16104;
			return false;
		}
		if (!configDataSixXuanXuEntryInfo.IsResident && configDataSixXuanXuLevelInfo.UnlockDayAfterActiveStart > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024wYD(configDataSixXuanXuEntryInfo.ActivityId, ActivtyOpenLimitFlag.InOperation);
			if (iLBOperationalActivityBase == null)
			{
				_1 = 16107;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase._0024RIe().AddDays(configDataSixXuanXuLevelInfo.UnlockDayAfterActiveStart);
			if (m_compBasicCtxBase._0024NTd() < dateTime)
			{
				_1 = 16115;
				return false;
			}
		}
		if (configDataSixXuanXuLevelInfo.PreLevelId > 0 && !m_dcBase._0024zhE(_1, configDataSixXuanXuLevelInfo.PreLevelId))
		{
			_1 = 16105;
			return false;
		}
		if (m_compPeakArenaBase != null && m_compPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Nee(int _1, int _1, out int _1)
	{
		if (!_0024mee(_1, out _1))
		{
			return false;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuLevelInfo == null)
		{
			_1 = 16101;
			return false;
		}
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuLevelInfo.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId)
		{
			_1 = 16104;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024oee(int _1, int _1, out int _1)
	{
		if (!_0024mee(_1, out _1))
		{
			return false;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		if (configDataSixXuanXuLevelInfo == null)
		{
			_1 = 16101;
			return false;
		}
		if (!_0024Oic(configDataSixXuanXuLevelInfo))
		{
			_1 = 16102;
			return false;
		}
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = m_dcBase._0024yhE(_1, _1);
		if (sixXuanXuLevelRecordInfo == null || sixXuanXuLevelRecordInfo.ChallengeRecord == null)
		{
			_1 = 16103;
			return false;
		}
		_1 = 0;
		return true;
	}

	public ConfigDataSixXuanXuEntryInfo _0024Oee(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSixXuanXuEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuEntryInfo())
		{
			if (item.Value.ActivityId == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public SixXuanXuEntryInfo _0024qee(int _1)
	{
		return m_dcBase._0024whE(_1);
	}

	public void _0024Qee(int _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		m_dcBase._0024HHE(_1);
		_0024qic(configDataSixXuanXuEntryInfo);
	}

	public void _0024ree(int _1, int _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo != null)
		{
			_0024lic(_1, _1, configDataSixXuanXuEntryInfo.LevelGroupId, new HashSet<int>());
			List<int> list = _0024nic(_1, configDataSixXuanXuEntryInfo);
			if (list.Count > 0)
			{
				m_dcBase._0024BHE(_1, list);
			}
			_0024sic(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements, _1, _0024Ric(_1), _1);
		}
	}

	private void _0024lic(int _1, int _1, int _1, HashSet<int> _1)
	{
		if (_1 <= 0 || !_1.Add(_1))
		{
			return;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		if (configDataSixXuanXuLevelInfo == null || configDataSixXuanXuLevelInfo.LevelGroupId != _1)
		{
			return;
		}
		if (configDataSixXuanXuLevelInfo.PreLevelId > 0 && !m_dcBase._0024zhE(_1, configDataSixXuanXuLevelInfo.PreLevelId))
		{
			_0024lic(_1, configDataSixXuanXuLevelInfo.PreLevelId, _1, _1);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSixXuanXuLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					m_compBattleBase._0024WJd(battleAchievementId);
				}
			}
		}
		m_dcBase._0024ZhE(_1, _1);
	}

	protected void _0024Lic(int _1, int _1)
	{
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		if (configDataSixXuanXuLevelInfo != null)
		{
			List<int> list = new List<int> { _1, configDataSixXuanXuLevelInfo.BattleSceneId, _1 };
			list.AddRange(m_dcBase._0024CHE(_1));
			m_compBattleBase._0024JJd(BattleType.BattleType_SixXuanXu, list.ToArray());
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_SixXuanXu, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected bool _0024mic(int _1, int _1)
	{
		if (m_compBattleBase._0024iJd() == BattleType.BattleType_SixXuanXu && m_compBattleBase._0024IJd(0) == _1)
		{
			return m_compBattleBase._0024IJd(2) == _1;
		}
		return false;
	}

	protected void _0024Mic(BattleType _1, BattleRecord _1, BattleResultStatInfo _1, int _1 = 0, int _1 = 0)
	{
		if (_1 != null)
		{
			BattleResultSixXuanXuExtraInfo battleResultSixXuanXuExtraInfo = ((_1 == null) ? null : new BattleResultSixXuanXuExtraInfo
			{
				EntryId = _1,
				LevelId = _1,
				MaxBattleRate = _1.m_sixXuanXuMaxBattleRate
			});
			m_compBattleBase._0024Ckd(_1, _1, _1?._0024MEb(), battleResultSixXuanXuExtraInfo);
		}
		m_compBattleBase._0024pJd();
	}

	protected List<int> _0024nic(int _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		List<int> list = new List<int>();
		if (_1 == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanInfo())
		{
			ConfigDataSixXuanXuTalismanInfo value = item.Value;
			if (value != null && !value.IsDeriveTalisman && !ConfigDataLoader.Instance.IsSixXuanXuDeriveTalisman(value.ID) && value.GroupId == _1.TalismanGroupId && !m_dcBase._0024cHE(_1, value.ID) && _0024Pee(_1, value.UnlockConditions))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	protected int _0024Nic(int _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanSlotInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanSlotInfo())
		{
			ConfigDataSixXuanXuTalismanSlotInfo value = item.Value;
			if (value.GroupId == _1.SlotGroupId && _0024Pee(_1, value.UnlockConditions))
			{
				num += Math.Max(0, value.SlotNum);
			}
		}
		return num;
	}

	protected List<ConfigDataSixXuanXuDamageRewardInfo> _0024oic(int _1, ConfigDataSixXuanXuEntryInfo _1, int _1)
	{
		List<ConfigDataSixXuanXuDamageRewardInfo> list = new List<ConfigDataSixXuanXuDamageRewardInfo>();
		if (_1 == null || _1.DamageRewardGroupId <= 0)
		{
			return list;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = m_dcBase._0024whE(_1);
		foreach (KeyValuePair<int, ConfigDataSixXuanXuDamageRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuDamageRewardInfo())
		{
			ConfigDataSixXuanXuDamageRewardInfo value = item.Value;
			if (value.GroupId == _1.DamageRewardGroupId && _1 >= value.NeedDamage && (sixXuanXuEntryInfo == null || !sixXuanXuEntryInfo.ClaimedDamageRewardStageIds.Contains(value.ID)))
			{
				list.Add(value);
			}
		}
		return list.OrderBy((ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo) => configDataSixXuanXuDamageRewardInfo.StageIndex).ToList();
	}

	protected bool _0024Oic(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_ChallengeSingle)
			{
				return _1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE;
			}
			return true;
		}
		return false;
	}

	protected bool _0024pic(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null)
		{
			return _1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_Big;
		}
		return false;
	}

	public bool _0024pee(int _1, SixXuanXuCondition _1)
	{
		if (_1 == null)
		{
			return true;
		}
		if (_1.Type == SixXuanXuUnlockType.SixXuanXuUnlockType_LevelCompleted)
		{
			return m_dcBase._0024zhE(_1, _1.P1);
		}
		return false;
	}

	public bool _0024Pee(int _1, IEnumerable<SixXuanXuCondition> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (SixXuanXuCondition item in _1)
		{
			if (!_0024pee(_1, item))
			{
				return false;
			}
		}
		return true;
	}

	private void _0024Pic(ILBOperationalActivityBase _1)
	{
		if (_1 != null)
		{
			ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = _0024Oee(_1._0024pIe());
			_0024qic(configDataSixXuanXuEntryInfo);
		}
	}

	private bool _0024qic(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 == null || m_dcBase._0024XhE(_1.ID))
		{
			return false;
		}
		if (!m_dcBase._0024WhE(_1.ID))
		{
			return false;
		}
		_0024Qic(_1.ID, _1);
		return true;
	}

	protected void _0024Qic(int _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		List<int> list = _0024nic(_1, _1);
		if (list.Count > 0)
		{
			m_dcBase._0024BHE(_1, list);
		}
	}

	protected void _0024ric(ConfigDataSixXuanXuLevelInfo _1, BattleResultStatInfo _1)
	{
		if (!_0024pic(_1) || _1 == null || _1.m_completedAchievementIds == null || _1.m_completedAchievementIds.Count == 0)
		{
			return;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId);
		if (configDataBattleSceneInfo == null || configDataBattleSceneInfo.BattleAchievementIds == null || configDataBattleSceneInfo.BattleAchievementIds.Count == 0)
		{
			return;
		}
		foreach (int completedAchievementId in _1.m_completedAchievementIds)
		{
			if (configDataBattleSceneInfo.BattleAchievementIds.Contains(completedAchievementId) && !m_compBattleBase._0024wJd(completedAchievementId))
			{
				m_compBattleBase._0024WJd(completedAchievementId);
			}
		}
	}

	protected int _0024Ric(int _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo == null)
		{
			return 0;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, ConfigDataSixXuanXuLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuLevelInfo())
		{
			ConfigDataSixXuanXuLevelInfo value = item.Value;
			if (value == null || value.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId || !_0024pic(value))
			{
				continue;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(value.BattleSceneId);
			if (configDataBattleSceneInfo == null || configDataBattleSceneInfo.BattleAchievementIds == null)
			{
				continue;
			}
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				hashSet.Add(battleAchievementId);
			}
		}
		int num = 0;
		foreach (int item2 in hashSet)
		{
			if (m_compBattleBase._0024wJd(item2))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024sic(MissionCompleteCondType _1, int _1, int _1, int _1)
	{
		if (m_compEventPipeBase != null)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SixXuanXuProgress, (int)_1, _1, _1, _1));
		}
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_SixXuanXu;
	}

	public bool _0024qkd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Qkd(BattleType _1)
	{
		int num = m_compBattleBase._0024IJd(0);
		int num2 = m_compBattleBase._0024IJd(2);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num);
		if (!_0024Oic(configDataSixXuanXuLevelInfo))
		{
			yield break;
		}
		HashSet<int> hashSet = m_dcBase._0024GHE(num2, num);
		foreach (int item in hashSet)
		{
			yield return item;
		}
	}

	public BattleBase _0024rkd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SixXuanXu(_1);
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
		if (_1 == null || _1.Count == 0)
		{
			_1 = 1086;
			return false;
		}
		int num = m_compBattleBase._0024IJd(0);
		int num2 = m_compBattleBase._0024IJd(2);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num);
		if (_0024Oic(configDataSixXuanXuLevelInfo))
		{
			HashSet<int> hashSet = m_dcBase._0024GHE(num2, num);
			foreach (PlayerTeamBattleFormationInfo.Item item in _1)
			{
				if (item != null && item.m_charIntanceInfo != null && hashSet.Contains(item.m_charIntanceInfo.m_charId))
				{
					_1 = 1086;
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
	}

	public void _0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024wkd(BattleType _1)
	{
		yield break;
	}
}
