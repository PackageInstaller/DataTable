using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEightDiagramBase : GamePlayerCompBase, IGamePlayerCompEightDiagramBase, IGamePlayerComp, IGamePlayerEightDiagramBase, ICustomizedProviderForBattle
{
	private IEightDiagramDataContainerBase _0024Ekb;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompBattleBase _0024fkb;

	private IOperateLog _0024Fkb;

	protected GamePlayerCompEightDiagramBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "EightDiagram";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_EightDiagram)
			{
				_0024Ekb._0024tYe();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Ekb = _0024NrB()._0024oRd();
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024fkb = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024Fkb = _0024NrB()._0024bQD().GetOperateLog();
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_EightDiagram)
			{
				_0024Ekb._0024tYe();
			}
		};
		_0024fkb._0024Kld(this);
		return true;
	}

	public bool _0024rRD(int p1, bool p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_EightDiagram, out p3))
		{
			return false;
		}
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p1);
		if (configDataEightDiagramLevelInfo == null)
		{
			p3 = 14801;
			return false;
		}
		ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			p3 = 14800;
			return false;
		}
		if (!m_compActivityBase._0024MBe(entryInfo.ActivityId, out p3, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (p2 && !_0024Ekb._0024wYe(p1, p2) && configDataEightDiagramLevelInfo.CostEnergy > 0 && !m_compBasicBase._0024BJD(configDataEightDiagramLevelInfo.CostEnergy))
		{
			p3 = 2005;
			return false;
		}
		if (configDataEightDiagramLevelInfo.Boss)
		{
			foreach (int level in entryInfo.LevelList)
			{
				if (level != p1 && !_0024Ekb._0024uYe(level))
				{
					p3 = 14806;
					return false;
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024RRD(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_EightDiagram, out p2))
		{
			return false;
		}
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p1);
		if (configDataEightDiagramLevelInfo == null)
		{
			p2 = 14801;
			return false;
		}
		ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			p2 = 14800;
			return false;
		}
		if (!m_compActivityBase._0024MBe(entryInfo.ActivityId, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024Ekb._0024uYe(p1))
		{
			p2 = 14802;
			return false;
		}
		return true;
	}

	public void _0024sRD()
	{
		_0024Ekb._0024tYe();
	}

	private void _0024wsB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_EightDiagram)
		{
			_0024Ekb._0024tYe();
		}
	}

	protected void _0024WsB(int p1, bool p2)
	{
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p1);
		ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
		int num = (p2 ? configDataEightDiagramLevelInfo.HardSceneId : configDataEightDiagramLevelInfo.NormalSceneId);
		_0024fkb._0024LKd(BattleType.BattleType_EightDiagram, p1, entryInfo.ID, p2 ? 1 : 0, num);
		_0024Fkb.OutputFightOperateLog(p1, BattleType.BattleType_EightDiagram, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024xsB(int p1, bool p2, bool p3, List<int> p4, BattleRecord p5, BattleStatisticsInfo p6)
	{
		if (p3)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p1);
			ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
			if (p2 && !_0024Ekb._0024wYe(p1, p2))
			{
				if (configDataEightDiagramLevelInfo.CostEnergy > 0)
				{
					m_compBasicBase._0024DkD(-configDataEightDiagramLevelInfo.CostEnergy, GameFunctionType.GameFunctionType_EightDiagram, p3: false, p1.ToString());
				}
				if (configDataEightDiagramLevelInfo.PlayerExp > 0)
				{
					m_compBasicBase._0024dkD(configDataEightDiagramLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_EightDiagram, p1.ToString());
				}
				if (p4 != null && configDataEightDiagramLevelInfo.CharacterExp > 0)
				{
					foreach (int item in p4)
					{
						m_compCharacterBase._0024unD(item, configDataEightDiagramLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_EightDiagram);
					}
				}
			}
			int p7 = 0;
			if (!configDataEightDiagramLevelInfo.Boss)
			{
				foreach (int item2 in p5.m_attackCampBattleAssist)
				{
					if (entryInfo.AssistList.Contains(item2))
					{
						p7 = item2;
						break;
					}
				}
			}
			_0024Ekb._0024TYe(p1, p7, p2);
		}
		_0024fkb._0024rKd();
		if (p3)
		{
			_0024fkb._0024Eld(BattleType.BattleType_EightDiagram, p5, p6);
		}
		_0024Fkb.OutputFightOperateLog(p1, BattleType.BattleType_EightDiagram, p5.m_controlTypes.get_Item(0), p3 ? BattleResult.Win : BattleResult.Fail, p5, p6);
	}

	protected void _0024XsB(int p1)
	{
		_0024Ekb._0024VYe(p1);
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_EightDiagram;
	}

	public bool _0024sld(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Sld(BattleType p1)
	{
		int p2 = _0024fkb._0024KKd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p2);
		if (configDataEightDiagramLevelInfo != null && configDataEightDiagramLevelInfo.Boss)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in _0024Ekb._0024vYe(p2))
		{
			if (item != 0)
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
				if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter != 0)
				{
					list.Add(configDataBattleAssistInfo.EyeCharacter);
				}
			}
		}
		return list;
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
		int p4 = _0024fkb._0024KKd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(p4);
		if (configDataEightDiagramLevelInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (!configDataEightDiagramLevelInfo.Boss)
		{
			p3 = 0;
			return true;
		}
		foreach (int item in _0024Ekb._0024vYe(p4))
		{
			if (item != 0)
			{
				ConfigDataBattleAssistInfo confAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
				if (confAssistInfo != null && confAssistInfo.EyeCharacter != 0 && !p2.Exists((PlayerTeamBattleFormationInfo.Item item) => item.m_charIntanceInfo != null && item.m_charIntanceInfo.m_charId == confAssistInfo.EyeCharacter))
				{
					p3 = 14803;
					return false;
				}
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024ykd(BattleType p1)
	{
		return true;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		int p4 = _0024fkb._0024KKd(0);
		int p5 = _0024fkb._0024KKd(1);
		ConfigDataEightDiagramEntryInfo configDataEightDiagramEntryInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramEntryInfo(p5);
		if (configDataEightDiagramEntryInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (!configDataEightDiagramEntryInfo.AssistList.Contains(p2))
		{
			p3 = 14804;
			return false;
		}
		if (_0024Ekb._0024UYe(p2, p4))
		{
			p3 = 14805;
			return false;
		}
		p3 = 0;
		return true;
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
		int p5 = _0024fkb._0024KKd(0);
		bool flag = _0024fkb._0024KKd(2) == 1;
		foreach (int item in _0024Ekb._0024vYe(p5))
		{
			ConfigDataEightDiagramAssistInfo configDataEightDiagramAssistInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistInfo(item);
			if (configDataEightDiagramAssistInfo == null)
			{
				continue;
			}
			foreach (int item2 in flag ? configDataEightDiagramAssistInfo.HardBufList : configDataEightDiagramAssistInfo.NormalBufList)
			{
				ConfigDataEightDiagramAssistBufInfo configDataEightDiagramAssistBufInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistBufInfo(item2);
				if (configDataEightDiagramAssistBufInfo != null && configDataEightDiagramAssistBufInfo.Type == AffixType.AffixType_Buff)
				{
					switch (configDataEightDiagramAssistBufInfo.EffectTarget)
					{
					case AffixEffectTarget.AffixEffectTarget_Side:
						p3.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Enemy:
						p4.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Both:
						p3.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						p4.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						break;
					}
				}
			}
		}
	}

	public IEnumerable<int> _0024yld(BattleType p1)
	{
		int p2 = _0024fkb._0024KKd(0);
		bool flag = _0024fkb._0024KKd(2) == 1;
		List<int> list = new List<int>();
		foreach (int item in _0024Ekb._0024vYe(p2))
		{
			ConfigDataEightDiagramAssistInfo configDataEightDiagramAssistInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistInfo(item);
			if (configDataEightDiagramAssistInfo == null)
			{
				continue;
			}
			foreach (int item2 in flag ? configDataEightDiagramAssistInfo.HardBufList : configDataEightDiagramAssistInfo.NormalBufList)
			{
				ConfigDataEightDiagramAssistBufInfo configDataEightDiagramAssistBufInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistBufInfo(item2);
				if (configDataEightDiagramAssistBufInfo != null && configDataEightDiagramAssistBufInfo.Type == AffixType.AffixType_EventTrigger)
				{
					list.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
				}
			}
		}
		return list;
	}
}
