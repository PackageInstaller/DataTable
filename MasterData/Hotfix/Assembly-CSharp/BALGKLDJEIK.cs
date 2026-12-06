using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class BALGKLDJEIK : HCMEGELGGDA
{
	[CompilerGenerated]
	private HCMEGELGGDA NAFLOMNHCJG__BackingField;

	[CompilerGenerated]
	private HFJGCOAAHHK HBNKAIKFOIB__BackingField;

	[CompilerGenerated]
	private readonly uint IPELGMLIEPD__BackingField;

	[CompilerGenerated]
	private readonly uint KMFDFGCLFKL__BackingField;

	[CompilerGenerated]
	private int MEDCBNBNKBJ__BackingField;

	[CompilerGenerated]
	private int FGLHFPMEEMA__BackingField;

	private int GMEKMNOLNIA;

	private int APPPLPKLPEC;

	public HCMEGELGGDA CAHMGKCBHIH
	{
		[CompilerGenerated]
		get
		{
			return NAFLOMNHCJG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NAFLOMNHCJG__BackingField = value;
		}
	}

	public HFJGCOAAHHK HNOBDDMAMNP
	{
		[CompilerGenerated]
		get
		{
			return HBNKAIKFOIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBNKAIKFOIB__BackingField = value;
		}
	}

	public override bool MLAHCNOFMJH => true;

	public override uint FHLLOFEAJDN
	{
		[CompilerGenerated]
		get
		{
			return IPELGMLIEPD__BackingField;
		}
	}

	public override uint HJAMBANEMFE
	{
		[CompilerGenerated]
		get
		{
			return KMFDFGCLFKL__BackingField;
		}
	}

	public bool EPCMGCCJFEP => base.OHAAPMNAEPF;

	public override bool OHAAPMNAEPF => JOBOAMLEBMC();

	public override uint FFBPLOIDHDG
	{
		get
		{
			if (HNOBDDMAMNP != null)
			{
				return HNOBDDMAMNP.BJHIGAPDGBP;
			}
			return 0u;
		}
	}

	public int ECPHDCOPOIK
	{
		[CompilerGenerated]
		get
		{
			return MEDCBNBNKBJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MEDCBNBNKBJ__BackingField = value;
		}
	}

	public int MBACKPBDABK
	{
		[CompilerGenerated]
		get
		{
			return FGLHFPMEEMA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FGLHFPMEEMA__BackingField = value;
		}
	}

	public void AMFBOCKIDAL()
	{
		switch (HNOBDDMAMNP.HNNMPOKMMOM)
		{
		case GHBIBJFIDMD.eBindChest:
			if (CAHMGKCBHIH != null)
			{
				AEMIODFJKKJ.CDGBJPIFIIN(CAHMGKCBHIH.JEMOHMDKCNI.HFGLPCNFDFP());
				AEMIODFJKKJ.BMPKMJAHGJB = Vector3.zero;
			}
			break;
		case GHBIBJFIDMD.eBindRoot:
		case GHBIBJFIDMD.eBindGridInsertSummoned:
			if (CAHMGKCBHIH != null && CAHMGKCBHIH.JEMOHMDKCNI.GJBBAIJOELD != null)
			{
				AEMIODFJKKJ.CDGBJPIFIIN(CAHMGKCBHIH.JEMOHMDKCNI.GJBBAIJOELD.transform);
				AEMIODFJKKJ.BMPKMJAHGJB = Vector3.zero;
			}
			if (HNOBDDMAMNP.HNNMPOKMMOM == GHBIBJFIDMD.eBindGridInsertSummoned)
			{
				AEMIODFJKKJ.GGIKAPJFCNL<GridSyncHelper>();
			}
			break;
		}
	}

	public string KHAJNIHCKML()
	{
		if (GMEKMNOLNIA == 0)
		{
			return "";
		}
		return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(GMEKMNOLNIA).NHIJNFCHPLL);
	}

	private void KBFHIAHBMOL(long FDNLLFPJDHD)
	{
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
		CAHMGKCBHIH = jPIBEPHOMCD.EPNMLFLMPJF(FDNLLFPJDHD);
		if (CAHMGKCBHIH == null)
		{
			CAHMGKCBHIH = jPIBEPHOMCD.LPACIILKJGH(FDNLLFPJDHD);
		}
	}

	public override void FDCHEKJPFDJ(HDMOGEFCEMI MJCKAFAFJCH)
	{
		base.FDCHEKJPFDJ(MJCKAFAFJCH);
		MIEPEBJGECJ.DNNMGNFMNJB = !string.IsNullOrEmpty(HNOBDDMAMNP.GECJANICDID);
	}

	public override void LJCMCAJKKPP()
	{
	}

	public bool GJOEDMDBMHL()
	{
		if (APPPLPKLPEC > 0)
		{
			return ECPHDCOPOIK > 0;
		}
		return false;
	}

	public override void DPFICIBAILK(AEMIODFJKKJ FPGEFLMBLHH)
	{
		base.DPFICIBAILK(FPGEFLMBLHH);
		Vector3 iMBDBDFDNLH = AMPNKEIAONA;
		if (ACDLDKFACEO.BEKHOLNEJPB)
		{
			iMBDBDFDNLH.y = 3.05f;
		}
		else
		{
			iMBDBDFDNLH.y = 0.05f;
		}
		if (AEMIODFJKKJ != null)
		{
			AEMIODFJKKJ.BMPKMJAHGJB = iMBDBDFDNLH;
		}
	}

	private bool JOBOAMLEBMC()
	{
		if (base.OHAAPMNAEPF && HNOBDDMAMNP.AEICEFFJCMP && HPMLIOLJFFH == StageSide.Player1)
		{
			if (HNOBDDMAMNP.EOCOANEODEO == BFMGJABJIAM.MustBehindMaster && CAHMGKCBHIH != null && !CAHMGKCBHIH.LADOMFNPHAO && !CAHMGKCBHIH.CMDCHMKIDID && !CAHMGKCBHIH.OEDGKBKECOE)
			{
				return !CAHMGKCBHIH.OHAAPMNAEPF;
			}
			return true;
		}
		return false;
	}

	public BALGKLDJEIK(MLGCBFDMNPA LBAGFFMFJLC, OOIEGLOIPCN AELKCIIBIFL, FEEBKCEFLHH EIGDNKPHKAF)
		: base(LBAGFFMFJLC, AELKCIIBIFL.EMELMHEJHPF, EIGDNKPHKAF)
	{
		GOOJKACKHMK = new HGMCBKNLAEM(0u);
		KBFHIAHBMOL(AELKCIIBIFL.OLGAMPAGFCE);
		HNOBDDMAMNP = LKPKEOCIFAI.MJJMACOEBCN.GetDataById(AELKCIIBIFL.EMELMHEJHPF.FDGBMNHFJAL);
		uint nIMBEPGKBLC = 0u;
		Dictionary<uint, uint> bBONDCJHMLM = null;
		if (CAHMGKCBHIH != null)
		{
			nIMBEPGKBLC = CAHMGKCBHIH.FHLLOFEAJDN;
			if (CAHMGKCBHIH is IMIPKEGHHMP { FOIFPEFLIJN: not null, FOIFPEFLIJN: var cEAEFDODDFO })
			{
				OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(cEAEFDODDFO.LMDNLBCMGBO);
				if (dataById.JAIEIHPFGKG != 0)
				{
					bBONDCJHMLM = KOHBDAIAAEO.CLNBDIDKEEM(dataById, cEAEFDODDFO.HJAMBANEMFE);
				}
			}
		}
		if (HNOBDDMAMNP.MHDPKOODPJF(nIMBEPGKBLC, bBONDCJHMLM, out var CAMEELKCGFE))
		{
			MPFHIJHNEIP = CAMEELKCGFE;
			IPELGMLIEPD__BackingField = CAHMGKCBHIH.FHLLOFEAJDN;
			KMFDFGCLFKL__BackingField = CAHMGKCBHIH.HJAMBANEMFE;
		}
		else
		{
			MPFHIJHNEIP = HNOBDDMAMNP.DMNKAJIIKHO;
			IPELGMLIEPD__BackingField = 0u;
			KMFDFGCLFKL__BackingField = 0u;
		}
		MIEPEBJGECJ.BFBADFOJAOI = HNOBDDMAMNP.MNHOBHFLEPI(bBONDCJHMLM);
		MIEPEBJGECJ.NMNNDHHFFIC = "Summon";
		AENAHKGIEBP = (uint)HNOBDDMAMNP.AENAHKGIEBP;
		PGFHGNNBODG = DGAGCDIJHME.AOLHCJJKHBA(HNOBDDMAMNP.EFGPFIDHMIO);
		JJFJOECBHPM = HNOBDDMAMNP.JJFJOECBHPM;
		MJKKDIJGFNA = (PNPHCOMDJDL)HNOBDDMAMNP.NGEHLFJDLCG;
		ILAIDCFCGCI = (PJEKEGFHHOC)HNOBDDMAMNP.ILAIDCFCGCI;
		HOEMCOPCBLP = HNOBDDMAMNP.AHDNEPGHKBH;
		MIEPEBJGECJ.HEAKDELLBPK = JPKBLHJDOAI.MEKONCAOKFG(HNOBDDMAMNP.LOFOELMBDBM);
		GGHOMCKIIKB = true;
		MIEPEBJGECJ.DNNMGNFMNJB = !string.IsNullOrEmpty(HNOBDDMAMNP.GECJANICDID);
		JAPMGIGGKDP = HNOBDDMAMNP.AOEKAAADNEL;
		ECPHDCOPOIK = AELKCIIBIFL.ECPHDCOPOIK;
		MBACKPBDABK = AELKCIIBIFL.MBACKPBDABK;
		if (HNOBDDMAMNP != null && !string.IsNullOrEmpty(HNOBDDMAMNP.KJJELAJNLCK))
		{
			string[] array = HNOBDDMAMNP.KJJELAJNLCK.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length != 0)
			{
				int.TryParse(array[0], out GMEKMNOLNIA);
			}
			if (array.Length > 1)
			{
				int.TryParse(array[1], out APPPLPKLPEC);
			}
		}
		else
		{
			GMEKMNOLNIA = 0;
			APPPLPKLPEC = 0;
		}
	}

	public override bool EBFKGAAALJG(JGLEJONPJJG EBMBKEMFICN)
	{
		bool result = base.EBFKGAAALJG(EBMBKEMFICN);
		if (CAHMGKCBHIH != null)
		{
			result = EBMBKEMFICN.GPNEDNDNELJ == CAHMGKCBHIH.GPNEDNDNELJ;
		}
		return result;
	}

	public void FJJIDKBFFBG(int OELLPPEOGOG)
	{
		ECPHDCOPOIK = OELLPPEOGOG;
	}

	public override void BEPDNMEENHG(NCNLJOAEJGK FOLIMFHAPKK)
	{
		if (HNOBDDMAMNP.HNNMPOKMMOM == GHBIBJFIDMD.eBindChest && CAHMGKCBHIH != null)
		{
			base.BEPDNMEENHG(CAHMGKCBHIH.BHHDFGNPJGE);
		}
		else
		{
			base.BEPDNMEENHG(FOLIMFHAPKK);
		}
	}
}
