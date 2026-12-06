using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class IOAMAEKGEEE : global::LPKNAOGAHDN<uint>
{
	private GNMONKGLIFA OMBEMCGNMFM;

	private BCBCGBMKDHJ JEFJGPFCHEJ;

	private List<KANCDGPDJMG> KIKDDGFINGB = new List<KANCDGPDJMG>();

	private KANCDGPDJMG NHCKPFNNJLG;

	private OIHIEBNKGOL MEMLFIGDLIO;

	private unsafe void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		if (NHCKPFNNJLG == null)
		{
			return;
		}
		Singleton<EJNANJKMKOA>.Instance.OPIHJCEBPKM(JEFJGPFCHEJ.LAAEEFGDILH, NHCKPFNNJLG.MAPBNAFHLBB, (bool JENJHNLHGFO) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected F8, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: stloc 182 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(double*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/% /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		});
	}

	public override void Update(float PHLIBECGKMO)
	{
	}

	private void DAMKHKPEJFA()
	{
		LABEOMEOMEL();
	}

	public override void AJLIMIOCPGD()
	{
		GIJKHKOKNJF();
		DOOKDDOEPED.BCPHLBJMDGK(HBNHOEKHIOH: false);
		for (int i = 0; i < KIKDDGFINGB.Count; i++)
		{
			KIKDDGFINGB.get_Item(i).GIINELPOPIP(BFKCHKNMDLJ: false);
		}
		KIKDDGFINGB.Clear();
		LABEOMEOMEL();
		OMBEMCGNMFM.AGHHMENBCAK(IDJOLHPECMD: false);
		DOOKDDOEPED.ALBEMEBGCDE();
		DOOKDDOEPED.BNBIBMPHCKD();
	}

	private bool IIIEEAKKODA(NJJIFINPNME PLBJLNMMDCI)
	{
		if (PLBJLNMMDCI.JCMDCMCCMAA == POCDCOEICMC.PlayerSide && !PLBJLNMMDCI.GJNBKCNCJEN)
		{
			OPMNBKMCBHA oPMNBKMCBHA = PLBJLNMMDCI.PBHFMDPNICM<OPMNBKMCBHA>();
			if (oPMNBKMCBHA != null && oPMNBKMCBHA.FHDDGKIGIJL(PNDKIMMLKGH.Teleport))
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private unsafe void NENFMBJJJAL(bool JENJHNLHGFO)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected F8, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 182 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(double*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/% /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void GIJKHKOKNJF()
	{
		DOOKDDOEPED.BDOCBDBCAGF(AIGFCOBHAFH);
		DOOKDDOEPED.EHBIPBODEAD(DAMKHKPEJFA);
		OMBEMCGNMFM.MHIFKOFDDHJ(null);
		OMBEMCGNMFM.ADFHDNKCOFO(null);
	}

	public override void GCOIBHGFMOC()
	{
	}

	public override void OALDFGABMCP(uint KBAGNMNNNFP)
	{
		DOOKDDOEPED.GDPPCLOPLCN();
		DOOKDDOEPED.ALBEMEBGCDE();
		OMBEMCGNMFM.AGHHMENBCAK(IDJOLHPECMD: true);
		OMBEMCGNMFM.CJGICGODKAP(KGLHBNLBMMA: true);
		OMBEMCGNMFM.NLIODEOLIOF(HOMJKCMHFCE.OEFJKLGKDEC(399453));
		OMBEMCGNMFM.BLJEBLHAODH(EFBEMALADAI.KOODHJPEOHI(), Singleton<EJNANJKMKOA>.Instance.CHDPHAJMCPC());
		OMBEMCGNMFM.NHMAEOLAHIN(NMBFAHLNFFF: false);
		JEFJGPFCHEJ = DOOKDDOEPED.MGGFPGCCHNP(KBAGNMNNNFP);
		List<NJJIFINPNME> list = Singleton<EJNANJKMKOA>.Instance.ODBOLPHDKGD();
		for (int i = 0; i < list.Count; i++)
		{
			NJJIFINPNME nJJIFINPNME = list.get_Item(i);
			if (IIIEEAKKODA(nJJIFINPNME))
			{
				KANCDGPDJMG item = DOOKDDOEPED.IBHEAHNHIII(nJJIFINPNME.OMLLHNECHED);
				KIKDDGFINGB.Add(item);
			}
		}
		for (int j = 0; j < KIKDDGFINGB.Count; j++)
		{
			KIKDDGFINGB.get_Item(j).GIINELPOPIP(BFKCHKNMDLJ: true);
		}
		DOOKDDOEPED.NBCFAMHFJIK();
		DOOKDDOEPED.BCPHLBJMDGK(HBNHOEKHIOH: true);
		BAPLPIKFMKH();
	}

	protected override void FAGHHFMMNLH()
	{
		OMBEMCGNMFM = DOOKDDOEPED.CAHMMIIADEC();
	}

	private unsafe void EIONBINDFLE(GameObject ILBHDFODPJI)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected F8, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 182 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(double*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/% /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void KIGENJKGMBJ()
	{
		if (MEMLFIGDLIO != null)
		{
			DOOKDDOEPED.JBKHGNOHEOA(MEMLFIGDLIO);
		}
	}

	private void LABEOMEOMEL()
	{
		NHCKPFNNJLG = null;
		KIGENJKGMBJ();
		OMBEMCGNMFM.NHMAEOLAHIN(NMBFAHLNFFF: false);
	}

	private void COLALCKILGI(uint ACPHHDMCGMP, uint CDEOKDFFKHP)
	{
		KIGENJKGMBJ();
		MEMLFIGDLIO = DOOKDDOEPED.ADNGOCHMMCL(JLHAODNNICJ.DotPlayer);
		MEMLFIGDLIO.PKBKGFGNFBL(DOOKDDOEPED, ACPHHDMCGMP, CDEOKDFFKHP, EOLEMADNBFN: true);
	}

	private void AIGFCOBHAFH(KANCDGPDJMG EENGCDJOFIM)
	{
		LABEOMEOMEL();
		if (IIIEEAKKODA(EENGCDJOFIM.HPJOBPOEPMB))
		{
			NHCKPFNNJLG = EENGCDJOFIM;
			COLALCKILGI(JEFJGPFCHEJ.DFBFJCBHAJE.AEDEGIPMMPG.OMLLHNECHED, NHCKPFNNJLG.MAPBNAFHLBB);
			OMBEMCGNMFM.NHMAEOLAHIN(NMBFAHLNFFF: true);
		}
	}

	private void BAPLPIKFMKH()
	{
		DOOKDDOEPED.ICALGJAODIE(AIGFCOBHAFH);
		DOOKDDOEPED.FKMLKKMLBEG(DAMKHKPEJFA);
		OMBEMCGNMFM.MHIFKOFDDHJ(IFIBHFNAELA);
		OMBEMCGNMFM.ADFHDNKCOFO(EIONBINDFLE);
	}
}
