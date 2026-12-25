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

	public void UpdateInfo(int p1, IReadOnlyList<TaiWuXiShuaiMainNodeViewData> p2, int p3)
	{
		m_nodeList = p2;
		m_selectedMasterNodeId = p3;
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
				Layer.CatchNodeTemplate.SetActiveSafely(p2: false);
				m_hasSetupCatchPool = true;
			}
			if (!m_hasSetupMasterPool && Layer.MasterNodeTemplate != null)
			{
				m_masterNodePool.Setup(Layer.MasterNodeTemplate, gameObject);
				Layer.MasterNodeTemplate.SetActiveSafely(p2: false);
				m_hasSetupMasterPool = true;
			}
			if (!m_hasSetupTreasurePool && Layer.TreasureNodeTemplate != null)
			{
				m_treasureNodePool.Setup(Layer.TreasureNodeTemplate, gameObject);
				Layer.TreasureNodeTemplate.SetActiveSafely(p2: false);
				m_hasSetupTreasurePool = true;
			}
		}
	}

	private void RefreshNodes()
	{
		int p = 0;
		int p2 = 0;
		int p3 = 0;
		if (m_nodeList != null)
		{
			for (int i = 0; i < m_nodeList.Count; i++)
			{
				TaiWuXiShuaiMainNodeViewData taiWuXiShuaiMainNodeViewData = m_nodeList.get_Item(i);
				if (ShouldDisplayNode(taiWuXiShuaiMainNodeViewData))
				{
					bool p5;
					switch (taiWuXiShuaiMainNodeViewData.NodeType)
					{
					case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch:
					{
						TaiWuXiShuaiMainCatchNodeUIController p7 = m_catchNodePool.Refresh(p++, out p5, Layer.MapObjectRoot.gameObject);
						RefreshNodeCtrl(p7, taiWuXiShuaiMainNodeViewData);
						break;
					}
					case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master:
					{
						TaiWuXiShuaiMainMasterNodeUIController p6 = m_masterNodePool.Refresh(p2++, out p5, Layer.MapObjectRoot.gameObject);
						RefreshNodeCtrl(p6, taiWuXiShuaiMainNodeViewData);
						break;
					}
					case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure:
					{
						TaiWuXiShuaiMainTreasureNodeUIController p4 = m_treasureNodePool.Refresh(p3++, out p5, Layer.MapObjectRoot.gameObject);
						RefreshNodeCtrl(p4, taiWuXiShuaiMainNodeViewData);
						break;
					}
					}
				}
			}
		}
		m_catchNodePool.DeactiveFrom(p);
		m_masterNodePool.DeactiveFrom(p2);
		m_treasureNodePool.DeactiveFrom(p3);
		ResetInactiveNodeNames(m_catchNodePool.GetList());
		ResetInactiveNodeNames(m_masterNodePool.GetList());
		ResetInactiveNodeNames(m_treasureNodePool.GetList());
	}

	private void RefreshNodeCtrl(TaiWuXiShuaiMainNodeUIControllerBase p1, TaiWuXiShuaiMainNodeViewData p2)
	{
		if (!(p1 == null) && !(Layer == null) && p2 != null)
		{
			p1.gameObject.name = p2.NodeId.ToString();
			p1.ActionOnClick = OnNodeClick;
			p1.Refresh(p2, p2.NodeId == m_selectedMasterNodeId, Layer.GridComponent, Layer.MapObjectRoot);
		}
	}

	private static bool ShouldDisplayNode(TaiWuXiShuaiMainNodeViewData p1)
	{
		return TaiWuXiShuaiViewDataUtility.IsMainMapNodeVisible(p1);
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

	private static void ResetInactiveNodeNames<T>(IReadOnlyList<T> p1) where T : TaiWuXiShuaiMainNodeUIControllerBase
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			T val = p1.get_Item(i);
			if (val != null && !val.gameObject.activeSelf)
			{
				val.gameObject.name = "InactiveNode";
			}
		}
	}

	private void OnNodeClick(TaiWuXiShuaiMainNodeViewData p1)
	{
		if (p1 != null && !(Layer == null) && p1.LinkageMapClientId == Layer.CurrentMapId)
		{
			Layer.RaiseNodeClick(p1);
		}
	}
}
