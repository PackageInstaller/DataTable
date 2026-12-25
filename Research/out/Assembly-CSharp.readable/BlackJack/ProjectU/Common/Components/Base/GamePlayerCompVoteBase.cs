using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompVoteBase : GamePlayerCompBase, IGamePlayerCompVoteBase, IGamePlayerComp, IGamePlayerVoteBase
{
	private IVoteDataContainerBase _0024Lrb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompVoteBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Vote";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Lrb = _0024NrB()._0024TRd();
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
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

	public bool _0024oGe(int p1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(p1);
		if (configDataVoteEntryInfo == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (dateTime < configDataVoteEntryInfo.StartTimeDT || dateTime > configDataVoteEntryInfo.EndTimeDT)
		{
			return false;
		}
		return true;
	}

	public bool _0024OGe(int p1)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(p1);
		if (configDataVoteEntryInfo == null)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (dateTime < configDataVoteEntryInfo.StartTimeDT || dateTime > configDataVoteEntryInfo.VoteEndTimeDT)
		{
			return false;
		}
		return true;
	}

	public bool _0024pGe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024oGe(p1))
		{
			p2 = 15451;
			return false;
		}
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(p1);
		if (m_compBasicCtxBase._0024wjD() < configDataVoteEntryInfo.VoteLevel)
		{
			p2 = 15454;
			return false;
		}
		if (_0024Lrb._0024dmE(p1).HasVotePoint)
		{
			p2 = 15456;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataVoteEntryInfo.VoteItemId);
		m_compBagBase._0024oiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataVoteEntryInfo.InitVoteNum, GameFunctionType.GameFunctionType_Vote);
		_0024Lrb._0024DmE(p1);
		return true;
	}

	public bool _0024PGe(int p1, Dictionary<int, int> p2, out int p3)
	{
		p3 = 0;
		if (!_0024OGe(p1))
		{
			p3 = 15452;
			return false;
		}
		if (p2 == null)
		{
			p3 = -33;
			return false;
		}
		int num = 0;
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(p1);
		foreach (KeyValuePair<int, int> item in p2)
		{
			if (!configDataVoteEntryInfo.VoteItemIds.Contains(item.Key))
			{
				p3 = -33;
				return false;
			}
			if (item.Value <= 0)
			{
				p3 = -33;
				return false;
			}
			num += item.Value;
		}
		if (num <= 0)
		{
			p3 = -33;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataVoteEntryInfo.VoteItemId);
		if (configDataItemInfo == null)
		{
			p3 = 3101;
			return false;
		}
		if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num))
		{
			p3 = 15453;
			return false;
		}
		return true;
	}

	public void _0024qGe(int p1, Dictionary<int, int> p2)
	{
		ConfigDataVoteEntryInfo configDataVoteEntryInfo = ConfigDataLoader.Instance.GetConfigDataVoteEntryInfo(p1);
		if (p2 == null || configDataVoteEntryInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in p2)
		{
			if (item.Value > 0)
			{
				num += item.Value;
			}
		}
		string p3 = JsonConvert.SerializeObject(p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataVoteEntryInfo.VoteItemId);
		m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_Vote, null, p3);
		_0024Lrb._0024emE(p1);
	}

	public VoteEntryInfo _0024QGe(int p1)
	{
		return _0024Lrb._0024dmE(p1);
	}
}
