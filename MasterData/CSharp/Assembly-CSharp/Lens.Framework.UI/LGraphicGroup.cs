using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LGraphicGroup : MonoBehaviour
{
	public List<Graphic> graphics;

	public bool includeInactive = true;

	public bool collectOnAwake;

	public bool collectOnEnable;

	[SerializeField]
	private Color m_Color = Color.white;

	public virtual Color color
	{
		get
		{
			return m_Color;
		}
		set
		{
			if (m_Color != value)
			{
				m_Color = value;
				ApplyColor();
			}
		}
	}

	public void Collect()
	{
		if (graphics == null)
		{
			graphics = new List<Graphic>();
		}
		GetComponentsInChildren(includeInactive, graphics);
	}

	public void ApplyColor()
	{
		if (!isActiveAndEnabled || graphics == null)
		{
			return;
		}
		foreach (Graphic graphic in graphics)
		{
			graphic.color = m_Color;
		}
	}

	private void OnValidate()
	{
		ApplyColor();
	}

	private void Awake()
	{
		if (collectOnAwake)
		{
			Collect();
		}
	}

	private void OnEnable()
	{
		if (collectOnEnable)
		{
			Collect();
		}
		ApplyColor();
	}

	private void OnDidApplyAnimationProperties()
	{
		ApplyColor();
	}
}
