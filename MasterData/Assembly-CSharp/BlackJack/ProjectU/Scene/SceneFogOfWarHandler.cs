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

	public void Initialize(FogOfWarPass _1, Camera _1, int _1, int _1)
	{
		if (_1 != null)
		{
			m_width = _1;
			m_height = _1;
			CinemachineCore.CameraUpdatedEvent.RemoveListener(CameraUpdatedCallback);
			CinemachineCore.CameraUpdatedEvent.AddListener(CameraUpdatedCallback);
			m_fogOfWarPass = _1;
			m_fogOfWarPass.SetMainCamera(_1 ?? Camera.main);
			m_fogOfWarPass.SetCheckboardInfo(0f, 0f, 1f);
			m_fogOfWarPass.OffsetCoordFactorInSample = 1f;
			m_fogOfWarPass.SetCheckboardSize(_1, _1);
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

	public void UpdateFogOfWar(List<BattleGrid> _1, bool _1 = false)
	{
		List<Grid2D> list = Convert2Grid2D(_1);
		UpdateFogOfWarInternal(list, Grid2D.Zero, _1);
	}

	public void UpdateFogOfWarWithGrid2D(List<Grid2D> _1, bool _1 = false)
	{
		List<Grid2D> list = RemoveRepeatGrid(_1);
		UpdateFogOfWarInternal(list, Grid2D.Zero, _1);
	}

	public void ShowOrHideFogOfWar(bool _1)
	{
		if (m_fogOfWarPass != null)
		{
			m_fogOfWarPass.enabled = _1;
			m_fogOfWarPass.EnableFogOfWar = _1;
		}
	}

	public static List<Grid2D> RemoveRepeatGrid(List<Grid2D> _1)
	{
		HashSet<Grid2D> hashSet = new HashSet<Grid2D>();
		if (_1 != null && _1.Count > 0)
		{
			foreach (Grid2D item in _1)
			{
				hashSet.Add(item);
			}
		}
		return hashSet.ToList();
	}

	public static List<Grid2D> Convert2Grid2D(List<BattleGrid> _1)
	{
		List<Grid2D> list = new List<Grid2D>();
		if (_1 != null && _1.Count > 0)
		{
			foreach (BattleGrid item in _1)
			{
				if (!list.Contains(item._0024dH()))
				{
					list.Add(item._0024dH());
				}
			}
		}
		return list;
	}

	public List<Grid2D> GetVisualFieldGridList()
	{
		return new List<Grid2D>(m_historyHideFogGrid);
	}

	private void CameraUpdatedCallback(CinemachineBrain _1)
	{
		if (m_fogOfWarPass != null)
		{
			m_fogOfWarPass.DrawFogOfWar();
		}
	}

	private void UpdateFogOfWarInternal(List<Grid2D> _1, Grid2D _1, bool _1 = false)
	{
		if (m_fogOfWarPass == null)
		{
			return;
		}
		FilterGridValidRange(ref _1);
		m_tempHidingFogGrids.Clear();
		m_tempShowingFogGrids.Clear();
		foreach (Grid2D item in _1)
		{
			if (m_historyHideFogGrid.Contains(item))
			{
				m_historyHideFogGrid.Remove(item);
				m_tempHidingFogGrids.Add(FogGrid.CreateHideFogGrid(item.m_x, item.m_y, 0f));
			}
			else
			{
				float delayTime = GetDelayTime(_1, item);
				m_tempHidingFogGrids.Add(FogGrid.CreateShowFogGrid(item.m_x, item.m_y, delayTime));
			}
		}
		float num = 0f;
		foreach (Grid2D item2 in m_historyHideFogGrid)
		{
			float delayTime2 = GetDelayTime(_1, item2);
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
		m_historyHideFogGrid.AddRange(_1);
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
		m_immediately = _1;
	}

	private void FilterGridValidRange(ref List<Grid2D> _1)
	{
		if (_1 == null || _1.Count <= 0)
		{
			return;
		}
		int num = 0;
		while (num < _1.Count)
		{
			if (_1.get_Item(num).m_x >= m_width || _1.get_Item(num).m_y >= m_height)
			{
				_1.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	private float GetDelayTime(Grid2D _1, Grid2D _1)
	{
		float result = 0f;
		if (Grid2D._0024afb(_1, Grid2D.Zero))
		{
			result = Mathf.Sqrt(Mathf.Pow(_1.m_x - _1.m_x, 2f) + Mathf.Pow(_1.m_y - _1.m_y, 2f)) * 0.2f;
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
