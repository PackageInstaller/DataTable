using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Unity.Mathematics;

namespace Azur.Gameplay.WorldPlayable;

public class WumiOneTouchDrawController : IClass
{
	public enum EWumiDataChangeType
	{
		None,
		Captured,
		Moved,
		Removed,
		Reset
	}

	public const int MAX_BOARD_WIDTH = 10;

	public const int MAX_BOARD_HEIGHT = 8;

	private WumiOneTouchDrawInitData m_InitData;

	public HashSet<int2> m_HollowBoardParts = new HashSet<int2>();

	public HashSet<int2> m_WumiBodyStartParts = new HashSet<int2>();

	private LinkedList<WumiOneTouchDrawBodyData> m_WumiBodyDatas = new LinkedList<WumiOneTouchDrawBodyData>();

	private Dictionary<int2, LinkedListNode<WumiOneTouchDrawBodyData>> m_CapturedBoardDic = new Dictionary<int2, LinkedListNode<WumiOneTouchDrawBodyData>>();

	private Queue<LinkedListNode<WumiOneTouchDrawBodyData>> m_LinkedListNodePool = new Queue<LinkedListNode<WumiOneTouchDrawBodyData>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int boardWidth => m_InitData.boardWidth;

	public int boardHeight => m_InitData.boardHeight;

	public bool initialized { get; private set; }

	public int totalBoardCount => boardWidth * boardHeight - m_HollowBoardParts.Count;

	public int capturedCount => m_WumiBodyDatas.Count;

	public bool isFinish
	{
		get
		{
			if (initialized)
			{
				return capturedCount >= totalBoardCount;
			}
			return false;
		}
	}

	public IEnumerable<WumiOneTouchDrawBodyData> dataEnumerator => m_WumiBodyDatas;

	public WumiOneTouchDrawBodyData wumiHeadData => m_WumiBodyDatas.Last?.Value;

	public event Action<EWumiDataChangeType, WumiOneTouchDrawBodyData, WumiOneTouchDrawBodyData> onWumiDataChanged;

	public void OnReset()
	{
		ResetAll();
	}

