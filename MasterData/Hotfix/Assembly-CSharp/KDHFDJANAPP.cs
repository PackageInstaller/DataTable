using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using SuperScrollView;
using UnityEngine;

public class KDHFDJANAPP : OGCELHEDEOL
{
	public static int CDNHHGCEBPD;

	private ComScreenItemV2RemouldPluginBase DEHEFBAMMLN;

	private List<FKLGDKPLALF> MOLLBAIAKEA = new List<FKLGDKPLALF>();

	private HashSet<LoopGridViewItem> EMKCHPKGLPF = new HashSet<LoopGridViewItem>();

	public override void OOBMAFNFHCM()
	{
		DEHEFBAMMLN.ELJBEGGFCNM(Singleton<LIKELBFEHGG>.Instance.JFBEMOLGKOO());
		DEHEFBAMMLN.LGCNDICBEGJ();
		DEHEFBAMMLN.HJGEEPHJFBJ();
	}

	public override void LCLBPPALKCI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((uint[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] > 2)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HLJGLJDHNLF()
	{
		MOLLBAIAKEA.Clear();
		List<FKLGDKPLALF> list = DEHEFBAMMLN.FNOOFEDENDP() as List<FKLGDKPLALF>;
		for (int i = 0; i < list.Count; i++)
		{
			MOLLBAIAKEA.Add(list.get_Item(i));
		}
		CIKOMNEDFOD.EJOBBEIIKCP(MOLLBAIAKEA.Count, (int)LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(99L).GPOMDCDLLJJ);
		CIKOMNEDFOD.LEAFIDEGJOA(MOLLBAIAKEA.Count == 0);
		CIKOMNEDFOD.GNKHACPHJAH(MOLLBAIAKEA.Count);
		CIKOMNEDFOD.LEIOLHOIMBN();
		CIKOMNEDFOD.NFOJOEBOLNA(CDNHHGCEBPD);
		foreach (LoopGridViewItem item in EMKCHPKGLPF)
		{
			(item.DMLAAAJAFLL as MJHJCPICCOD)?.KAEKFEPMOGF(item.CKBCDPFIMLH == CDNHHGCEBPD);
		}
	}

	public unsafe override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		CIKOMNEDFOD.NFFCHAAKGHF(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: true);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: true);
		CIKOMNEDFOD.JMHDNEKCGIL(HOMJKCMHFCE.OEFJKLGKDEC(398036));
		CIKOMNEDFOD.IJLCPDBIFMK(KFPHNKPNIPP, IBKHNIKNMJB);
		CDNHHGCEBPD = -1;
		MOLLBAIAKEA = Singleton<LIKELBFEHGG>.Instance.JFBEMOLGKOO();
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.JJEPDEHBGLI(CIKOMNEDFOD.ADOAMOFNPGJ(), MOLLBAIAKEA, HLJGLJDHNLF);
		DEHEFBAMMLN.MJDAJBNFPFI(() =>
		{
			CIKOMNEDFOD.CPOPOICFLFE(NMBFAHLNFFF: true, () =>
			{
				DEHEFBAMMLN.OFBLAKBJHLF();
			});
		});
		DEHEFBAMMLN.SortId = 250048;
		DEHEFBAMMLN.PMCDMBHKPJN(() =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ <= 1)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid metadata token*/;
		});
		DEHEFBAMMLN.LGCNDICBEGJ();
		CIKOMNEDFOD.ENDPJDEKBAC().OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void LNHCEPMDKHO()
	{
		CIKOMNEDFOD.CPOPOICFLFE(NMBFAHLNFFF: true, () =>
		{
			DEHEFBAMMLN.OFBLAKBJHLF();
		});
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		CIKOMNEDFOD.IJLCPDBIFMK(null, null);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		CIKOMNEDFOD.LEAFIDEGJOA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: false);
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
		}
		DEHEFBAMMLN = null;
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		CDNHHGCEBPD = -1;
		MOLLBAIAKEA.Clear();
		MOLLBAIAKEA = null;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		if (JFDBEBMJNEE < MOLLBAIAKEA.Count)
		{
			FKLGDKPLALF fKLGDKPLALF = MOLLBAIAKEA.get_Item(JFDBEBMJNEE);
			if (FDMMKGKDJHI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
			{
				mJHJCPICCOD.ANNIBBKJHLA(fKLGDKPLALF.EJNJEKKMDMC, fKLGDKPLALF.EEIHHPDOLBF, fKLGDKPLALF.NLCEOGLCJCH, fKLGDKPLALF.AAFADPIBLFO, fKLGDKPLALF.CJDBGAAANPA, null, IEIJKAKKJDO: true, EOIFINEGPDO: true);
				mJHJCPICCOD.KAEKFEPMOGF(JFDBEBMJNEE == CDNHHGCEBPD);
			}
		}
	}

	public KDHFDJANAPP(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
		: base(NMMILDIJDLE, ONMOPBIIKHF, IIHMKDNGOAA)
	{
	}

	[CompilerGenerated]
	private void HFJCGICFAPD()
	{
		DEHEFBAMMLN.OFBLAKBJHLF();
	}

	[CompilerGenerated]
	private unsafe void GGEMHKNLEED()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ <= 1)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Invalid metadata token*/;
	}

	private void KFPHNKPNIPP(LoopGridViewItem FDMMKGKDJHI)
	{
		FDMMKGKDJHI.DMLAAAJAFLL = new MJHJCPICCOD(FDMMKGKDJHI.HEBBAPGFALO);
		EMKCHPKGLPF.Add(FDMMKGKDJHI);
	}
}
