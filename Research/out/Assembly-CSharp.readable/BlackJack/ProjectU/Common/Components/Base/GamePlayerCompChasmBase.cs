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

	protected GamePlayerCompChasmBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024trd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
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

	public override string GetName()
	{
		return "Chasm";
	}

	public bool _0024WOD(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataChasmInfo configDataChasmInfo = ConfigDataLoader.Instance.GetConfigDataChasmInfo(p1);
		if (configDataChasmInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (!configDataChasmInfo.Nodes.Contains(p2))
		{
			p3 = -33;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p2) == null)
		{
			p3 = -33;
			return false;
		}
		if (m_dcBase._0024CWe(p1, p2))
		{
			p3 = 7800;
			return false;
		}
		return true;
	}

	public void _0024xOD(int p1, int p2)
	{
		m_dcBase._0024dWe(p1, p2);
	}

	public bool _0024XOD(int p1, int p2, out int p3, out int p4)
	{
		p3 = 0;
		ConfigDataChasmInfo configDataChasmInfo = ConfigDataLoader.Instance.GetConfigDataChasmInfo(p1);
		p4 = p2;
		if (configDataChasmInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (p2 <= 0)
		{
			p3 = -33;
			return false;
		}
		if (p2 > configDataChasmInfo.SubmitItemMax)
		{
			p4 = configDataChasmInfo.SubmitItemMax;
		}
		int itemId = configDataChasmInfo.ItemId;
		if (!m_compBagBase._0024YiD(ItemType.ItemType_Item, itemId, p4))
		{
			p3 = 3002;
			return false;
		}
		return true;
	}

	public void _0024yOD(int p1, int p2)
	{
		int itemId = ConfigDataLoader.Instance.GetConfigDataChasmInfo(p1).ItemId;
		m_compBagBase._0024OiD(ItemType.ItemType_Item, itemId, p2, GameFunctionType.GameFunctionType_Chasm, p1.ToString());
	}

	public virtual IEnumerable<int> _0024Zvd()
	{
		throw new NotImplementedException();
	}

	public virtual void _0024aVd(int p1, int p2, bool p3, DateTime p4)
	{
		ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p2);
		if (configDataChasmNodeInfo != null && configDataChasmNodeInfo.EffectList.Count > 0)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, p1));
		}
	}

	public virtual void _0024AVd(ProChasmInfo p1)
	{
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ChasmBegin, p1.ChasmId));
		foreach (ProChasmNodeInfo node in p1.Nodes)
		{
			if (node.IsCompleted && ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(node.NodeId).EffectList.Count > 0)
			{
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, p1.ChasmId));
			}
		}
	}

	public virtual void _0024YOD(int p1)
	{
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ChasmEnd, p1));
	}

	public void _0024zOD()
	{
		m_dcBase._0024eWe();
	}

	public virtual bool _0024bVd()
	{
		throw new NotImplementedException("IsOldRegionOpen not Implemented");
	}
}
