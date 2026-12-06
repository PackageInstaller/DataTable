using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

public abstract class JMKLFMHKNJN : IFAGNBBCIOJ
{
	private float NDLCNIDOGAJ;

	private float BMOLINMGGPM;

	public bool LNNLPNAHFGH;

	public JMKLFMHKNJN BAJPKLKHOBA;

	[CompilerGenerated]
	private Transform NLPICDMLKGH__BackingField;

	protected NNIOMOPACHA[] FIAMIBIEHKK;

	private Dictionary<KHGDKGNNICC, List<BBOBJLCHAOD>> FHNCOBPMLAF = new Dictionary<KHGDKGNNICC, List<BBOBJLCHAOD>>();

	private bool AGKJICILPID;

	protected List<NFMHDNEAOKM> OJPCAFJBMDI = new List<NFMHDNEAOKM>();

	public LKLMENKHLFH MPNGHKMLHOM;

	public int BFNCILJPLCF;

	public int OBMPCABEPHF;

	public int MLKOGLOMDBP = -1;

	public int IBNMGALKKCO;

	public List<int> AFLLCLIDPHL = new List<int>();

	protected List<uint> ILKJFHIIFGI = new List<uint>();

	protected List<EABFGOFLDAK> DEDCBHFBOGK = new List<EABFGOFLDAK>();

	private Dictionary<NBCKPKBLDHA, List<ANKGNOJFCMD>> EHCEIFMKJEP = new Dictionary<NBCKPKBLDHA, List<ANKGNOJFCMD>>();

	private List<GEJDDAMFEIB> GEIOAAGINNP = new List<GEJDDAMFEIB>();

	private CGALNBFDKDL POMLIGNNHIF;

	public abstract JNJPLOALDLK AFBJKPILLPH { get; }

	public abstract string MLKAKGIKFBM { get; }

	public Transform NPOBPNMFFBB
	{
		[CompilerGenerated]
		get
		{
			return NLPICDMLKGH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NLPICDMLKGH__BackingField = value;
		}
	}

	public bool ECNLBLFMABN
	{
		get
		{
			FHNCOBPMLAF.TryGetValue(KHGDKGNNICC.Invincible, out var value);
			if (value != null)
			{
				return value.Count > 0;
			}
			return false;
		}
	}

	public virtual void GGMBBFPLMHH()
	{
		OBMPCABEPHF = 0;
		NBDIBENMLOH();
		ILKJFHIIFGI.Clear();
		for (int i = 0; i < DEDCBHFBOGK.Count; i++)
		{
			if (DEDCBHFBOGK.get_Item(i) is DOEPHGHHFGM dOEPHGHHFGM)
			{
				if (!dOEPHGHHFGM.OKLNJCJIEMN)
				{
					dOEPHGHHFGM.CFGCFGIJEAN();
					continue;
				}
				TickManager.IMEHFOJFKKB.BJNEOJNPEPI(dOEPHGHHFGM);
				dOEPHGHHFGM.EKAPGCHIKMP(HBDBPEHOLAP: true);
			}
			else if (DEDCBHFBOGK.get_Item(i) is JGJBDCBPIIK mPDPCLPCCKI)
			{
				TickManager.IMEHFOJFKKB.BJNEOJNPEPI(mPDPCLPCCKI);
			}
		}
		foreach (KeyValuePair<NBCKPKBLDHA, List<ANKGNOJFCMD>> item in EHCEIFMKJEP)
		{
			for (int j = 0; j < item.Value.Count; j++)
			{
				if (item.Value.get_Item(j).LICBEEKJNFM.DDLCEIHIBFF)
				{
					item.Value.get_Item(j).EKAPGCHIKMP(HBDBPEHOLAP: true, LCLMAJGCADD: true);
				}
			}
		}
		DEDCBHFBOGK.Clear();
		EHCEIFMKJEP.Clear();
		NPOBPNMFFBB = null;
		BAJPKLKHOBA = null;
		LNNLPNAHFGH = false;
		NDLCNIDOGAJ = 0f;
		BMOLINMGGPM = 0f;
		foreach (KeyValuePair<KHGDKGNNICC, List<BBOBJLCHAOD>> item2 in FHNCOBPMLAF)
		{
			List<BBOBJLCHAOD> value = item2.Value;
			for (int k = 0; k < value.Count; k++)
			{
				TickManager.IMEHFOJFKKB.BJNEOJNPEPI(value.get_Item(k) as JGJBDCBPIIK);
			}
		}
		FHNCOBPMLAF.Clear();
		GEIOAAGINNP.Clear();
		AFLLCLIDPHL.Clear();
		POMLIGNNHIF = null;
		GDJOFPBCPPH();
	}

