using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MountainDataContainerBase : IMountainDataContainerBase
{
	private MountainDataSectionBase _0024APb;

	protected List<MountainNodeInfo> m_nodes = new List<MountainNodeInfo>();

	public void _0024Kpc(MountainDataSectionBase _1)
	{
		_0024APb = _1;
	}

	public int _0024QVe()
	{
		return _0024APb.m_mountainId;
	}

	public void _0024rVe(int _1)
	{
		_0024APb.m_mountainId = _1;
		_0024APb._0024scd();
	}

	public DateTime _0024RVe()
	{
		return _0024APb.m_nextRefreshTime;
	}

	public void _0024sVe(DateTime _1)
	{
		_0024APb.m_nextRefreshTime = _1;
		_0024APb._0024scd();
	}

	public int _0024SVe()
	{
		return _0024APb.m_curNodeIndex;
	}

	public void _0024tVe(int _1)
	{
		_0024APb.m_curNodeIndex = _1;
		_0024APb._0024scd();
	}

	public void _0024TVe()
	{
		_0024APb.m_curNodeIndex = m_nodes.Count;
		_0024APb._0024scd();
	}

	public int _0024uVe()
	{
		return _0024APb.m_curNodeSelectIndex;
	}

	public void _0024UVe(int _1)
	{
		_0024APb.m_curNodeSelectIndex = _1;
		_0024APb._0024scd();
	}

	public int _0024vVe()
	{
		return _0024APb.m_curDialogNodeSelectIndex;
	}

	public void _0024VVe(int _1)
	{
		_0024APb.m_curDialogNodeSelectIndex = _1;
		_0024APb._0024scd();
	}

	public bool _0024wVe()
	{
		return _0024APb.m_curBattleIsAngry;
	}

	public void _0024WVe(bool _1)
	{
		_0024APb.m_curBattleIsAngry = _1;
		_0024APb._0024scd();
	}

	public int _0024xVe()
	{
		return _0024APb.m_curBattleUseArtifact;
	}

	public void _0024XVe(int _1)
	{
		_0024APb.m_curBattleUseArtifact = _1;
		_0024APb._0024scd();
	}

	public List<int> _0024yVe()
	{
		return _0024APb.m_curShopBoughtIndexes;
	}

	public void _0024YVe(int _1)
	{
		_0024APb.m_curShopBoughtIndexes.Add(_1);
		_0024APb._0024scd();
	}

	public void _0024zVe()
	{
		_0024APb.m_curBattleIsAngry = false;
		_0024APb.m_curBattleUseArtifact = 0;
		_0024APb.m_curNodeSelectIndex = -1;
		_0024APb.m_curShopBoughtIndexes.Clear();
		_0024APb.m_curDialogNodeSelectIndex = -1;
		_0024APb._0024scd();
	}

	public MountainNodeInfo _0024ZVe()
	{
		if (m_nodes.Count > _0024APb.m_curNodeIndex)
		{
			return m_nodes.get_Item(_0024APb.m_curNodeIndex);
		}
		return null;
	}

	public List<MountainNodeInfo> _0024awe()
	{
		return m_nodes;
	}

	public List<int> _0024Awe()
	{
		return _0024APb.m_deathCharIds;
	}

	public void _0024bwe(int _1)
	{
		_0024APb.m_deathCharIds.Add(_1);
		_0024APb._0024scd();
	}

	public void _0024Bwe(int _1)
	{
		if (_0024APb.m_deathCharIds.Contains(_1))
		{
			_0024APb.m_deathCharIds.Remove(_1);
			_0024APb._0024scd();
		}
	}

	public List<BagItem> _0024cwe()
	{
		return _0024APb.m_gotRewards;
	}

	public void _0024Cwe(BagItem _1)
	{
		if (_1 != null)
		{
			BagItemHelper._0024oKB(_0024APb.m_gotRewards, _1._0024bCd());
			_0024APb._0024scd();
		}
	}

	public void _0024dwe(List<BagItem> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			BagItemHelper._0024oKB(_0024APb.m_gotRewards, item._0024bCd());
		}
		_0024APb._0024scd();
	}

	public Dictionary<int, int> _0024Dwe()
	{
		return _0024APb.m_charId2Buff;
	}

	public void _0024ewe(int _1, int _1)
	{
		_0024APb.m_charId2Buff.set_Item(_1, _1);
		_0024APb._0024scd();
	}

	public int _0024Ewe()
	{
		return _0024APb.m_charDeathTimes;
	}

	public void _0024fwe(int _1)
	{
		_0024APb.m_charDeathTimes += _1;
		_0024APb._0024scd();
	}

	public int _0024Fwe()
	{
		return _0024APb.m_manualBattleTimes;
	}

	public void _0024gwe(int _1)
	{
		_0024APb.m_manualBattleTimes += _1;
		_0024APb._0024scd();
	}

	public int _0024Gwe()
	{
		return _0024APb.m_killEnemyCount;
	}

	public void _0024hwe(int _1)
	{
		_0024APb.m_killEnemyCount += _1;
		_0024APb._0024scd();
	}

	public HashSet<int> _0024Hwe()
	{
		return _0024APb.m_gotArtifactIds;
	}

	public void _0024iwe(int _1)
	{
		_0024APb.m_gotArtifactIds.Add(_1);
		_0024APb._0024scd();
	}

	public void _0024Iwe(List<BagItem> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			if (item.m_type == ItemType.ItemType_MountainArtifact)
			{
				_0024iwe(item.m_itemId);
			}
		}
	}

	public bool _0024jwe()
	{
		return m_nodes.Count == 0;
	}

	public void _0024Jwe(List<MountainNodeInfo> _1)
	{
		m_nodes.Clear();
		m_nodes.AddRange(_1);
	}

	public void _0024kwe(int _1)
	{
		_0024APb.m_shopBuyTimes = _1;
		_0024APb._0024scd();
	}

	public int _0024Kwe()
	{
		return _0024APb.m_shopBuyTimes;
	}

	public void _0024lwe()
	{
		_0024APb.m_mountainId = 0;
		_0024APb.m_curNodeIndex = 0;
		_0024APb.m_charDeathTimes = 0;
		_0024APb.m_charId2Buff.Clear();
		_0024APb.m_deathCharIds.Clear();
		_0024APb.m_gotArtifactIds.Clear();
		_0024APb.m_gotRewards.Clear();
		_0024APb.m_killEnemyCount = 0;
		_0024APb.m_manualBattleTimes = 0;
		_0024APb.m_shopBuyTimes = 0;
		_0024APb.m_nextRefreshTime = DateTime.MinValue;
		_0024zVe();
		m_nodes.Clear();
		_0024APb._0024scd();
	}

	public int _0024Lwe(int _1)
	{
		if (_0024APb.m_mountainId2CompletedMaxNodeIndex.ContainsKey(_1))
		{
			return _0024APb.m_mountainId2CompletedMaxNodeIndex.get_Item(_1);
		}
		return -1;
	}

	public void _0024mwe(int _1, int _1)
	{
		_0024APb.m_mountainId2CompletedMaxNodeIndex.set_Item(_1, _1);
		_0024APb._0024scd();
	}

	public int _0024Mwe(int _1)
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

	public int _0024nwe()
	{
		return _0024APb.m_sweepLevel;
	}

	public void _0024Nwe(int _1)
	{
		if (_0024APb.m_sweepLevel < _1)
		{
			_0024APb.m_sweepLevel = _1;
			_0024APb._0024scd();
		}
	}
}
