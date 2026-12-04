using System;
using System.Collections.Generic;
using UnityEngine;

namespace JL.TerrainVT;

public class TileNode
{
	public int TileX;

	public int TileZ;

	public int TileSize;

	public int LodLevel;

	private Vector2 Center;

	private TileNode[] children;

	private TileNode parent;

	public LoadRequest LoadRequest;

	private static Dictionary<TileNode, List<TileNode>> m_ReleaseInfo;

	public bool parentMerged;

	public int AddressingIndex = -1;

	public TileNode[] ReleaseTarget;

	public static Queue<TileNode> CurrentLeaveNodes;

	private static Queue<TileNode> m_NextLeaveNodes;

	private static Queue<int> m_NousedIndexQueue;

	private static Action<TileNode> OnLoadData;

	private static int SplitCount;

	private const int MaxSplitCountInFrame = 1;

	public bool IsLeaf => children == null;

	private void UpdateState(Vector2 camPos)
	{
		if (parentMerged)
		{
			return;
		}
		if (parent != null)
		{
			int num = parent.CalculateLodLevel(camPos);
			bool flag = true;
			for (int i = 0; i < 4; i++)
			{
				if (!parent.children[i].IsLeaf || parent.children[i].LoadRequest != null)
				{
					flag = false;
				}
			}
			if (((parent.LodLevel <= num) & flag) && m_NousedIndexQueue.Count > 1)
			{
				parent.Merge();
				return;
			}
		}
		int num2 = CalculateLodLevel(camPos);
		if (LodLevel == num2)
		{
			m_NextLeaveNodes.Enqueue(this);
		}
		else if (LodLevel > num2)
		{
			if (SplitCount < 1 && m_NousedIndexQueue.Count > 4 && LoadRequest == null)
			{
				SplitCount++;
				Split();
			}
			else
			{
				m_NextLeaveNodes.Enqueue(this);
			}
		}
		else
		{
			m_NextLeaveNodes.Enqueue(this);
		}
	}

	private int CalculateLodLevel(Vector2 camPos)
	{
		float num = Mathf.Log((Vector2.Distance(Center, camPos) * TerrainVTManager.NodeDistToWorldDist).magnitude * TerrainVTManager.LodConvertParam, 2f) - 1f;
		num += TerrainVTManager.LodBias;
		if (num < 0f)
		{
			num = 0f;
		}
		return (int)num;
	}

	private void Merge()
	{
		m_NextLeaveNodes.Enqueue(this);
		ReleaseTarget = new TileNode[4];
		for (int i = 0; i < 4; i++)
		{
			MarkReleaseInfo(children[i], this);
			ReleaseTarget[i] = children[i];
			children[i].parentMerged = true;
			children[i].parent = null;
		}
		AddressingIndex = GetOneIndex();
		OnLoadData(this);
		children = null;
	}

	private void Split()
	{
		children = new TileNode[4];
		int num = TileSize / 2;
		children[0] = new TileNode
		{
			TileX = TileX,
			TileZ = TileZ,
			Center = new Vector2(Center.x - (float)num / 2f, Center.y - (float)num / 2f),
			LodLevel = LodLevel - 1
		};
		children[1] = new TileNode
		{
			TileX = TileX + num,
			TileZ = TileZ,
			Center = new Vector2(Center.x + (float)num / 2f, Center.y - (float)num / 2f),
			LodLevel = LodLevel - 1
		};
		children[2] = new TileNode
		{
			TileX = TileX,
			TileZ = TileZ + num,
			Center = new Vector2(Center.x - (float)num / 2f, Center.y + (float)num / 2f),
			LodLevel = LodLevel - 1
		};
		children[3] = new TileNode
		{
			TileX = TileX + num,
			TileZ = TileZ + num,
			Center = new Vector2(Center.x + (float)num / 2f, Center.y + (float)num / 2f),
			LodLevel = LodLevel - 1
		};
		for (int i = 0; i < 4; i++)
		{
			children[i].parent = this;
			children[i].TileSize = num;
			children[i].AddressingIndex = GetOneIndex();
			m_NextLeaveNodes.Enqueue(children[i]);
			children[i].ReleaseTarget = new TileNode[1] { this };
			MarkReleaseInfo(this, children[i]);
			OnLoadData(children[i]);
		}
	}

