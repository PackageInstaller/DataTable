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

	private IActivityCampDataContainerBase _0024Eib;

	protected GamePlayerCompActivityCampBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024Eib = _0024NrB()._0024vrd();
		m_compWorldMapBase = _0024NrB()._0024aQD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024NrB()._0024aQD<GamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPipeBase = _0024NrB()._0024aQD<GamePlayerCompEventPipeBase>("EventPipe");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		_0024NrB()._0024aQD<GamePlayerCompEventPipeBase>("EventPipe")._0024RtD(this);
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public bool _0024OhD(int p1, out int p2)
	{
		int num = _0024Eib._0024Qte(p1);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num + 1);
		if (configDataActivityCampLevelInfo == null || configDataActivityCampLevelInfo2 == null)
		{
			p2 = 5405;
			return false;
		}
		if (_0024Eib._0024Ste(p1) < configDataActivityCampLevelInfo.Exp)
		{
			p2 = 5406;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024phD(int p1)
	{
		int num = _0024Eib._0024Qte(p1);
		ConfigDataActivityCampLevelInfo configDataActivityCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataActivityCampLevelInfo(num);
		int p2 = _0024Eib._0024Ste(p1) - configDataActivityCampLevelInfo.Exp;
		_0024Eib._0024rte(p1, num + 1);
		_0024Eib._0024tte(p1, p2);
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.ActivityCampLevelUp);
		m_compPipeBase._0024StD(p3);
		m_operateLog.OutputExperienceLog(num, _0024Eib._0024Qte(p1));
	}

	public int _0024GLB(int p1)
	{
		return _0024Eib._0024Qte(p1);
	}

	public int _0024hLB(int p1)
	{
		return _0024Eib._0024Rte(p1);
	}

	public int _0024HLB(int p1)
	{
		return _0024Eib._0024Ste(p1);
	}

	public bool _0024iLB(int p1, int p2, out int p3, int p4 = -1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p2);
		if (configDataActivityOperationInCamp == null)
		{
			p3 = 3101;
			return false;
		}
		if (configDataActivityOperationInCamp.ShowType == ActivityDialogueShowTypeEnum.ActivityDialogueShowTypeEnum_Chat && _0024Eib._0024ute(p1, configDataActivityOperationInCamp.ShowType))
		{
			p3 = 5408;
			return false;
		}
		if (configDataActivityOperationInCamp.FuncInfos.Count <= p4)
		{
			p3 = 5407;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataActivityOperationInCamp.AppearCondition, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024PhD(int p1, int p2, out int p3)
	{
		if (!_0024iLB(p1, p2, out p3))
		{
			return false;
		}
		if (_0024QhD(p2))
		{
			p3 = 5404;
			return false;
		}
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p2);
		if (configDataActivityOperationInCamp.DisappearCondition.Count == 0)
		{
			return true;
		}
		return !m_compConditionBase._0024cQD(configDataActivityOperationInCamp.DisappearCondition, out p3);
	}

	public bool _0024qhD(int p1, out int p2)
	{
		if (!_0024ILB(p1, out p2))
		{
			return false;
		}
		ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataActivityCharacterInCamp(p1);
		if (!m_compConditionBase._0024cQD(configDataActivityCharacterInCamp.AppearCondition, out p2))
		{
			return false;
		}
		bool flag = configDataActivityCharacterInCamp.DisappearCondition.Count != 0 && m_compConditionBase._0024cQD(configDataActivityCharacterInCamp.DisappearCondition, out p2);
		p2 = (flag ? 5403 : 0);
		return !flag;
	}

	public bool _0024ILB(int p1, out int p2)
	{
		ConfigDataActivityCharacterInCamp configDataActivityCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataActivityCharacterInCamp(p1);
		if (configDataActivityCharacterInCamp == null)
		{
			p2 = 3101;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(configDataActivityCharacterInCamp.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6902;
			return false;
		}
		if (!iLBOperationalActivityBase._0024ike(m_compBasicBase._0024PUd()))
		{
			p2 = 6907;
			return false;
		}
		return m_compConditionBase._0024cQD(configDataActivityCharacterInCamp.AppearCondition, out p2);
	}

	protected bool _0024jLB(int p1, int p2, sbyte p3, out int p4)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p2);
		if (configDataActivityOperationInCamp == null)
		{
			p4 = 5413;
			return false;
		}
		if (_0024JLB(p2))
		{
			if (!m_compBasicBase._0024RkD(configDataActivityOperationInCamp.ReCallCurrencyType, configDataActivityOperationInCamp.ReCallCost))
			{
				p4 = 2008;
				return false;
			}
		}
		else
		{
			if (!_0024ILB(p1, out p4))
			{
				return false;
			}
			if (!_0024iLB(p1, p2, out p4, p3))
			{
				return false;
			}
		}
		p4 = 0;
		return true;
	}

	public bool _0024JLB(int p1)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p1);
		if (!configDataActivityOperationInCamp.CanRecallDisappear)
		{
			return false;
		}
		if (configDataActivityOperationInCamp.DisappearCondition.Count == 0)
		{
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataActivityOperationInCamp.DisappearCondition, out var _))
		{
			return false;
		}
		return !_0024QhD(p1);
	}

	protected bool _0024kLB(int p1, int p2)
	{
		ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p1);
		if (configDataActivityOperationInCamp.FuncInfos.Count == 0 || p2 < 0)
		{
			return true;
		}
		return !configDataActivityOperationInCamp.IsWaitFunc;
	}

	public bool _0024QhD(int p1)
	{
		return _0024Eib._0024Vte(p1);
	}

	public bool _0024KLB(int p1)
	{
		ConfigDataActivityCampTimeLine configDataActivityCampTimeLine = ConfigDataLoader.Instance.GetConfigDataActivityCampTimeLine(p1);
		if (configDataActivityCampTimeLine == null)
		{
			return true;
		}
		return _0024Eib._0024vte(p1) >= configDataActivityCampTimeLine.TriggerTimes;
	}

	public void _0024rhD(int p1)
	{
		_0024Eib._0024Ute(p1);
	}

	public bool _0024RhD(int p1, out int p2)
	{
		ConfigDataCollectionInfo configDataCollectionInfo = ConfigDataLoader.Instance.GetConfigDataCollectionInfo(p1);
		if (configDataCollectionInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (m_compOperationalActivityBase._0024XZD(configDataCollectionInfo.ActivityId) == null)
		{
			p2 = 6906;
			return false;
		}
		if (!m_compBagBase._0024YiD(ItemType.ItemType_SpecialItem, configDataCollectionInfo.ItemId, 1))
		{
			p2 = 5414;
			return false;
		}
		if (_0024Eib._0024wte(p1))
		{
			p2 = 5415;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024shD(int p1)
	{
		_0024Eib._0024Wte(p1);
	}

	public void _0024ShD(int p1, int p2, GameFunctionType p3, string p4)
	{
		int p5 = _0024Eib._0024Ste(p1) + p2;
		_0024Eib._0024tte(p1, p5);
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ExperiencePoint, p2, _0024Eib._0024Ste(p1), p3, p4);
	}

	public void _0024thD(int p1, int p2, sbyte p3, bool p4 = true)
	{
		if (p4 && _0024JLB(p2))
		{
			ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(p2);
			m_compBasicBase._0024gJD(configDataActivityOperationInCamp.ReCallCurrencyType, -configDataActivityOperationInCamp.ReCallCost, GameFunctionType.GameFunctionType_ActivityCampOperation, p2.ToString());
		}
		_0024Eib._0024Tte(p1, p2, p3);
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.ActivityCampDialogComplete, p2, p3);
		m_compPipeBase._0024StD(p5);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>();
	}

	public virtual void OnEvent(GameEvent p1)
	{
	}
}
