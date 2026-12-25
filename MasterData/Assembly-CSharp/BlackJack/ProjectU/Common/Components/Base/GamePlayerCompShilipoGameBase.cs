using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompShilipoGameBase : GamePlayerCompBase, IGamePlayerCompShilipoGameBase, IGamePlayerComp, IGamePlayerShilipoGameBase
{
	private IShilipoGameDataContainerBase _0024aPb;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected GamePlayerCompShilipoGameBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024aPb = _0024NrB()._0024Vrd();
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024aPb._0024kiE(0);
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ShilipoGame)
			{
				_0024oIc();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ShilipoGame)
			{
				_0024oIc();
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		if (_0024eBe() != _0024aPb._0024LiE())
		{
			_0024oIc();
		}
		return true;
	}

	public int _0024cBe()
	{
		return _0024aPb._0024HiE();
	}

	public int _0024CBe()
	{
		return _0024aPb._0024IiE();
	}

	public int _0024dBe()
	{
		return _0024aPb._0024JiE();
	}

	public int _0024DBe()
	{
		return _0024aPb._0024KiE();
	}

	public int _0024eBe()
	{
		return m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_ShilipoGame)?._0024Fke().OperationalActivityParms.get_Item(0).P1 ?? 0;
	}

	public bool _0024EBe(Dictionary<int, int> p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 9101;
			return false;
		}
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_ShilipoGame, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		int num = 0;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ShilipoGameKillMax);
		foreach (KeyValuePair<int, int> item in p1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(item.Key) == null)
			{
				p2 = 9101;
				return false;
			}
			if (item.Value <= 0)
			{
				p2 = 9102;
				return false;
			}
			if (item.Value > configDataConfigableConstInt)
			{
				p2 = 9104;
				return false;
			}
			num += item.Value;
			if (num > configDataConfigableConstInt)
			{
				p2 = 9104;
				return false;
			}
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ShilipoGameUpgradeMax);
		int p3 = _0024MIc(p1);
		ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(_0024aPb._0024LiE()).LevelGroup, _0024aPb._0024HiE(), _0024aPb._0024IiE(), p3, out var p4, out var _);
		if (p4 - _0024aPb._0024HiE() > configDataConfigableConstInt2)
		{
			p2 = 9105;
			return false;
		}
		if (_0024aPb._0024JiE() >= ConfigDataLoader.Instance.GetConfigDataConfigableConst(323).Value)
		{
			p2 = 9103;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024Hoe(int p1)
	{
		_0024aPb._0024iiE(p1);
	}

	public void _0024ioe(int p1)
	{
		_0024aPb._0024jiE(p1);
	}

	public void _0024Ioe(int p1)
	{
		_0024aPb._0024kiE(p1);
	}

	public void _0024joe(int p1)
	{
		_0024aPb._0024liE(p1);
	}

	protected int _0024MIc(Dictionary<int, int> p1)
	{
		int num = 0;
		if (p1 == null)
		{
			return num;
		}
		foreach (KeyValuePair<int, int> item in p1)
		{
			ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(item.Key);
			if (configDataXianJianGameEnemyInfo != null && item.Value > 0 && configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Exp)
			{
				num += configDataXianJianGameEnemyInfo.XianJianKilledEffectValue * item.Value;
			}
		}
		return num;
	}

	protected void _0024nIc(int p1)
	{
		ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(_0024aPb._0024LiE()).LevelGroup, _0024aPb._0024HiE(), _0024aPb._0024IiE(), p1, out var p2, out var p3);
		_0024aPb._0024iiE(p2);
		_0024aPb._0024jiE(p3);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ShilipoGameLevelUp, p2));
	}

	private void _0024NIc()
	{
		_0024aPb._0024kiE(0);
	}

	protected void _0024oIc()
	{
		int num = _0024eBe();
		int num2 = _0024aPb._0024LiE();
		if (num == num2)
		{
			_0024PrB("GamePlayerCompShilipoGameBase::ResetShilipoGameData ShilipoGameInfoId Err. dbGameInfoId={0} currGameInfoId={1}", num2, num);
			return;
		}
		_0024OrB("GamePlayerCompShilipoGameBase::ResetShilipoGameData dbGameInfoId={0} currGameInfoId={1}", num2, num);
		_0024aPb._0024miE(num);
		_0024aPb._0024iiE(1);
		_0024aPb._0024jiE(0);
		_0024aPb._0024liE(0);
		_0024aPb._0024kiE(0);
		m_compMissionBase._0024LIe(MissionType.MissionType_ShilipoGame);
		if (num <= 0)
		{
			return;
		}
		foreach (int mission in ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(num).MissionList)
		{
			m_compMissionBase._0024VYD(mission, out var _, out var _);
		}
	}

	private void _0024OIc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ShilipoGame)
		{
			_0024oIc();
		}
	}

	private void _0024pIc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_ShilipoGame)
		{
			_0024oIc();
		}
	}
}
