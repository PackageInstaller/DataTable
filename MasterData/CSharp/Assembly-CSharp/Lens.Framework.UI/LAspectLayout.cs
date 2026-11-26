using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
public class LAspectLayout : MonoBehaviour
{
	public enum EAspectMode
	{
		Discrete,
		Continue
	}

	public List<float> gearList = new List<float>();

	public EAspectMode aspectMode;

	private RectTransform m_rTrans;

	private Canvas m_canvas;

	private Vector2 m_renderSize;

	public void OnEnable()
	{
		m_rTrans = GetComponent<RectTransform>();
		m_canvas = GetComponent<Canvas>();
		Canvas.preWillRenderCanvases += AutoAspect;
		Refresh();
	}

	public void OnDisable()
	{
		Canvas.preWillRenderCanvases -= AutoAspect;
	}

	private void AutoAspect()
	{
		if (m_canvas.renderingDisplaySize != m_renderSize)
		{
			Refresh();
		}
	}

	public void Refresh()
	{
		m_renderSize = m_canvas.renderingDisplaySize;
		Vector2 size = RefreshAspectSize();
		UpdateRectTransSize(m_rTrans, size);
	}

	private Vector2 RefreshAspectSize()
	{
		Vector2 vector = m_canvas.renderingDisplaySize / m_canvas.scaleFactor;
		float num = vector.x / vector.y;
		float geerRatio = GetGeerRatio(num);
		Vector2 result;
		if (geerRatio > num)
		{
			float num2 = num / geerRatio;
			result = new Vector2(vector.x, vector.y * num2);
		}
		else
		{
			float num2 = geerRatio / num;
			result = new Vector2(vector.x * num2, vector.y);
		}
		return result;
	}

	protected float GetGeerRatio(float renderRatio)
	{
		float result = renderRatio;
		if (gearList.Count > 0)
		{
			int num = 0;
			int num2 = gearList.Count - 1;
			for (int num3 = gearList.Count - 1; num3 >= 0; num3--)
			{
				if (renderRatio >= gearList.get_Item(num3))
				{
					num = num3;
					break;
				}
				num2 = num3;
			}
			switch (aspectMode)
			{
			case EAspectMode.Continue:
				if (num == num2)
				{
					result = gearList.get_Item(num);
				}
				break;
			case EAspectMode.Discrete:
				result = gearList.get_Item(num);
				break;
			}
			if (num2 == 0)
			{
				result = renderRatio;
			}
		}
		return result;
	}

	public void UpdateRectTransSize(RectTransform rectTrans, Vector2 size)
	{
		rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
		rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
		rectTrans.sizeDelta = size;
	}
}