	public virtual void HHDHEEPJKHB()
	{
		Singleton<FOIODEOPAEC>.Instance.GBCNPCHKCBF(this);
	}

	public void BBKIFAAJKLO(uint IHCHOJFOAAJ)
	{
		ILKJFHIIFGI.Add(IHCHOJFOAAJ);
	}

	public bool LADOMFNPHAO()
	{
		return NDLCNIDOGAJ <= 0f;
	}

	public float GKDAGPBODOB()
	{
		return NDLCNIDOGAJ + BMOLINMGGPM;
	}

	public void KPCBIGPMEIM(NFMHDNEAOKM FKFJGGJJNIP)
	{
		OJPCAFJBMDI.Add(FKFJGGJJNIP);
	}

	public virtual void MPCNKJNKGOL(uint IHCHOJFOAAJ)
	{
	}

	public void FMHOOJFGPFB(NBCKPKBLDHA PEDPBELODOD, ANKGNOJFCMD MGECHKNIMJO)
	{
		if (!EHCEIFMKJEP.TryGetValue(PEDPBELODOD, out var value))
		{
			value = new List<ANKGNOJFCMD>();
			EHCEIFMKJEP.Add(PEDPBELODOD, value);
		}
		value.Add(MGECHKNIMJO);
	}

	public void NBDIBENMLOH()
	{
		for (int num = OJPCAFJBMDI.Count - 1; num >= 0; num--)
		{
			NFMHDNEAOKM nFMHDNEAOKM = OJPCAFJBMDI.get_Item(num);
			DOEPHGHHFGM dOEPHGHHFGM = KDNBBLIJDNL(nFMHDNEAOKM);
			if (dOEPHGHHFGM != null && !dOEPHGHHFGM.OKLNJCJIEMN)
			{
				dOEPHGHHFGM.CFGCFGIJEAN();
				OJPCAFJBMDI.RemoveAt(num);
			}
			else
			{
				if (nFMHDNEAOKM != null && nFMHDNEAOKM.OEHBJHOIKDN != null)
				{
					nFMHDNEAOKM.PKOMMMIOICP?.FHODCLEFDJP();
					nFMHDNEAOKM.PKOMMMIOICP?.PCIKKIOHMNI();
					Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().HKFGPOFGBAB(nFMHDNEAOKM.LJOKKHADJFE, nFMHDNEAOKM.OEHBJHOIKDN);
				}
				Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().DBFCMEMBCKD(nFMHDNEAOKM);
				OJPCAFJBMDI.RemoveAt(num);
			}
		}
	}

