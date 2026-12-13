using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGraphicGrayComponent : MonoBehaviour
{
	public Material m_uiGrayMaterial;

	public List<Graphic> m_graphics = new List<Graphic>();

	public void Awake()
	{
		ResetToNormal();
	}

	public void SetGrayState(bool _1)
	{
		if (_1)
		{
			Gray();
		}
		else
		{
			ResetToNormal();
		}
	}

	public void ResetToNormal()
	{
		m_graphics.ForEach((Graphic graphic) =>
		{
			graphic.material = null;
		});
	}

	public void Gray()
	{
		m_graphics.ForEach((Graphic graphic) =>
		{
			graphic.material = m_uiGrayMaterial;
		});
	}
}
