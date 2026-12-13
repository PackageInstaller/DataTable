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
		m_dcBase = _0024fQB()._0024rqd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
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

	public override string GetName()
	{
		return "Chasm";
	}

	public bool _0024UND(int _1, int _1, out int _1)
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
		if (m_dcBase._0024Nve(_1, _1))
		{
			_1 = 7800;
			return false;
		}
		return true;
	}

	public void _0024vND(int _1, int _1)
	{
		m_dcBase._0024ove(_1, _1);
	}

	public bool _0024VND(int _1, int _1, out int _1, out int _1)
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
		if (!m_compBagBase._0024WhD(ItemType.ItemType_Item, itemId, _1))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public void _0024wND(int _1, int _1)
	{
		int itemId = ConfigDataLoader.Instance.GetConfigDataChasmInfo(_1).ItemId;
		m_compBagBase._0024MhD(ItemType.ItemType_Item, itemId, _1, GameFunctionType.GameFunctionType_Chasm, _1.ToString());
	}

	public virtual IEnumerable<int> _0024Xud()
	{
		throw new NotImplementedException();
	}

	public virtual void _0024yud(int _1, int _1, bool _1, DateTime _1)
	{
		ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(_1);
		if (configDataChasmNodeInfo != null && configDataChasmNodeInfo.EffectList.Count > 0)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, _1));
		}
	}

	public virtual void _0024Yud(ProChasmInfo _1)
	{
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ChasmBegin, _1.ChasmId));
		foreach (ProChasmNodeInfo node in _1.Nodes)
		{
			if (node.IsCompleted && ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(node.NodeId).EffectList.Count > 0)
			{
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ChasmGlobalEventListUpdate, _1.ChasmId));
			}
		}
	}

	public virtual void _0024WND(int _1)
	{
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ChasmEnd, _1));
	}

	public void _0024xND()
	{
		m_dcBase._0024pve();
	}

	public virtual bool _0024zud()
	{
		throw new NotImplementedException("IsOldRegionOpen not Implemented");
	}
}
