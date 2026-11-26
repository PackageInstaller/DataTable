using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

public class ChiyoDebugView : ChiyoPerformanceView
{
	public const int BAFFLE_LINE_SEGMENT_COUNT = 10;

	private static readonly Color[] m_WaveColors = new Color[4]
	{
		Color.green,
		Color.yellow,
		Color.white,
		Color.blue
	};

	private ChiyoPerformanceController m_Controller;

	private GameObject m_BallGo;

	private Dictionary<int, LineRenderer> m_CurWaveLines;

	private Dictionary<int, LineRenderer> m_NextWaveLines;

	private List<LineRenderer> m_LineCaches;

	private Dictionary<Color, Material> m_LineRendererMaterials;

	private int m_WaveColorIndex;

	public override EChiyoPerformanceViewType viewType => EChiyoPerformanceViewType.Debug;

	public override ChiyoPerformanceController controller { get; }

	public override void Init(ChiyoViewInitData data, ChiyoPerformanceController controller)
	{
		m_Controller = controller;
		m_CurWaveLines = CollectionPool<Dictionary<int, LineRenderer>, KeyValuePair<int, LineRenderer>>.Get();
		m_NextWaveLines = CollectionPool<Dictionary<int, LineRenderer>, KeyValuePair<int, LineRenderer>>.Get();
		m_LineCaches = CollectionPool<List<LineRenderer>, LineRenderer>.Get();
		m_LineRendererMaterials = CollectionPool<Dictionary<Color, Material>, KeyValuePair<Color, Material>>.Get();
		if ((object)m_BallGo == null)
		{
			m_BallGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		}
		m_WaveColorIndex = 0;
		Show(isShow: false);
	}

	public override void OnReset()
	{
		m_Controller = null;
		if ((bool)m_BallGo)
		{
			Object.Destroy(m_BallGo);
			m_BallGo = null;
		}
		if (m_CurWaveLines != null)
		{
			foreach (KeyValuePair<int, LineRenderer> curWaveLine in m_CurWaveLines)
			{
				Object.Destroy(curWaveLine.Value.gameObject);
			}
			m_CurWaveLines.Clear();
			CollectionPool<Dictionary<int, LineRenderer>, KeyValuePair<int, LineRenderer>>.Release(m_CurWaveLines);
			m_CurWaveLines = null;
		}
		if (m_NextWaveLines != null)
		{
			foreach (KeyValuePair<int, LineRenderer> nextWaveLine in m_NextWaveLines)
			{
				Object.Destroy(nextWaveLine.Value.gameObject);
			}
			m_NextWaveLines.Clear();
			CollectionPool<Dictionary<int, LineRenderer>, KeyValuePair<int, LineRenderer>>.Release(m_NextWaveLines);
			m_NextWaveLines = null;
		}
		if (m_LineCaches != null)
		{
			foreach (LineRenderer lineCache in m_LineCaches)
			{
				Object.Destroy(lineCache.gameObject);
			}
			m_LineCaches.Clear();
			CollectionPool<List<LineRenderer>, LineRenderer>.Release(m_LineCaches);
			m_LineCaches = null;
		}
		if (m_LineRendererMaterials != null)
		{
			foreach (KeyValuePair<Color, Material> lineRendererMaterial in m_LineRendererMaterials)
			{
				Object.Destroy(lineRendererMaterial.Value);
			}
			m_LineRendererMaterials.Clear();
			CollectionPool<Dictionary<Color, Material>, KeyValuePair<Color, Material>>.Release(m_LineRendererMaterials);
			m_LineRendererMaterials = null;
		}
		m_WaveColorIndex = 0;
	}

	public override void Show(bool isShow)
	{
		m_BallGo.SetActive(isShow);
		foreach (KeyValuePair<int, LineRenderer> curWaveLine in m_CurWaveLines)
		{
			curWaveLine.Value.enabled = isShow;
		}
		foreach (KeyValuePair<int, LineRenderer> nextWaveLine in m_NextWaveLines)
		{
			nextWaveLine.Value.enabled = isShow;
		}
		if (isShow)
		{
			InitWaveLineRenderers(ref m_CurWaveLines, m_Controller.m_CurWave, GetWaveColor(0));
			InitWaveLineRenderers(ref m_NextWaveLines, m_Controller.m_NextWave, GetWaveColor(1));
			RefreshBallTransform();
			RefreshWaveLineTransform(ref m_CurWaveLines, m_Controller.m_CurWave);
			RefreshWaveLineTransform(ref m_NextWaveLines, m_Controller.m_NextWave);
		}
	}

