using UnityEngine;

public class AGDLLBBHCDH : JBGIKFEFICP
{
	private float CGDKDPOCBIE;

	public float EAEOCKOMKAO
	{
		get
		{
			return CGDKDPOCBIE;
		}
		set
		{
			CGDKDPOCBIE = value;
		}
	}

	protected override int MOKAMFDGMGG()
	{
		if (!(CGDKDPOCBIE <= 0f))
		{
			return Physics.OverlapSphereNonAlloc(CGALHNDBCOK.position, CGDKDPOCBIE, DFJGEJEAIEB, JPBHFPKBEND.value);
		}
		return 0;
	}

	public AGDLLBBHCDH()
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

	public void LPGHBBNLIFA(Transform PPJGFEAOAKE, LayerMask BCDLGENOHEG, float KKLLNAOJDIL, JDHIIIPEEPG JAJLPLAJDGB, JDHIIIPEEPG GADPKDHJAGC)
	{
		LPGHBBNLIFA(PPJGFEAOAKE, BCDLGENOHEG, JAJLPLAJDGB, GADPKDHJAGC);
		CGDKDPOCBIE = KKLLNAOJDIL;
	}
}
