using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI.Map;

public class MapBuilder
{
	public MapBuilderData m_mapBuilderData;

	public Transform m_mapContainer;

	public MapPainter m_painter;

	public RectTransform containerRect;

	public MapBuilderData data => m_mapBuilderData;

	public MapPainter painter => m_painter;

	public MapBuilder(MapBuilderData data, Transform mapContainer)
	{
		m_mapContainer = mapContainer;
		SetData(data);
	}

	public MapBuilderData GetData()
	{
		return m_mapBuilderData;
	}

	public void SetData(MapBuilderData data)
	{
		m_mapBuilderData = data;
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(m_mapBuilderData.m_areaId).CellInfoList.Count > 0)
		{
			if (m_mapBuilderData.isBigMap)
			{
				m_painter = new MapStreamPainter(this);
			}
			else
			{
				m_painter = new MapFixedStreamPainter(this);
			}
		}
		else
		{
			m_painter = new MapSimplePainter(this);
		}
	}

	public void Paint(Transform container)
	{
		m_mapContainer = container;
		containerRect = m_mapContainer.GetComponent<RectTransform>();
		m_painter.Paint(container);
	}

	public void paint(Transform container)
	{
		Paint(container);
	}

	public void SetTargetTrans(Transform targetTrans)
	{
		m_painter.SetTargetTrans(targetTrans);
	}

	public void setTargetTrans(Transform targetTrans)
	{
		SetTargetTrans(targetTrans);
	}

	public void OnSlider(float value)
	{
		m_painter.OnSlider(value);
	}

	public void SetMapOffset(Vector2 deltaPos)
	{
		Vector2 anchoredPosition = containerRect.anchoredPosition;
		anchoredPosition.x += deltaPos.x;
		anchoredPosition.y += deltaPos.y;
		SetMapPosition(anchoredPosition);
	}

	public void SetMapPosition(Vector2 imgPos)
	{
		Vector2 anchoredPosition = m_mapBuilderData.ClampImgPos(imgPos);
		containerRect.anchoredPosition = anchoredPosition;
	}

	public void SetMapSlider(float value)
	{
		m_mapBuilderData.SetSlider(value);
		Vector3 localScale = m_mapContainer.localScale;
		Camera uiCamera = CameraManager.uiCamera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRect, m_mapBuilderData.showSize, uiCamera, out var localPoint);
		Vector2 mapOffset = localPoint * (localScale.x - m_mapBuilderData.imgScale);
		float imgScale = m_mapBuilderData.imgScale;
		m_mapContainer.SetScale(imgScale, imgScale, imgScale);
		SetMapOffset(mapOffset);
	}

	public void RemovePaint()
	{
		m_mapContainer = null;
		m_painter.RemovePaint();
	}

	public void removePaint()
	{
		RemovePaint();
	}

	public void OnDestroy()
	{
		m_mapContainer = null;
		m_painter.OnDestroy();
	}
}
