using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompActivityCampBase : GamePlayerCompBase, IGamePlayerCompActivityCampBase, IGamePlayerComp, IGamePlayerActivityCampBase, IGameEventPipeListener
{
	protected IGamePlayerCompWorldMapBase m_compWorldMapBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IOperateLog m_operateLog;

	private IActivityCampDataContainerBase _0024hHb;

	protected GamePlayerCompActivityCampBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "ActivityCamp";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024hHb = _0024fQB()._0024tqd();
		m_compWorldMapBase = _0024fQB()._0024ypD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024fQB()._0024ypD<GamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPipeBase = _0024fQB()._0024ypD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		_0024fQB()._0024ypD<GamePlayerCompEventPipeBase>("EventPipe")._0024PsD(this);
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public bool _0024MgD(int _1, out int _1)
	{
		int num = _0024hHb._0024Bse(_1);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num + 1);
		if (configDataActivityCampLevelInfo == null || configDataActivityCampLevelInfo2 == null)
		{
			_1 = 5405;
			return false;
		}
		if (_0024hHb._0024Dse(_1) < configDataActivityCampLevelInfo.Exp)
		{
			_1 = 5406;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ngD(int _1)
	{
		int num = _0024hHb._0024Bse(_1);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num);
		int num2 = _0024hHb._0024Dse(_1) - configDataActivityCampLevelInfo.Exp;
		_0024hHb._0024cse(_1, num + 1);
		_0024hHb._0024ese(_1, num2);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ActivityCampLevelUp);
		m_compPipeBase._0024QsD(gameEventDefault);
		m_operateLog.OutputExperienceLog(num, _0024hHb._0024Bse(_1));
	}

	public int _0024yKB(int _1)
	{
		return _0024hHb._0024Bse(_1);
	}

	public int _0024YKB(int _1)
	{
		return _0024hHb._0024Cse(_1);
	}

	public int _0024zKB(int _1)
	{
		return _0024hHb._0024Dse(_1);
	}

	public bool _0024ZKB(int _1, int _1, out int _1, int _1 = -1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Chat && _0024hHb._0024fse(_1, configDataActivityOperationInCamp.ShowType))
		{
			_1 = 5408;
			return false;
		}
		if (configDataActivityOperationInCamp.FuncInfos.Count <= _1)
		{
			_1 = 5407;
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataActivityOperationInCamp.AppearCondition, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024NgD(int _1, int _1, out int _1)
	{
		if (!_0024ZKB(_1, _1, out _1))
		{
			return false;
		}
		if (_0024OgD(_1))
		{
			_1 = 5404;
			return false;
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp.DisappearCondition.Count == 0)
		{
			return true;
		}
		return !m_compConditionBase._0024aPD(configDataActivityOperationInCamp.DisappearCondition, out _1);
	}

	public bool _0024ogD(int _1, out int _1)
	{
		if (!_0024alB(_1, out _1))
		{
			return false;
		}
		ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataActivityCharacterInCamp(_1);
		if (!m_compConditionBase._0024aPD(configDataActivityCharacterInCamp.AppearCondition, out _1))
		{
			return false;
		}
		bool flag = configDataActivityCharacterInCamp.DisappearCondition.Count != 0 && m_compConditionBase._0024aPD(configDataActivityCharacterInCamp.DisappearCondition, out _1);
		_1 = (flag ? 5403 : 0);
		return !flag;
	}

	public bool _0024alB(int _1, out int _1)
	{
		ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataActivityCharacterInCamp(_1);
		if (configDataActivityCharacterInCamp == null)
		{
			_1 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(configDataActivityCharacterInCamp.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6902;
			return false;
		}
		if (!iLBOperationalActivityBase._0024tIe(m_compBasicBase._0024NTd()))
		{
			_1 = 6907;
			return false;
		}
		return m_compConditionBase._0024aPD(configDataActivityCharacterInCamp.AppearCondition, out _1);
	}

	protected bool _0024AlB(int _1, int _1, sbyte _1, out int _1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp == null)
		{
			_1 = 5413;
			return false;
		}
		if (_0024blB(_1))
		{
			if (!m_compBasicBase._0024PjD(configDataActivityOperationInCamp.ReCallCurrencyType, configDataActivityOperationInCamp.ReCallCost))
			{
				_1 = 2008;
				return false;
			}
		}
		else
		{
			if (!_0024alB(_1, out _1))
			{
				return false;
			}
			if (!_0024ZKB(_1, _1, out _1, _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024blB(int _1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (!configDataActivityOperationInCamp.CanRecallDisappear)
		{
			return false;
		}
		if (configDataActivityOperationInCamp.DisappearCondition.Count == 0)
		{
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataActivityOperationInCamp.DisappearCondition, out var _))
		{
			return false;
		}
		return !_0024OgD(_1);
	}

	protected bool _0024BlB(int _1, int _1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp.FuncInfos.Count == 0 || _1 < 0)
		{
			return true;
		}
		return !configDataActivityOperationInCamp.IsWaitFunc;
	}

	public bool _0024OgD(int _1)
	{
		return _0024hHb._0024Gse(_1);
	}

	public bool _0024clB(int _1)
	{
		ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(_1);
		if (configDataActivityCampTimeLine == null)
		{
			return true;
		}
		return _0024hHb._0024gse(_1) >= configDataActivityCampTimeLine.TriggerTimes;
	}

	public void _0024pgD(int _1)
	{
		_0024hHb._0024Fse(_1);
	}

	public bool _0024PgD(int _1, out int _1)
	{
		ConfigDataCollectionInfo configDataCollectionInfo = ConfigDataLoader.Instance.GetConfigDataCollectionInfo(_1);
		if (configDataCollectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (m_compOperationalActivityBase._0024VYD(configDataCollectionInfo.ActivityId) == null)
		{
			_1 = 6906;
			return false;
		}
		if (!m_compBagBase._0024WhD(ItemType.ItemType_SpecialItem, configDataCollectionInfo.ItemId, 1))
		{
			_1 = 5414;
			return false;
		}
		if (_0024hHb._0024hse(_1))
		{
			_1 = 5415;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024qgD(int _1)
	{
		_0024hHb._0024Hse(_1);
	}

	public void _0024QgD(int _1, int _1, GameFunctionType _1, string _1)
	{
		int num = _0024hHb._0024Dse(_1) + _1;
		_0024hHb._0024ese(_1, num);
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ExperiencePoint, _1, _0024hHb._0024Dse(_1), _1, _1);
	}

	public void _0024rgD(int _1, int _1, sbyte _1, bool _1 = true)
	{
		if (_1 && _0024blB(_1))
		{
			ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
			m_compBasicBase._0024eID(configDataActivityOperationInCamp.ReCallCurrencyType, -configDataActivityOperationInCamp.ReCallCost, GameFunctionType.GameFunctionType_ActivityCampOperation, _1.ToString());
		}
		_0024hHb._0024Ese(_1, _1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ActivityCampDialogComplete, _1, _1);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>();
	}

	public virtual void OnEvent(GameEvent _1)
	{
	}
}
