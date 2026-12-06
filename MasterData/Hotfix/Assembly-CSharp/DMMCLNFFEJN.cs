using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class DMMCLNFFEJN : MJHJCPICCOD
{
	[CompilerGenerated]
	private sealed class EDJFLPHPPOO
	{
		public Action<DMMCLNFFEJN> action;

		public DMMCLNFFEJN _003C_003E4__this;

		internal void BCANMNIKKCF()
		{
			action?.Invoke(_003C_003E4__this);
		}

		public EDJFLPHPPOO()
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
	}

	public CNMMKFNGAMN JDCOBDCNKLP;

	public OIJFLKHENML HLBEMDFFEFE;

	public bool OCPCPAPOHFG;

	public DMMCLNFFEJN(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
	}

	public void GCEJBJHKDON(CNMMKFNGAMN AEIEEPKLJCO, Action<DMMCLNFFEJN> EKKHGACDHMG)
	{
		EDJFLPHPPOO CS_0024_003C_003E8__locals4 = new EDJFLPHPPOO();
		CS_0024_003C_003E8__locals4.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		JDCOBDCNKLP = AEIEEPKLJCO;
		HLBEMDFFEFE = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JDCOBDCNKLP.BBIPLPPPFFN);
		AGBIEHDPONB(HLBEMDFFEFE, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
		{
			CS_0024_003C_003E8__locals4.action?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(JDCOBDCNKLP.BBIPLPPPFFN, MDNIILLFDAD: false, 0L);
		OCPCPAPOHFG = num <= 0;
		FLMAELDAEOK(OCPCPAPOHFG);
	}

	public DMMCLNFFEJN(Transform NMMILDIJDLE, bool OCGOGGDCOFE)
		: base(NMMILDIJDLE, OCGOGGDCOFE)
	{
	}

	public new void CBIPHMHCHHI(bool HAGLNLAFGNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -11;
		/*Error near IL_0004: Unknown opcode: 0xAA*/;
	}
}
