using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack;

public class BorderLine : MonoBehaviour
{
	public GameObject m_Wall;

	public GameObject m_Corner;

	public Transform m_wallRoot;

	public Transform m_cornerRoot;

	private readonly Dictionary<int, byte> m_crossPoint = new Dictionary<int, byte>();

	private Dictionary<int, List<ProtoTypeInfo>> m_MaskTable = new Dictionary<int, List<ProtoTypeInfo>>();

	private int MAXLINE = 100;

	public Transform m_pool;

	private readonly HashSet<int> m_dirtySet = new HashSet<int>();

	private readonly Dictionary<int, List<GameObject>> m_crossPointWalls = new Dictionary<int, List<GameObject>>();

	private readonly Dictionary<int, List<GameObject>> m_crossPointCorners = new Dictionary<int, List<GameObject>>();

	private readonly Stack<GameObject> m_wallPool = new Stack<GameObject>();

	private readonly Stack<GameObject> m_cornerPool = new Stack<GameObject>();

	public static Vector3 s_vec = Vector3.zero;

	private void Start()
	{
		InitMaskTable();
	}

	public void ShowBorderLine(Dictionary<Grid2D, BattleGrid> p1)
	{
		foreach (KeyValuePair<Grid2D, BattleGrid> item in p1)
		{
			CalcData(item.Key.m_x, item.Key.m_y, p3: true);
		}
		foreach (int item2 in m_dirtySet)
		{
			int p2 = Mathf.FloorToInt((float)item2 / (float)MAXLINE);
			int p3 = item2 % MAXLINE;
			UpdateDisplay(item2, p2, p3, (byte)(m_crossPoint.ContainsKey(item2) ? m_crossPoint.get_Item(item2) : 0));
		}
		m_dirtySet.Clear();
	}

	private void ShowBorderLine()
	{
		int[][] array = new int[6][]
		{
			new int[2],
			new int[2] { 1, 0 },
			new int[2] { 1, 1 },
			new int[2] { 2, 2 },
			new int[2] { 2, 0 },
			new int[2] { 3, 0 }
		};
		for (int i = 0; i < array.Length; i++)
		{
			CalcData(array[i][0], array[i][1], p3: true);
		}
		foreach (int item in m_dirtySet)
		{
			int p = Mathf.FloorToInt((float)item / (float)MAXLINE);
			int p2 = item % MAXLINE;
			UpdateDisplay(item, p, p2, (byte)(m_crossPoint.ContainsKey(item) ? m_crossPoint.get_Item(item) : 0));
		}
		m_dirtySet.Clear();
		Invoke("hideborder", 5f);
	}

	private void hideborder()
	{
		int[][] array = new int[3][]
		{
			new int[2] { 1, 1 },
			new int[2] { 0, 1 },
			new int[2] { 3, 3 }
		};
		CalcData(array[0][0], array[0][1], p3: false);
		CalcData(array[1][0], array[1][1], p3: true);
		CalcData(array[2][0], array[2][1], p3: true);
		foreach (int item in m_dirtySet)
		{
			int p = Mathf.FloorToInt((float)item / (float)MAXLINE);
			int p2 = item % MAXLINE;
			UpdateDisplay(item, p, p2, (byte)(m_crossPoint.ContainsKey(item) ? m_crossPoint.get_Item(item) : 0));
		}
		m_dirtySet.Clear();
	}

	private int GetCrossPointIndex(int p1, int p2)
	{
		return p1 * MAXLINE + p2;
	}

	private void CalcData(int p1, int p2, bool p3)
	{
		SetData(p1, p2, 2, p3);
		SetData(p1 + 1, p2, 3, p3);
		SetData(p1 + 1, p2 + 1, 0, p3);
		SetData(p1, p2 + 1, 1, p3);
	}

