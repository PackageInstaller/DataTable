using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEightDiagramBase : GamePlayerCompBase, IGamePlayerCompEightDiagramBase, IGamePlayerComp, IGamePlayerEightDiagramBase, ICustomizedProviderForBattle
{
	private IEightDiagramDataContainerBase _0024hJb;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompBattleBase _0024HJb;

	private IOperateLog _0024iJb;

	protected GamePlayerCompEightDiagramBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "EightDiagram";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_EightDiagram)
			{
				_0024hJb._0024eXe();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024hJb = _0024fQB()._0024mQd();
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024HJb = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024iJb = _0024fQB()._0024zpD().GetOperateLog();
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_EightDiagram)
			{
				_0024hJb._0024eXe();
			}
		};
		_0024HJb._0024Ikd(this);
		return true;
	}

	public bool _0024pQD(int _1, bool _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_EightDiagram, out _1))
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
		if (!m_compActivityBase._0024KAe(entryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (_1 && !_0024hJb._0024hXe(_1, _1) && configDataEightDiagramLevelInfo.CostEnergy > 0 && !m_compBasicBase._0024ZiD(configDataEightDiagramLevelInfo.CostEnergy))
		{
			_1 = 2005;
			return false;
		}
		if (configDataEightDiagramLevelInfo.Boss)
		{
			foreach (int level in entryInfo.LevelList)
			{
				if (level != _1 && !_0024hJb._0024fXe(level))
				{
					_1 = 14806;
					return false;
				}
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024PQD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_EightDiagram, out _1))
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
		if (!m_compActivityBase._0024KAe(entryInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024hJb._0024fXe(_1))
		{
			_1 = 14802;
			return false;
		}
		return true;
	}

	public void _0024qQD()
	{
		_0024hJb._0024eXe();
	}

	private void _0024NRB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_EightDiagram)
		{
			_0024hJb._0024eXe();
		}
	}

	protected void _0024oRB(int _1, bool _1)
	{
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(_1);
		ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
		int num = (_1 ? configDataEightDiagramLevelInfo.HardSceneId : configDataEightDiagramLevelInfo.NormalSceneId);
		_0024HJb._0024JJd(BattleType.BattleType_EightDiagram, _1, entryInfo.ID, _1 ? 1 : 0, num);
		_0024iJb.OutputFightOperateLog(_1, BattleType.BattleType_EightDiagram, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024ORB(int _1, bool _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(_1);
			ConfigDataEightDiagramEntryInfo entryInfo = configDataEightDiagramLevelInfo.GetEntryInfo();
			if (_1 && !_0024hJb._0024hXe(_1, _1))
			{
				if (configDataEightDiagramLevelInfo.CostEnergy > 0)
				{
					m_compBasicBase._0024BjD(-configDataEightDiagramLevelInfo.CostEnergy, GameFunctionType.GameFunctionType_EightDiagram, _1: false, _1.ToString());
				}
				if (configDataEightDiagramLevelInfo.PlayerExp > 0)
				{
					m_compBasicBase._0024bjD(configDataEightDiagramLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_EightDiagram, _1.ToString());
				}
				if (_1 != null && configDataEightDiagramLevelInfo.CharacterExp > 0)
				{
					foreach (int item in _1)
					{
						m_compCharacterBase._0024smD(item, configDataEightDiagramLevelInfo.CharacterExp, GameFunctionType.GameFunctionType_EightDiagram);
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
			_0024hJb._0024EXe(_1, num, _1);
		}
		_0024HJb._0024pJd();
		if (_1)
		{
			_0024HJb._0024Ckd(BattleType.BattleType_EightDiagram, _1, _1);
		}
		_0024iJb.OutputFightOperateLog(_1, BattleType.BattleType_EightDiagram, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
	}

	protected void _0024pRB(int _1)
	{
		_0024hJb._0024GXe(_1);
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_EightDiagram;
	}

	public bool _0024qkd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Qkd(BattleType _1)
	{
		int num = _0024HJb._0024IJd(0);
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(num);
		if (configDataEightDiagramLevelInfo != null && configDataEightDiagramLevelInfo.Boss)
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in _0024hJb._0024gXe(num))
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
		int num = _0024HJb._0024IJd(0);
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
		foreach (int item in _0024hJb._0024gXe(num))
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

	public bool _0024wjd(BattleType _1)
	{
		return true;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		int num = _0024HJb._0024IJd(0);
		int num2 = _0024HJb._0024IJd(1);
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
		if (_0024hJb._0024FXe(_1, num))
		{
			_1 = 14805;
			return false;
		}
		_1 = 0;
		return true;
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
		int num = _0024HJb._0024IJd(0);
		bool flag = _0024HJb._0024IJd(2) == 1;
		foreach (int item in _0024hJb._0024gXe(num))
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

	public IEnumerable<int> _0024wkd(BattleType _1)
	{
		int num = _0024HJb._0024IJd(0);
		bool flag = _0024HJb._0024IJd(2) == 1;
		List<int> list = new List<int>();
		foreach (int item in _0024hJb._0024gXe(num))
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
