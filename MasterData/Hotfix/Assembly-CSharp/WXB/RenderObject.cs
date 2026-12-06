using System;
using UnityEngine;

namespace WXB;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasRenderer))]
[ExecuteInEditMode]
public class RenderObject : MonoBehaviour
{
	private RectTransform ODKMBEEDKME;

	[NonSerialized]
	private CanvasRenderer PNHOKBLCNEO;

	public CanvasRenderer JEOODHBBIFA
	{
		get
		{
			if (PNHOKBLCNEO == null)
			{
				PNHOKBLCNEO = GetComponent<CanvasRenderer>();
			}
			return PNHOKBLCNEO;
		}
	}

	private void LDAPGFBOLKG()
	{
		if (ODKMBEEDKME == null)
		{
			ODKMBEEDKME = GetComponent<RectTransform>();
		}
		RectTransform rectTransform = ODKMBEEDKME.parent as RectTransform;
		if (!(rectTransform == null))
		{
			ODKMBEEDKME.pivot = rectTransform.pivot;
			ODKMBEEDKME.anchorMin = Vector2.zero;
			ODKMBEEDKME.anchorMax = Vector2.one;
			ODKMBEEDKME.offsetMax = Vector2.zero;
			ODKMBEEDKME.offsetMin = Vector2.zero;
		}
	}

	public void FPIHNPKDHGP(Material DJJEAPHOLIM, Texture AOADCNPBNJH)
	{
		JEOODHBBIFA.materialCount = 1;
		JEOODHBBIFA.SetMaterial(DJJEAPHOLIM, 0);
		JEOODHBBIFA.SetTexture(AOADCNPBNJH);
	}

	protected void OnDisable()
	{
		if (!(PNHOKBLCNEO == null))
		{
			PNHOKBLCNEO.Clear();
		}
	}

	public RenderObject()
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

	protected void Start()
	{
		LDAPGFBOLKG();
	}

	public void FMDELILNLAE(Mesh MALABJEAKIP)
	{
		JEOODHBBIFA.SetMesh(MALABJEAKIP);
	}

	protected virtual void OnTransformParentChanged()
	{
		if (!isActiveAndEnabled)
		{
			LDAPGFBOLKG();
		}
	}
}
