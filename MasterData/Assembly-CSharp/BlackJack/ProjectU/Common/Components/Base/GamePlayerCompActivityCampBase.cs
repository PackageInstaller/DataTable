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

	private IActivityCampDataContainerBase _0024HFb;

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
		_0024HFb = _0024kPB()._0024qLd();
		m_compWorldMapBase = _0024kPB()._0024ikD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024kPB()._0024ikD<GamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPipeBase = _0024kPB()._0024ikD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		_0024kPB()._0024ikD<GamePlayerCompEventPipeBase>("EventPipe")._0024ZMD(this);
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public bool _0024obD(int _1, out int _1)
	{
		int num = _0024HFb._0024HLe(_1);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num + 1);
		if (configDataActivityCampLevelInfo == null || configDataActivityCampLevelInfo2 == null)
		{
			_1 = 5405;
			return false;
		}
		if (_0024HFb._0024JLe(_1) < configDataActivityCampLevelInfo.Exp)
		{
			_1 = 5406;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ObD(int _1)
	{
		int num = _0024HFb._0024HLe(_1);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num);
		int num2 = _0024HFb._0024JLe(_1) - configDataActivityCampLevelInfo.Exp;
		_0024HFb._0024iLe(_1, num + 1);
		_0024HFb._0024kLe(_1, num2);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ActivityCampLevelUp);
		m_compPipeBase._0024AnD(gameEventDefault);
		m_operateLog.OutputExperienceLog(num, _0024HFb._0024HLe(_1));
	}

	public int _0024zJB(int _1)
	{
		return _0024HFb._0024HLe(_1);
	}

	public int _0024ZJB(int _1)
	{
		return _0024HFb._0024ILe(_1);
	}

	public int _0024akB(int _1)
	{
		return _0024HFb._0024JLe(_1);
	}

	public bool _0024AkB(int _1, int _1, out int _1, int _1 = -1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Chat && _0024HFb._0024lLe(_1, configDataActivityOperationInCamp.ShowType))
		{
			_1 = 5408;
			return false;
		}
		if (configDataActivityOperationInCamp.FuncInfos.Count <= _1)
		{
			_1 = 5407;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataActivityOperationInCamp.AppearCondition, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024pbD(int _1, int _1, out int _1)
	{
		if (!_0024AkB(_1, _1, out _1))
		{
			return false;
		}
		if (_0024qbD(_1))
		{
			_1 = 5404;
			return false;
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp.DisappearCondition.Count == 0)
		{
			return true;
		}
		return !m_compConditionBase._0024kkD(configDataActivityOperationInCamp.DisappearCondition, out _1);
	}

	public bool _0024PbD(int _1, out int _1)
	{
		if (!_0024bkB(_1, out _1))
		{
			return false;
		}
		ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataActivityCharacterInCamp(_1);
		if (!m_compConditionBase._0024kkD(configDataActivityCharacterInCamp.AppearCondition, out _1))
		{
			return false;
		}
		bool flag = configDataActivityCharacterInCamp.DisappearCondition.Count != 0 && m_compConditionBase._0024kkD(configDataActivityCharacterInCamp.DisappearCondition, out _1);
		_1 = (flag ? 5403 : 0);
		return !flag;
	}

	public bool _0024bkB(int _1, out int _1)
	{
		ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataActivityCharacterInCamp(_1);
		if (configDataActivityCharacterInCamp == null)
		{
			_1 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(configDataActivityCharacterInCamp.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6902;
			return false;
		}
		if (!iLBOperationalActivityBase._0024hCe(m_compBasicBase._0024Jpd()))
		{
			_1 = 6907;
			return false;
		}
		return m_compConditionBase._0024kkD(configDataActivityCharacterInCamp.AppearCondition, out _1);
	}

	protected bool _0024BkB(int _1, int _1, sbyte _1, out int _1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp == null)
		{
			_1 = 5413;
			return false;
		}
		if (_0024ckB(_1))
		{
			if (!m_compBasicBase._0024reD(configDataActivityOperationInCamp.ReCallCurrencyType, configDataActivityOperationInCamp.ReCallCost))
			{
				_1 = 2008;
				return false;
			}
		}
		else
		{
			if (!_0024bkB(_1, out _1))
			{
				return false;
			}
			if (!_0024AkB(_1, _1, out _1, _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024ckB(int _1)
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
		if (!m_compConditionBase._0024kkD(configDataActivityOperationInCamp.DisappearCondition, out var _))
		{
			return false;
		}
		return !_0024qbD(_1);
	}

	protected bool _0024CkB(int _1, int _1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
		if (configDataActivityOperationInCamp.FuncInfos.Count == 0 || _1 < 0)
		{
			return true;
		}
		return !configDataActivityOperationInCamp.IsWaitFunc;
	}

	public bool _0024qbD(int _1)
	{
		return _0024HFb._0024MLe(_1);
	}

	public bool _0024dkB(int _1)
	{
		ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(_1);
		if (configDataActivityCampTimeLine == null)
		{
			return true;
		}
		return _0024HFb._0024mLe(_1) >= configDataActivityCampTimeLine.TriggerTimes;
	}

	public void _0024QbD(int _1)
	{
		_0024HFb._0024LLe(_1);
	}

	public bool _0024rbD(int _1, out int _1)
	{
		ConfigDataCollectionInfo configDataCollectionInfo = ConfigDataLoader.Instance.GetConfigDataCollectionInfo(_1);
		if (configDataCollectionInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (m_compOperationalActivityBase._0024eTD(configDataCollectionInfo.ActivityId) == null)
		{
			_1 = 6906;
			return false;
		}
		if (!m_compBagBase._0024ycD(ItemType.ItemType_SpecialItem, configDataCollectionInfo.ItemId, 1))
		{
			_1 = 5414;
			return false;
		}
		if (_0024HFb._0024nLe(_1))
		{
			_1 = 5415;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024RbD(int _1)
	{
		_0024HFb._0024NLe(_1);
	}

	public void _0024sbD(int _1, int _1, GameFunctionType _1, string _1)
	{
		int num = _0024HFb._0024JLe(_1) + _1;
		_0024HFb._0024kLe(_1, num);
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ExperiencePoint, _1, _0024HFb._0024JLe(_1), _1, _1);
	}

	public void _0024SbD(int _1, int _1, sbyte _1, bool _1 = true)
	{
		if (_1 && _0024ckB(_1))
		{
			ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(_1);
			m_compBasicBase._0024FDD(configDataActivityOperationInCamp.ReCallCurrencyType, -configDataActivityOperationInCamp.ReCallCost, GameFunctionType.GameFunctionType_ActivityCampOperation, _1.ToString());
		}
		_0024HFb._0024KLe(_1, _1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ActivityCampDialogComplete, _1, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>();
	}

	public virtual void OnEvent(GameEvent _1)
	{
	}
}
