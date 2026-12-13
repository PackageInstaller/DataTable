using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompVoteBase : GamePlayerCompBase, IGamePlayerCompVoteBase, IGamePlayerComp, IGamePlayerVoteBase
{
	private IVoteDataContainerBase _0024SNb;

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

	public override void _0024Vrd()
	{
		base._0024Vrd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024SNb = _0024kPB()._0024Omd();
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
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

	public bool _0024GZD(int _1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		if (configDataVoteEntryInfo == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (dateTime < configDataVoteEntryInfo.StartTimeDT || dateTime > configDataVoteEntryInfo.EndTimeDT)
		{
			return false;
		}
		return true;
	}

	public bool _0024hZD(int _1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		if (configDataVoteEntryInfo == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (dateTime < configDataVoteEntryInfo.StartTimeDT || dateTime > configDataVoteEntryInfo.VoteEndTimeDT)
		{
			return false;
		}
		return true;
	}

	public bool _0024HZD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024GZD(_1))
		{
			_1 = 15451;
			return false;
		}
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(_1);
		if (m_compBasicCtxBase._0024VdD() < configDataVoteEntryInfo.VoteLevel)
		{
			_1 = 15454;
			return false;
		}
		if (_0024SNb._0024vdE(_1).HasVotePoint)
		{
			_1 = 15456;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataVoteEntryInfo.VoteItemId);
		m_compBagBase._0024NcD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataVoteEntryInfo.InitVoteNum, GameFunctionType.GameFunctionType_Vote);
		_0024SNb._0024VdE(_1);
		return true;
	}

	public bool _0024iZD(int _1, Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024hZD(_1))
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
		if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, configDataItemInfo.ID, num))
		{
			_1 = 15453;
			return false;
		}
		return true;
	}

	public void _0024IZD(int _1, Dictionary<int, int> _1)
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
		m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_Vote, null, text);
		_0024SNb._0024wdE(_1);
	}

	public VoteEntryInfo _0024jZD(int _1)
	{
		return _0024SNb._0024vdE(_1);
	}
}
