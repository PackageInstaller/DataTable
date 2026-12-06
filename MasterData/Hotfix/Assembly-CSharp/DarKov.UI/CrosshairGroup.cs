using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DarKov.UI;

public class CrosshairGroup : MonoBehaviour
{
	public RectTransform[] trans;

	public Image center;

	public Image[] images;

	public CanvasGroup canvasGroup;

	public Animation fadeAnimation;

	[Tooltip("十字线半径的额外加成")]
	public float extraRadius;

	public void GPAHFGCPCKK(Color DEMILDDLMBN)
	{
		if (images != null)
		{
			Image[] array = images;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].color = DEMILDDLMBN;
			}
		}
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (!(canvasGroup == null))
		{
			canvasGroup.alpha = NCAKKBGLALN;
		}
	}

	public void KJNOJDDIPIC()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		int childCount = transform.childCount;
		List<RectTransform> list = new List<RectTransform>(4);
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.name.Contains("Center"))
			{
				center = child.GetComponent<Image>();
			}
			else
			{
				list.Add(child.GetComponent<RectTransform>());
			}
		}
		trans = list.ToArray();
		images = GetComponentsInChildren<Image>(includeInactive: true);
		canvasGroup = GetComponent<CanvasGroup>();
		fadeAnimation = GetComponent<Animation>();
	}

	public void CAKBEDDDAKG(float IMBDBDFDNLH)
	{
		if (trans != null)
		{
			RectTransform[] array = trans;
			foreach (RectTransform rectTransform in array)
			{
				rectTransform.localPosition = new Vector2(Mathf.Cos(rectTransform.localEulerAngles.z * ((float)Math.PI / 180f)), Mathf.Sin(rectTransform.localEulerAngles.z * ((float)Math.PI / 180f))) * (IMBDBDFDNLH + extraRadius);
			}
		}
	}

	public void EKPALGJNNIE()
	{
		if (fadeAnimation != null)
		{
			fadeAnimation.Stop();
			fadeAnimation.Play();
		}
	}

	public CrosshairGroup()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void BCFDGEGLHOO(Crosshair.JEMHMOLIMMD PAPJDGEPNMB, Sprite IFECOKPIPNB)
	{
		if (center != null)
		{
			center.sprite = IFECOKPIPNB;
		}
	}
}
