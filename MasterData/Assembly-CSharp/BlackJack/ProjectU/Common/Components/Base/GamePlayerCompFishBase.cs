using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFishBase : GamePlayerCompBase, IGamePlayerCompFishBase, IGamePlayerComp, IGamePlayerFishBase
{
	private IFishDataContainerBase _0024BKb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected GamePlayerCompFishBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Fish";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024BKb = _0024fQB()._0024DQd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_Fish)
			{
				_0024BKb._0024QYe();
			}
		};
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_Fish)
			{
				_0024BKb._0024QYe();
			}
		};
	}

	protected void _0024ITB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_Fish)
		{
			_0024BKb._0024QYe();
		}
	}

	public void _0024ZTD()
	{
		_0024BKb._0024QYe();
	}

	public bool _0024auD(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(_1);
		if (configDataFishLevelInfo == null)
		{
			_1 = 12951;
			return false;
		}
		if (m_compBasicCtxBase._0024NTd() < configDataFishLevelInfo.OpenTime)
		{
			_1 = 12952;
			return false;
		}
		if (configDataFishLevelInfo.PreLevelId != 0)
		{
			ConfigDataFishLevelInfo configDataFishLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(configDataFishLevelInfo.PreLevelId);
			if (configDataFishLevelInfo2 == null || _0024BKb._0024oYe(configDataFishLevelInfo.PreLevelId) < configDataFishLevelInfo2.AimScore)
			{
				_1 = 12953;
				return false;
			}
		}
		if (!m_compConditionBase._0024aPD(configDataFishLevelInfo.UnlockConditionList, out _1))
		{
			return false;
		}
		if (_1 < 0 || _1 > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishMaxScore) || _1.Count > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishMaxFishCount))
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	public int _0024AuD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_Fish);
		if (iLBOperationalActivityBase == null)
		{
			return -1;
		}
		RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024QIe().OperationalActivityParms;
		if (operationalActivityParms == null || operationalActivityParms.Count == 0)
		{
			return -1;
		}
		return operationalActivityParms.get_Item(0).P1;
	}

	public int _0024buD()
	{
		return _0024BKb._0024NYe();
	}

	public int _0024BuD(int _1)
	{
		return _0024BKb._0024oYe(_1);
	}

	public int _0024cuD()
	{
		return _0024BKb._0024PYe();
	}

	public Dictionary<int, int> _0024CuD()
	{
		return _0024BKb._0024qYe();
	}

	protected void _0024jTB(int _1, int _1, List<int> _1)
	{
		if (_1 > _0024BKb._0024oYe(_1))
		{
			_0024BKb._0024OYe(_1, _1);
		}
		if (_1.Count > 0)
		{
			_0024BKb._0024pYe(_1);
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.FishGameFinished, 3);
		objectGameEvent._0024chb(0, _1);
		objectGameEvent._0024chb(1, _1);
		objectGameEvent._0024chb(2, _1);
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(objectGameEvent);
	}
}
