using System.Threading.Tasks;
using CommonFrameWork;

public class PKNKEAANPII : GMGHLOGLJHG
{
	protected override async void IAEAODFINFO()
	{
		JBPOEBBEHFG jBPOEBBEHFG = await FCGGHFDONJD();
		if (jBPOEBBEHFG != JBPOEBBEHFG.Success)
		{
			KJFBKFFEHOJ(jBPOEBBEHFG);
		}
		else
		{
			KJFBKFFEHOJ(await BGOLNFMFKPG());
		}
	}

	protected async Task<JBPOEBBEHFG> BGOLNFMFKPG()
	{
		(DDEHPPENKLP, ADACNNHIHMJ) tuple = await CNOMHCCAMCC<DDEHPPENKLP>(AFKDMDMGOAJ.MsgScDarkZonePrepared);
		if (tuple.Item2 != ADACNNHIHMJ.Success)
		{
			return JBPOEBBEHFG.Failed;
		}
		var (dDEHPPENKLP, _) = tuple;
		LBAGFFMFJLC.EHNMECKNNDO(dDEHPPENKLP.LKFDNAABKHC);
		LBAGFFMFJLC.LKIJOBODHDN(dDEHPPENKLP.ACDBIDFPPPC);
		LBAGFFMFJLC.DPOLKCMDGBF(JLDANEKNAAH: true);
		LBAGFFMFJLC.GJAJGDDCHCJ(MCAEACHGLJG.Normal);
		Singleton<IIPIBFFGLKH>.Instance.OCJJBDEFECM = dDEHPPENKLP.ELNACDAMPEL.Count;
		Singleton<IIPIBFFGLKH>.Instance.BABAMACGMOD = true;
		return JBPOEBBEHFG.Success;
	}

	protected virtual async Task<JBPOEBBEHFG> FCGGHFDONJD()
	{
		EEDPOPNBKBD oGCBNKODAJE = LBAGFFMFJLC.OGCBNKODAJE;
		JEKJFJHMDNA jEKJFJHMDNA = new JEKJFJHMDNA();
		if (oGCBNKODAJE.PAPJDGEPNMB != NODFEJPDEFA.DzRogue)
		{
			jEKJFJHMDNA.NNLNCDFHMCM.AddRange(oGCBNKODAJE.PJBBFJBCHIC);
			jEKJFJHMDNA.NJPHIOHJBJJ = oGCBNKODAJE.LHIPDFJONPK;
		}
		jEKJFJHMDNA.OJAABOLCFIE = oGCBNKODAJE.PAPJDGEPNMB;
		jEKJFJHMDNA.NIGNAOPNOIE = oGCBNKODAJE.DBOHNGAAECE;
		jEKJFJHMDNA.BJJDGJBHGNC = oGCBNKODAJE.ILPFBONJBCK;
		jEKJFJHMDNA.OBABGIKACIM = oGCBNKODAJE.OBABGIKACIM;
		jEKJFJHMDNA.BPLPIFDAPIE = oGCBNKODAJE.BPLPIFDAPIE;
		jEKJFJHMDNA.BOFNDDFNGMD = oGCBNKODAJE.JONOLPJOCKG;
		if (!(await OGFHOPDKPGI<GBMPANHBHBE, JEKJFJHMDNA>(jEKJFJHMDNA, FPDPCLKGMJF.Main)).MBMAABPMKGO())
		{
			return JBPOEBBEHFG.Failed;
		}
		return JBPOEBBEHFG.Success;
	}

	public PKNKEAANPII()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
