using UnityEngine;

namespace Lens.Gameplay.UI.Map;

public abstract class MapPainter
{
	public MapBuilderData m_mapData;

	public MapBuilder m_mapBuilder;

	public MapPainter(MapBuilder builder)
	{
		m_mapBuilder = builder;
		m_mapData = builder.m_mapBuilderData;
	}

	public abstract void Paint(Transform container);

	public abstract void RemovePaint();

	public void OnDrag(Transform container)
	{
	}

	public virtual void SetTargetTrans(Transform targetTrans)
	{
	}

	public virtual void OnSlider(float scale)
	{
	}

	public void OnDestroy()
	{
	}
}
