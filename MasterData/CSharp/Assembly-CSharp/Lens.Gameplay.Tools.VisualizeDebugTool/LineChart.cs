using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class LineChart : MaskableGraphic
{
	public float maxDamage = 250f;

	[Header("LineChart Base Data Setting")]
	[SerializeField]
	public LineChartData LineChartBasis;

	private LineChartDataMediator m_dataMediator;

	private List<GameObject> m_units = new List<GameObject>();

	public LineChart3 LineChartCreator => new LineChart3();

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		if (!LineChartBasis.Lines.Count.Equals(0))
		{
			Rect pixelAdjustedRect = GetPixelAdjustedRect();
			LineChartCreator.DrawLineChart(vh, pixelAdjustedRect, LineChartBasis);
		}
	}

	public void Refresh()
	{
		if (isActiveAndEnabled)
		{
			OnEnable();
		}
	}

	private void ClearUnit()
	{
		foreach (GameObject unit in m_units)
		{
			Object.Destroy(unit);
		}
	}

	public void ShowUnit()
	{
		LineChartBasis.XUnitTemplate.gameObject.SetActive(value: false);
		LineChartBasis.YUnitTemplate.gameObject.SetActive(value: false);
		if (!LineChartBasis.IsShowUnit)
		{
			return;
		}
		ClearUnit();
		Vector2 size = GetPixelAdjustedRect().size;
		Vector2 vector = new Vector2((0f - size.x) / 2f, (0f - size.y) / 2f);
		if (null != LineChartBasis.XUnitTemplate)
		{
			float num = 0f;
			float num2 = 0f;
			while (num < size.y)
			{
				float num3 = num2 * LineChartBasis.MeshCellYSize;
				GeneratorUnit(LineChartBasis.XUnitTemplate, vector + new Vector2(0f, num2 * LineChartBasis.MeshCellYSize) + new Vector2(-5f, 0f)).text = num3.ToString("F");
				num += LineChartBasis.MeshCellYSize;
				num2++;
			}
		}
		if (null != LineChartBasis.YUnitTemplate)
		{
			float num4 = 0f;
			float num5 = 0f;
			while (num4 < size.x)
			{
				float num6 = num5 * LineChartBasis.MeshCellXSize;
				GeneratorUnit(LineChartBasis.YUnitTemplate, vector + new Vector2(num5 * LineChartBasis.MeshCellXSize, size.y) + new Vector2(0f, 5f)).text = num6.ToString("F");
				num4 += LineChartBasis.MeshCellXSize;
				num5++;
			}
		}
	}

	private Text GeneratorUnit(Text prefab, Vector3 position)
	{
		Text text = Object.Instantiate(prefab);
		text.gameObject.SetActive(value: true);
		text.transform.SetParent(transform);
		text.transform.localPosition = position;
		text.transform.localScale = Vector3.one;
		m_units.Add(text.gameObject);
		return text;
	}

	public void Inject<T>(IList<T> vertexs)
	{
		if (m_dataMediator == null)
		{
			m_dataMediator = new LineChartDataMediator();
		}
		LineChartBasis.AddLine(m_dataMediator.Inject(vertexs));
	}

	public void Inject(IList<Vector2> vertexs)
	{
		if (m_dataMediator == null)
		{
			m_dataMediator = new LineChartDataMediator();
		}
		LineChartBasis.AddLine(m_dataMediator.Inject(vertexs));
	}

	public void RemoveLine(int id)
	{
		RemoveLine(new int[1] { id });
	}

	public void RemoveLine(int[] ids)
	{
		LineChartBasis.RemoveLine(ids);
		Refresh();
	}

	public void ClearLine()
	{
		LineChartBasis.ClearLines();
		Refresh();
	}

	public void Replace<T>(int id, IList<T> vertexs)
	{
		Replace(new int[1] { id }, new IList<T>[1] { vertexs });
	}

	public void Replace<T>(int[] ids, IList<T>[] vertexs)
	{
		LineChartBasis.ReplaceLines(ids, m_dataMediator.Inject(vertexs));
		Refresh();
	}

	public void InjectVertexStream<T>(int id, IList<T> vertexs)
	{
		IList<Vector2> vertexs2 = m_dataMediator.Inject(vertexs);
		StartCoroutine(StreamInject(id, vertexs2));
	}

	public void InjectVertexStream<T>(int[] ids, IList<T>[] vertexs)
	{
		for (int i = 0; i < ids.Length; i++)
		{
			InjectVertexStream(ids[i], vertexs[i]);
		}
	}

	private IEnumerator StreamInject(int id, IList<Vector2> vertexs)
	{
		for (int m = 0; m < vertexs.Count; m++)
		{
			IList<Vector2> oldVertexs = LineChartBasis.GetLine(id);
			oldVertexs.Add(new Vector2(oldVertexs.get_Item(oldVertexs.Count - 1).x + 0.1f, vertexs.get_Item(m).y));
			float startOffset = oldVertexs.get_Item(1).y - oldVertexs.get_Item(0).y;
			float endOffset = oldVertexs.get_Item(oldVertexs.Count - 1).y - oldVertexs.get_Item(oldVertexs.Count - 2).y;
			for (int i = 1; i <= 10; i++)
			{
				IList<Vector2> list = new List<Vector2>();
				list.Add(new Vector2(0f, oldVertexs.get_Item(0).y + (float)i * 0.1f * startOffset));
				for (int j = 0; j < oldVertexs.Count - 2; j++)
				{
					list.Add(oldVertexs.get_Item(j + 1) - new Vector2(0.01f * (float)i, 0f));
				}
				list.Add(new Vector2(1f, oldVertexs.get_Item(oldVertexs.Count - 2).y + 0.1f * (float)i * endOffset));
				LineChartBasis.ReplaceLines(new int[1] { id }, new IList<Vector2>[1] { list });
				Refresh();
				if (i.Equals(10))
				{
					list.RemoveAt(0);
					LineChartBasis.ReplaceLines(new int[1] { id }, new IList<Vector2>[1] { list });
				}
				yield return new WaitForSeconds(0.05f);
			}
		}
	}
}
