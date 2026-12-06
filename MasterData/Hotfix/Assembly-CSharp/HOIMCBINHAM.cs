using System.Collections.Generic;
using UnityEngine;

public class HOIMCBINHAM : BGNHLBBMIAL
{
	private uint KKCEFCMAOEJ;

	private KIDEGKCKNOP MDLDJMNKJBA;

	protected override uint KOADEIGFGMP => KKCEFCMAOEJ;

	public override bool LCNBMABLKPC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void AIIBAAAOEDI()
	{
	}

	public override void EJKACELDLFE()
	{
		JIGGOPONGPN(new MEEAPLAMAPD
		{
			BDPILBNMDBB = MDLDJMNKJBA
		});
	}

	public unsafe HOIMCBINHAM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE3*/;
	}

	protected override void MHEEICBDOEE()
	{
		KKCEFCMAOEJ = 0u;
		MDLDJMNKJBA = null;
	}

	protected override bool FEIBPPLPJJF()
	{
		return true;
	}

	public HOIMCBINHAM FEFCMDCNIAL(uint MKCJOCBBDMM, uint CMIJCFHPPEM, List<Vector3> OGJPBPCGEEF)
	{
		KKCEFCMAOEJ = MKCJOCBBDMM;
		MDLDJMNKJBA = new KIDEGKCKNOP
		{
			BOEJKPDMCBH = CMIJCFHPPEM
		};
		foreach (Vector3 item in OGJPBPCGEEF)
		{
			MDLDJMNKJBA.GPHDCFACILF.Add(item.AEMJODJAIPA(Quaternion.identity));
		}
		return this;
	}
}
