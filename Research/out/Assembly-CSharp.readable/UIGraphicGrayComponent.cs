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

	public void SetGrayState(bool p1)
	{
		if (p1)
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
		m_graphics.ForEach((Graphic p1) =>
		{
			p1.material = null;
		});
	}

	public void Gray()
	{
		m_graphics.ForEach((Graphic p1) =>
		{
			p1.material = m_uiGrayMaterial;
		});
	}
}
