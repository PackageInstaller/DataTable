using System;
using System.Collections.Generic;

namespace UnityEngine.UI;

public class UIPolygonImage : Graphic
{
	[SerializeField]
	private float m_Radius = 100f;

	[SerializeField]
	private float m_MinValue;

	[SerializeField]
	private float m_MaxValue = 1f;

	[SerializeField]
	private List<float> m_Values = new List<float> { 1f, 1f, 1f, 1f, 1f, 1f };

	private readonly List<UIVertex> GEOFALCFFCC = new List<UIVertex>();

	private readonly List<int> PCEIOIMBHOJ = new List<int>();

	public float EAEOCKOMKAO
	{
		get
		{
			return m_Radius;
		}
		set
		{
			m_Radius = value;
			SetVerticesDirty();
		}
	}

	public void PKBKGFGNFBL(List<float> MHJJIJFELHB, bool EIAPNCKDALP = false)
	{
		m_Values = MHJJIJFELHB;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		IMKMEEMFBJP.Clear();
		Vector2[] array = new Vector2[m_Values.Count];
		float num = (float)Math.PI * 2f / (float)m_Values.Count;
		for (int i = 0; i < m_Values.Count; i++)
		{
			float f = num * (float)i;
			array[i].x = m_Radius * Mathf.Sin(f);
			array[i].y = m_Radius * Mathf.Cos(f);
		}
		float num2 = m_MaxValue - m_MinValue;
		int count = GEOFALCFFCC.Count;
		GEOFALCFFCC.Add(new UIVertex
		{
			position = Vector3.zero,
			color = color
		});
		for (int j = 0; j < array.Length; j++)
		{
			GEOFALCFFCC.Add(new UIVertex
			{
				position = array[j] * (m_Values.get_Item(j) - m_MinValue) / num2,
				color = color
			});
		}
		for (int k = 0; k < m_Values.Count; k++)
		{
			PCEIOIMBHOJ.Add(count);
			PCEIOIMBHOJ.Add(k + 1 + count);
			PCEIOIMBHOJ.Add(((k + 2 > m_Values.Count) ? 1 : (k + 2)) + count);
		}
		IMKMEEMFBJP.AddUIVertexStream(GEOFALCFFCC, PCEIOIMBHOJ);
		GEOFALCFFCC.Clear();
		PCEIOIMBHOJ.Clear();
	}
}
