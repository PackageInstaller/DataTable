using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

public class IListRectExtends : MonoBehaviour
{
	public RectTransform IListRect;

	public RectTransform ContentRect;

	public float RectSpacing;

	private float m_DefaultHeight = -1f;

	private Vector2 m_SizeData;

	public LScrollView ScrollViewItem;

	public float ScrollHeight;

	private void Start()
	{
		m_SizeData = Vector2.zero;
	}

	private void ResetRectData()
	{
		if (!(IListRect == null) && !(ContentRect == null) && IListRect.sizeDelta.y != m_DefaultHeight)
		{
			m_DefaultHeight = IListRect.sizeDelta.y;
			if (IListRect.sizeDelta.y > ScrollHeight)
			{
				ScrollViewItem.movementType = ScrollRect.MovementType.Elastic;
				m_SizeData.Set(ContentRect.sizeDelta.x, m_DefaultHeight);
				ContentRect.sizeDelta = m_SizeData;
			}
			else
			{
				m_SizeData.Set(ContentRect.sizeDelta.x, ScrollHeight);
				ContentRect.sizeDelta = m_SizeData;
				ScrollViewItem.movementType = ScrollRect.MovementType.Clamped;
			}
		}
	}

	private void Update()
	{
		ResetRectData();
	}
}
