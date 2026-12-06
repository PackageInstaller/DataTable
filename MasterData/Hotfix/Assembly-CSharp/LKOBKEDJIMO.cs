using System.Collections.Generic;
using UnityEngine;

public class LKOBKEDJIMO : BGNHLBBMIAL
{
	private uint KKCEFCMAOEJ;

	private MKCHKADOGFN OJJGINDBBGO;

	protected override ulong BAHHJJOIEJL => OJJGINDBBGO?.HFECNFHCGGM ?? 0;

	protected override uint KOADEIGFGMP => KKCEFCMAOEJ;

	public override bool LCNBMABLKPC => true;

	public override void AIIBAAAOEDI()
	{
	}

	public unsafe LKOBKEDJIMO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE3*/;
	}

	protected override void BLDAIEKGHJG()
	{
	}

	protected override void MHEEICBDOEE()
	{
		OJJGINDBBGO = null;
		KKCEFCMAOEJ = 0u;
	}

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
	}

	public LKOBKEDJIMO FEFCMDCNIAL(uint MKCJOCBBDMM, ulong KOKKEMABOMA, Vector3 BMNOGOLJEKG, int KKLLNAOJDIL, List<DLOFIDEBDKI> KDHMFJEPJAP = null)
	{
		KKCEFCMAOEJ = MKCJOCBBDMM;
		OJJGINDBBGO = new MKCHKADOGFN
		{
			HFECNFHCGGM = KOKKEMABOMA,
			ONOLMKNAOJE = BMNOGOLJEKG.AEMJODJAIPA(),
			EAEOCKOMKAO = KKLLNAOJDIL
		};
		if (KDHMFJEPJAP != null)
		{
			foreach (DLOFIDEBDKI item in KDHMFJEPJAP)
			{
				OJJGINDBBGO.LGFMDEONNHI.Add(item);
			}
		}
		return this;
	}

	public override void EJKACELDLFE()
	{
		JIGGOPONGPN(new MEEAPLAMAPD
		{
			BBIPLPPPFFN = OJJGINDBBGO
		});
	}

	protected override bool FEIBPPLPJJF()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
