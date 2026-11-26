using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class CustomVerticalLayout : MonoBehaviour, ICacheAble
{
	[InspectorName("间隔")]
	public float Spacing;

	private float spacingScale = 1f;

	[InspectorName("锚点偏移")]
	public Vector3 RootOffset;

	private List<HudEntityBase> m_Children = new List<HudEntityBase>();

	public int ChildrenCount => m_Children.Count;

	private Vector3 m_RootPos => transform.position;

	public bool cacheFlag { get; set; }

	public void Reset2Cache()
	{
		spacingScale = 1f;
		m_Children.Clear();
	}

	public void Insert(HudEntityBase hudEntity, int idx)
	{
		if (idx <= 0)
		{
			m_Children.Insert(0, hudEntity);
		}
		else if (idx >= ChildrenCount)
		{
			m_Children.Add(hudEntity);
		}
		else
		{
			m_Children.Insert(idx, hudEntity);
		}
	}

	public void Remove(HudEntityBase hudEntity)
	{
		m_Children.Remove(hudEntity);
	}

	public void SetSiblingIndex(HudEntityBase hudEntity, int idx)
	{
		m_Children.Remove(hudEntity);
		if (idx <= 0)
		{
			m_Children.Insert(0, hudEntity);
		}
		else if (idx >= ChildrenCount)
		{
			m_Children.Add(hudEntity);
		}
		else
		{
			m_Children.Insert(idx, hudEntity);
		}
	}

	public int GetSiblingIndex(HudEntityBase hudEntity)
	{
		return m_Children.IndexOf(hudEntity);
	}

	public void CalculateLayout()
	{
		float num = 0f;
		foreach (HudEntityBase child in m_Children)
		{
			RectTransform rectTransform = child.ViewHandler.Gameobject?.transform as RectTransform;
			if (rectTransform != null && rectTransform.gameObject != null && rectTransform.gameObject.activeSelf && rectTransform.gameObject.layer != 13)
			{
				rectTransform.localRotation = Quaternion.identity;
				rectTransform.localPosition = RootOffset + new Vector3(0f, num + child.ViewHandler.UISize.y / 2f + Spacing * spacingScale, 0f);
				num += child.ViewHandler.UISize.y;
			}
		}
	}

	public void SetSpacingScale(float scale)
	{
		spacingScale = scale;
	}
}
