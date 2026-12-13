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

	public override void _0024Vrd()
	{
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase != null)
				{
					ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = _0024QYD(iLBOperationalActivityBase._0024dCe());
					_0024QFc(configDataSixXuanXuEntryInfo);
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
		m_dcBase = _0024kPB()._0024Smd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compBattleBase._0024gFd(this);
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase != null)
			{
				ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = _0024QYD(iLBOperationalActivityBase._0024dCe());
				_0024QFc(configDataSixXuanXuEntryInfo);
			}
		};
		return true;
	}

	public bool _0024oYD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SixXuanXu, out _1))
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
			if (!m_compOperationalActivityBase._0024tvD(configDataSixXuanXuEntryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
			{
				return false;
			}
			ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo2 = _0024QYD(configDataSixXuanXuEntryInfo.ActivityId);
			if (configDataSixXuanXuEntryInfo2 == null || configDataSixXuanXuEntryInfo2.ID != _1)
			{
				_1 = 16107;
				return false;
			}
		}
		if (m_dcBase._0024NAE(_1) == null)
		{
			_1 = 16108;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024OYD(int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024oYD(_1, out _1))
		{
			return false;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = m_dcBase._0024NAE(_1);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		List<int> list = ((_1 == null) ? new List<int>() : new List<int>(_1));
		int num = _0024oFc(_1, configDataSixXuanXuEntryInfo);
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

	public bool _0024pYD(int _1, int _1, out int _1)
	{
		if (!_0024oYD(_1, out _1))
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
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024ETD(configDataSixXuanXuEntryInfo.ActivityId, ActivtyOpenLimitFlag.InOperation);
			if (iLBOperationalActivityBase == null)
			{
				_1 = 16107;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase._0024FCe().AddDays(configDataSixXuanXuLevelInfo.UnlockDayAfterActiveStart);
			if (m_compBasicCtxBase._0024Jpd() < dateTime)
			{
				_1 = 16115;
				return false;
			}
		}
		if (configDataSixXuanXuLevelInfo.PreLevelId > 0 && !m_dcBase._0024QAE(_1, configDataSixXuanXuLevelInfo.PreLevelId))
		{
			_1 = 16105;
			return false;
		}
		if (m_compPeakArenaBase != null && m_compPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024PYD(int _1, int _1, out int _1)
	{
		if (!_0024oYD(_1, out _1))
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

	public bool _0024qYD(int _1, int _1, out int _1)
	{
		if (!_0024oYD(_1, out _1))
		{
			return false;
		}
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		if (configDataSixXuanXuLevelInfo == null)
		{
			_1 = 16101;
			return false;
		}
		if (!_0024pFc(configDataSixXuanXuLevelInfo))
		{
			_1 = 16102;
			return false;
		}
		SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = m_dcBase._0024PAE(_1, _1);
		if (sixXuanXuLevelRecordInfo == null || sixXuanXuLevelRecordInfo.ChallengeRecord == null)
		{
			_1 = 16103;
			return false;
		}
		_1 = 0;
		return true;
	}

	public ConfigDataSixXuanXuEntryInfo _0024QYD(int _1)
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

	public SixXuanXuEntryInfo _0024sYD(int _1)
	{
		return m_dcBase._0024NAE(_1);
	}

	public void _0024SYD(int _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		m_dcBase._0024zAE(_1);
		_0024QFc(configDataSixXuanXuEntryInfo);
	}

	public void _0024tYD(int _1, int _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo != null)
		{
			_0024LFc(_1, _1, configDataSixXuanXuEntryInfo.LevelGroupId, new HashSet<int>());
			List<int> list = _0024NFc(_1, configDataSixXuanXuEntryInfo);
			if (list.Count > 0)
			{
				m_dcBase._0024tAE(_1, list);
			}
			_0024SFc(MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements, _1, _0024sFc(_1), _1);
		}
	}

	private void _0024LFc(int _1, int _1, int _1, HashSet<int> _1)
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
		if (configDataSixXuanXuLevelInfo.PreLevelId > 0 && !m_dcBase._0024QAE(_1, configDataSixXuanXuLevelInfo.PreLevelId))
		{
			_0024LFc(_1, configDataSixXuanXuLevelInfo.PreLevelId, _1, _1);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSixXuanXuLevelInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
				{
					m_compBattleBase._0024Ufd(battleAchievementId);
				}
			}
		}
		m_dcBase._0024rAE(_1, _1);
	}

	protected void _0024mFc(int _1, int _1)
	{
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		if (configDataSixXuanXuLevelInfo != null)
		{
			List<int> list = new List<int> { _1, configDataSixXuanXuLevelInfo.BattleSceneId, _1 };
			list.AddRange(m_dcBase._0024uAE(_1));
			m_compBattleBase._0024Hfd(BattleType.BattleType_SixXuanXu, list.ToArray());
			m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_SixXuanXu, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
	}

	protected bool _0024MFc(int _1, int _1)
	{
		if (m_compBattleBase._0024gfd() == BattleType.BattleType_SixXuanXu && m_compBattleBase._0024Gfd(0) == _1)
		{
			return m_compBattleBase._0024Gfd(2) == _1;
		}
		return false;
	}

	protected void _0024nFc(BattleType _1, BattleRecord _1, BattleResultStatInfo _1, int _1 = 0, int _1 = 0)
	{
		if (_1 != null)
		{
			BattleResultSixXuanXuExtraInfo battleResultSixXuanXuExtraInfo = ((_1 == null) ? null : new BattleResultSixXuanXuExtraInfo
			{
				EntryId = _1,
				LevelId = _1,
				MaxBattleRate = _1.m_sixXuanXuMaxBattleRate
			});
			m_compBattleBase._0024aFd(_1, _1, _1?._0024lEb(), battleResultSixXuanXuExtraInfo);
		}
		m_compBattleBase._0024nfd();
	}

	protected List<int> _0024NFc(int _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		List<int> list = new List<int>();
		if (_1 == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanInfo())
		{
			ConfigDataSixXuanXuTalismanInfo value = item.Value;
			if (value != null && !value.IsDeriveTalisman && !ConfigDataLoader.Instance.IsSixXuanXuDeriveTalisman(value.ID) && value.GroupId == _1.TalismanGroupId && !m_dcBase._0024TAE(_1, value.ID) && _0024RYD(_1, value.UnlockConditions))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	protected int _0024oFc(int _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanSlotInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanSlotInfo())
		{
			ConfigDataSixXuanXuTalismanSlotInfo value = item.Value;
			if (value.GroupId == _1.SlotGroupId && _0024RYD(_1, value.UnlockConditions))
			{
				num += Math.Max(0, value.SlotNum);
			}
		}
		return num;
	}

	protected List<ConfigDataSixXuanXuDamageRewardInfo> _0024OFc(int _1, ConfigDataSixXuanXuEntryInfo _1, int _1)
	{
		List<ConfigDataSixXuanXuDamageRewardInfo> list = new List<ConfigDataSixXuanXuDamageRewardInfo>();
		if (_1 == null || _1.DamageRewardGroupId <= 0)
		{
			return list;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = m_dcBase._0024NAE(_1);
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

	protected bool _0024pFc(ConfigDataSixXuanXuLevelInfo _1)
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

	protected bool _0024PFc(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null)
		{
			return _1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_Big;
		}
		return false;
	}

	public bool _0024rYD(int _1, SixXuanXuCondition _1)
	{
		if (_1 == null)
		{
			return true;
		}
		if (_1.Type == SixXuanXuUnlockType.SixXuanXuUnlockType_LevelCompleted)
		{
			return m_dcBase._0024QAE(_1, _1.P1);
		}
		return false;
	}

	public bool _0024RYD(int _1, IEnumerable<SixXuanXuCondition> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (SixXuanXuCondition item in _1)
		{
			if (!_0024rYD(_1, item))
			{
				return false;
			}
		}
		return true;
	}

	private void _0024qFc(ILBOperationalActivityBase _1)
	{
		if (_1 != null)
		{
			ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = _0024QYD(_1._0024dCe());
			_0024QFc(configDataSixXuanXuEntryInfo);
		}
	}

	private bool _0024QFc(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 == null || m_dcBase._0024pAE(_1.ID))
		{
			return false;
		}
		if (!m_dcBase._0024oAE(_1.ID))
		{
			return false;
		}
		_0024rFc(_1.ID, _1);
		return true;
	}

	protected void _0024rFc(int _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		List<int> list = _0024NFc(_1, _1);
		if (list.Count > 0)
		{
			m_dcBase._0024tAE(_1, list);
		}
	}

	protected void _0024RFc(ConfigDataSixXuanXuLevelInfo _1, BattleResultStatInfo _1)
	{
		if (!_0024PFc(_1) || _1 == null || _1.m_completedAchievementIds == null || _1.m_completedAchievementIds.Count == 0)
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
			if (configDataBattleSceneInfo.BattleAchievementIds.Contains(completedAchievementId) && !m_compBattleBase._0024ufd(completedAchievementId))
			{
				m_compBattleBase._0024Ufd(completedAchievementId);
			}
		}
	}

	protected int _0024sFc(int _1)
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
			if (value == null || value.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId || !_0024PFc(value))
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
			if (m_compBattleBase._0024ufd(item2))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024SFc(MissionCompleteCondType _1, int _1, int _1, int _1)
	{
		if (m_compEventPipeBase != null)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SixXuanXuProgress, (int)_1, _1, _1, _1));
		}
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_SixXuanXu;
	}

	public bool _0024NFd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024oFd(BattleType _1)
	{
		int num = m_compBattleBase._0024Gfd(0);
		int num2 = m_compBattleBase._0024Gfd(2);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num);
		if (!_0024pFc(configDataSixXuanXuLevelInfo))
		{
			yield break;
		}
		HashSet<int> hashSet = m_dcBase._0024yAE(num2, num);
		foreach (int item in hashSet)
		{
			yield return item;
		}
	}

	public BattleBase _0024OFd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SixXuanXu(_1);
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
		if (_1 == null || _1.Count == 0)
		{
			_1 = 1086;
			return false;
		}
		int num = m_compBattleBase._0024Gfd(0);
		int num2 = m_compBattleBase._0024Gfd(2);
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num);
		if (_0024pFc(configDataSixXuanXuLevelInfo))
		{
			HashSet<int> hashSet = m_dcBase._0024yAE(num2, num);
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
	}

	public void _0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024TFd(BattleType _1)
	{
		yield break;
	}
}
