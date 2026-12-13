using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompVoteBase : GamePlayerCompBase, IGamePlayerCompVoteBase, IGamePlayerComp, IGamePlayerVoteBase
{
	private IVoteDataContainerBase _0024pQb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompVoteBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Vote";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024pQb = _0024fQB()._0024RQd();
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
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

	public bool _0024DFe(int _1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		if (configDataVoteEntryInfo == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (dateTime < configDataVoteEntryInfo.StartTimeDT || dateTime > configDataVoteEntryInfo.EndTimeDT)
		{
			return false;
		}
		return true;
	}

	public bool _0024eFe(int _1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		if (configDataVoteEntryInfo == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (dateTime < configDataVoteEntryInfo.StartTimeDT || dateTime > configDataVoteEntryInfo.VoteEndTimeDT)
		{
			return false;
		}
		return true;
	}

	public bool _0024EFe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024DFe(_1))
		{
			_1 = 15451;
			return false;
		}
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		if (m_compBasicCtxBase._0024uiD() < configDataVoteEntryInfo.VoteLevel)
		{
			_1 = 15454;
			return false;
		}
		if (_0024pQb._0024LKE(_1).HasVotePoint)
		{
			_1 = 15456;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataVoteEntryInfo.VoteItemId);
		m_compBagBase._0024mhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataVoteEntryInfo.InitVoteNum, GameFunctionType.GameFunctionType_Vote);
		_0024pQb._0024mKE(_1);
		return true;
	}

	public bool _0024fFe(int _1, Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024eFe(_1))
		{
			_1 = 15452;
			return false;
		}
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		int num = 0;
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (!configDataVoteEntryInfo.VoteItemIds.Contains(item.Key))
			{
				_1 = -33;
				return false;
			}
			if (item.Value <= 0)
			{
				_1 = -33;
				return false;
			}
			num += item.Value;
		}
		if (num <= 0)
		{
			_1 = -33;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataVoteEntryInfo.VoteItemId);
		if (configDataItemInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num))
		{
			_1 = 15453;
			return false;
		}
		return true;
	}

	public void _0024FFe(int _1, Dictionary<int, int> _1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		if (_1 == null || configDataVoteEntryInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (item.Value > 0)
			{
				num += item.Value;
			}
		}
		string text = JsonConvert.SerializeObject(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataVoteEntryInfo.VoteItemId);
		m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_Vote, null, text);
		_0024pQb._0024MKE(_1);
	}

	public VoteEntryInfo _0024gFe(int _1)
	{
		return _0024pQb._0024LKE(_1);
	}
}
