using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FNLIGMFLKDH : CCHFMCOLAPB
{
	[CompilerGenerated]
	private int LJKELIJECGL__BackingField;

	[CompilerGenerated]
	private Vector3 HBKODFGJPNN__BackingField;

	[CompilerGenerated]
	private Vector3 CPPHBGHLJKK__BackingField;

	public int NBDLGELMEMF
	{
		[CompilerGenerated]
		get
		{
			return LJKELIJECGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJKELIJECGL__BackingField = value;
		}
	}

	public Vector3 IGNBLLBFLNL
	{
		[CompilerGenerated]
		get
		{
			return HBKODFGJPNN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBKODFGJPNN__BackingField = value;
		}
	}

	public Vector3 NLNIOFKGBOH
	{
		[CompilerGenerated]
		get
		{
			return CPPHBGHLJKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPPHBGHLJKK__BackingField = value;
		}
	}

	public override void DGFCIHCNDKP(NOIBENINIII IEELGIJIDAL)
	{
		if ((IEELGIJIDAL.EOOGFICNNAN == GAOIAFMJJNA.CoverEntity || IEELGIJIDAL.EOOGFICNNAN == GAOIAFMJJNA.InterationEntity) && IEELGIJIDAL.CCGEDCMGLCK != null && IEELGIJIDAL.MFIOGNJJLCB != null)
		{
			NBDLGELMEMF = INPCDELNIBI(0);
			IEELGIJIDAL.CCGEDCMGLCK.GMPELDMCFJO(KPNIDJECOML.Hp, -NBDLGELMEMF);
		}
	}

	public FNLIGMFLKDH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	public void JANPNHLNOEB(float DHGMFPJDFNG)
	{
		float f = DHGMFPJDFNG * ((float)Math.PI / 180f);
		NLNIOFKGBOH = new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
	}

	public void EDIEEOPCNLN(Vector3 PLBJLNMMDCI)
	{
		IGNBLLBFLNL = PLBJLNMMDCI;
	}
}
