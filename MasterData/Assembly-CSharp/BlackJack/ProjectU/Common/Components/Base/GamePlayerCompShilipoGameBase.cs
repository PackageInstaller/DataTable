using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompShilipoGameBase : GamePlayerCompBase, IGamePlayerCompShilipoGameBase, IGamePlayerComp, IGamePlayerShilipoGameBase
{
	private IShilipoGameDataContainerBase _0024Cpb;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected GamePlayerCompShilipoGameBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "ShilipoGame";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Cpb = _0024fQB()._0024Tqd();
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024Cpb._0024TGE(0);
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
			{
				_0024aic();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
			{
				_0024aic();
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		if (_0024cAe() != _0024Cpb._0024vGE())
		{
			_0024aic();
		}
		return true;
	}

	public int _0024aAe()
	{
		return _0024Cpb._0024rGE();
	}

	public int _0024AAe()
	{
		return _0024Cpb._0024sGE();
	}

	public int _0024bAe()
	{
		return _0024Cpb._0024tGE();
	}

	public int _0024BAe()
	{
		return _0024Cpb._0024uGE();
	}

	public int _0024cAe()
	{
		return m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_ShilipoGame)?._0024QIe().OperationalActivityParms.get_Item(0).P1 ?? 0;
	}

	public bool _0024CAe(Dictionary<int, int> _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 9101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_ShilipoGame, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		int num = 0;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ShilipoGameKillMax);
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(item.Key) == null)
			{
				_1 = 9101;
				return false;
			}
			if (item.Value <= 0)
			{
				_1 = 9102;
				return false;
			}
			if (item.Value > configDataConfigableConstInt)
			{
				_1 = 9104;
				return false;
			}
			num += item.Value;
			if (num > configDataConfigableConstInt)
			{
				_1 = 9104;
				return false;
			}
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ShilipoGameUpgradeMax);
		int num2 = _0024YHc(_1);
		ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(_0024Cpb._0024vGE()).LevelGroup, _0024Cpb._0024rGE(), _0024Cpb._0024sGE(), num2, out var _2, out var _);
		if (_2 - _0024Cpb._0024rGE() > configDataConfigableConstInt2)
		{
			_1 = 9105;
			return false;
		}
		if (_0024Cpb._0024tGE() >= ConfigDataLoader.Instance.GetConfigDataConfigableConst(323).Value)
		{
			_1 = 9103;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024SMe(int _1)
	{
		_0024Cpb._0024RGE(_1);
	}

	public void _0024tMe(int _1)
	{
		_0024Cpb._0024SGE(_1);
	}

	public void _0024TMe(int _1)
	{
		_0024Cpb._0024TGE(_1);
	}

	public void _0024uMe(int _1)
	{
		_0024Cpb._0024UGE(_1);
	}

	protected int _0024YHc(Dictionary<int, int> _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(item.Key);
			if (configDataXianJianGameEnemyInfo != null && item.Value > 0 && configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Exp)
			{
				num += configDataXianJianGameEnemyInfo.XianJianKilledEffectValue * item.Value;
			}
		}
		return num;
	}

	protected void _0024zHc(int _1)
	{
		ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(_0024Cpb._0024vGE()).LevelGroup, _0024Cpb._0024rGE(), _0024Cpb._0024sGE(), _1, out var _2, out var _3);
		_0024Cpb._0024RGE(_2);
		_0024Cpb._0024SGE(_3);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ShilipoGameLevelUp, _2));
	}

	private void _0024ZHc()
	{
		_0024Cpb._0024TGE(0);
	}

	protected void _0024aic()
	{
		int num = _0024cAe();
		int num2 = _0024Cpb._0024vGE();
		if (num == num2)
		{
			_0024hQB("GamePlayerCompShilipoGameBase::ResetShilipoGameData ShilipoGameInfoId Err. dbGameInfoId={0} currGameInfoId={1}", num2, num);
			return;
		}
		_0024gQB("GamePlayerCompShilipoGameBase::ResetShilipoGameData dbGameInfoId={0} currGameInfoId={1}", num2, num);
		_0024Cpb._0024VGE(num);
		_0024Cpb._0024RGE(1);
		_0024Cpb._0024SGE(0);
		_0024Cpb._0024UGE(0);
		_0024Cpb._0024TGE(0);
		m_compMissionBase._0024Whe(MissionType.MissionType_ShilipoGame);
		if (num <= 0)
		{
			return;
		}
		foreach (int mission in ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(num).MissionList)
		{
			m_compMissionBase._0024TXD(mission, out var _, out var _);
		}
	}

	private void _0024Aic(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
		{
			_0024aic();
		}
	}

	private void _0024bic(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
		{
			_0024aic();
		}
	}
}
