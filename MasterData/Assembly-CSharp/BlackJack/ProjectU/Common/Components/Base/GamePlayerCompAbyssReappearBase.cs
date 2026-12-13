using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompAbyssReappearBase : GamePlayerCompBase, IGamePlayerCompAbyssReappearBase, IGamePlayerComp, IGamePlayerAbyssReappearBase, ICustomizedProviderForBattle
{
	private IAbyssReappearDataContainerBase _0024cHb;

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
		_0024cHb = _0024fQB()._0024MQd();
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public bool _0024EFD(int _1, out int _1)
	{
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(_1, out var _))
		{
			_1 = 14810;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (dateTime < iLBOperationalActivityBase._0024RIe())
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024sIe())
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024fFD(int _1, int _1, out int _1)
	{
		int num = _0024hKB();
		if (!_0024EFD(num, out _1))
		{
			return false;
		}
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024HKB(num);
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
		if (_0024cHb._0024lRe(_1) < configDataAbyssReappearLevelInfo.DamageRewards.get_Item(_1).EvaluateValue)
		{
			_1 = 14814;
			return false;
		}
		if (_0024cHb._0024mRe(_1) >= _1)
		{
			_1 = 14813;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024FFD(int _1, out int _1)
	{
		int num = _0024hKB();
		if (!_0024EFD(num, out _1))
		{
			return false;
		}
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024HKB(num);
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
		if (!_0024gKB(configDataAbyssReappearLevelInfo.Conditions))
		{
			_1 = 14811;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public void _0024gFD(int _1)
	{
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
		switch (configDataAbyssReappearLevelInfo.LevelType)
		{
		case AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower:
		{
			int num = 10000;
			_0024cHb._0024LRe(_1, num);
			break;
		}
		case AbyssReappearLevelType.AbyssReappearLevelType_Endless:
		{
			int evaluateValue = configDataAbyssReappearLevelInfo.DamageRewards.LastOrDefault().EvaluateValue;
			_0024cHb._0024LRe(_1, evaluateValue);
			break;
		}
		}
	}

	public void _0024GFD(int _1)
	{
		foreach (int levelId in _0024HKB(_1).LevelIdList)
		{
			_0024cHb._0024JRe(levelId);
		}
	}

	protected void _0024EKB(int _1)
	{
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_AbyssReappear, _1, configDataAbyssReappearLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbyssReappear, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024fKB(int _1, BattleRecord _1, BattleResultStatInfo _1, out List<CharSimpleInfo> _1)
	{
		_1 = null;
		bool flag = _1._0024bEb(m_compBasicCtxBase._0024ojD());
		BattleStatisticsInfo battleStatisticsInfo = _1._0024MEb();
		if (flag)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
			int num = _1._0024NEb(m_compBasicCtxBase._0024ojD());
			if (num > 0 && num >= _0024cHb._0024kRe(_1))
			{
				_0024cHb._0024KRe(_1, num);
				if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless)
				{
					_1 = _1._0024LEb(m_compBasicCtxBase._0024ojD()).Select((int num3, int num4) => m_compCharacterBase._0024qmD(num3)._0024nLD()).ToList();
					if (_1.Count == 0)
					{
						DebugUtility._0024rdb("GamePlayerCompAbyssReappearBase::OnAbyssReappearBattleFinish charSimpleInfos is empty");
					}
					GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbyssReappearTopDamage, _1, num);
					m_compEventPipeBase._0024QsD(gameEventDefault);
				}
			}
			switch (configDataAbyssReappearLevelInfo.LevelType)
			{
			case AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower:
			{
				if (_1._0024oEb(out var _2))
				{
					int num2 = 10000 - _2;
					if (num2 > _0024cHb._0024lRe(_1))
					{
						_0024cHb._0024LRe(_1, num2);
					}
				}
				else
				{
					_0024HQB("AbyssReappear LevelId:{0} BattleResultStateInfo doesn't exist boss info", _1);
				}
				break;
			}
			case AbyssReappearLevelType.AbyssReappearLevelType_Endless:
				if (num > _0024cHb._0024lRe(_1))
				{
					_0024cHb._0024LRe(_1, num);
				}
				break;
			}
			m_compBattleBase._0024Ckd(BattleType.BattleType_AbyssReappear, _1, battleStatisticsInfo);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AbyssReappearBattleFinish, _1));
		m_compBattleBase._0024pJd();
		m_operateLog.OutputFightOperateLog(_1.m_battleSceneId, BattleType.BattleType_AbyssReappear, _1.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, _1, battleStatisticsInfo);
	}

	protected void _0024FKB(int _1, int _1)
	{
		_0024cHb._0024MRe(_1, _1);
	}

	protected bool _0024gKB(List<AbyssReappearCondInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (AbyssReappearCondInfo item in _1)
		{
			if (!_0024GKB(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024GKB(AbyssReappearCondInfo _1)
	{
		if (_1.CondType == AbyssReappearConditionType.AbyssReappearConditionType_ClaimedAllLevelReward)
		{
			AbyssReappearLevelInfo abyssReappearLevelInfo = _0024cHb._0024jRe(_1.P1);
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

	protected int _0024hKB()
	{
		return m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_AbyssReappear)?._0024pIe() ?? 0;
	}

	protected ConfigDataAbyssReappearContent _0024HKB(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value))
		{
			return null;
		}
		return value;
	}

	protected int _0024iKB()
	{
		return m_compBattleBase._0024IJd(0);
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_AbyssReappear;
	}

	public bool _0024qkd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Qkd(BattleType _1)
	{
		return null;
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
		return false;
	}

	public bool _0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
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
		if (_1 == null || _1 != BattleType.BattleType_AbyssReappear)
		{
			return;
		}
		int num = _0024iKB();
		if (ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(num) == null)
		{
			return;
		}
		int num2 = _0024hKB();
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024HKB(num2);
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

	public void _0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	public IEnumerable<int> _0024wkd(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
