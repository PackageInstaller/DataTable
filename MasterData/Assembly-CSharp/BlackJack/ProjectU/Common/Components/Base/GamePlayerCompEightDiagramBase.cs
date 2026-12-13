using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEightDiagramBase : GamePlayerCompBase, IGamePlayerCompEightDiagramBase, IGamePlayerComp, IGamePlayerEightDiagramBase, ICustomizedProviderForBattle
{
	private IEightDiagramDataContainerBase _0024hHb;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompBattleBase _0024HHb;

	private IOperateLog _0024iHb;

	protected GamePlayerCompEightDiagramBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "EightDiagram";
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_EightDiagram)
			{
				_0024hHb._0024kre();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024hHb = _0024kPB()._0024jmd();
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024HHb = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024iHb = _0024kPB()._0024jkD().GetOperateLog();
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_EightDiagram)
			{
				_0024hHb._0024kre();
			}
		};
		_0024HHb._0024gFd(this);
		return true;
	}

	public bool _0024zlD(int _1, bool _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_EightDiagram, out _1))
		{
			return false;
		}
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(_1);
		if (configDataEightDiagramLevelInfo == null)
		{
			_1 = 14801;
			return false;
		}
		ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			_1 = 14800;
			return false;
		}
		if (!m_compActivityBase._0024tvD(entryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (_1 && !_0024hHb._0024nre(_1, _1) && configDataEightDiagramLevelInfo.CostEnergy > 0 && !m_compBasicBase._0024bDD(configDataEightDiagramLevelInfo.CostEnergy))
		{
			_1 = 2005;
			return false;
		}
		if (configDataEightDiagramLevelInfo.Boss)
		{
			foreach (int level in entryInfo.LevelList)
			{
				if (level != _1 && !_0024hHb._0024lre(level))
				{
					_1 = 14806;
					return false;
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024ZlD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_EightDiagram, out _1))
		{
			return false;
		}
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(_1);
		if (configDataEightDiagramLevelInfo == null)
		{
			_1 = 14801;
			return false;
		}
		ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
		if (entryInfo == null)
		{
			_1 = 14800;
			return false;
		}
		if (!m_compActivityBase._0024tvD(entryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024hHb._0024lre(_1))
		{
			_1 = 14802;
			return false;
		}
		return true;
	}

	public void _0024aLD()
	{
		_0024hHb._0024kre();
	}

	private void _0024SQB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_EightDiagram)
		{
			_0024hHb._0024kre();
		}
	}

	protected void _0024tQB(int _1, bool _1)
	{
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(_1);
		ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
		int num = (_1 ? configDataEightDiagramLevelInfo.HardSceneId : configDataEightDiagramLevelInfo.NormalSceneId);
		_0024HHb._0024Hfd(BattleType.BattleType_EightDiagram, _1, entryInfo.ID, _1 ? 1 : 0, num);
		_0024iHb.OutputFightOperateLog(_1, BattleType.BattleType_EightDiagram, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024TQB(int _1, bool _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(_1);
			ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
			if (_1 && !_0024hHb._0024nre(_1, _1))
			{
				if (configDataEightDiagramLevelInfo.CostEnergy > 0)
				{
					m_compBasicBase._0024deD(-configDataEightDiagramLevelInfo.CostEnergy, GameFunctionType.GameFunctionType_EightDiagram, _1: false, _1.ToString());
				}
				if (configDataEightDiagramLevelInfo.PlayerExp > 0)
				{
					m_compBasicBase._0024CeD(configDataEightDiagramLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_EightDiagram, _1.ToString());
				}
				if (_1 != null && configDataEightDiagramLevelInfo.CharacterExp > 0)
				{
					foreach (int item in _1)
					{
						m_compCharacterBase._0024chD(item, configDataEightDiagramLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_EightDiagram);
					}
				}
			}
			int num = 0;
			if (!configDataEightDiagramLevelInfo.Boss)
			{
				foreach (int item2 in _1.m_attackCampBattleAssist)
				{
					if (entryInfo.AssistList.Contains(item2))
					{
						num = item2;
						break;
					}
				}
			}
			_0024hHb._0024Kre(_1, num, _1);
		}
		_0024HHb._0024nfd();
		if (_1)
		{
			_0024HHb._0024aFd(BattleType.BattleType_EightDiagram, _1, _1);
		}
		_0024iHb.OutputFightOperateLog(_1, BattleType.BattleType_EightDiagram, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
	}

	protected void _0024uQB(int _1)
	{
		_0024hHb._0024Mre(_1);
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_EightDiagram;
	}

	public bool _0024NFd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024oFd(BattleType _1)
	{
		int num = _0024HHb._0024Gfd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(num);
		if (configDataEightDiagramLevelInfo != null && configDataEightDiagramLevelInfo.Boss)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in _0024hHb._0024mre(num))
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
		int num = _0024HHb._0024Gfd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(num);
		if (configDataEightDiagramLevelInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataEightDiagramLevelInfo.Boss)
		{
			_1 = 0;
			return true;
		}
		foreach (int item in _0024hHb._0024mre(num))
		{
			if (item != 0)
			{
				ConfigDataBattleAssistInfo confAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
				if (confAssistInfo != null && confAssistInfo.EyeCharacter != 0 && !_1.Exists((PlayerTeamBattleFormationInfo.Item item) => item.m_charIntanceInfo != null && item.m_charIntanceInfo.m_charId == confAssistInfo.EyeCharacter))
				{
					_1 = 14803;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024uEd(BattleType _1)
	{
		return true;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		int num = _0024HHb._0024Gfd(0);
		int num2 = _0024HHb._0024Gfd(1);
		ConfigDataEightDiagramEntryInfo configDataEightDiagramEntryInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramEntryInfo(num2);
		if (configDataEightDiagramEntryInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataEightDiagramEntryInfo.AssistList.Contains(_1))
		{
			_1 = 14804;
			return false;
		}
		if (_0024hHb._0024Lre(_1, num))
		{
			_1 = 14805;
			return false;
		}
		_1 = 0;
		return true;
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
		int num = _0024HHb._0024Gfd(0);
		bool flag = _0024HHb._0024Gfd(2) == 1;
		foreach (int item in _0024hHb._0024mre(num))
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
						_1.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Enemy:
						_1.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						break;
					case AffixEffectTarget.AffixEffectTarget_Both:
						_1.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						_1.AddRange(configDataEightDiagramAssistBufInfo.ParamList);
						break;
					}
				}
			}
		}
	}

	public IEnumerable<int> _0024TFd(BattleType _1)
	{
		int num = _0024HHb._0024Gfd(0);
		bool flag = _0024HHb._0024Gfd(2) == 1;
		List<int> list = new List<int>();
		foreach (int item in _0024hHb._0024mre(num))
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
