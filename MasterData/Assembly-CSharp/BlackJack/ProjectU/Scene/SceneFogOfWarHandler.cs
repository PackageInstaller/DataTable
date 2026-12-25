using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class SceneFogOfWarHandler
{
	private FogOfWarPass m_fogOfWarPass;

	private int m_width;

	private int m_height;

	private bool m_dirty;

	private bool m_immediately;

	private readonly List<Vector3> m_visibleGrid = new List<Vector3>();

	private readonly List<FogGrid> m_showingFogGrids = new List<FogGrid>();

	private readonly List<FogGrid> m_tempShowingFogGrids = new List<FogGrid>();

	private readonly List<FogGrid> m_hidingFogGrids = new List<FogGrid>();

	private readonly List<FogGrid> m_tempHidingFogGrids = new List<FogGrid>();

	private readonly List<Grid2D> m_historyHideFogGrid = new List<Grid2D>();

	public FogOfWarPass FogOfWarPass => m_fogOfWarPass;

	public void Initialize(FogOfWarPass p1, Camera p2, int p3, int p4)
	{
		if (p1 != null)
		{
			m_width = p3;
			m_height = p4;
			CinemachineCore.CameraUpdatedEvent.RemoveListener(CameraUpdatedCallback);
			CinemachineCore.CameraUpdatedEvent.AddListener(CameraUpdatedCallback);
			m_fogOfWarPass = p1;
			m_fogOfWarPass.SetMainCamera(p2 ?? Camera.main);
			m_fogOfWarPass.SetCheckboardInfo(0f, 0f, 1f);
			m_fogOfWarPass.OffsetCoordFactorInSample = 1f;
			m_fogOfWarPass.SetCheckboardSize(p3, p4);
			m_fogOfWarPass.Init();
		}
	}

	public void UnInitialize()
	{
		m_fogOfWarPass = null;
		CinemachineCore.CameraUpdatedEvent.RemoveListener(CameraUpdatedCallback);
	}

	public void Tick()
	{
		DrawFogProcess();
	}

	public void UpdateFogOfWar(List<BattleGrid> p1, bool p2 = false)
	{
		List<Grid2D> p3 = Convert2Grid2D(p1);
		UpdateFogOfWarInternal(p3, Grid2D.Zero, p2);
	}

	public void UpdateFogOfWarWithGrid2D(List<Grid2D> p1, bool p2 = false)
	{
		List<Grid2D> p3 = RemoveRepeatGrid(p1);
		UpdateFogOfWarInternal(p3, Grid2D.Zero, p2);
	}

	public void ShowOrHideFogOfWar(bool p1)
	{
		if (m_fogOfWarPass != null)
		{
			m_fogOfWarPass.enabled = p1;
			m_fogOfWarPass.EnableFogOfWar = p1;
		}
	}

	public static List<Grid2D> RemoveRepeatGrid(List<Grid2D> p1)
	{
		HashSet<Grid2D> hashSet = new HashSet<Grid2D>();
		if (p1 != null && p1.Count > 0)
		{
			foreach (Grid2D item in p1)
			{
				hashSet.Add(item);
			}
		}
		return hashSet.ToList();
	}

	public static List<Grid2D> Convert2Grid2D(List<BattleGrid> p1)
	{
		List<Grid2D> list = new List<Grid2D>();
		if (p1 != null && p1.Count > 0)
		{
			foreach (BattleGrid item in p1)
			{
				if (!list.Contains(item._0024DH()))
				{
					list.Add(item._0024DH());
				}
			}
		}
		return list;
	}

	public List<Grid2D> GetVisualFieldGridList()
	{
		return new List<Grid2D>(m_historyHideFogGrid);
	}

	private void CameraUpdatedCallback(CinemachineBrain p1)
	{
		if (m_fogOfWarPass != null)
		{
			m_fogOfWarPass.DrawFogOfWar();
		}
	}

	private void UpdateFogOfWarInternal(List<Grid2D> p1, Grid2D p2, bool p3 = false)
	{
		if (m_fogOfWarPass == null)
		{
			return;
		}
		FilterGridValidRange(ref p1);
		m_tempHidingFogGrids.Clear();
		m_tempShowingFogGrids.Clear();
		foreach (Grid2D item in p1)
		{
			if (m_historyHideFogGrid.Contains(item))
			{
				m_historyHideFogGrid.Remove(item);
				m_tempHidingFogGrids.Add(FogGrid.CreateHideFogGrid(item.m_x, item.m_y, 0f));
			}
			else
			{
				float delayTime = GetDelayTime(p2, item);
				m_tempHidingFogGrids.Add(FogGrid.CreateShowFogGrid(item.m_x, item.m_y, delayTime));
			}
		}
		float num = 0f;
		foreach (Grid2D item2 in m_historyHideFogGrid)
		{
			float delayTime2 = GetDelayTime(p2, item2);
			num = Mathf.Max(num, delayTime2);
			m_tempShowingFogGrids.Add(FogGrid.CreateHideFogGrid(item2.m_x, item2.m_y, delayTime2));
		}
		for (int i = 0; i < m_tempShowingFogGrids.Count; i++)
		{
			FogGrid value = m_tempShowingFogGrids.get_Item(i);
			value.ReverseDelayTime(num);
			m_tempShowingFogGrids.set_Item(i, value);
		}
		m_historyHideFogGrid.Clear();
		m_historyHideFogGrid.AddRange(p1);
		if (m_tempHidingFogGrids.Count <= 0 && m_tempShowingFogGrids.Count <= 0)
		{
			return;
		}
		if (m_dirty)
		{
			foreach (FogGrid showFogGrid in m_tempShowingFogGrids)
			{
				int num2 = m_hidingFogGrids.FindIndex((FogGrid fogGrid) => fogGrid.Equals(showFogGrid));
				if (num2 != -1)
				{
					m_showingFogGrids.Add(m_hidingFogGrids.get_Item(num2));
					m_hidingFogGrids.RemoveAt(num2);
				}
				else if (m_showingFogGrids.FindIndex((FogGrid fogGrid) => fogGrid.Equals(showFogGrid)) == -1)
				{
					m_showingFogGrids.Add(showFogGrid);
				}
			}
			foreach (FogGrid hideFogGrid in m_tempHidingFogGrids)
			{
				int num3 = m_showingFogGrids.FindIndex((FogGrid fogGrid) => fogGrid.Equals(hideFogGrid));
				if (num3 != -1)
				{
					m_hidingFogGrids.Add(m_showingFogGrids.get_Item(num3));
					m_showingFogGrids.RemoveAt(num3);
				}
				else if (m_hidingFogGrids.FindIndex((FogGrid fogGrid) => fogGrid.Equals(hideFogGrid)) == -1)
				{
					m_hidingFogGrids.Add(hideFogGrid);
				}
			}
		}
		else
		{
			m_hidingFogGrids.Clear();
			m_hidingFogGrids.AddRange(m_tempHidingFogGrids);
			m_showingFogGrids.Clear();
			m_showingFogGrids.AddRange(m_tempShowingFogGrids);
		}
		m_dirty = true;
		m_immediately = p3;
	}

	private void FilterGridValidRange(ref List<Grid2D> p1)
	{
		if (p1 == null || p1.Count <= 0)
		{
			return;
		}
		int num = 0;
		while (num < p1.Count)
		{
			if (p1.get_Item(num).m_x >= m_width || p1.get_Item(num).m_y >= m_height)
			{
				p1.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	private float GetDelayTime(Grid2D p1, Grid2D p2)
	{
		float result = 0f;
		if (Grid2D._0024HFb(p1, Grid2D.Zero))
		{
			result = Mathf.Sqrt(Mathf.Pow(p1.m_x - p2.m_x, 2f) + Mathf.Pow(p1.m_y - p2.m_y, 2f)) * 0.2f;
		}
		return result;
	}

	private void DrawFogProcess()
	{
		if (m_fogOfWarPass == null || !m_dirty)
		{
			return;
		}
		m_visibleGrid.Clear();
		bool flag = false;
		for (int i = 0; i < m_showingFogGrids.Count; i++)
		{
			FogGrid value = m_showingFogGrids.get_Item(i);
			value.TickValue(m_immediately ? (-1f) : (-0.02f));
			m_visibleGrid.Add(value.ToVector3());
			if (!flag && value.m_value > 1E-05f)
			{
				flag = true;
			}
			m_showingFogGrids.set_Item(i, value);
		}
		for (int j = 0; j < m_hidingFogGrids.Count; j++)
		{
			FogGrid value2 = m_hidingFogGrids.get_Item(j);
			value2.TickValue(m_immediately ? 1f : 0.02f);
			m_visibleGrid.Add(value2.ToVector3());
			if (!flag && value2.m_value < 1f)
			{
				flag = true;
			}
			m_hidingFogGrids.set_Item(j, value2);
		}
		m_dirty = flag;
		m_fogOfWarPass.FillBufferElements(m_visibleGrid);
	}
}
