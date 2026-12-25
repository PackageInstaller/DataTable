using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompAbyssReappearBase : GamePlayerCompBase, IGamePlayerCompAbyssReappearBase, IGamePlayerComp, IGamePlayerAbyssReappearBase, ICustomizedProviderForBattle
{
	private IAbyssReappearDataContainerBase _0024ZHb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	protected const int PercentDenominator = 10000;

	protected GamePlayerCompAbyssReappearBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024ZHb = _0024NrB()._0024ORd();
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public bool _0024GGD(int p1, out int p2)
	{
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(p1, out var _))
		{
			p2 = 14810;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6907;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Mke())
		{
			p2 = 6955;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (dateTime < iLBOperationalActivityBase._0024Gke())
		{
			p2 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024hke())
		{
			p2 = 6916;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024hGD(int p1, int p2, out int p3)
	{
		int p4 = _0024PlB();
		if (!_0024GGD(p4, out p3))
		{
			return false;
		}
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024qlB(p4);
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p1);
		if (configDataAbyssReappearContent == null || configDataAbyssReappearLevelInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (!configDataAbyssReappearContent.LevelIdList.Contains(p1))
		{
			p3 = 14812;
			return false;
		}
		if (p2 < 0 || p2 >= configDataAbyssReappearLevelInfo.DamageRewards.Count)
		{
			p3 = 14812;
			return false;
		}
		if (_0024ZHb._0024ate(p1) < configDataAbyssReappearLevelInfo.DamageRewards.get_Item(p2).EvaluateValue)
		{
			p3 = 14814;
			return false;
		}
		if (_0024ZHb._0024bte(p1) >= p2)
		{
			p3 = 14813;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024HGD(int p1, out int p2)
	{
		int p3 = _0024PlB();
		if (!_0024GGD(p3, out p2))
		{
			return false;
		}
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024qlB(p3);
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p1);
		if (configDataAbyssReappearContent == null || configDataAbyssReappearLevelInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (!configDataAbyssReappearContent.LevelIdList.Contains(p1))
		{
			p2 = 14812;
			return false;
		}
		if (!_0024OlB(configDataAbyssReappearLevelInfo.Conditions))
		{
			p2 = 14811;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		return true;
	}

	public void _0024iGD(int p1)
	{
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p1);
		switch (configDataAbyssReappearLevelInfo.LevelType)
		{
		case AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower:
		{
			int p2 = 10000;
			_0024ZHb._0024Ate(p1, p2);
			break;
		}
		case AbyssReappearLevelType.AbyssReappearLevelType_Endless:
		{
			int evaluateValue = configDataAbyssReappearLevelInfo.DamageRewards.LastOrDefault().EvaluateValue;
			_0024ZHb._0024Ate(p1, evaluateValue);
			break;
		}
		}
	}

	public void _0024IGD(int p1)
	{
		foreach (int levelId in _0024qlB(p1).LevelIdList)
		{
			_0024ZHb._0024YSe(levelId);
		}
	}

	protected void _0024nlB(int p1)
	{
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_AbyssReappear, p1, configDataAbyssReappearLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_AbyssReappear, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024NlB(int p1, BattleRecord p2, BattleResultStatInfo p3, out List<CharSimpleInfo> p4)
	{
		p4 = null;
		bool flag = p2._0024hfb(m_compBasicCtxBase._0024qkD());
		BattleStatisticsInfo battleStatisticsInfo = p3._0024Sfb();
		if (flag)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p1);
			int num = p3._0024Tfb(m_compBasicCtxBase._0024qkD());
			if (num > 0 && num >= _0024ZHb._0024zSe(p1))
			{
				_0024ZHb._0024ZSe(p1, num);
				if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless)
				{
					p4 = p3._0024Rfb(m_compBasicCtxBase._0024qkD()).Select((int p7, int num3) => m_compCharacterBase._0024snD(p7)._0024pMD()).ToList();
					if (p4.Count == 0)
					{
						DebugUtility._0024WDb("GamePlayerCompAbyssReappearBase::OnAbyssReappearBattleFinish charSimpleInfos is empty");
					}
					GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.AbyssReappearTopDamage, p1, num);
					m_compEventPipeBase._0024StD(p5);
				}
			}
			switch (configDataAbyssReappearLevelInfo.LevelType)
			{
			case AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower:
			{
				if (p3._0024ufb(out var p6))
				{
					int num2 = 10000 - p6;
					if (num2 > _0024ZHb._0024ate(p1))
					{
						_0024ZHb._0024Ate(p1, num2);
					}
				}
				else
				{
					_0024qrB("AbyssReappear LevelId:{0} BattleResultStateInfo doesn't exist boss info", p1);
				}
				break;
			}
			case AbyssReappearLevelType.AbyssReappearLevelType_Endless:
				if (num > _0024ZHb._0024ate(p1))
				{
					_0024ZHb._0024Ate(p1, num);
				}
				break;
			}
			m_compBattleBase._0024Eld(BattleType.BattleType_AbyssReappear, p2, battleStatisticsInfo);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AbyssReappearBattleFinish, p1));
		m_compBattleBase._0024rKd();
		m_operateLog.OutputFightOperateLog(p2.m_battleSceneId, BattleType.BattleType_AbyssReappear, p2.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, p2, battleStatisticsInfo);
	}

	protected void _0024olB(int p1, int p2)
	{
		_0024ZHb._0024Bte(p1, p2);
	}

	protected bool _0024OlB(List<AbyssReappearCondInfo> p1)
	{
		if (p1 == null)
		{
			return true;
		}
		foreach (AbyssReappearCondInfo item in p1)
		{
			if (!_0024plB(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024plB(AbyssReappearCondInfo p1)
	{
		if (p1.CondType == AbyssReappearConditionType.AbyssReappearConditionType_ClaimedAllLevelReward)
		{
			AbyssReappearLevelInfo abyssReappearLevelInfo = _0024ZHb._0024ySe(p1.P1);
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

	protected int _0024PlB()
	{
		return m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_AbyssReappear)?._0024eke() ?? 0;
	}

	protected ConfigDataAbyssReappearContent _0024qlB(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		if (!ConfigDataAbyssReappearContent.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024eke(), out var value))
		{
			return null;
		}
		return value;
	}

	protected int _0024QlB()
	{
		return m_compBattleBase._0024KKd(0);
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_AbyssReappear;
	}

	public bool _0024sld(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Sld(BattleType p1)
	{
		return null;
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
		return false;
	}

	public bool _0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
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
		if (p3 == null || p1 != BattleType.BattleType_AbyssReappear)
		{
			return;
		}
		int p5 = _0024QlB();
		if (ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p5) == null)
		{
			return;
		}
		int p6 = _0024PlB();
		ConfigDataAbyssReappearContent configDataAbyssReappearContent = _0024qlB(p6);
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
				p3.Add(item);
			}
		}
	}

	public void _0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	public IEnumerable<int> _0024yld(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}
}