	public override void OnStateChanged(EChiyoPerformanceState prevState)
	{
	}

	public override void OnMovedToNextWave()
	{
		m_WaveColorIndex++;
		InitWaveLineRenderers(ref m_CurWaveLines, m_Controller.m_CurWave, GetWaveColor(m_WaveColorIndex));
		InitWaveLineRenderers(ref m_NextWaveLines, m_Controller.m_NextWave, GetWaveColor(m_WaveColorIndex + 1));
		RefreshWaveLineTransform(ref m_CurWaveLines, m_Controller.m_CurWave);
		RefreshWaveLineTransform(ref m_NextWaveLines, m_Controller.m_NextWave);
	}

	public override void Update(float deltaTime)
	{
		RefreshBallTransform();
		RefreshWaveLineTransform(ref m_CurWaveLines, m_Controller.m_CurWave);
		RefreshWaveLineTransform(ref m_NextWaveLines, m_Controller.m_NextWave);
	}

	private LineRenderer GetLine(Color color)
	{
		LineRenderer lineRenderer = null;
		if (m_LineCaches.Count > 0)
		{
			lineRenderer = m_LineCaches.get_Item(m_LineCaches.Count - 1);
			m_LineCaches.RemoveAt(m_LineCaches.Count - 1);
			lineRenderer.enabled = true;
		}
		else
		{
			lineRenderer = new GameObject().AddComponent<LineRenderer>();
			lineRenderer.startWidth = 0.2f;
			lineRenderer.endWidth = lineRenderer.startWidth;
			lineRenderer.positionCount = 11;
		}
		SetLineColor(lineRenderer, color);
		return lineRenderer;
	}

	private void SetLineColor(LineRenderer line, Color color)
	{
		if (!m_LineRendererMaterials.TryGetValue(color, out var value))
		{
			value = new Material(Shader.Find("Lens Render Pipeline/Standard/Particles/Lit"));
			m_LineRendererMaterials.Add(color, value);
		}
		line.material = value;
		line.startColor = color;
		line.endColor = color;
	}

	private void ReleaseLine(LineRenderer line)
	{
		if ((bool)line)
		{
			line.enabled = false;
			m_LineCaches.Add(line);
		}
	}

	private void InitWaveLineRenderers(ref Dictionary<int, LineRenderer> waveLines, ChiyoPerformanceWave wave, Color newLineColor)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		if (wave != null)
		{
			foreach (int baffleSectorIndex in wave.m_BaffleSectorIndexes)
			{
				if (!waveLines.TryGetValue(baffleSectorIndex, out var value))
				{
					waveLines.set_Item(baffleSectorIndex, GetLine(newLineColor));
				}
				else
				{
					SetLineColor(value, newLineColor);
				}
			}
			foreach (int key in waveLines.Keys)
			{
				if (!wave.m_BaffleSectorIndexes.Contains(key))
				{
					list.Add(key);
				}
			}
		}
		else
		{
			foreach (int key2 in waveLines.Keys)
			{
				list.Add(key2);
			}
		}
		foreach (int item in list)
		{
			ReleaseLine(waveLines.get_Item(item));
			waveLines.Remove(item);
		}
		list.Clear();
		CollectionPool<List<int>, int>.Release(list);
	}

	private Color GetWaveColor(int index)
	{
		index %= m_WaveColors.Length;
		return m_WaveColors[index];
	}

	private void RefreshBallTransform()
	{
		m_BallGo.transform.position = m_Controller.m_RootTransform.TransformPoint(m_Controller.m_BallPos.ToVector3XZ());
	}

	private void RefreshWaveLineTransform(ref Dictionary<int, LineRenderer> waveLines, ChiyoPerformanceWave wave)
	{
		if (wave == null)
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, LineRenderer> waveLine in waveLines)
		{
			if (!wave.m_BaffleSectorIndexes.Contains(waveLine.Key))
			{
				list.Add(waveLine.Key);
				continue;
			}
			LineRenderer value = waveLine.Value;
			float num = wave.m_SectorMidRads.get_Item(waveLine.Key);
			float num2 = wave.m_BaffleRad / 10f;
			for (int i = 0; i <= 10; i++)
			{
				float f = num - wave.m_BaffleRad / 2f + num2 * (float)i;
				Vector3 position = new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * wave.radius;
				Vector3 position2 = m_Controller.m_RootTransform.TransformPoint(position);
				value.SetPosition(i, position2);
			}
		}
		foreach (int item in list)
		{
			ReleaseLine(waveLines.get_Item(item));
			waveLines.Remove(item);
		}
		list.Clear();
		CollectionPool<List<int>, int>.Release(list);
	}
}
