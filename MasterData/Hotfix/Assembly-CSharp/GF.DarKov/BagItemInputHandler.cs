using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF.DarKov;

public sealed class BagItemInputHandler : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	[CompilerGenerated]
	private object GCIBALJECAF__BackingField;

	[CompilerGenerated]
	private object IINBHGEEPEJ__BackingField;

	private MFKKHHCPBEP PDIAHFGKLMG;

	private MFKKHHCPBEP PPPKGIHCHDE;

	private MFKKHHCPBEP MNEJKDMLJIJ;

	private MFKKHHCPBEP GDHEEHIBGMH;

	private MFKKHHCPBEP LKGINJBAGJG;

	public object GIHKAGKCKEL
	{
		[CompilerGenerated]
		get
		{
			return GCIBALJECAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCIBALJECAF__BackingField = value;
		}
	}

	public object KNJKDOKBBCM
	{
		[CompilerGenerated]
		get
		{
			return IINBHGEEPEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IINBHGEEPEJ__BackingField = value;
		}
	}

	public void NPDMGKJOMDO(object AGFOOEIJDHF, object EOGMPOAMPEK, MFKKHHCPBEP HKKODEKGBIG, MFKKHHCPBEP NCFONHLGGKK, MFKKHHCPBEP KCBJEEABHAM, MFKKHHCPBEP HOIFFIIGKMB, MFKKHHCPBEP HNHGEIBBBEJ)
	{
		GIHKAGKCKEL = AGFOOEIJDHF;
		KNJKDOKBBCM = EOGMPOAMPEK;
		PDIAHFGKLMG = HKKODEKGBIG;
		PPPKGIHCHDE = NCFONHLGGKK;
		MNEJKDMLJIJ = KCBJEEABHAM;
		GDHEEHIBGMH = HOIFFIIGKMB;
		LKGINJBAGJG = HNHGEIBBBEJ;
		enabled = true;
	}

	public void NIJCKENBIHJ()
	{
		GIHKAGKCKEL = null;
		KNJKDOKBBCM = null;
		PDIAHFGKLMG = null;
		PPPKGIHCHDE = null;
		MNEJKDMLJIJ = null;
		GDHEEHIBGMH = null;
		LKGINJBAGJG = null;
		enabled = false;
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		LKGINJBAGJG?.Invoke(GIHKAGKCKEL, gameObject, IKDKPBFGCLO);
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO != null)
		{
			IKDKPBFGCLO.useDragThreshold = false;
		}
		PDIAHFGKLMG?.Invoke(GIHKAGKCKEL, gameObject, IKDKPBFGCLO);
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		GDHEEHIBGMH?.Invoke(GIHKAGKCKEL, gameObject, IKDKPBFGCLO);
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		MNEJKDMLJIJ?.Invoke(GIHKAGKCKEL, gameObject, IKDKPBFGCLO);
	}

	public BagItemInputHandler()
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

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		PPPKGIHCHDE?.Invoke(GIHKAGKCKEL, gameObject, IKDKPBFGCLO);
	}
}
