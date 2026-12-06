using UnityEngine;

public class ALACEGCHEJA : JBGIKFEFICP
{
	private Vector3 HNFECNEHEOF;

	public Vector3 GNGBDDHDBMH
	{
		get
		{
			return HNFECNEHEOF;
		}
		set
		{
			HNFECNEHEOF = value;
		}
	}

	public ALACEGCHEJA()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public new void LPGHBBNLIFA(Transform PPJGFEAOAKE, LayerMask BCDLGENOHEG, JDHIIIPEEPG JAJLPLAJDGB, JDHIIIPEEPG GADPKDHJAGC)
	{
		base.LPGHBBNLIFA(PPJGFEAOAKE, BCDLGENOHEG, JAJLPLAJDGB, GADPKDHJAGC);
	}

	public void NNDKGGNAOCK()
	{
		Vector3 center = new Vector3(0f, 0f - HNFECNEHEOF.y, HNFECNEHEOF.z);
		Gizmos.matrix = CGALHNDBCOK.localToWorldMatrix;
		Gizmos.DrawWireCube(center, HNFECNEHEOF * 2f);
	}

	protected override int MOKAMFDGMGG()
	{
		Vector3 vector = CGALHNDBCOK.rotation * new Vector3(0f, 0f - HNFECNEHEOF.y, HNFECNEHEOF.z);
		return Physics.OverlapBoxNonAlloc(CGALHNDBCOK.position + vector, HNFECNEHEOF, DFJGEJEAIEB, CGALHNDBCOK.rotation, JPBHFPKBEND.value);
	}
}
