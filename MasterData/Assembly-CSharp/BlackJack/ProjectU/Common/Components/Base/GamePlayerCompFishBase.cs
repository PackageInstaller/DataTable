using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFishBase : GamePlayerCompBase, IGamePlayerCompFishBase, IGamePlayerComp, IGamePlayerFishBase
{
	private IFishDataContainerBase _0024zKb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected GamePlayerCompFishBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024zKb = _0024NrB()._0024FRd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_Fish)
			{
				_0024zKb._0024FaE();
			}
		};
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_Fish)
			{
				_0024zKb._0024FaE();
			}
		};
	}

	protected void _0024ruB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_Fish)
		{
			_0024zKb._0024FaE();
		}
	}

	public void _0024BvD()
	{
		_0024zKb._0024FaE();
	}

	public bool _0024cvD(int p1, int p2, List<int> p3, out int p4)
	{
		p4 = 0;
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(p1);
		if (configDataFishLevelInfo == null)
		{
			p4 = 12951;
			return false;
		}
		if (m_compBasicCtxBase._0024PUd() < configDataFishLevelInfo.OpenTime)
		{
			p4 = 12952;
			return false;
		}
		if (configDataFishLevelInfo.PreLevelId != 0)
		{
			ConfigDataFishLevelInfo configDataFishLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(configDataFishLevelInfo.PreLevelId);
			if (configDataFishLevelInfo2 == null || _0024zKb._0024daE(configDataFishLevelInfo.PreLevelId) < configDataFishLevelInfo2.AimScore)
			{
				p4 = 12953;
				return false;
			}
		}
		if (!m_compConditionBase._0024cQD(configDataFishLevelInfo.UnlockConditionList, out p4))
		{
			return false;
		}
		if (p2 < 0 || p2 > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishMaxScore) || p3.Count > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishMaxFishCount))
		{
			p4 = -33;
			return false;
		}
		return true;
	}

	public int _0024CvD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_Fish);
		if (iLBOperationalActivityBase == null)
		{
			return -1;
		}
		RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024Fke().OperationalActivityParms;
		if (operationalActivityParms == null || operationalActivityParms.Count == 0)
		{
			return -1;
		}
		return operationalActivityParms.get_Item(0).P1;
	}

	public int _0024dvD()
	{
		return _0024zKb._0024CaE();
	}

	public int _0024DvD(int p1)
	{
		return _0024zKb._0024daE(p1);
	}

	public int _0024evD()
	{
		return _0024zKb._0024EaE();
	}

	public Dictionary<int, int> _0024EvD()
	{
		return _0024zKb._0024faE();
	}

	protected void _0024RuB(int p1, int p2, List<int> p3)
	{
		if (p2 > _0024zKb._0024daE(p1))
		{
			_0024zKb._0024DaE(p1, p2);
		}
		if (p3.Count > 0)
		{
			_0024zKb._0024eaE(p3);
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.FishGameFinished, 3);
		objectGameEvent._0024iHb(0, p1);
		objectGameEvent._0024iHb(1, p2);
		objectGameEvent._0024iHb(2, p3);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(objectGameEvent);
	}
}
