using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MountainDataContainerBase : IMountainDataContainerBase
{
	private MountainDataSectionBase _0024xsb;

	protected List<MountainNodeInfo> m_nodes = new List<MountainNodeInfo>();

	public void _0024Etc(MountainDataSectionBase _1)
	{
		_0024xsb = _1;
	}

	public int _0024zcE()
	{
		return _0024xsb.m_mountainId;
	}

	public void _0024ZcE(int _1)
	{
		_0024xsb.m_mountainId = _1;
		_0024xsb._0024uGd();
	}

	public DateTime _0024aCE()
	{
		return _0024xsb.m_nextRefreshTime;
	}

	public void _0024ACE(DateTime _1)
	{
		_0024xsb.m_nextRefreshTime = _1;
		_0024xsb._0024uGd();
	}

	public int _0024bCE()
	{
		return _0024xsb.m_curNodeIndex;
	}

	public void _0024BCE(int _1)
	{
		_0024xsb.m_curNodeIndex = _1;
		_0024xsb._0024uGd();
	}

	public void _0024cCE()
	{
		_0024xsb.m_curNodeIndex = m_nodes.Count;
		_0024xsb._0024uGd();
	}

	public int _0024CCE()
	{
		return _0024xsb.m_curNodeSelectIndex;
	}

	public void _0024dCE(int _1)
	{
		_0024xsb.m_curNodeSelectIndex = _1;
		_0024xsb._0024uGd();
	}

	public int _0024DCE()
	{
		return _0024xsb.m_curDialogNodeSelectIndex;
	}

	public void _0024eCE(int _1)
	{
		_0024xsb.m_curDialogNodeSelectIndex = _1;
		_0024xsb._0024uGd();
	}

	public bool _0024ECE()
	{
		return _0024xsb.m_curBattleIsAngry;
	}

	public void _0024fCE(bool _1)
	{
		_0024xsb.m_curBattleIsAngry = _1;
		_0024xsb._0024uGd();
	}

	public int _0024FCE()
	{
		return _0024xsb.m_curBattleUseArtifact;
	}

	public void _0024gCE(int _1)
	{
		_0024xsb.m_curBattleUseArtifact = _1;
		_0024xsb._0024uGd();
	}

	public List<int> _0024GCE()
	{
		return _0024xsb.m_curShopBoughtIndexes;
	}

	public void _0024hCE(int _1)
	{
		_0024xsb.m_curShopBoughtIndexes.Add(_1);
		_0024xsb._0024uGd();
	}

	public void _0024HCE()
	{
		_0024xsb.m_curBattleIsAngry = false;
		_0024xsb.m_curBattleUseArtifact = 0;
		_0024xsb.m_curNodeSelectIndex = -1;
		_0024xsb.m_curShopBoughtIndexes.Clear();
		_0024xsb.m_curDialogNodeSelectIndex = -1;
		_0024xsb._0024uGd();
	}

	public MountainNodeInfo _0024iCE()
	{
		if (m_nodes.Count > _0024xsb.m_curNodeIndex)
		{
			return m_nodes.get_Item(_0024xsb.m_curNodeIndex);
		}
		return null;
	}

	public List<MountainNodeInfo> _0024ICE()
	{
		return m_nodes;
	}

	public List<int> _0024jCE()
	{
		return _0024xsb.m_deathCharIds;
	}

	public void _0024JCE(int _1)
	{
		_0024xsb.m_deathCharIds.Add(_1);
		_0024xsb._0024uGd();
	}

	public void _0024kCE(int _1)
	{
		if (_0024xsb.m_deathCharIds.Contains(_1))
		{
			_0024xsb.m_deathCharIds.Remove(_1);
			_0024xsb._0024uGd();
		}
	}

	public List<BagItem> _0024KCE()
	{
		return _0024xsb.m_gotRewards;
	}

	public void _0024lCE(BagItem _1)
	{
		if (_1 != null)
		{
			BagItemHelper._0024nLB(_0024xsb.m_gotRewards, _1._0024dhd());
			_0024xsb._0024uGd();
		}
	}

	public void _0024LCE(List<BagItem> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			BagItemHelper._0024nLB(_0024xsb.m_gotRewards, item._0024dhd());
		}
		_0024xsb._0024uGd();
	}

	public Dictionary<int, int> _0024mCE()
	{
		return _0024xsb.m_charId2Buff;
	}

	public void _0024MCE(int _1, int _1)
	{
		_0024xsb.m_charId2Buff.set_Item(_1, _1);
		_0024xsb._0024uGd();
	}

	public int _0024nCE()
	{
		return _0024xsb.m_charDeathTimes;
	}

	public void _0024NCE(int _1)
	{
		_0024xsb.m_charDeathTimes += _1;
		_0024xsb._0024uGd();
	}

	public int _0024oCE()
	{
		return _0024xsb.m_manualBattleTimes;
	}

	public void _0024OCE(int _1)
	{
		_0024xsb.m_manualBattleTimes += _1;
		_0024xsb._0024uGd();
	}

	public int _0024pCE()
	{
		return _0024xsb.m_killEnemyCount;
	}

	public void _0024PCE(int _1)
	{
		_0024xsb.m_killEnemyCount += _1;
		_0024xsb._0024uGd();
	}

	public HashSet<int> _0024qCE()
	{
		return _0024xsb.m_gotArtifactIds;
	}

	public void _0024QCE(int _1)
	{
		_0024xsb.m_gotArtifactIds.Add(_1);
		_0024xsb._0024uGd();
	}

	public void _0024rCE(List<BagItem> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			if (item.m_type == ItemType.ItemType_MountainArtifact)
			{
				_0024QCE(item.m_itemId);
			}
		}
	}

	public bool _0024RCE()
	{
		return m_nodes.Count == 0;
	}

	public void _0024sCE(List<MountainNodeInfo> _1)
	{
		m_nodes.Clear();
		m_nodes.AddRange(_1);
	}

	public void _0024SCE(int _1)
	{
		_0024xsb.m_shopBuyTimes = _1;
		_0024xsb._0024uGd();
	}

	public int _0024tCE()
	{
		return _0024xsb.m_shopBuyTimes;
	}

	public void _0024TCE()
	{
		_0024xsb.m_mountainId = 0;
		_0024xsb.m_curNodeIndex = 0;
		_0024xsb.m_charDeathTimes = 0;
		_0024xsb.m_charId2Buff.Clear();
		_0024xsb.m_deathCharIds.Clear();
		_0024xsb.m_gotArtifactIds.Clear();
		_0024xsb.m_gotRewards.Clear();
		_0024xsb.m_killEnemyCount = 0;
		_0024xsb.m_manualBattleTimes = 0;
		_0024xsb.m_shopBuyTimes = 0;
		_0024xsb.m_nextRefreshTime = DateTime.MinValue;
		_0024HCE();
		m_nodes.Clear();
		_0024xsb._0024uGd();
	}

	public int _0024uCE(int _1)
	{
		if (_0024xsb.m_mountainId2CompletedMaxNodeIndex.ContainsKey(_1))
		{
			return _0024xsb.m_mountainId2CompletedMaxNodeIndex.get_Item(_1);
		}
		return -1;
	}

	public void _0024UCE(int _1, int _1)
	{
		_0024xsb.m_mountainId2CompletedMaxNodeIndex.set_Item(_1, _1);
		_0024xsb._0024uGd();
	}

	public int _0024vCE(int _1)
	{
		int num = 0;
		foreach (MountainNodeInfo node in m_nodes)
		{
			ConfigDataMountainBattleNodeInfo configDataMountainBattleNodeInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleNodeInfo(node.NodeId);
			if (configDataMountainBattleNodeInfo != null)
			{
				if (configDataMountainBattleNodeInfo.Type == MountainBattleNodeType.MountainBattleNodeType_Boss)
				{
					num++;
				}
				if (node.NodeId == _1)
				{
					return num;
				}
			}
		}
		return 0;
	}

	public int _0024VCE()
	{
		return _0024xsb.m_sweepLevel;
	}

	public void _0024wCE(int _1)
	{
		if (_0024xsb.m_sweepLevel < _1)
		{
			_0024xsb.m_sweepLevel = _1;
			_0024xsb._0024uGd();
		}
	}
}