	private DOEPHGHHFGM KDNBBLIJDNL(NFMHDNEAOKM DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return null;
		}
		for (int i = 0; i < DEDCBHFBOGK.Count; i++)
		{
			if (DEDCBHFBOGK.get_Item(i) is DOEPHGHHFGM dOEPHGHHFGM && dOEPHGHHFGM.GEKMPCCMJFK() == DMLAAAJAFLL)
			{
				return dOEPHGHHFGM;
			}
		}
		return null;
	}

	public bool LMJDAGLJBEC(IPIFBFAEOOO JKNGHMEGEDL)
	{
		List<EABFGOFLDAK> list = DIKKGLMDMIN();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).JNJMGPMMKMM == PJAIJCGIBEH.SkillResult && list.get_Item(i) == JKNGHMEGEDL)
			{
				return true;
			}
		}
		return false;
	}

	public int KLLDPAFPGPD(int JDIOPLGDMBD)
	{
		for (int i = 0; i < DEDCBHFBOGK.Count; i++)
		{
			if (DEDCBHFBOGK.get_Item(i) is AIAMOKHKEJG)
			{
				AIAMOKHKEJG aIAMOKHKEJG = DEDCBHFBOGK.get_Item(i) as AIAMOKHKEJG;
				if (aIAMOKHKEJG.JDNBNOOPFOA() == JDIOPLGDMBD)
				{
					return aIAMOKHKEJG.CKFJEAHGBBK();
				}
			}
		}
		return 0;
	}

	public bool IMDPDIPEMOD(int INBEPFFJIJG, int ANHLKODNBDP, JMKLFMHKNJN HMBPHAKPELD)
	{
		if (POMLIGNNHIF == null)
		{
			return false;
		}
		if (POMLIGNNHIF.MPHHMBBAMOB >= INBEPFFJIJG && ((1 << ANHLKODNBDP) & POMLIGNNHIF.MBBPGMPNLKM) > 0)
		{
			POMLIGNNHIF.MPHHMBBAMOB -= INBEPFFJIJG;
			if (POMLIGNNHIF.MPHHMBBAMOB <= 0)
			{
				POMLIGNNHIF.MPHHMBBAMOB = 0;
				JMKLFMHKNJN jMKLFMHKNJN = null;
				if (POMLIGNNHIF.GPKFJNBHPEA == 0)
				{
					jMKLFMHKNJN = POMLIGNNHIF.CJFMKBOELMI;
				}
				else if (POMLIGNNHIF.GPKFJNBHPEA == 1)
				{
					jMKLFMHKNJN = HMBPHAKPELD;
				}
				else if (POMLIGNNHIF.GPKFJNBHPEA == 2)
				{
					jMKLFMHKNJN = POMLIGNNHIF.HDNOFLPMLOE;
				}
				if (jMKLFMHKNJN != null && !jMKLFMHKNJN.LNNLPNAHFGH)
				{
					Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)POMLIGNNHIF.NKADKGAMLLJ, jMKLFMHKNJN);
				}
				for (int i = 0; i < GEIOAAGINNP.Count; i++)
				{
					if (GEIOAAGINNP.get_Item(i).EPPBMNECGHD.GHNIPGEEMII == 13)
					{
						GEIOAAGINNP.get_Item(i).EKAPGCHIKMP(OAOGNLALFOE: true);
					}
				}
			}
			return true;
		}
		return false;
	}

	public bool LADEFIDHCGF(GEJDDAMFEIB ANMBONNBGFA)
	{
		if (IBDMPMCICHH().IndexOf(ANMBONNBGFA) > -1)
		{
			return true;
		}
		return false;
	}

	public void MLMPJDHJPDC(float DFEOLOMNKLF)
	{
		BMOLINMGGPM = DFEOLOMNKLF;
	}

	public float BJGCMDALLIH()
	{
		return NDLCNIDOGAJ;
	}

	public List<EABFGOFLDAK> DIKKGLMDMIN()
	{
		return DEDCBHFBOGK;
	}

	public void NFGCAEFKAJH(GEJDDAMFEIB ANMBONNBGFA)
	{
		GEIOAAGINNP.Remove(ANMBONNBGFA);
	}

	public void GCLLBDNKIEK(GEJDDAMFEIB ANMBONNBGFA)
	{
		GEIOAAGINNP.Add(ANMBONNBGFA);
	}

	public virtual void IEPOHNAOPPK(float CJEEBPIAIHK)
	{
		if (ECNLBLFMABN && CJEEBPIAIHK < 0f)
		{
			return;
		}
		if (CJEEBPIAIHK > 0f)
		{
			float num = OPODKNHGLMD(LKLMENKHLFH.HpMax);
			if (num < NDLCNIDOGAJ + CJEEBPIAIHK)
			{
				if (OPODKNHGLMD(LKLMENKHLFH.ChangeToSheildHp) > 0f)
				{
					BMLDEGDCGMI(NDLCNIDOGAJ + CJEEBPIAIHK - num);
				}
				if (NDLCNIDOGAJ < num)
				{
					MLKOGLOMDBP = 0;
					IBNMGALKKCO = 1;
				}
				NDLCNIDOGAJ = num;
			}
			else
			{
				MLKOGLOMDBP = 0;
				IBNMGALKKCO = 1;
				NDLCNIDOGAJ += CJEEBPIAIHK;
			}
		}
		else
		{
			IBNMGALKKCO = 2;
			BMLDEGDCGMI(CJEEBPIAIHK);
			if (CBIOPCCOCMM() < 0f)
			{
				NDLCNIDOGAJ += BMOLINMGGPM;
				MLMPJDHJPDC(0f);
			}
		}
		if (NDLCNIDOGAJ < 0f)
		{
			NDLCNIDOGAJ = 0f;
		}
	}

	public List<ANKGNOJFCMD> GBNIJONFLOD(NBCKPKBLDHA PEDPBELODOD)
	{
		EHCEIFMKJEP.TryGetValue(PEDPBELODOD, out var value);
		return value;
	}

	public void HHNOAILBKEH(JMKLFMHKNJN GEEIOAEFEIG)
	{
		_ = ECNLBLFMABN;
	}

	public void CDODILIPJKH(LKLMENKHLFH PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		FIAMIBIEHKK[(int)PAPJDGEPNMB].HKLMIDDLBAG = IMBDBDFDNLH;
	}

	public virtual void IGCMJPNGHLO(LKLMENKHLFH OLLFOONEOBL, HOFJKJCOKHO LDAAMIJPECN, float IMBDBDFDNLH, bool KNHDHCFMOGN = false)
	{
		FIAMIBIEHKK[(int)OLLFOONEOBL].KKDPKKJAADO(LDAAMIJPECN, IMBDBDFDNLH);
		if (OLLFOONEOBL == LKLMENKHLFH.HpMax)
		{
			float num = OPODKNHGLMD(LKLMENKHLFH.HpMax);
			if (NDLCNIDOGAJ > num)
			{
				HLOFELBABKB.CHAENMGOPIE(-(int)(NDLCNIDOGAJ - num));
			}
		}
		if (!KNHDHCFMOGN)
		{
			MPNGHKMLHOM = OLLFOONEOBL;
			BFNCILJPLCF = ((IMBDBDFDNLH > 0f) ? 1 : 2);
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AttrChange, this, this);
		}
	}

	public void EMFMNCDAPEC(KHGDKGNNICC OIFBMHPLAGA, BBOBJLCHAOD FBKDAMFDNKN)
	{
		if (!FHNCOBPMLAF.TryGetValue(OIFBMHPLAGA, out var value))
		{
			value = new List<BBOBJLCHAOD>();
			FHNCOBPMLAF.Add(OIFBMHPLAGA, value);
		}
		value.Add(FBKDAMFDNKN);
	}

	public void PEFGBFCCCDI(LKLMENKHLFH PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		FIAMIBIEHKK[(int)PAPJDGEPNMB].PEFGBFCCCDI(IMBDBDFDNLH);
	}

	public virtual void AHPPCKAIMPI(Transform PPJGFEAOAKE)
	{
		NPOBPNMFFBB = PPJGFEAOAKE;
		HLOFELBABKB.JMAMDKGHJHI(this, NPOBPNMFFBB);
	}

	public NFMHDNEAOKM HBKCIKDGMOE(string LJOKKHADJFE)
	{
		for (int i = 0; i < OJPCAFJBMDI.Count; i++)
		{
			NFMHDNEAOKM nFMHDNEAOKM = OJPCAFJBMDI.get_Item(i);
			if (nFMHDNEAOKM != null && nFMHDNEAOKM.OEHBJHOIKDN != null && nFMHDNEAOKM.LJOKKHADJFE == LJOKKHADJFE)
			{
				return nFMHDNEAOKM;
			}
		}
		return null;
	}

	public void PDIBKJCPEKK(KHGDKGNNICC OIFBMHPLAGA, BBOBJLCHAOD FBKDAMFDNKN)
	{
		if (FHNCOBPMLAF.TryGetValue(OIFBMHPLAGA, out var value))
		{
			value.Remove(FBKDAMFDNKN);
		}
	}

	public float CBIOPCCOCMM()
	{
		return BMOLINMGGPM;
	}

	public List<uint> OECJHHOLDLL()
	{
		return ILKJFHIIFGI;
	}

	public List<LJPIDECHBCG> NONJLMHBFPP()
	{
		List<LJPIDECHBCG> list = new List<LJPIDECHBCG>();
		List<EABFGOFLDAK> list2 = DIKKGLMDMIN();
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2.get_Item(i).JNJMGPMMKMM == PJAIJCGIBEH.Buff)
			{
				LJPIDECHBCG item = HLOFELBABKB.FJAFKHJABON(list2.get_Item(i) as AIAMOKHKEJG);
				list.Add(item);
			}
		}
		return list;
	}

	public void LANEEGDOJEP(LKLMENKHLFH PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		FIAMIBIEHKK[(int)PAPJDGEPNMB].LANEEGDOJEP(IMBDBDFDNLH);
	}

	public virtual void BMLDEGDCGMI(float CJEEBPIAIHK)
	{
		if (ECNLBLFMABN && CJEEBPIAIHK < 0f)
		{
			return;
		}
		float num = OPODKNHGLMD(LKLMENKHLFH.Shield_Hpmax);
		if (BMOLINMGGPM < num)
		{
			MLKOGLOMDBP = 1;
			if (CJEEBPIAIHK > 0f)
			{
				IBNMGALKKCO = 1;
			}
		}
		if (num < BMOLINMGGPM + CJEEBPIAIHK)
		{
			BMOLINMGGPM = num;
			return;
		}
		MLKOGLOMDBP = 1;
		BMOLINMGGPM += CJEEBPIAIHK;
	}

	public void GDJOFPBCPPH()
	{
		FIAMIBIEHKK = new NNIOMOPACHA[29];
		for (int i = 0; i < 29; i++)
		{
			NNIOMOPACHA nNIOMOPACHA = new NNIOMOPACHA();
			nNIOMOPACHA.GGMBBFPLMHH((LKLMENKHLFH)i);
			FIAMIBIEHKK[i] = nNIOMOPACHA;
		}
	}

	public void HPGFOIMBOID(float DFEOLOMNKLF)
	{
		NDLCNIDOGAJ = DFEOLOMNKLF;
		if (NDLCNIDOGAJ < 0f)
		{
			NDLCNIDOGAJ = 0f;
		}
	}

	public void LIMIAENPJNA(EABFGOFLDAK PLDNADKNAIA)
	{
		DEDCBHFBOGK.Add(PLDNADKNAIA);
		if (PLDNADKNAIA.JNJMGPMMKMM == PJAIJCGIBEH.Buff)
		{
			AIAMOKHKEJG aIAMOKHKEJG = PLDNADKNAIA as AIAMOKHKEJG;
			if (aIAMOKHKEJG.OOFNHKBPKHK.MDKNKKPMLJG == 6 && AFLLCLIDPHL.IndexOf(aIAMOKHKEJG.OOFNHKBPKHK.GPMBFPDHJKH[2]) < 0)
			{
				AFLLCLIDPHL.Add(aIAMOKHKEJG.OOFNHKBPKHK.GPMBFPDHJKH[2]);
			}
		}
	}

	public float OPODKNHGLMD(LKLMENKHLFH PAPJDGEPNMB)
	{
		return FIAMIBIEHKK[(int)PAPJDGEPNMB].KGDFBBOLGIH();
	}

	public virtual void AOKANODNFBN(LKLMENKHLFH OLLFOONEOBL, HOFJKJCOKHO LDAAMIJPECN, float IMBDBDFDNLH, bool KNHDHCFMOGN = false)
	{
		FIAMIBIEHKK[(int)OLLFOONEOBL].KJIKAAIHAGN(LDAAMIJPECN, IMBDBDFDNLH);
		if (!KNHDHCFMOGN)
		{
			MPNGHKMLHOM = OLLFOONEOBL;
			BFNCILJPLCF = ((!(IMBDBDFDNLH > 0f)) ? 1 : 2);
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AttrChange, this, this);
		}
	}

	public List<GEJDDAMFEIB> IBDMPMCICHH()
	{
		return GEIOAAGINNP;
	}

	public float MGHIHCGBACM(LKLMENKHLFH PAPJDGEPNMB)
	{
		return FIAMIBIEHKK[(int)PAPJDGEPNMB].HKLMIDDLBAG;
	}

	public void OLHFJCKFJBL(NFMHDNEAOKM FKFJGGJJNIP)
	{
		OJPCAFJBMDI.Remove(FKFJGGJJNIP);
	}

	public void BHLBDIJAJBB(int OMKJEJJLHBD, int MDDFCPFGBOJ, int NIBPJNFAFLJ, int NBLKKEKGAGC, JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN GEEIOAEFEIG)
	{
		if (POMLIGNNHIF == null)
		{
			POMLIGNNHIF = new CGALNBFDKDL();
		}
		if (OMKJEJJLHBD > POMLIGNNHIF.MPHHMBBAMOB)
		{
			POMLIGNNHIF.MPHHMBBAMOB = OMKJEJJLHBD;
			POMLIGNNHIF.MBBPGMPNLKM = MDDFCPFGBOJ;
			POMLIGNNHIF.GPKFJNBHPEA = NIBPJNFAFLJ;
			POMLIGNNHIF.NKADKGAMLLJ = NBLKKEKGAGC;
			POMLIGNNHIF.HDNOFLPMLOE = EBMBKEMFICN;
			POMLIGNNHIF.CJFMKBOELMI = GEEIOAEFEIG;
		}
	}
}
