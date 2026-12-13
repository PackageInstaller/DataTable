using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompAbyssReappearBase : GamePlayerCompBase, IGamePlayerCompAbyssReappearBase, IGamePlayerComp, IGamePlayerAbyssReappearBase, ICustomizedProviderForBattle
{
	private IAbyssReappearDataContainerBase _0024CFb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	protected const int PercentDenominator = 10000;

	protected GamePlayerCompAbyssReappearBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "AbyssReappear";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024CFb = _0024kPB()._0024Jmd();
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public bool _0024gAD(int _1, out int _1)
	{
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(_1, out var _))
		{
			_1 = 14810;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (dateTime < iLBOperationalActivityBase._0024FCe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024gCe())
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024GAD(int _1, int _1, out int _1)
	{
		int num = _0024iJB();
		if (!_0024gAD(num, out _1))
		{
			return false;
		}
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024IJB(num);
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
		if (configDataAbyssReappearContent == null || configDataAbyssReappearLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataAbyssReappearContent.LevelIdList.Contains(_1))
		{
			_1 = 14812;
			return false;
		}
		if (_1 < 0 || _1 >= configDataAbyssReappearLevelInfo.DamageRewards.Count)
		{
			_1 = 14812;
			return false;
		}
		if (_0024CFb._0024rle(_1) < configDataAbyssReappearLevelInfo.DamageRewards.get_Item(_1).EvaluateValue)
		{
			_1 = 14814;
			return false;
		}
		if (_0024CFb._0024sle(_1) >= _1)
		{
			_1 = 14813;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024hAD(int _1, out int _1)
	{
		int num = _0024iJB();
		if (!_0024gAD(num, out _1))
		{
			return false;
		}
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024IJB(num);
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
		if (configDataAbyssReappearContent == null || configDataAbyssReappearLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataAbyssReappearContent.LevelIdList.Contains(_1))
		{
			_1 = 14812;
			return false;
		}
		if (!_0024hJB(configDataAbyssReappearLevelInfo.Conditions))
		{
			_1 = 14811;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public void _0024HAD(int _1)
	{
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
		switch (configDataAbyssReappearLevelInfo.LevelType)
		{
		case AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower:
		{
			int num = 10000;
			_0024CFb._0024Rle(_1, num);
			break;
		}
		case AbyssReappearLevelType.AbyssReappearLevelType_Endless:
		{
			int evaluateValue = configDataAbyssReappearLevelInfo.DamageRewards.LastOrDefault().EvaluateValue;
			_0024CFb._0024Rle(_1, evaluateValue);
			break;
		}
		}
	}

	public void _0024iAD(int _1)
	{
		foreach (int levelId in _0024IJB(_1).LevelIdList)
		{
			_0024CFb._0024Ple(levelId);
		}
	}

	protected void _0024FJB(int _1)
	{
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_AbyssReappear, _1, configDataAbyssReappearLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbyssReappear, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024gJB(int _1, BattleRecord _1, BattleResultStatInfo _1, out List<CharSimpleInfo> _1)
	{
		_1 = null;
		bool flag = _1._0024Zeb(m_compBasicCtxBase._0024PeD());
		BattleStatisticsInfo battleStatisticsInfo = _1._0024lEb();
		if (flag)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
			int num = _1._0024mEb(m_compBasicCtxBase._0024PeD());
			if (num > 0 && num >= _0024CFb._0024qle(_1))
			{
				_0024CFb._0024Qle(_1, num);
				if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless)
				{
					_1 = _1._0024kEb(m_compBasicCtxBase._0024PeD()).Select((int num3, int num4) => m_compCharacterBase._0024ahD(num3)._0024OGD()).ToList();
					if (_1.Count == 0)
					{
						DebugUtility._0024Pdb("GamePlayerCompAbyssReappearBase::OnAbyssReappearBattleFinish charSimpleInfos is empty");
					}
					GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbyssReappearTopDamage, _1, num);
					m_compEventPipeBase._0024AnD(gameEventDefault);
				}
			}
			switch (configDataAbyssReappearLevelInfo.LevelType)
			{
			case AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower:
			{
				if (_1._0024MEb(out var _2))
				{
					int num2 = 10000 - _2;
					if (num2 > _0024CFb._0024rle(_1))
					{
						_0024CFb._0024Rle(_1, num2);
					}
				}
				else
				{
					_0024MPB("AbyssReappear LevelId:{0} BattleResultStateInfo doesn't exist boss info", _1);
				}
				break;
			}
			case AbyssReappearLevelType.AbyssReappearLevelType_Endless:
				if (num > _0024CFb._0024rle(_1))
				{
					_0024CFb._0024Rle(_1, num);
				}
				break;
			}
			m_compBattleBase._0024aFd(BattleType.BattleType_AbyssReappear, _1, battleStatisticsInfo);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AbyssReappearBattleFinish, _1));
		m_compBattleBase._0024nfd();
		m_operateLog.OutputFightOperateLog(_1.m_battleSceneId, BattleType.BattleType_AbyssReappear, _1.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, _1, battleStatisticsInfo);
	}

	protected void _0024GJB(int _1, int _1)
	{
		_0024CFb._0024Sle(_1, _1);
	}

	protected bool _0024hJB(List<AbyssReappearCondInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (AbyssReappearCondInfo item in _1)
		{
			if (!_0024HJB(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024HJB(AbyssReappearCondInfo _1)
	{
		if (_1.CondType == AbyssReappearConditionType.AbyssReappearConditionType_ClaimedAllLevelReward)
		{
			AbyssReappearLevelInfo abyssReappearLevelInfo = _0024CFb._0024ple(_1.P1);
			if (abyssReappearLevelInfo == null)
			{
				return false;
			}
			int count = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(abyssReappearLevelInfo.LevelId).DamageRewards.Count;
			if (abyssReappearLevelInfo.ClaimedTopRewardIndex >= count - 1)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	protected int _0024iJB()
	{
		return m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_AbyssReappear)?._0024dCe() ?? 0;
	}

	protected ConfigDataAbyssReappearContent _0024IJB(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024dCe(), out var value))
		{
			return null;
		}
		return value;
	}

	protected int _0024jJB()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_AbyssReappear;
	}

	public bool _0024NFd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024oFd(BattleType _1)
	{
		return null;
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
		return false;
	}

	public bool _0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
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
		if (_1 == null || _1 != BattleType.BattleType_AbyssReappear)
		{
			return;
		}
		int num = _0024jJB();
		if (ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(num) == null)
		{
			return;
		}
		int num2 = _0024iJB();
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024IJB(num2);
		if (configDataAbyssReappearContent == null)
		{
			return;
		}
		foreach (int upCharacterInfoId in configDataAbyssReappearContent.UpCharacterInfoIdList)
		{
			ConfigDataAbyssReappearUpCharacterInfo configDataAbyssReappearUpCharacterInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearUpCharacterInfo(upCharacterInfoId);
			foreach (int bufId in configDataAbyssReappearUpCharacterInfo.BufIds)
			{
				ParticularBufInfo item = new ParticularBufInfo
				{
					BufId = bufId,
					BufSrcType = BufSrcType.AbyssReappearUpChar,
					CharId = configDataAbyssReappearUpCharacterInfo.CharId
				};
				_1.Add(item);
			}
		}
	}

	public void _0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024TFd(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
