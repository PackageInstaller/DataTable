using System.Collections.Generic;
using CommonFrameWork;
using DarKov.UI;
using UnityEngine;

public class DCMPKBPHLAH : global::ANCBEFNHEDD<NENJIEOHKEH>, AGJEOIJMICO
{
	private FJBKPGJHANE IFKPAOMFCIJ;

	private bool ALHIHPABMCC;

	private Vector3 EKNPNIDDKMI;

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI CKAAEELGKDP)
	{
		IFKPAOMFCIJ = AJEIKDPGGEK.FLFJNKKPLDJ();
		IFKPAOMFCIJ.ENGADFKMDHK();
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		pMNDGJJMIOH.BHGFJIGNHLI.HMBDEOJNJML.BKLNOBHICGJ(HIGMNDCNEMC);
		pMNDGJJMIOH.BHGFJIGNHLI.CNDOKKJHIAN.BKLNOBHICGJ(LNMIIGCFLBK);
		pMNDGJJMIOH.OOAMFGHCGLH.BMHOHLKEOAF.BKLNOBHICGJ(LJPJDPECAGI);
	}

	private void HIGMNDCNEMC()
	{
		GHGGHEAOGMP gOOJKACKHMK = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK;
		gOOJKACKHMK.EMJFEAFOMEO(out var BLBNLLEOMPI);
		List<(uint, int)> list = new List<(uint, int)>();
		int fNABKCDNAAD = -1;
		if (BLBNLLEOMPI != null)
		{
			foreach (KeyValuePair<uint, uint> item in BLBNLLEOMPI)
			{
				list.Add((item.Key, (int)item.Value));
				if (item.Key == gOOJKACKHMK.CPBBIOMDJFD.NJDOHPDMNOG)
				{
					fNABKCDNAAD = list.Count - 1;
				}
			}
		}
		MGMEGBDKEPF(list, fNABKCDNAAD);
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (ALHIHPABMCC)
		{
			Vector3 vector = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
			Vector3 vector2 = vector - EKNPNIDDKMI;
			EKNPNIDDKMI = vector;
			Vector2 lNMBPJHDCHD = new Vector2(vector2.x, 0f - vector2.y);
			IFKPAOMFCIJ?.OCCJGMCEKJB(lNMBPJHDCHD);
		}
	}

	public unsafe void MGMEGBDKEPF(List<(uint itemId, int num)> FJCKKPPFOEF, int FNABKCDNAAD = -1)
	{
		DarKovCursor.OCFCFLOIGBC(GKOADLMBFME.DBGNCHIOPAJ, HKELMGOHKCH.RadialMenu);
		ALHIHPABMCC = true;
		EKNPNIDDKMI = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
		IFKPAOMFCIJ.PGGIPMNNIKI(FJCKKPPFOEF, FNABKCDNAAD, ADLCCKBEOEC.Bullet, (List<(uint itemId, int num)> list, int i) =>
		{
			//IL_0005: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0007: Stack underflow*/ < (int)checked((ushort)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/&& /*Error near IL_0012: Stack underflow*/<= /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			_ = 6;
			/*Error near IL_0014: ldloca 234 (out-of-bounds)*/;
			/*Error near IL_0016: Invalid branch target*/;
		});
	}

	private void LJPJDPECAGI(uint NHLLDNKMFMG, uint GCJPMPHCKAN)
	{
		if (ALHIHPABMCC)
		{
			HIGMNDCNEMC();
		}
	}

	private void LNMIIGCFLBK(bool BBIDFCCAKMM)
	{
		DarKovCursor.DPFEIGDGFFM(GKOADLMBFME.DBGNCHIOPAJ);
		ALHIHPABMCC = false;
		IFKPAOMFCIJ.OFCHJEBIIKP(BBIDFCCAKMM);
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		pMNDGJJMIOH.BHGFJIGNHLI.HMBDEOJNJML.MODICEEOPPK(HIGMNDCNEMC);
		pMNDGJJMIOH.BHGFJIGNHLI.CNDOKKJHIAN.MODICEEOPPK(LNMIIGCFLBK);
		pMNDGJJMIOH.OOAMFGHCGLH.BMHOHLKEOAF.MODICEEOPPK(LJPJDPECAGI);
		IFKPAOMFCIJ.MHEEICBDOEE();
	}
}
