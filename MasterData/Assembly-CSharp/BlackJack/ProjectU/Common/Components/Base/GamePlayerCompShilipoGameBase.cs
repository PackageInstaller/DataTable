using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompShilipoGameBase : GamePlayerCompBase, IGamePlayerCompShilipoGameBase, IGamePlayerComp, IGamePlayerShilipoGameBase
{
	private IShilipoGameDataContainerBase _0024cMb;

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
		_0024cMb = _0024kPB()._0024QLd();
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024cMb._0024laE(0);
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
			{
				_0024AFc();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
			{
				_0024AFc();
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		if (_0024KvD() != _0024cMb._0024MaE())
		{
			_0024AFc();
		}
		return true;
	}

	public int _0024IvD()
	{
		return _0024cMb._0024IaE();
	}

	public int _0024jvD()
	{
		return _0024cMb._0024JaE();
	}

	public int _0024JvD()
	{
		return _0024cMb._0024KaE();
	}

	public int _0024kvD()
	{
		return _0024cMb._0024LaE();
	}

	public int _0024KvD()
	{
		return m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_ShilipoGame)?._0024ECe().OperationalActivityParms.get_Item(0).P1 ?? 0;
	}

	public bool _0024lvD(Dictionary<int, int> _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 9101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_ShilipoGame, out _1, ActivtyOpenLimitFlag.InOperation))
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
		int num2 = _0024zfc(_1);
		ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(_0024cMb._0024MaE()).LevelGroup, _0024cMb._0024IaE(), _0024cMb._0024JaE(), num2, out var _2, out var _);
		if (_2 - _0024cMb._0024IaE() > configDataConfigableConstInt2)
		{
			_1 = 9105;
			return false;
		}
		if (_0024cMb._0024KaE() >= ConfigDataLoader.Instance.GetConfigDataConfigableConst(323).Value)
		{
			_1 = 9103;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024GGe(int _1)
	{
		_0024cMb._0024jaE(_1);
	}

	public void _0024hGe(int _1)
	{
		_0024cMb._0024kaE(_1);
	}

	public void _0024HGe(int _1)
	{
		_0024cMb._0024laE(_1);
	}

	public void _0024iGe(int _1)
	{
		_0024cMb._0024maE(_1);
	}

	protected int _0024zfc(Dictionary<int, int> _1)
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

	protected void _0024Zfc(int _1)
	{
		ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(_0024cMb._0024MaE()).LevelGroup, _0024cMb._0024IaE(), _0024cMb._0024JaE(), _1, out var _2, out var _3);
		_0024cMb._0024jaE(_2);
		_0024cMb._0024kaE(_3);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ShilipoGameLevelUp, _2));
	}

	private void _0024aFc()
	{
		_0024cMb._0024laE(0);
	}

	protected void _0024AFc()
	{
		int num = _0024KvD();
		int num2 = _0024cMb._0024MaE();
		if (num == num2)
		{
			_0024mPB("GamePlayerCompShilipoGameBase::ResetShilipoGameData ShilipoGameInfoId Err. dbGameInfoId={0} currGameInfoId={1}", num2, num);
			return;
		}
		_0024lPB("GamePlayerCompShilipoGameBase::ResetShilipoGameData dbGameInfoId={0} currGameInfoId={1}", num2, num);
		_0024cMb._0024naE(num);
		_0024cMb._0024jaE(1);
		_0024cMb._0024kaE(0);
		_0024cMb._0024maE(0);
		_0024cMb._0024laE(0);
		m_compMissionBase._0024Kbe(MissionType.MissionType_ShilipoGame);
		if (num <= 0)
		{
			return;
		}
		foreach (int mission in ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(num).MissionList)
		{
			m_compMissionBase._0024cSD(mission, out var _, out var _);
		}
	}

	private void _0024bFc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
		{
			_0024AFc();
		}
	}

	private void _0024BFc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_ShilipoGame)
		{
			_0024AFc();
		}
	}
}
