using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CBCLNEEEMBL : PMMJFGFGAJG
{
	[CompilerGenerated]
	private NOIBENINIII HIJLKJFFFJM__BackingField;

	[CompilerGenerated]
	private GNJOLCEGFNA AKONANJFPND__BackingField;

	[CompilerGenerated]
	private JFKCECHCMMP ODCBMLEFBMK__BackingField;

	protected NOIBENINIII DNCPDCJEAIG
	{
		[CompilerGenerated]
		get
		{
			return HIJLKJFFFJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HIJLKJFFFJM__BackingField = value;
		}
	}

	protected GNJOLCEGFNA BADEFDBIIJB
	{
		[CompilerGenerated]
		get
		{
			return AKONANJFPND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AKONANJFPND__BackingField = value;
		}
	}

	protected JFKCECHCMMP JICGODOHJEM
	{
		[CompilerGenerated]
		get
		{
			return ODCBMLEFBMK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODCBMLEFBMK__BackingField = value;
		}
	}

	public virtual void FIGBNJFFPAI(NOIBENINIII JIDAPEJFCPB)
	{
		BADEFDBIIJB?.FIGBNJFFPAI(DNCPDCJEAIG, JIDAPEJFCPB);
	}

	private JFKCECHCMMP MHCABHOAEJN(JFKCECHCMMP CAKDIEMBMML)
	{
		NEJKOIBFJCH nEJKOIBFJCH = new NEJKOIBFJCH(CAKDIEMBMML);
		nEJKOIBFJCH.KEEGOIHEOEA(new LLBPKOCFBMB(1));
		return nEJKOIBFJCH;
	}

	private void GAMFMFIBBGN(in HashSet<GAOIAFMJJNA> DEEFGAJACKE)
	{
		POEBPNHADJM(in DEEFGAJACKE);
	}

	void PMMJFGFGAJG.POEBPNHADJM(in HashSet<GAOIAFMJJNA> DEEFGAJACKE)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GAMFMFIBBGN
		this.GAMFMFIBBGN(in DEEFGAJACKE);
	}

	public void HGGABMHKMLJ(NOIBENINIII JIDAPEJFCPB)
	{
		BADEFDBIIJB?.OGKBCFGKEBO(DNCPDCJEAIG, JIDAPEJFCPB, JMHJIGNADOP.FGKDCDDGFPB.NJPKMOCFDOH.FIPMAFFFCIK.BOCEMHBPBHO.InteractRange);
	}

	public void DDPPCKBJBHN(NOIBENINIII AGFOOEIJDHF)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
		MOMJIPHNCLF();
	}

	public CBCLNEEEMBL()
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

	private void ACJNOOCDJEL(List<JFKCECHCMMP> PACNGCELMEC, int JFDBEBMJNEE, JFKCECHCMMP OICAEJNKIED)
	{
		if (OICAEJNKIED is HPJOIOOJDEI hPJOIOOJDEI)
		{
			hPJOIOOJDEI.LMFDIBCAOKH(ACJNOOCDJEL);
			return;
		}
		if (OICAEJNKIED is NEJKOIBFJCH nEJKOIBFJCH)
		{
			nEJKOIBFJCH.KEEGOIHEOEA(new LLBPKOCFBMB(1));
			return;
		}
		JFKCECHCMMP value = MHCABHOAEJN(OICAEJNKIED);
		PACNGCELMEC.set_Item(JFDBEBMJNEE, value);
	}

	public virtual void HLJJBFMFKNL(NOIBENINIII JIDAPEJFCPB)
	{
		BADEFDBIIJB?.HLJJBFMFKNL(DNCPDCJEAIG, JIDAPEJFCPB);
		HGGABMHKMLJ(JIDAPEJFCPB);
	}

	public bool JPGGJIDOMLD(NOIBENINIII DKCCIKDMMLJ)
	{
		return JICGODOHJEM.BKOOEELFODE(DKCCIKDMMLJ, DNCPDCJEAIG, CABOLFFPIPE.RangeAuto, NBMOLDKLMIA.Hold).KMJFHKHIHJC == LKGCPLHEDDK.Success;
	}

	private void MOMJIPHNCLF()
	{
		CMPEJBMILLI cMPEJBMILLI = DNCPDCJEAIG.ENJLGCDCFFB<CGKHNJMOKCF>().AKFBPHIKGDJ;
		if (cMPEJBMILLI == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("没有交互物主表配置");
			return;
		}
		if (!KOGHHNJMGHO.LMKFPIAPCCP(cMPEJBMILLI.HAPNHDIJOAD, out var FKEIBFINEJB) && IAFIIOHONGP.MKAAGLIIIPI("proximity_interact_range:" + cMPEJBMILLI.IHCHOJFOAAJ))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"proximity_interact_range 中存在无法解析的搜索范围, id:{cMPEJBMILLI.IHCHOJFOAAJ}");
		}
		DNCPDCJEAIG.CAOAEDFGECI.MOMJIPHNCLF(FKEIBFINEJB);
	}

	public void OPJBMLCLGDB(MELNGAHFKKB CBJNHMPKKCN)
	{
		JICGODOHJEM = CBJNHMPKKCN.DFDGMMHKHGI;
		BADEFDBIIJB = CBJNHMPKKCN.KMJFHKHIHJC;
		if (!JICGODOHJEM.KICPMDMEJON<LLBPKOCFBMB>(out var _))
		{
			if (JICGODOHJEM is AGIDMJMDBGA aGIDMJMDBGA)
			{
				aGIDMJMDBGA.LMFDIBCAOKH(ACJNOOCDJEL);
				return;
			}
			JFKCECHCMMP iMBDBDFDNLH = MHCABHOAEJN(JICGODOHJEM);
			JICGODOHJEM = iMBDBDFDNLH;
		}
	}

	public void POEBPNHADJM(in HashSet<GAOIAFMJJNA> DEEFGAJACKE)
	{
		DEEFGAJACKE.Add(GAOIAFMJJNA.UnitCharacter);
		DEEFGAJACKE.Add(GAOIAFMJJNA.EnemyEntity);
	}
}
