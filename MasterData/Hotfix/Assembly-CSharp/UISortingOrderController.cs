using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISortingOrderController : MonoBehaviour
{
	public enum DBNALDLIOBH
	{
		Normal,
		ParticleSystem,
		MeshRender,
		Node
	}

	public DBNALDLIOBH UIType;

	[SerializeField]
	private Canvas m_Canvas;

	[SerializeField]
	private Renderer[] m_ParticleSystems;

	[SerializeField]
	private Renderer[] m_MeshRenders;

	public int PrefabRelativeSortingOrder;

	private UISortingOrderController IOAOEGCBNGH;

	private HashSet<UISortingOrderController> OPPEFHLJOIO;

	private int FJFAEEACMHK;

	private void EJDCIDLCFEK()
	{
		if (!(IOAOEGCBNGH == null))
		{
			IOAOEGCBNGH.EJDCIDLCFEK(this);
		}
	}

	public UISortingOrderController()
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

	public void CDGBJPIFIIN(UISortingOrderController NMMILDIJDLE)
	{
		IOAOEGCBNGH = NMMILDIJDLE;
		if (!(IOAOEGCBNGH == null))
		{
			IOAOEGCBNGH.JLIHDMMCKED(this);
		}
	}

	public int GNFDKJFLNKC(bool ABGIDPCIHHI = false)
	{
		if (!ABGIDPCIHHI)
		{
			if (!gameObject.activeInHierarchy)
			{
				return 0;
			}
			if (!enabled)
			{
				return 0;
			}
		}
		int fJFAEEACMHK = FJFAEEACMHK;
		FJFAEEACMHK = (IOAOEGCBNGH ? IOAOEGCBNGH.FJFAEEACMHK : 0) + PrefabRelativeSortingOrder;
		switch (UIType)
		{
		case DBNALDLIOBH.Normal:
			if ((m_Canvas != null && m_Canvas.sortingOrder != FJFAEEACMHK) || ((m_Canvas != null) & ABGIDPCIHHI))
			{
				m_Canvas.overrideSorting = true;
				m_Canvas.sortingOrder = FJFAEEACMHK;
			}
			break;
		case DBNALDLIOBH.ParticleSystem:
			if ((fJFAEEACMHK != FJFAEEACMHK) | ABGIDPCIHHI)
			{
				Renderer[] meshRenders = m_ParticleSystems;
				foreach (Renderer mFKFOFGANOO2 in meshRenders)
				{
					BOFGNJJMGPE(mFKFOFGANOO2);
				}
			}
			break;
		case DBNALDLIOBH.MeshRender:
			if ((fJFAEEACMHK != FJFAEEACMHK) | ABGIDPCIHHI)
			{
				Renderer[] meshRenders = m_MeshRenders;
				foreach (Renderer mFKFOFGANOO in meshRenders)
				{
					BOFGNJJMGPE(mFKFOFGANOO);
				}
			}
			break;
		}
		int num = FJFAEEACMHK;
		if (OPPEFHLJOIO == null)
		{
			return num;
		}
		foreach (UISortingOrderController item in OPPEFHLJOIO)
		{
			if (!(item == null))
			{
				num = Math.Max(item.GNFDKJFLNKC(ABGIDPCIHHI), num);
			}
		}
		return num;
	}

	public void Awake()
	{
		if (UIType != DBNALDLIOBH.Normal)
		{
			_ = 1;
		}
		else if (m_Canvas == null)
		{
			m_Canvas = GetComponent<Canvas>();
			if (m_Canvas == null)
			{
				m_Canvas = gameObject.AddComponent<Canvas>();
				gameObject.AddComponent<GraphicRaycaster>();
			}
		}
	}

	private void JLIHDMMCKED(UISortingOrderController IIFNEBFEMAN)
	{
		if (OPPEFHLJOIO == null)
		{
			OPPEFHLJOIO = new HashSet<UISortingOrderController>();
		}
		OPPEFHLJOIO.Add(IIFNEBFEMAN);
	}

	private void BOFGNJJMGPE(Renderer MFKFOFGANOO)
	{
		if (MFKFOFGANOO != null)
		{
			MFKFOFGANOO.sortingOrder = FJFAEEACMHK;
		}
	}

	private void EJDCIDLCFEK(UISortingOrderController IIFNEBFEMAN)
	{
		OPPEFHLJOIO?.Remove(IIFNEBFEMAN);
	}

	private void OnDisable()
	{
		EJDCIDLCFEK();
	}

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OnTransformParentChanged()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public int ONMBCBPIBGH()
	{
		if (!(m_Canvas == null))
		{
			return m_Canvas.sortingOrder;
		}
		return 0;
	}

	public void JLIHDMMCKED()
	{
		if (gameObject.activeInHierarchy && enabled && !(transform.parent == null))
		{
			IOAOEGCBNGH = null;
			UISortingOrderController componentInParent = transform.parent.GetComponentInParent<UISortingOrderController>();
			CDGBJPIFIIN(componentInParent);
		}
	}
}
