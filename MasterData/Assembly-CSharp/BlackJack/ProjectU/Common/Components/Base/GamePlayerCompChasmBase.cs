using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompChasmBase : GamePlayerCompBase, IGamePlayerCompChasmBase, IGamePlayerComp, IGamePlayerChasmBase
{
	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IChasmDataContainerBase m_dcBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected GamePlayerCompChasmBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024oLd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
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

	public override string GetName()
	{
		return "Chasm";
	}

	public bool _0024EID(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataChasmInfo configDataChasmInfo = ConfigDataLoader.Instance.GetConfigDataChasmInfo(_1);
		if (configDataChasmInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (!configDataChasmInfo.Nodes.Contains(_1))
		{
			_1 = -33;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (m_dcBase._0024TOe(_1, _1))
		{
			_1 = 7800;
			return false;
		}
		return true;
	}

	public void _0024fID(int _1, int _1)
	{
		m_dcBase._0024uOe(_1, _1);
	}

	public bool _0024FID(int _1, int _1, out int _1, out int _1)
	{
		_1 = 0;
		ConfigDataChasmInfo configDataChasmInfo = ConfigDataLoader.Instance.GetConfigDataChasmInfo(_1);
		_1 = _1;
		if (configDataChasmInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 <= 0)
		{
			_1 = -33;
			return false;
		}
		if (_1 > configDataChasmInfo.SubmitItemMax)
		{
			_1 = configDataChasmInfo.SubmitItemMax;
		}
		int itemId = configDataChasmInfo.ItemId;
		if (!m_compBagBase._0024ycD(ItemType.ItemType_Item, itemId, _1))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public void _0024gID(int _1, int _1)
	{
		int itemId = ConfigDataLoader.Instance.GetConfigDataChasmInfo(_1).ItemId;
		m_compBagBase._0024ocD(ItemType.ItemType_Item, itemId, _1, GameFunctionType.GameFunctionType_Chasm, _1.ToString());
	}

	public virtual IEnumerable<int> _0024TPd()
	{
		throw new NotImplementedException();
	}

	public virtual void _0024uPd(int _1, int _1, bool _1, DateTime _1)
	{
		ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(_1);
		if (configDataChasmNodeInfo != null && configDataChasmNodeInfo.EffectList.Count > 0)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, _1));
		}
	}

	public virtual void _0024UPd(ProChasmInfo _1)
	{
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ChasmBegin, _1.ChasmId));
		foreach (ProChasmNodeInfo node in _1.Nodes)
		{
			if (node.IsCompleted && ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(node.NodeId).EffectList.Count > 0)
			{
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, _1.ChasmId));
			}
		}
	}

	public virtual void _0024GID(int _1)
	{
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ChasmEnd, _1));
	}

	public void _0024hID()
	{
		m_dcBase._0024vOe();
	}

	public virtual bool _0024vPd()
	{
		throw new NotImplementedException("IsOldRegionOpen not Implemented");
	}
}
