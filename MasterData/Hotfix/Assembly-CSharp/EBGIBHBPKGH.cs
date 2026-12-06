using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class EBGIBHBPKGH : PMMJFGFGAJG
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

	public EBGIBHBPKGH()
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

	public bool JPGGJIDOMLD(NOIBENINIII DKCCIKDMMLJ)
	{
		return JICGODOHJEM.BKOOEELFODE(DKCCIKDMMLJ, DNCPDCJEAIG, CABOLFFPIPE.RangeAuto, NBMOLDKLMIA.Hold).KMJFHKHIHJC == LKGCPLHEDDK.Success;
	}

	public void JHBDCDDEEDL(GFPKAOMCCAD BMBCCIFFPIA)
	{
		if (BMBCCIFFPIA is JEFCGIHHNED jEFCGIHHNED)
		{
			POHFKDOAKPA pOHFKDOAKPA = DNCPDCJEAIG.ENJLGCDCFFB<POHFKDOAKPA>();
			CAEDAECMNBG dataById = LKPKEOCIFAI.MCFPAEAAIAH.GetDataById(pOHFKDOAKPA.JPLPGLAMCNK);
			jEFCGIHHNED.PECLNHPENHM("Assets/_UI/UIRes/Atlas/Icon/Avatar/" + dataById.NICODGJNKBK + ".png");
		}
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

	public void POEBPNHADJM(in HashSet<GAOIAFMJJNA> DEEFGAJACKE)
	{
		DEEFGAJACKE.Add(GAOIAFMJJNA.UnitCharacter);
	}

	public virtual void HLJJBFMFKNL(NOIBENINIII JIDAPEJFCPB)
	{
		BADEFDBIIJB.HLJJBFMFKNL(DNCPDCJEAIG, JIDAPEJFCPB);
	}

	public void OPJBMLCLGDB(FHKMCLOJIBG CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN != null && CBJNHMPKKCN.DDIALIBMIKC != null)
		{
			MELNGAHFKKB dDIALIBMIKC = CBJNHMPKKCN.DDIALIBMIKC;
			JICGODOHJEM = dDIALIBMIKC.DFDGMMHKHGI;
			BADEFDBIIJB = dDIALIBMIKC.KMJFHKHIHJC;
			BADEFDBIIJB.PAPBEMBLBMO(JHBDCDDEEDL);
		}
	}

	public void DDPPCKBJBHN(NOIBENINIII AGFOOEIJDHF)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
		MOMJIPHNCLF();
	}

	public virtual void FIGBNJFFPAI(NOIBENINIII JIDAPEJFCPB)
	{
		BADEFDBIIJB.FIGBNJFFPAI(DNCPDCJEAIG, JIDAPEJFCPB);
	}
}
