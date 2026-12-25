using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UIAutoClose : MonoBehaviour
{
	public List<Graphic> m_reserveGraphics = new List<Graphic>();

	public List<SpriteRenderer> m_reserveRendererList = new List<SpriteRenderer>();

	private void Awake()
	{
		Transform parent = gameObject.transform.parent;
		Debug.LogWarningFormat("[UIAutoClose]: {0}/{1}", (parent != null) ? parent.name : "Root", transform.name);
		foreach (Graphic reserveGraphic in m_reserveGraphics)
		{
			if (reserveGraphic != null)
			{
				_ = reserveGraphic.mainTexture;
			}
		}
		foreach (SpriteRenderer reserveRenderer in m_reserveRendererList)
		{
			if (reserveRenderer != null)
			{
				_ = reserveRenderer.material.mainTexture;
			}
		}
	}
}
