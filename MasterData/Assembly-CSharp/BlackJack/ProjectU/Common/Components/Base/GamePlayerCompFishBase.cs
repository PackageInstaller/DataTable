using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFishBase : GamePlayerCompBase, IGamePlayerCompFishBase, IGamePlayerComp, IGamePlayerFishBase
{
	private IFishDataContainerBase _0024BIb;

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
		_0024BIb = _0024kPB()._0024Amd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_Fish)
			{
				_0024BIb._0024Wse();
			}
		};
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_Fish)
			{
				_0024BIb._0024Wse();
			}
		};
	}

	protected void _0024NSB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_Fish)
		{
			_0024BIb._0024Wse();
		}
	}

	public void _0024JOD()
	{
		_0024BIb._0024Wse();
	}

	public bool _0024kOD(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(_1);
		if (configDataFishLevelInfo == null)
		{
			_1 = 12951;
			return false;
		}
		if (m_compBasicCtxBase._0024Jpd() < configDataFishLevelInfo.OpenTime)
		{
			_1 = 12952;
			return false;
		}
		if (configDataFishLevelInfo.PreLevelId != 0)
		{
			ConfigDataFishLevelInfo configDataFishLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(configDataFishLevelInfo.PreLevelId);
			if (configDataFishLevelInfo2 == null || _0024BIb._0024use(configDataFishLevelInfo.PreLevelId) < configDataFishLevelInfo2.AimScore)
			{
				_1 = 12953;
				return false;
			}
		}
		if (!m_compConditionBase._0024kkD(configDataFishLevelInfo.UnlockConditionList, out _1))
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

	public int _0024KOD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_Fish);
		if (iLBOperationalActivityBase == null)
		{
			return -1;
		}
		RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
		if (operationalActivityParms == null || operationalActivityParms.Count == 0)
		{
			return -1;
		}
		return operationalActivityParms.get_Item(0).P1;
	}

	public int _0024lOD()
	{
		return _0024BIb._0024Tse();
	}

	public int _0024LOD(int _1)
	{
		return _0024BIb._0024use(_1);
	}

	public int _0024mOD()
	{
		return _0024BIb._0024Vse();
	}

	public Dictionary<int, int> _0024MOD()
	{
		return _0024BIb._0024wse();
	}

	protected void _0024oSB(int _1, int _1, List<int> _1)
	{
		if (_1 > _0024BIb._0024use(_1))
		{
			_0024BIb._0024Use(_1, _1);
		}
		if (_1.Count > 0)
		{
			_0024BIb._0024vse(_1);
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.FishGameFinished, 3);
		objectGameEvent._0024ZGb(0, _1);
		objectGameEvent._0024ZGb(1, _1);
		objectGameEvent._0024ZGb(2, _1);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(objectGameEvent);
	}
}
