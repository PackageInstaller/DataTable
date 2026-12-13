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

		public LayerGroupInfo(int _1)
		{
			Id = _1;
		}

		public bool HasWayPoint(int _1)
		{
			return m_wayPointIndexList.Contains(_1);
		}

		public bool IsGroupWayPoint(int _1)
		{
			if (m_parentWayPointIndexList.Contains(_1))
			{
				return true;
			}
			return false;
		}

		public void AddWayPoint(int _1, int _1)
		{
			if (!m_wayPointIndexList.Contains(_1))
			{
				m_wayPointIndexList.Add(_1);
			}
			m_parentWayPointIndexList.Add(_1);
		}

		public float GetWayPointPos(int _1)
		{
			if (!m_wayPointIndexList.Contains(_1))
			{
				return -1f;
			}
			int num = m_wayPointIndexList.IndexOf(_1);
			return GroupPosX + GroupLength / (float)m_wayPointIndexList.Count * ((float)num + 0.5f);
		}
	}

	private int m_level;

	private GameObjectPool<XiYouRogueWayPointItemUIController> m_wayPointItemPool = new GameObjectPool<XiYouRogueWayPointItemUIController>();

	private List<XiYouRogueWayPointItemUIController> m_wayPointItemList = new List<XiYouRogueWayPointItemUIController>();

	public int Level => m_level;

	private float LayerLength => 1340f;

	public event Action<int, int, GameObject> EventOnWayPointClick;

	public void Init(GameObject _1)
	{
		m_wayPointItemPool.Setup(_1, gameObject);
	}

	public void CreateLayer(List<int> _1, List<int> _1, int _1, XiYouRogueMapParam _1)
	{
		m_level = _1;
		List<LayerGroupInfo> list = new List<LayerGroupInfo>();
		if (_1.Count > 0)
		{
			foreach (int item in _1)
			{
				bool flag = false;
				int num = item >> 16;
				int num2 = item & 0xFFFF;
				foreach (LayerGroupInfo item2 in list)
				{
					if (item2.HasWayPoint(num2))
					{
						flag = true;
						item2.AddWayPoint(num2, num);
						break;
					}
					if (item2.IsGroupWayPoint(num))
					{
						flag = true;
						item2.AddWayPoint(num2, num);
						break;
					}
				}
				if (!flag)
				{
					LayerGroupInfo layerGroupInfo = new LayerGroupInfo(list.Count);
					layerGroupInfo.AddWayPoint(num2, num);
					list.Add(layerGroupInfo);
				}
			}
		}
		else
		{
			for (int i = 0; i < _1.Count; i++)
			{
				LayerGroupInfo layerGroupInfo2 = new LayerGroupInfo(i);
				layerGroupInfo2.AddWayPoint(i, -1);
				list.Add(layerGroupInfo2);
			}
		}
		float num3 = 0f;
		foreach (LayerGroupInfo item3 in list)
		{
			item3.GroupLengthRatio = XiYouRogueUIUtil.GetWayPointGroupRatio(list.Count, _1.Count, item3.WayPointCount, _1.WayPointGroupLengthRatio);
			num3 += item3.GroupLengthRatio;
		}
		float num4 = 0f;
		foreach (LayerGroupInfo item4 in list)
		{
			item4.GroupLength = item4.GroupLengthRatio / num3 * LayerLength;
			item4.GroupPosX = num4;
			num4 += item4.GroupLength;
		}
		m_wayPointItemPool.Deactive();
		m_wayPointItemList.Clear();
		for (int j = 0; j < _1.Count; j++)
		{
			int num5 = _1.get_Item(j);
			XiYouRogueWayPointItemUIController xiYouRogueWayPointItemUIController = m_wayPointItemPool.Allocate(out var _2);
			if (_2)
			{
				xiYouRogueWayPointItemUIController.Init();
				xiYouRogueWayPointItemUIController.EventOnButtonClick += OnWayPointItemClick;
			}
			xiYouRogueWayPointItemUIController.UpdateItem(num5, m_level, j);
			float num6 = -1f;
			foreach (LayerGroupInfo item5 in list)
			{
				num6 = item5.GetWayPointPos(j);
				if (num6 > 0f)
				{
					break;
				}
			}
			xiYouRogueWayPointItemUIController.UpdatePos(num6);
			m_wayPointItemList.Add(xiYouRogueWayPointItemUIController);
		}
	}

	public void UpdateLayer(XiyouGameInfo _1, List<int> _1)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < _1.SelectedWayPointIdxList.Count; i++)
		{
			list.Add(_1.SelectedWayPointIdxList.get_Item(i) + i * 100);
		}
		for (int j = 0; j < m_wayPointItemList.Count; j++)
		{
			int item = m_level * 100 + j;
			m_wayPointItemList.get_Item(j).RefreshItem(_1.Level, _1.CurWayPoint != null && _1.SelectedWayPointIdxList.Count > 0, list.Contains(item), _1.Contains(item));
		}
	}

	public Vector2 GetWayPointPos(int _1)
	{
		if (m_wayPointItemList.Count > _1)
		{
			Vector2 anchoredPosition = m_wayPointItemList.get_Item(_1).GetComponent<RectTransform>().anchoredPosition;
			return gameObject.GetComponent<RectTransform>().anchoredPosition + anchoredPosition;
		}
		return Vector2.down;
	}

	private void OnWayPointItemClick(int _1, int _1, GameObject _1)
	{
		if (EventOnWayPointClick != null)
		{
			EventOnWayPointClick(_1, _1, _1);
		}
	}
}
