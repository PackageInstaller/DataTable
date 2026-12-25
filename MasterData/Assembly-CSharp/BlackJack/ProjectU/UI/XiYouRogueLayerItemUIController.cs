using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueLayerItemUIController : UIControllerBase
{
	private class LayerGroupInfo
	{
		private HashSet<int> m_parentWayPointIndexList = new HashSet<int>();

		private List<int> m_wayPointIndexList = new List<int>();

		public int Id { get; private set; }

		public int WayPointCount => m_wayPointIndexList.Count;

		public float GroupLengthRatio { get; set; }

		public float GroupLength { get; set; }

		public float GroupPosX { get; set; }

		public LayerGroupInfo(int p1)
		{
			Id = p1;
		}

		public bool HasWayPoint(int p1)
		{
			return m_wayPointIndexList.Contains(p1);
		}

		public bool IsGroupWayPoint(int p1)
		{
			if (m_parentWayPointIndexList.Contains(p1))
			{
				return true;
			}
			return false;
		}

		public void AddWayPoint(int p1, int p2)
		{
			if (!m_wayPointIndexList.Contains(p1))
			{
				m_wayPointIndexList.Add(p1);
			}
			m_parentWayPointIndexList.Add(p2);
		}

		public float GetWayPointPos(int p1)
		{
			if (!m_wayPointIndexList.Contains(p1))
			{
				return -1f;
			}
			int num = m_wayPointIndexList.IndexOf(p1);
			return GroupPosX + GroupLength / (float)m_wayPointIndexList.Count * ((float)num + 0.5f);
		}
	}

	private int m_level;

	private GameObjectPool<XiYouRogueWayPointItemUIController> m_wayPointItemPool = new GameObjectPool<XiYouRogueWayPointItemUIController>();

	private List<XiYouRogueWayPointItemUIController> m_wayPointItemList = new List<XiYouRogueWayPointItemUIController>();

	public int Level => m_level;

	private float LayerLength => 1340f;

	public event Action<int, int, GameObject> EventOnWayPointClick;

	public void Init(GameObject p1)
	{
		m_wayPointItemPool.Setup(p1, gameObject);
	}

	public void CreateLayer(List<int> p1, List<int> p2, int p3, XiYouRogueMapParam p4)
	{
		m_level = p3;
		List<LayerGroupInfo> list = new List<LayerGroupInfo>();
		if (p2.Count > 0)
		{
			foreach (int item in p2)
			{
				bool flag = false;
				int num = item >> 16;
				int p5 = item & 0xFFFF;
				foreach (LayerGroupInfo item2 in list)
				{
					if (item2.HasWayPoint(p5))
					{
						flag = true;
						item2.AddWayPoint(p5, num);
						break;
					}
					if (item2.IsGroupWayPoint(num))
					{
						flag = true;
						item2.AddWayPoint(p5, num);
						break;
					}
				}
				if (!flag)
				{
					LayerGroupInfo layerGroupInfo = new LayerGroupInfo(list.Count);
					layerGroupInfo.AddWayPoint(p5, num);
					list.Add(layerGroupInfo);
				}
			}
		}
		else
		{
			for (int i = 0; i < p1.Count; i++)
			{
				LayerGroupInfo layerGroupInfo2 = new LayerGroupInfo(i);
				layerGroupInfo2.AddWayPoint(i, -1);
				list.Add(layerGroupInfo2);
			}
		}
		float num2 = 0f;
		foreach (LayerGroupInfo item3 in list)
		{
			item3.GroupLengthRatio = XiYouRogueUIUtil.GetWayPointGroupRatio(list.Count, p1.Count, item3.WayPointCount, p4.WayPointGroupLengthRatio);
			num2 += item3.GroupLengthRatio;
		}
		float num3 = 0f;
		foreach (LayerGroupInfo item4 in list)
		{
			item4.GroupLength = item4.GroupLengthRatio / num2 * LayerLength;
			item4.GroupPosX = num3;
			num3 += item4.GroupLength;
		}
		m_wayPointItemPool.Deactive();
		m_wayPointItemList.Clear();
		for (int j = 0; j < p1.Count; j++)
		{
			int p6 = p1.get_Item(j);
			XiYouRogueWayPointItemUIController xiYouRogueWayPointItemUIController = m_wayPointItemPool.Allocate(out var p7);
			if (p7)
			{
				xiYouRogueWayPointItemUIController.Init();
				xiYouRogueWayPointItemUIController.EventOnButtonClick += OnWayPointItemClick;
			}
			xiYouRogueWayPointItemUIController.UpdateItem(p6, m_level, j);
			float num4 = -1f;
			foreach (LayerGroupInfo item5 in list)
			{
				num4 = item5.GetWayPointPos(j);
				if (num4 > 0f)
				{
					break;
				}
			}
			xiYouRogueWayPointItemUIController.UpdatePos(num4);
			m_wayPointItemList.Add(xiYouRogueWayPointItemUIController);
		}
	}

	public void UpdateLayer(XiyouGameInfo p1, List<int> p2)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < p1.SelectedWayPointIdxList.Count; i++)
		{
			list.Add(p1.SelectedWayPointIdxList.get_Item(i) + i * 100);
		}
		for (int j = 0; j < m_wayPointItemList.Count; j++)
		{
			int item = m_level * 100 + j;
			m_wayPointItemList.get_Item(j).RefreshItem(p1.Level, p1.CurWayPoint != null && p1.SelectedWayPointIdxList.Count > 0, list.Contains(item), p2.Contains(item));
		}
	}

	public Vector2 GetWayPointPos(int p1)
	{
		if (m_wayPointItemList.Count > p1)
		{
			Vector2 anchoredPosition = m_wayPointItemList.get_Item(p1).GetComponent<RectTransform>().anchoredPosition;
			return gameObject.GetComponent<RectTransform>().anchoredPosition + anchoredPosition;
		}
		return Vector2.down;
	}

	private void OnWayPointItemClick(int p1, int p2, GameObject p3)
	{
		if (EventOnWayPointClick != null)
		{
			EventOnWayPointClick(p1, p2, p3);
		}
	}
}
