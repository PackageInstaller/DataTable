using System.Collections.Generic;
using UnityEngine;

public class OIAHPOGOEDP : BGNHLBBMIAL
{
	private uint KKCEFCMAOEJ;

	private MMKNPKIIDFA KFMKGGBNAFL;

	private List<NLNOBANFGHG> DMDLPOAJLHA;

	protected override uint KOADEIGFGMP => KKCEFCMAOEJ;

	protected override List<NLNOBANFGHG> OGDBPDLFLEA => DMDLPOAJLHA;

	public override bool LCNBMABLKPC => true;

	public override void EJKACELDLFE()
	{
		JIGGOPONGPN(new MEEAPLAMAPD
		{
			JLOHPADANOA = KFMKGGBNAFL
		});
	}

	protected override void OBHDEJPIIHL()
	{
		NNABMOBNCML(DMDLPOAJLHA);
	}

	protected override bool FEIBPPLPJJF()
	{
		return true;
	}

	public override void KDOAIAJNBPB(uint OHIEAEDCIGB)
	{
		if (DMDLPOAJLHA == null)
		{
			return;
		}
		foreach (NLNOBANFGHG item in DMDLPOAJLHA)
		{
			item.CCHLCPIKCCH(OHIEAEDCIGB, IAFJDOGNNLM.JFDBEBMJNEE);
			if (item.AHJPDMPGKDO == 1001)
			{
				DebugDarKovCalculate.FAGIEJBBLFA(OHIEAEDCIGB, item.ACIBPBNJPFD, item.JMICAHDKNCE, item.NLFABMFOEDH, item.FMJHLHDGAPD);
			}
		}
	}

	public unsafe OIAHPOGOEDP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE3*/;
	}

	internal override KABMFHJOBHO OLGBGEFPJMO()
	{
		return DEOIGGBEGDB.ONAMGOJJOHF(KFMKGGBNAFL);
	}

	protected override void OLBDJFHGJFG()
	{
		OPDPDIECGLO(DMDLPOAJLHA);
	}

	public override void AIIBAAAOEDI()
	{
	}

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
		LEAICBGAHCB(DMDLPOAJLHA);
	}

	protected override void MHEEICBDOEE()
	{
		KFMKGGBNAFL = null;
		KKCEFCMAOEJ = 0u;
		if (DMDLPOAJLHA != null)
		{
			DMMLHHHGHOH(DMDLPOAJLHA);
			DMDLPOAJLHA.Clear();
			DMDLPOAJLHA = null;
		}
	}

	protected override void DMHFBALIHPG()
	{
		JGENOOKCDCF(DMDLPOAJLHA, OBLPGKNMAGO: true);
	}

	protected override void BLDAIEKGHJG()
	{
		JGENOOKCDCF(DMDLPOAJLHA, OBLPGKNMAGO: false);
	}

	public OIAHPOGOEDP FEFCMDCNIAL(uint MKCJOCBBDMM, uint CMIJCFHPPEM, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, List<DHBILMGKDOF> KDHMFJEPJAP = null, List<BKLKBBMDOEK> NAIJCLKMPEF = null, List<ALGPLACKJBH> GDOIMPJOAPF = null, Dictionary<uint, NLNOBANFGHG> ENJBHIMCLOE = null)
	{
		KKCEFCMAOEJ = MKCJOCBBDMM;
		if (KFMKGGBNAFL == null || (KFMKGGBNAFL != null && KFMKGGBNAFL.BOEJKPDMCBH != CMIJCFHPPEM))
		{
			KFMKGGBNAFL = new MMKNPKIIDFA
			{
				BOEJKPDMCBH = CMIJCFHPPEM,
				GPHDCFACILF = OPADFCOKLIM.AEMJODJAIPA(LLKOLAIIBDB)
			};
		}
		if (KDHMFJEPJAP != null)
		{
			foreach (DHBILMGKDOF item in KDHMFJEPJAP)
			{
				KFMKGGBNAFL.LGFMDEONNHI.Add(item);
			}
		}
		if (NAIJCLKMPEF != null)
		{
			foreach (BKLKBBMDOEK item2 in NAIJCLKMPEF)
			{
				KFMKGGBNAFL.LBGJIAPKMDE.Add(item2);
			}
		}
		if (GDOIMPJOAPF != null)
		{
			foreach (ALGPLACKJBH item3 in GDOIMPJOAPF)
			{
				KFMKGGBNAFL.PNEHGJGMHPK.Add(item3);
			}
		}
		if (ENJBHIMCLOE != null)
		{
			if (DMDLPOAJLHA == null)
			{
				DMDLPOAJLHA = new List<NLNOBANFGHG>();
			}
			foreach (NLNOBANFGHG value in ENJBHIMCLOE.Values)
			{
				DMDLPOAJLHA.Add(value);
			}
		}
		return this;
	}
}