	private static int GetOneIndex()
	{
		return m_NousedIndexQueue.Dequeue();
	}

	private static void ReleaseIndex(TileNode targetNode)
	{
		m_NousedIndexQueue.Enqueue(targetNode.AddressingIndex);
	}

	private static void MarkReleaseInfo(TileNode targetNode, TileNode referenceNode)
	{
		if (targetNode.AddressingIndex > -1)
		{
			if (!m_ReleaseInfo.ContainsKey(targetNode))
			{
				m_ReleaseInfo.set_Item(targetNode, new List<TileNode>());
			}
			m_ReleaseInfo.get_Item(targetNode).Add(referenceNode);
		}
	}

	public static void TryReleaseReference(TileNode loadedNode)
	{
		TileNode[] releaseTarget = loadedNode.ReleaseTarget;
		for (int i = 0; i < releaseTarget.Length; i++)
		{
			DoReleaseIndex(releaseTarget[i], loadedNode);
		}
		loadedNode.ReleaseTarget = null;
		loadedNode.LoadRequest = null;
	}

	private static void DoReleaseIndex(TileNode targetNode, TileNode loadedNode)
	{
		m_ReleaseInfo.get_Item(targetNode).Remove(loadedNode);
		if (m_ReleaseInfo.get_Item(targetNode).Count == 0)
		{
			m_ReleaseInfo.Remove(targetNode);
			m_NousedIndexQueue.Enqueue(targetNode.AddressingIndex);
		}
	}

	private static int Log2(int value)
	{
		if (value <= 0)
		{
			throw new ArgumentException("Value Must Be Positive", "value");
		}
		int num = -1;
		while (value != 0)
		{
			value >>= 1;
			num++;
		}
		return num;
	}

	public static bool IsPowerOfTwo(int n)
	{
		if (n <= 0)
		{
			return false;
		}
		return (n & (n - 1)) == 0;
	}

	public static TileNode CreateRoot(int rootSize, int allAddressingNum, Action<TileNode> onLoadData)
	{
		if (!IsPowerOfTwo(rootSize))
		{
			throw new ArgumentException("RootSize Must Be PowerOfTwo", "rootSize");
		}
		OnLoadData = onLoadData;
		CurrentLeaveNodes = new Queue<TileNode>();
		m_NextLeaveNodes = new Queue<TileNode>();
		m_NousedIndexQueue = new Queue<int>();
		for (int i = 0; i < allAddressingNum; i++)
		{
			m_NousedIndexQueue.Enqueue(i);
		}
		TileNode tileNode = new TileNode();
		tileNode.AddressingIndex = GetOneIndex();
		tileNode.TileSize = rootSize;
		tileNode.LodLevel = Log2(rootSize);
		tileNode.TileX = 0;
		tileNode.TileZ = 0;
		tileNode.Center = new Vector2((float)tileNode.TileX + (float)rootSize / 2f, (float)tileNode.TileZ + (float)rootSize / 2f);
		m_ReleaseInfo = new Dictionary<TileNode, List<TileNode>>();
		CurrentLeaveNodes.Enqueue(tileNode);
		return tileNode;
	}

	public static void UpdateLeaveStates(Vector2 camPos)
	{
		SplitCount = 0;
		m_NextLeaveNodes.Clear();
		while (CurrentLeaveNodes.Count > 0)
		{
			CurrentLeaveNodes.Dequeue().UpdateState(camPos);
		}
		Queue<TileNode> nextLeaveNodes = m_NextLeaveNodes;
		Queue<TileNode> currentLeaveNodes = CurrentLeaveNodes;
		CurrentLeaveNodes = nextLeaveNodes;
		m_NextLeaveNodes = currentLeaveNodes;
	}
}