	public void Initialize(WumiOneTouchDrawInitData initData)
	{
		if (initialized)
		{
			return;
		}
		if (initData.boardHeight <= 0 || initData.boardWidth <= 0)
		{
			MJLog.LogError("[乌咪一笔画]初始化失败,棋盘宽高数据不合法,宽:{0},高:{1}", initData.boardWidth, initData.boardHeight, ELogModule.Playable);
			return;
		}
		if (initData.wumiBodyStartPartList == null || initData.wumiBodyStartPartList.Count < 1)
		{
			MJLog.LogError("[乌咪一笔画]初始化失败,乌咪起始位置定义不合法,至少要有一个起点", ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		int2 int5 = initData.wumiBodyStartPartList.get_Item(0);
		if (!IsPosOnBoard(int5))
		{
			MJLog.LogError("[乌咪一笔画]初始化失败,乌咪起始位置定义不合法,起始位置:{0},{1}", int5.x, int5.y, ELogModule.Playable);
			m_InitData = default;
			return;
		}
		WumiOneTouchDrawBodyData wumiOneTouchDrawBodyData = ClassManager.Get<WumiOneTouchDrawBodyData>();
		wumiOneTouchDrawBodyData.boardPos = int5;
		wumiOneTouchDrawBodyData.index = 0;
		LinkedListNode<WumiOneTouchDrawBodyData> node = GetNode(wumiOneTouchDrawBodyData);
		m_WumiBodyDatas.AddLast(node);
		m_CapturedBoardDic.Add(int5, node);
		int2 cur = wumiOneTouchDrawBodyData.boardPos;
		for (int i = 1; i < initData.wumiBodyStartPartList.Count; i++)
		{
			int2 int6 = initData.wumiBodyStartPartList.get_Item(i);
			if (!IsInNearBoardPos(cur, int6))
			{
				MJLog.LogError("[乌咪一笔画]乌咪起始位置定义不合法,与上一个起始点不相邻,起始位置:{0},{1}", int6.x, int6.y, ELogModule.Playable);
				break;
			}
			if (!IsPosOnBoard(int6))
			{
				MJLog.LogError("[乌咪一笔画]乌咪起始位置定义不合法,起始位置:{0},{1}不在棋盘上", int6.x, int6.y, ELogModule.Playable);
				break;
			}
			if (m_CapturedBoardDic.ContainsKey(int6))
			{
				MJLog.LogError("[乌咪一笔画]乌咪起始位置定义不合法,起始位置:{0},{1}已经配置过", int6.x, int6.y, ELogModule.Playable);
				break;
			}
			WumiOneTouchDrawBodyData wumiOneTouchDrawBodyData2 = ClassManager.Get<WumiOneTouchDrawBodyData>();
			wumiOneTouchDrawBodyData2.index = m_WumiBodyDatas.Count;
			wumiOneTouchDrawBodyData2.boardPos = int6;
			LinkedListNode<WumiOneTouchDrawBodyData> node2 = GetNode(wumiOneTouchDrawBodyData2);
			m_WumiBodyDatas.AddLast(node2);
			m_CapturedBoardDic.Add(int6, node2);
			cur = int6;
			m_WumiBodyStartParts.Add(int6);
		}
		if (initData.hollowBoardPartList != null)
		{
			foreach (int2 hollowBoardPart in initData.hollowBoardPartList)
			{
				if (!m_HollowBoardParts.Add(hollowBoardPart))
				{
					MJLog.LogError("[乌咪一笔画]空洞格子配置重复,空洞格子:{0},{1}", hollowBoardPart.x, hollowBoardPart.y, ELogModule.Playable);
				}
			}
		}
		initialized = true;
	}

	public bool TrySetWumiHeadPosition(int2 boardPos)
	{
		if (!initialized)
		{
			return false;
		}
		if (!IsPosOnBoard(boardPos))
		{
			return false;
		}
		LinkedListNode<WumiOneTouchDrawBodyData> last = m_WumiBodyDatas.Last;
		if (last == null)
		{
			return false;
		}
		WumiOneTouchDrawBodyData value = last.Value;
		if (value == null)
		{
			MJLog.LogError("[乌咪一笔画]乌咪身体data链表有问题,检查！", ELogModule.Playable);
			return false;
		}
		if (value.boardPos.Equals(boardPos))
		{
			return false;
		}
		LinkedListNode<WumiOneTouchDrawBodyData> previous = last.Previous;
		WumiOneTouchDrawBodyData wumiOneTouchDrawBodyData = null;
		if (previous != null)
		{
			wumiOneTouchDrawBodyData = previous.Value;
			if (wumiOneTouchDrawBodyData == null)
			{
				MJLog.LogError("[乌咪一笔画]乌咪身体data链表有问题,检查！", ELogModule.Playable);
				return false;
			}
		}
		if (wumiOneTouchDrawBodyData != null && wumiOneTouchDrawBodyData.boardPos.Equals(boardPos))
		{
			if (m_WumiBodyStartParts.Contains(value.boardPos))
			{
				return false;
			}
			int2 boardPos2 = value.boardPos;
			m_WumiBodyDatas.RemoveLast();
			m_CapturedBoardDic.Remove(boardPos2);
			onWumiDataChanged?.Invoke(EWumiDataChangeType.Removed, value, wumiOneTouchDrawBodyData);
			ReleaseNode(last);
			return true;
		}
		if (IsInNearBoardPos(value.boardPos, boardPos) && !m_CapturedBoardDic.ContainsKey(boardPos))
		{
			WumiOneTouchDrawBodyData wumiOneTouchDrawBodyData2 = ClassManager.Get<WumiOneTouchDrawBodyData>();
			wumiOneTouchDrawBodyData2.index = m_WumiBodyDatas.Count;
			wumiOneTouchDrawBodyData2.boardPos = boardPos;
			LinkedListNode<WumiOneTouchDrawBodyData> node = GetNode(wumiOneTouchDrawBodyData2);
			m_WumiBodyDatas.AddLast(node);
			m_CapturedBoardDic.Add(boardPos, node);
			onWumiDataChanged?.Invoke(EWumiDataChangeType.Captured, wumiOneTouchDrawBodyData2, value);
			return true;
		}
		if (previous != null && IsInNearBoardPos(wumiOneTouchDrawBodyData.boardPos, boardPos) && !m_CapturedBoardDic.ContainsKey(boardPos))
		{
			int2 boardPos3 = value.boardPos;
			value.boardPos = boardPos;
			m_CapturedBoardDic.Remove(boardPos3);
			m_CapturedBoardDic.Add(boardPos, last);
			onWumiDataChanged?.Invoke(EWumiDataChangeType.Moved, value, wumiOneTouchDrawBodyData);
			return true;
		}
		return false;
	}

	public void ResetWumiBody()
	{
		if (initialized)
		{
			ResetWumiBodyToInit();
			onWumiDataChanged?.Invoke(EWumiDataChangeType.Reset, null, null);
		}
	}

	public static bool IsInNearBoardPos(int2 cur, int2 other)
	{
		if (other.x < 0 || other.y < 0)
		{
			return false;
		}
		int2 int5 = math.abs(other - cur);
		if (int5.x != 1 || int5.y != 0)
		{
			if (int5.x == 0)
			{
				return int5.y == 1;
			}
			return false;
		}
		return true;
	}

	public bool TryGetBoardPosWithIndex(int index, out int2 boardPos)
	{
		boardPos = int2.zero;
		if (!initialized)
		{
			return false;
		}
		if (index < 0 || index >= totalBoardCount)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < boardHeight; i++)
		{
			for (int j = 0; j < boardWidth; j++)
			{
				int2 int5 = new int2(j, i);
				if (!m_HollowBoardParts.Contains(int5))
				{
					if (num == index)
					{
						boardPos = int5;
						return true;
					}
					num++;
				}
			}
		}
		return false;
	}

	public bool TryGetWumiBodyDataWithIndex(int index, out WumiOneTouchDrawBodyData targetData, out WumiOneTouchDrawBodyData previousData, out WumiOneTouchDrawBodyData nextData)
	{
		nextData = null;
		targetData = null;
		previousData = null;
		if (index < 0)
		{
			return false;
		}
		LinkedListNode<WumiOneTouchDrawBodyData> linkedListNode = m_WumiBodyDatas.Last;
		while (linkedListNode != null && linkedListNode.Value != null)
		{
			if (linkedListNode.Value.index == index)
			{
				nextData = linkedListNode.Next?.Value;
				targetData = linkedListNode.Value;
				previousData = linkedListNode.Previous?.Value;
				return true;
			}
			if (linkedListNode.Value.index < index)
			{
				break;
			}
			linkedListNode = linkedListNode.Previous;
		}
		return false;
	}

	private bool IsPosOnBoard(int2 pos)
	{
		if (!m_HollowBoardParts.Contains(pos) && pos.x >= 0 && pos.x < boardWidth && pos.y >= 0)
		{
			return pos.y < boardHeight;
		}
		return false;
	}

	private LinkedListNode<WumiOneTouchDrawBodyData> GetNode(WumiOneTouchDrawBodyData data)
	{
		if (data == null)
		{
			return null;
		}
		LinkedListNode<WumiOneTouchDrawBodyData> linkedListNode = null;
		if (!m_LinkedListNodePool.TryDequeue(ref linkedListNode))
		{
			linkedListNode = new LinkedListNode<WumiOneTouchDrawBodyData>(data);
		}
		else
		{
			linkedListNode.Value = data;
		}
		return linkedListNode;
	}

	private void ReleaseNode(LinkedListNode<WumiOneTouchDrawBodyData> node)
	{
		if (node != null)
		{
			if (node.Value != null)
			{
				ClassManager.Free(node.Value);
				node.Value = null;
			}
			m_LinkedListNodePool.Enqueue(node);
		}
	}

	private void ResetWumiBodyToInit()
	{
		LinkedListNode<WumiOneTouchDrawBodyData> linkedListNode = m_WumiBodyDatas.Last;
		if (linkedListNode == null)
		{
			m_CapturedBoardDic.Clear();
			return;
		}
		while (linkedListNode != null)
		{
			if (linkedListNode.Value == null)
			{
				linkedListNode = null;
				continue;
			}
			if (m_WumiBodyStartParts.Contains(linkedListNode.Value.boardPos))
			{
				linkedListNode = null;
				continue;
			}
			LinkedListNode<WumiOneTouchDrawBodyData> previous = linkedListNode.Previous;
			int2 boardPos = linkedListNode.Value.boardPos;
			m_WumiBodyDatas.Remove(linkedListNode);
			ReleaseNode(linkedListNode);
			m_CapturedBoardDic.Remove(boardPos);
			linkedListNode = previous;
		}
	}

	private void ResetInitData()
	{
		m_InitData = default;
		initialized = false;
		m_HollowBoardParts.Clear();
		m_WumiBodyStartParts.Clear();
		ResetAllWumiBody();
	}

	private void ResetAllWumiBody()
	{
		while (m_WumiBodyDatas.Last != null)
		{
			LinkedListNode<WumiOneTouchDrawBodyData> last = m_WumiBodyDatas.Last;
			ReleaseNode(last);
			m_WumiBodyDatas.RemoveLast();
		}
		m_CapturedBoardDic.Clear();
	}

	private void ResetAll()
	{
		ResetInitData();
		onWumiDataChanged = null;
		m_LinkedListNodePool.Clear();
	}
}
