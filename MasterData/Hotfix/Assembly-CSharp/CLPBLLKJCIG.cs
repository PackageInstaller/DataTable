using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class CLPBLLKJCIG : FMABEJIKOKB, FBEMHFJMCBL, IAOOPEPOJDO, KJKCOMAABEA, PBOANENAIOB
{
	public readonly global::GENBBHIBOKB<PFMAHPMJNBK> BECGPGAINKJ = new global::GENBBHIBOKB<PFMAHPMJNBK>();

	[CompilerGenerated]
	private bool AMJJEGKEKHO__BackingField;

	[CompilerGenerated]
	private CMPFHPLNELF HGMDICBGEGP__BackingField;

	private HashSet<uint> GMJFCBFJIOF = new HashSet<uint>();

	[CompilerGenerated]
	private List<FPMCGHHDJCP> BOBGGPPKOBG__BackingField = new List<FPMCGHHDJCP>();

	public bool FALCNCOFNKO
	{
		[CompilerGenerated]
		get
		{
			return AMJJEGKEKHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AMJJEGKEKHO__BackingField = value;
		}
	}

	public BDMBBEEBBJP MCJPFDOOONA => GIHKAGKCKEL;

	public CMPFHPLNELF IMGJCKONECM
	{
		[CompilerGenerated]
		get
		{
			return HGMDICBGEGP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGMDICBGEGP__BackingField = value;
		}
	}

	public List<FPMCGHHDJCP> MIFDHNPBDKI
	{
		[CompilerGenerated]
		get
		{
			return BOBGGPPKOBG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOBGGPPKOBG__BackingField = value;
		}
	}

	public void MNAMNMIPEKA(bool DCEJBBHADLK)
	{
		if (IMGJCKONECM != null && IMGJCKONECM is PBOANENAIOB pBOANENAIOB)
		{
			pBOANENAIOB.MNAMNMIPEKA(DCEJBBHADLK);
		}
	}

	public void FIGBNJFFPAI(BDMBBEEBBJP JIDAPEJFCPB)
	{
		IMGJCKONECM?.FIGBNJFFPAI(JIDAPEJFCPB);
	}

	public bool AINICGNNCEE()
	{
		if (IMGJCKONECM == null)
		{
			return false;
		}
		return IMGJCKONECM.AINICGNNCEE();
	}

	public override void Destroy()
	{
		IMGJCKONECM?.Destroy();
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.StateChange:
			IMGJCKONECM?.GEBLNEFJAEG(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC), (KEPKGPJDHAP)KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.MLFAICGELIL));
			break;
		case GNGCBBDALLC.RefreshPickTimes:
		{
			uint iNBEPFFJIJG = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			IMGJCKONECM?.FKLDFEAANNH(iNBEPFFJIJG);
			break;
		}
		case GNGCBBDALLC.SetPickCd:
			IMGJCKONECM?.IDPPJAEDFKG(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.PickFail:
			IMGJCKONECM?.PKFNCNHNAEE();
			break;
		case GNGCBBDALLC.EventState:
			if (IMGJCKONECM is HLCGEAKPPGK hLCGEAKPPGK)
			{
				hLCGEAKPPGK.PBPFCNDPFFJ((CKGMLKHKBNH)KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			}
			break;
		case GNGCBBDALLC.RefreshServerBagData:
			GIHKAGKCKEL.GCKMBLNNGPO?.DJGIEFHKCNL((FBEMHFJMCBL behaviour, PKMPPCKFFBA _update) =>
			{
				behaviour.BBMGCLPGEML(_update);
			}, GIHKAGKCKEL.EECLMFDFDOC);
			break;
		case GNGCBBDALLC.PickedItem:
			GIHKAGKCKEL.GCKMBLNNGPO?.DJGIEFHKCNL((FBEMHFJMCBL behaviour, PKMPPCKFFBA _update) =>
			{
				behaviour.IFPIJFKEAFN(_update);
			}, GIHKAGKCKEL.EECLMFDFDOC);
			break;
		}
	}

	public void ABBBNCGFAON()
	{
		IMGJCKONECM?.ABBBNCGFAON();
	}

	private void LKIBAKEGJIN()
	{
		if (IMGJCKONECM != null)
		{
			IMGJCKONECM.AALOOKGPCPP(MIFDHNPBDKI);
		}
	}

	public string GNMPPAOPFLM()
	{
		return $"服务器唯一ID({MCJPFDOOONA.EJNJEKKMDMC}), 客户端唯一ID({MCJPFDOOONA.JIKEGFMPGMP})";
	}

	public override void Init()
	{
		LKIBAKEGJIN();
	}

	public void BEMEONBGEAC(CMPFHPLNELF LBAGFFMFJLC)
	{
		IMGJCKONECM = LBAGFFMFJLC;
		IMGJCKONECM.DNGOOEBKGBL(this);
	}

	public void BBMGCLPGEML(PKMPPCKFFBA CDIIEDDILEP)
	{
		if (IMGJCKONECM != null && IMGJCKONECM is LBLOGPKEDLI lBLOGPKEDLI)
		{
			lBLOGPKEDLI.BBMGCLPGEML(CDIIEDDILEP);
		}
	}

	public void IEFOAMLCBKL()
	{
		foreach (uint item in GMJFCBFJIOF)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item, out var PLJIMODMACH))
			{
				PLJIMODMACH.KGEIICEKNJL?.OILIDOBNLJD(this);
			}
		}
		GMJFCBFJIOF.Clear();
	}

	public void IFPIJFKEAFN(PKMPPCKFFBA CDIIEDDILEP)
	{
		if (IMGJCKONECM != null && IMGJCKONECM is LBLOGPKEDLI lBLOGPKEDLI)
		{
			lBLOGPKEDLI.IFPIJFKEAFN(CDIIEDDILEP);
		}
	}

	public bool HDAOKPHDAHF(uint MKCJOCBBDMM)
	{
		return GMJFCBFJIOF.Contains(MKCJOCBBDMM);
	}

	public void HLJJBFMFKNL(BDMBBEEBBJP JIDAPEJFCPB)
	{
		IMGJCKONECM?.HLJJBFMFKNL(JIDAPEJFCPB);
	}

	public bool KGAIBFLFONA(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (MCJPFDOOONA.BMCIMKEPKIP)
		{
			return false;
		}
		if (MCJPFDOOONA.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (IMGJCKONECM == null)
		{
			return false;
		}
		return IMGJCKONECM.PHBHPOGLEHJ(LHNLBNABPBD);
	}

	public bool BHKPIMKOLLF(BDMBBEEBBJP LHNLBNABPBD, out bool PLDNADKNAIA)
	{
		if (!GIHKAGKCKEL.EECLMFDFDOC.MNEFOBDNBMD)
		{
			PLDNADKNAIA = false;
			return false;
		}
		if (BECGPGAINKJ.IJPBNGKKNBN(PFMAHPMJNBK.WaitAutoSending))
		{
			PLDNADKNAIA = false;
			return true;
		}
		if (LHNLBNABPBD.BINOPALHLCI)
		{
			PLDNADKNAIA = BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.MMFOJPGINHO(14u);
			return true;
		}
		if (LHNLBNABPBD.EOOGFICNNAN == CCPAMCMKACC.Car)
		{
			PLDNADKNAIA = true;
			return true;
		}
		PLDNADKNAIA = false;
		return false;
	}

	public void OLCNOIEEIAH()
	{
		BECGPGAINKJ.HHMAJHLPDKB(PFMAHPMJNBK.WaitAutoSending);
	}

	public void HKIGNENHJCO(uint MKCJOCBBDMM, bool DJDEMLDMDHL)
	{
		bool flag = false;
		if (!((!DJDEMLDMDHL) ? GMJFCBFJIOF.Remove(MKCJOCBBDMM) : GMJFCBFJIOF.Add(MKCJOCBBDMM)))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"SetCheckPass failed ! SetId:{MKCJOCBBDMM}, CheckPass:{DJDEMLDMDHL}");
		}
	}

	public void BBJNDLDCFMP()
	{
		BECGPGAINKJ.DDFFPKBKAHM(PFMAHPMJNBK.WaitAutoSending);
	}

	public float HAAMHFDLLGF()
	{
		if (IMGJCKONECM == null)
		{
			return 0f;
		}
		return IMGJCKONECM.HAAMHFDLLGF();
	}

	public CLPBLLKJCIG(BDMBBEEBBJP LHNLBNABPBD, CMPFHPLNELF LBAGFFMFJLC)
		: base(LHNLBNABPBD)
	{
		BEMEONBGEAC(LBAGFFMFJLC);
	}

	public bool FKKGGOBGFKE(BDMBBEEBBJP JIDAPEJFCPB, float BNBMJLCNGLL)
	{
		if (IMGJCKONECM != null)
		{
			return IMGJCKONECM.KOJCPNHKJHO(JIDAPEJFCPB, BNBMJLCNGLL);
		}
		return true;
	}

	public void OJGGEIBIOOG()
	{
		IMGJCKONECM?.OJGGEIBIOOG();
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (IMGJCKONECM != null && IMGJCKONECM is KJKCOMAABEA kJKCOMAABEA)
		{
			kJKCOMAABEA.GMLIDEGFIOM(PHLIBECGKMO, FFABEPFMOEI);
		}
	}

	public bool EKCAGFBKGCJ()
	{
		if (!AINICGNNCEE())
		{
			return false;
		}
		return true;
	}

	public void GGHJDMHBNOE()
	{
		IMGJCKONECM?.GGHJDMHBNOE();
	}
}
