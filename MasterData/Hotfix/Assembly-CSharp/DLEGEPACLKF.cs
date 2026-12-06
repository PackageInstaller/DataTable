using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class DLEGEPACLKF : JFJBHMNCMHP
{
	[CompilerGenerated]
	private sealed class DGKDPIDMGJA
	{
		public HHJDAHGOEAP source;

		public DGKDPIDMGJA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal float MHMCFKOHAAK()
		{
			return source?.PKELDFLBJKL ?? 0f;
		}
	}

	private readonly KeyAimIK ICEKJGJNBJO;

	public override bool DOPNDNCHIAB
	{
		get
		{
			if (ICEKJGJNBJO != null)
			{
				return ICEKJGJNBJO.JMPMDLNJKKJ;
			}
			return false;
		}
		set
		{
			if (!value)
			{
				ICEKJGJNBJO?.ABJMOLEAPHG();
			}
		}
	}

	public override Transform KKGEHCPMFDC
	{
		get
		{
			if (!(ICEKJGJNBJO == null))
			{
				return ICEKJGJNBJO.KKGEHCPMFDC;
			}
			return null;
		}
		set
		{
			if (ICEKJGJNBJO != null)
			{
				ICEKJGJNBJO.KKGEHCPMFDC = value;
			}
		}
	}

	public override float KEGGDENOAGC
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		set
		{
		}
	}

	public override bool AFFJPPPMDLD
	{
		get
		{
			if (ICEKJGJNBJO != null)
			{
				return ICEKJGJNBJO.AFFJPPPMDLD;
			}
			return false;
		}
	}

	public void NKLIHGKNFHD(IEnumerable<string> LJPPCHPGGJF)
	{
		ICEKJGJNBJO?.GPIJEPMACPH(LJPPCHPGGJF);
	}

	public DLEGEPACLKF(KeyAimIK FOBCLAFPIEC)
	{
		ICEKJGJNBJO = FOBCLAFPIEC;
	}

	public void LPBCOBKBDHC()
	{
		ICEKJGJNBJO?.ABJMOLEAPHG();
	}

	public override void JMGMLGCOFKL(Vector3 OLFDNCCMMIL)
	{
	}

	public override void AAOMNENONNM()
	{
		ICEKJGJNBJO?.AAOMNENONNM();
	}

	public void NDHKCCPGIJI(HHJDAHGOEAP IMJEPJKHLDA)
	{
		DGKDPIDMGJA CS_0024_003C_003E8__locals2 = new DGKDPIDMGJA();
		CS_0024_003C_003E8__locals2.source = IMJEPJKHLDA;
		if (ICEKJGJNBJO != null)
		{
			ICEKJGJNBJO.OOPPPJEPJID = () => CS_0024_003C_003E8__locals2.source?.PKELDFLBJKL ?? 0f;
		}
	}
}
