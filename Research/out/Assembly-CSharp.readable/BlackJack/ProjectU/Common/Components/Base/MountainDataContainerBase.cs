using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MountainDataContainerBase : IMountainDataContainerBase
{
	private MountainDataSectionBase _0024TSb;

	protected List<MountainNodeInfo> m_nodes = new List<MountainNodeInfo>();

	public void _0024zTc(MountainDataSectionBase p1)
	{
		_0024TSb = p1;
	}

	public int _0024PDE()
	{
		return _0024TSb.m_mountainId;
	}

	public void _0024qDE(int p1)
	{
		_0024TSb.m_mountainId = p1;
		_0024TSb._0024wHd();
	}

	public DateTime _0024QDE()
	{
		return _0024TSb.m_nextRefreshTime;
	}

	public void _0024rDE(DateTime p1)
	{
		_0024TSb.m_nextRefreshTime = p1;
		_0024TSb._0024wHd();
	}

	public int _0024RDE()
	{
		return _0024TSb.m_curNodeIndex;
	}

	public void _0024sDE(int p1)
	{
		_0024TSb.m_curNodeIndex = p1;
		_0024TSb._0024wHd();
	}

	public void _0024SDE()
	{
		_0024TSb.m_curNodeIndex = m_nodes.Count;
		_0024TSb._0024wHd();
	}

	public int _0024tDE()
	{
		return _0024TSb.m_curNodeSelectIndex;
	}

	public void _0024TDE(int p1)
	{
		_0024TSb.m_curNodeSelectIndex = p1;
		_0024TSb._0024wHd();
	}

	public int _0024uDE()
	{
		return _0024TSb.m_curDialogNodeSelectIndex;
	}

	public void _0024UDE(int p1)
	{
		_0024TSb.m_curDialogNodeSelectIndex = p1;
		_0024TSb._0024wHd();
	}

	public bool _0024vDE()
	{
		return _0024TSb.m_curBattleIsAngry;
	}

	public void _0024VDE(bool p1)
	{
		_0024TSb.m_curBattleIsAngry = p1;
		_0024TSb._0024wHd();
	}

	public int _0024wDE()
	{
		return _0024TSb.m_curBattleUseArtifact;
	}

	public void _0024WDE(int p1)
	{
		_0024TSb.m_curBattleUseArtifact = p1;
		_0024TSb._0024wHd();
	}

	public List<int> _0024xDE()
	{
		return _0024TSb.m_curShopBoughtIndexes;
	}

	public void _0024XDE(int p1)
	{
		_0024TSb.m_curShopBoughtIndexes.Add(p1);
		_0024TSb._0024wHd();
	}

	public void _0024yDE()
	{
		_0024TSb.m_curBattleIsAngry = false;
		_0024TSb.m_curBattleUseArtifact = 0;
		_0024TSb.m_curNodeSelectIndex = -1;
		_0024TSb.m_curShopBoughtIndexes.Clear();
		_0024TSb.m_curDialogNodeSelectIndex = -1;
		_0024TSb._0024wHd();
	}

	public MountainNodeInfo _0024YDE()
	{
		if (m_nodes.Count > _0024TSb.m_curNodeIndex)
		{
			return m_nodes.get_Item(_0024TSb.m_curNodeIndex);
		}
		return null;
	}

	public List<MountainNodeInfo> _0024zDE()
	{
		return m_nodes;
	}

	public List<int> _0024ZDE()
	{
		return _0024TSb.m_deathCharIds;
	}

	public void _0024aeE(int p1)
	{
		_0024TSb.m_deathCharIds.Add(p1);
		_0024TSb._0024wHd();
	}

	public void _0024AeE(int p1)
	{
		if (_0024TSb.m_deathCharIds.Contains(p1))
		{
			_0024TSb.m_deathCharIds.Remove(p1);
			_0024TSb._0024wHd();
		}
	}

	public List<BagItem> _0024beE()
	{
		return _0024TSb.m_gotRewards;
	}

	public void _0024BeE(BagItem p1)
	{
		if (p1 != null)
		{
			BagItemHelper._0024VmB(_0024TSb.m_gotRewards, p1._0024fid());
			_0024TSb._0024wHd();
		}
	}

	public void _0024ceE(List<BagItem> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BagItem item in p1)
		{
			BagItemHelper._0024VmB(_0024TSb.m_gotRewards, item._0024fid());
		}
		_0024TSb._0024wHd();
	}

	public Dictionary<int, int> _0024CeE()
	{
		return _0024TSb.m_charId2Buff;
	}

	public void _0024deE(int p1, int p2)
	{
		_0024TSb.m_charId2Buff.set_Item(p1, p2);
		_0024TSb._0024wHd();
	}

	public int _0024DeE()
	{
		return _0024TSb.m_charDeathTimes;
	}

	public void _0024eeE(int p1)
	{
		_0024TSb.m_charDeathTimes += p1;
		_0024TSb._0024wHd();
	}

	public int _0024EeE()
	{
		return _0024TSb.m_manualBattleTimes;
	}

	public void _0024feE(int p1)
	{
		_0024TSb.m_manualBattleTimes += p1;
		_0024TSb._0024wHd();
	}

	public int _0024FeE()
	{
		return _0024TSb.m_killEnemyCount;
	}

	public void _0024geE(int p1)
	{
		_0024TSb.m_killEnemyCount += p1;
		_0024TSb._0024wHd();
	}

	public HashSet<int> _0024GeE()
	{
		return _0024TSb.m_gotArtifactIds;
	}

	public void _0024heE(int p1)
	{
		_0024TSb.m_gotArtifactIds.Add(p1);
		_0024TSb._0024wHd();
	}

	public void _0024HeE(List<BagItem> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BagItem item in p1)
		{
			if (item.m_type == ItemType.ItemType_MountainArtifact)
			{
				_0024heE(item.m_itemId);
			}
		}
	}

	public bool _0024ieE()
	{
		return m_nodes.Count == 0;
	}

	public void _0024IeE(List<MountainNodeInfo> p1)
	{
		m_nodes.Clear();
		m_nodes.AddRange(p1);
	}

	public void _0024jeE(int p1)
	{
		_0024TSb.m_shopBuyTimes = p1;
		_0024TSb._0024wHd();
	}

	public int _0024JeE()
	{
		return _0024TSb.m_shopBuyTimes;
	}

	public void _0024keE()
	{
		_0024TSb.m_mountainId = 0;
		_0024TSb.m_curNodeIndex = 0;
		_0024TSb.m_charDeathTimes = 0;
		_0024TSb.m_charId2Buff.Clear();
		_0024TSb.m_deathCharIds.Clear();
		_0024TSb.m_gotArtifactIds.Clear();
		_0024TSb.m_gotRewards.Clear();
		_0024TSb.m_killEnemyCount = 0;
		_0024TSb.m_manualBattleTimes = 0;
		_0024TSb.m_shopBuyTimes = 0;
		_0024TSb.m_nextRefreshTime = DateTime.MinValue;
		_0024yDE();
		m_nodes.Clear();
		_0024TSb._0024wHd();
	}

	public int _0024KeE(int p1)
	{
		if (_0024TSb.m_mountainId2CompletedMaxNodeIndex.ContainsKey(p1))
		{
			return _0024TSb.m_mountainId2CompletedMaxNodeIndex.get_Item(p1);
		}
		return -1;
	}

	public void _0024leE(int p1, int p2)
	{
		_0024TSb.m_mountainId2CompletedMaxNodeIndex.set_Item(p1, p2);
		_0024TSb._0024wHd();
	}

	public int _0024LeE(int p1)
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
				if (node.NodeId == p1)
				{
					return num;
				}
			}
		}
		return 0;
	}

	public int _0024meE()
	{
		return _0024TSb.m_sweepLevel;
	}

	public void _0024MeE(int p1)
	{
		if (_0024TSb.m_sweepLevel < p1)
		{
			_0024TSb.m_sweepLevel = p1;
			_0024TSb._0024wHd();
		}
	}
}