	private void SetData(int p1, int p2, int p3, bool p4)
	{
		int crossPointIndex = GetCrossPointIndex(p1, p2);
		if (!m_crossPoint.ContainsKey(crossPointIndex))
		{
			m_crossPoint.set_Item(crossPointIndex, (byte)((!p4) ? 15 : 0));
		}
		if (p4)
		{
			m_crossPoint.get_Item(crossPointIndex) |= (byte)(1 << p3);
		}
		else
		{
			m_crossPoint.get_Item(crossPointIndex) &= (byte)(~(1 << p3));
		}
		if (m_crossPoint.get_Item(crossPointIndex) == 15 || m_crossPoint.get_Item(crossPointIndex) == 0)
		{
			m_crossPoint.Remove(crossPointIndex);
		}
		if (!m_dirtySet.Contains(crossPointIndex))
		{
			m_dirtySet.Add(crossPointIndex);
		}
	}

	private void UpdateDisplay(int p1, int p2, int p3, byte p4)
	{
		UpdateTransInfoAndCache(p1);
		s_vec.x = p2;
		s_vec.z = p3;
		if (!m_crossPoint.ContainsKey(p1))
		{
			return;
		}
		foreach (ProtoTypeInfo item in m_MaskTable.get_Item((int)p4))
		{
			GameObject res = GetRes(item.m_protoType);
			RecordRes(item.m_protoType, p1, res);
			Transform parent = ((item.m_protoType == ProtoType.PT_Wall) ? m_wallRoot : m_cornerRoot);
			res.transform.SetParent(parent);
			res.transform.localPosition += s_vec + item.m_PosOffset;
			res.transform.localEulerAngles += item.m_Rotation;
		}
	}

	private void InitMaskTable()
	{
		m_MaskTable.Clear();
		Vector3 p = new Vector3(-1f, 0f, 0f);
		Vector3 p2 = new Vector3(0f, 0f, -1f);
		Vector3 p3 = new Vector3(-1f, 0f, -1f);
		Vector3 p4 = new Vector3(0f, 90f, 0f);
		Vector3 p5 = new Vector3(0f, 180f, 0f);
		Vector3 p6 = new Vector3(0f, 270f, 0f);
		ProtoTypeInfo item = new ProtoTypeInfo(ProtoType.PT_Corner, Vector3.zero, Vector3.zero);
		List<ProtoTypeInfo> list = new List<ProtoTypeInfo> { item };
		Dictionary<int, List<ProtoTypeInfo>> maskTable = m_MaskTable;
		List<ProtoTypeInfo> value;
		m_MaskTable.set_Item(11, value = list);
		maskTable.set_Item(4, value);
		ProtoTypeInfo item2 = new ProtoTypeInfo(ProtoType.PT_Corner, p6, p);
		List<ProtoTypeInfo> list2 = new List<ProtoTypeInfo> { item2 };
		Dictionary<int, List<ProtoTypeInfo>> maskTable2 = m_MaskTable;
		m_MaskTable.set_Item(7, value = list2);
		maskTable2.set_Item(8, value);
		ProtoTypeInfo item3 = new ProtoTypeInfo(ProtoType.PT_Corner, p5, p3);
		List<ProtoTypeInfo> list3 = new List<ProtoTypeInfo> { item3 };
		Dictionary<int, List<ProtoTypeInfo>> maskTable3 = m_MaskTable;
		m_MaskTable.set_Item(14, value = list3);
		maskTable3.set_Item(1, value);
		ProtoTypeInfo item4 = new ProtoTypeInfo(ProtoType.PT_Corner, p4, p2);
		List<ProtoTypeInfo> list4 = new List<ProtoTypeInfo> { item4 };
		Dictionary<int, List<ProtoTypeInfo>> maskTable4 = m_MaskTable;
		m_MaskTable.set_Item(13, value = list4);
		maskTable4.set_Item(2, value);
		ProtoTypeInfo item5 = new ProtoTypeInfo(ProtoType.PT_Corner, Vector3.zero, Vector3.zero);
		ProtoTypeInfo item6 = new ProtoTypeInfo(ProtoType.PT_Corner, p5, p3);
		List<ProtoTypeInfo> value2 = new List<ProtoTypeInfo> { item5, item6 };
		m_MaskTable.set_Item(10, value2);
		ProtoTypeInfo item7 = new ProtoTypeInfo(ProtoType.PT_Corner, p6, p);
		ProtoTypeInfo item8 = new ProtoTypeInfo(ProtoType.PT_Corner, p4, p2);
		List<ProtoTypeInfo> value3 = new List<ProtoTypeInfo> { item7, item8 };
		m_MaskTable.set_Item(5, value3);
		ProtoTypeInfo item9 = new ProtoTypeInfo(ProtoType.PT_Wall, p4, p2);
		List<ProtoTypeInfo> list5 = new List<ProtoTypeInfo> { item9 };
		Dictionary<int, List<ProtoTypeInfo>> maskTable5 = m_MaskTable;
		m_MaskTable.set_Item(12, value = list5);
		maskTable5.set_Item(3, value);
		ProtoTypeInfo item10 = new ProtoTypeInfo(ProtoType.PT_Wall, Vector3.zero, Vector3.zero);
		List<ProtoTypeInfo> list6 = new List<ProtoTypeInfo> { item10 };
		Dictionary<int, List<ProtoTypeInfo>> maskTable6 = m_MaskTable;
		m_MaskTable.set_Item(9, value = list6);
		maskTable6.set_Item(6, value);
	}

