using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompJiuruCompanionBase : GamePlayerCompBase, IGamePlayerCompJiuruCompanionBase, IGamePlayerComp, IGamePlayerJiuruCompanionBase, ICustomizedProviderForBattle
{
	private IJiuruCompanionDataContainerBase _0024Dnb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompBattleBase _0024enb;

	private IOperateLog _0024Enb;

	protected GamePlayerCompJiuruCompanionBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "JiuruCompanion";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
			{
				_0024Dnb._0024NCE();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Dnb = _0024NrB()._0024MRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024enb = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024Enb = _0024NrB()._0024bQD().GetOperateLog();
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
			{
				_0024Dnb._0024NCE();
			}
		};
		_0024enb._0024Kld(this);
		return true;
	}

	public bool _0024dDe(int p1, out int p2)
	{
		if (!_0024DZB(p1, out p2, null))
		{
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

	public bool _0024DDe(int p1, out int p2)
	{
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = new JiuruCompanionEnterInfo();
		if (!_0024DZB(p1, out p2, jiuruCompanionEnterInfo))
		{
			return false;
		}
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo2 = _0024Dnb._0024MCE(jiuruCompanionEnterInfo.EnterType);
		if (jiuruCompanionEnterInfo2 == null || JiuruCompanionEnterInfo._0024oJb(jiuruCompanionEnterInfo2, jiuruCompanionEnterInfo))
		{
			p2 = 14677;
			return false;
		}
		return true;
	}

	public bool _0024eDe(out int p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_JiuruCompanion, out p1))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_JiuruCompanion, out p1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		return true;
	}

	private void _0024dZB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
		{
			_0024Dnb._0024NCE();
		}
	}

	private bool _0024DZB(int p1, out int p2, JiuruCompanionEnterInfo p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_JiuruCompanion, out p2))
		{
			return false;
		}
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(p1);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			p2 = 14670;
			return false;
		}
		if (_0024Dnb._0024LCE((int)configDataJiuruCompanionLevelInfo.EnterType))
		{
			p2 = 14671;
			return false;
		}
		ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
		if (configDataJiuruCompanionDifficultyInfo == null)
		{
			p2 = 14672;
			return false;
		}
		if (_0024Dnb._0024KCE() < configDataJiuruCompanionDifficultyInfo.Level)
		{
			p2 = 14673;
			return false;
		}
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(configDataJiuruCompanionDifficultyInfo.GradeId);
		if (configDataJiuruCompanionGradeInfo == null)
		{
			p2 = 14674;
			return false;
		}
		if (_0024Dnb._0024lCE(configDataJiuruCompanionGradeInfo.ID))
		{
			p2 = 14675;
			return false;
		}
		if (configDataJiuruCompanionGradeInfo.PreGradeId != 0 && !_0024Dnb._0024lCE(configDataJiuruCompanionGradeInfo.PreGradeId))
		{
			p2 = 14676;
			return false;
		}
		if (!m_compOperationalActivityBase._0024MBe(configDataJiuruCompanionGradeInfo.ActivityId, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (p3 != null)
		{
			p3.EnterType = (int)configDataJiuruCompanionLevelInfo.EnterType;
			p3.Grade = configDataJiuruCompanionDifficultyInfo.GradeId;
			p3.DifficultyLevel = configDataJiuruCompanionDifficultyInfo.Level;
		}
		return true;
	}

	protected void _0024eZB(int p1)
	{
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(p1);
		_0024enb._0024LKd(BattleType.BattleType_JiuruCompanion, p1, configDataJiuruCompanionLevelInfo.BattleSceneId);
		_0024Enb.OutputFightOperateLog(p1, BattleType.BattleType_JiuruCompanion, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024EZB(int p1, int p2, int p3, int p4, bool p5, List<int> p6, BattleRecord p7, BattleStatisticsInfo p8)
	{
		if (p5)
		{
			_0024Dnb._0024mCE(p2, p3, p4, p6);
		}
		_0024enb._0024rKd();
		if (p5)
		{
			_0024enb._0024Eld(BattleType.BattleType_JiuruCompanion, p7, p8);
		}
		_0024Enb.OutputFightOperateLog(p1, BattleType.BattleType_JiuruCompanion, p7.m_controlTypes.get_Item(0), p5 ? BattleResult.Win : BattleResult.Fail, p7, p8);
	}

	protected void _0024fZB(int p1, int p2, int p3, int p4, List<int> p5)
	{
		_0024Dnb._0024mCE(p2, p3, p4, p5);
		_0024Enb.OutputFightOperateLog(p1, BattleType.BattleType_JiuruCompanion, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	protected void _0024FZB()
	{
		_0024Dnb._0024nCE();
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_JiuruCompanion;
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
	}

	public void _0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int p5 = _0024enb._0024KKd(0);
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(p5);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			return;
		}
		foreach (int affix in configDataJiuruCompanionLevelInfo.AffixList)
		{
			ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(affix);
			if (configDataJiuruCompanionAffixInfo != null && configDataJiuruCompanionAffixInfo.Type == AffixType.AffixType_Buff)
			{
				switch (configDataJiuruCompanionAffixInfo.EffectTarget)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					p3.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					p4.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					p3.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					p4.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					break;
				}
			}
		}
	}

	public IEnumerable<int> _0024yld(BattleType p1)
	{
		int p2 = _0024enb._0024KKd(0);
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(p2);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (int affix in configDataJiuruCompanionLevelInfo.AffixList)
		{
			ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(affix);
			if (configDataJiuruCompanionAffixInfo != null && configDataJiuruCompanionAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				list.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
			}
		}
		return list;
	}
}
