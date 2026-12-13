using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainMapObjectComponent : TaiWuMapObjectLayerBase
{
	private int m_selectedMasterNodeId;

	private IReadOnlyList<TaiWuXiShuaiMainNodeViewData> m_nodeList;

	private bool m_hasSetupCatchPool;

	private bool m_hasSetupMasterPool;

	private bool m_hasSetupTreasurePool;

	private const string InactiveNodeName = "InactiveNode";

	private readonly GameObjectPool<TaiWuXiShuaiMainCatchNodeUIController> m_catchNodePool = new GameObjectPool<TaiWuXiShuaiMainCatchNodeUIController>();

	private readonly GameObjectPool<TaiWuXiShuaiMainMasterNodeUIController> m_masterNodePool = new GameObjectPool<TaiWuXiShuaiMainMasterNodeUIController>();

	private readonly GameObjectPool<TaiWuXiShuaiMainTreasureNodeUIController> m_treasureNodePool = new GameObjectPool<TaiWuXiShuaiMainTreasureNodeUIController>();

	private TaiWuXiShuaiMainMapLayer Layer => Owner as TaiWuXiShuaiMainMapLayer;

	public void UpdateInfo(int _1, IReadOnlyList<TaiWuXiShuaiMainNodeViewData> _1, int _1)
	{
		m_nodeList = _1;
		m_selectedMasterNodeId = _1;
	}

	public override void Refresh()
	{
		if (Layer == null || Layer.MapObjectRoot == null)
		{
			HideAllNodes();
			return;
		}
		EnsureNodePools();
		RefreshNodes();
	}

	public override void Clear()
	{
		HideAllNodes();
		m_selectedMasterNodeId = 0;
		m_nodeList = null;
	}

	private void EnsureNodePools()
	{
		if (!(Layer == null) && !(Layer.MapObjectRoot == null))
		{
			GameObject gameObject = Layer.MapObjectRoot.gameObject;
			if (!m_hasSetupCatchPool && Layer.CatchNodeTemplate != null)
			{
				m_catchNodePool.Setup(Layer.CatchNodeTemplate, gameObject);
				Layer.CatchNodeTemplate.SetActiveSafely(_1: false);
				m_hasSetupCatchPool = true;
			}
			if (!m_hasSetupMasterPool && Layer.MasterNodeTemplate != null)
			{
				m_masterNodePool.Setup(Layer.MasterNodeTemplate, gameObject);
				Layer.MasterNodeTemplate.SetActiveSafely(_1: false);
				m_hasSetupMasterPool = true;
			}
			if (!m_hasSetupTreasurePool && Layer.TreasureNodeTemplate != null)
			{
				m_treasureNodePool.Setup(Layer.TreasureNodeTemplate, gameObject);
				Layer.TreasureNodeTemplate.SetActiveSafely(_1: false);
				m_hasSetupTreasurePool = true;
			}
		}
	}

	private void RefreshNodes()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (m_nodeList != null)
		{
			for (int i = 0; i < m_nodeList.Count; i++)
			{
				TaiWuXiShuaiMainNodeViewData taiWuXiShuaiMainNodeViewData = m_nodeList.get_Item(i);
				if (ShouldDisplayNode(taiWuXiShuaiMainNodeViewData))
				{
					bool ;
					switch (taiWuXiShuaiMainNodeViewData.NodeType)
					{
					case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch:
					{
						TaiWuXiShuaiMainCatchNodeUIController taiWuXiShuaiMainCatchNodeUIController = m_catchNodePool.Refresh(num++, out , Layer.MapObjectRoot.gameObject);
						RefreshNodeCtrl(taiWuXiShuaiMainCatchNodeUIController, taiWuXiShuaiMainNodeViewData);
						break;
					}
					case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master:
					{
						TaiWuXiShuaiMainMasterNodeUIController taiWuXiShuaiMainMasterNodeUIController = m_masterNodePool.Refresh(num2++, out , Layer.MapObjectRoot.gameObject);
						RefreshNodeCtrl(taiWuXiShuaiMainMasterNodeUIController, taiWuXiShuaiMainNodeViewData);
						break;
					}
					case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure:
					{
						TaiWuXiShuaiMainTreasureNodeUIController taiWuXiShuaiMainTreasureNodeUIController = m_treasureNodePool.Refresh(num3++, out , Layer.MapObjectRoot.gameObject);
						RefreshNodeCtrl(taiWuXiShuaiMainTreasureNodeUIController, taiWuXiShuaiMainNodeViewData);
						break;
					}
					}
				}
			}
		}
		m_catchNodePool.DeactiveFrom(num);
		m_masterNodePool.DeactiveFrom(num2);
		m_treasureNodePool.DeactiveFrom(num3);
		ResetInactiveNodeNames(m_catchNodePool.GetList());
		ResetInactiveNodeNames(m_masterNodePool.GetList());
		ResetInactiveNodeNames(m_treasureNodePool.GetList());
	}

	private void RefreshNodeCtrl(TaiWuXiShuaiMainNodeUIControllerBase _1, TaiWuXiShuaiMainNodeViewData _1)
	{
		if (!(_1 == null) && !(Layer == null) && _1 != null)
		{
			_1.gameObject.name = _1.NodeId.ToString();
			_1.ActionOnClick = OnNodeClick;
			_1.Refresh(_1, _1.NodeId == m_selectedMasterNodeId, Layer.GridComponent, Layer.MapObjectRoot);
		}
	}

	private static bool ShouldDisplayNode(TaiWuXiShuaiMainNodeViewData _1)
	{
		return TaiWuXiShuaiViewDataUtility.IsMainMapNodeVisible(_1);
	}

	private void HideAllNodes()
	{
		m_catchNodePool.DeactiveFrom(0);
		m_masterNodePool.DeactiveFrom(0);
		m_treasureNodePool.DeactiveFrom(0);
		ResetInactiveNodeNames(m_catchNodePool.GetList());
		ResetInactiveNodeNames(m_masterNodePool.GetList());
		ResetInactiveNodeNames(m_treasureNodePool.GetList());
	}

	private static void ResetInactiveNodeNames<T>(IReadOnlyList<T> _1) where T : TaiWuXiShuaiMainNodeUIControllerBase
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			T val = _1.get_Item(i);
			if (val != null && !val.gameObject.activeSelf)
			{
				val.gameObject.name = "InactiveNode";
			}
		}
	}

	private void OnNodeClick(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (_1 != null && !(Layer == null) && _1.LinkageMapClientId == Layer.CurrentMapId)
		{
			Layer.RaiseNodeClick(_1);
		}
	}
}