	private GameObject GetRes(ProtoType p1)
	{
		if (p1 == ProtoType.PT_Wall)
		{
			if (m_wallPool.Count > 0)
			{
				return m_wallPool.Pop();
			}
			return Object.Instantiate(m_Wall);
		}
		if (m_cornerPool.Count > 0)
		{
			return m_cornerPool.Pop();
		}
		return Object.Instantiate(m_Corner);
	}

	private void RecordRes(ProtoType p1, int p2, GameObject p3)
	{
		Dictionary<int, List<GameObject>> dictionary = ((p1 == ProtoType.PT_Wall) ? m_crossPointWalls : m_crossPointCorners);
		if (!dictionary.ContainsKey(p2))
		{
			dictionary.set_Item(p2, new List<GameObject>());
		}
		dictionary.get_Item(p2).Add(p3);
	}

	private void InitTransform(GameObject p1, GameObject p2)
	{
	}

	private void UpdateTransInfoAndCache(int p1)
	{
		if (m_crossPointWalls.ContainsKey(p1))
		{
			for (int num = m_crossPointWalls.get_Item(p1).Count - 1; num >= 0; num--)
			{
				GameObject gameObject = m_crossPointWalls.get_Item(p1).get_Item(num);
				gameObject.transform.localPosition = m_Wall.transform.localPosition;
				gameObject.transform.localEulerAngles = m_Wall.transform.localEulerAngles;
				gameObject.transform.SetParent(m_pool);
				m_wallPool.Push(m_crossPointWalls.get_Item(p1).get_Item(num));
				m_crossPointWalls.get_Item(p1).RemoveAt(num);
			}
		}
		if (m_crossPointCorners.ContainsKey(p1))
		{
			for (int num2 = m_crossPointCorners.get_Item(p1).Count - 1; num2 >= 0; num2--)
			{
				GameObject gameObject2 = m_crossPointCorners.get_Item(p1).get_Item(num2);
				gameObject2.transform.localPosition = m_Corner.transform.localPosition;
				gameObject2.transform.localEulerAngles = m_Corner.transform.localEulerAngles;
				gameObject2.transform.SetParent(m_pool);
				m_cornerPool.Push(m_crossPointCorners.get_Item(p1).get_Item(num2));
				m_crossPointCorners.get_Item(p1).RemoveAt(num2);
			}
		}
	}
}
