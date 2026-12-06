using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Battle.Meta;
using UnityEngine;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
public class DGBHFPIMCAC : KMCFPLPHIFL
{
	public struct GJFGCFOJEOH
	{
		public uint JEPIDDBKLIN;

		public EFHAFGNGNDK OJBADDCFKGM;

		public bool CFCEILEOJIB;

		public string LPKNPCOLKDJ;
	}

	[CompilerGenerated]
	private sealed class OEDBCOIFDNH
	{
		public uint gridID;

		internal bool DBFHJCGFIDL(GJFGCFOJEOH e)
		{
			return e.JEPIDDBKLIN == gridID;
		}

		public OEDBCOIFDNH()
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
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public FDKGCJJJIKE BBIBCNNCPOL;

	[CompilerGenerated]
	private int[] GGLFFLBDCDG__BackingField;

	[CompilerGenerated]
	private StageSide HKJMBPOCFAK__BackingField;

	[CompilerGenerated]
	private NCNLJOAEJGK AAPICHJMLEA__BackingField;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	private ulong JOHBNLCJAFH;

	private readonly EOCNHCBHJFJ BCEKBGGLABF;

	private readonly List<uint> EJLILJMHNFH;

	[CompilerGenerated]
	private long BMPOFLDHALK__BackingField;

	[CompilerGenerated]
	private int MEDCBNBNKBJ__BackingField;

	[CompilerGenerated]
	private LJDMKEIMDCM CCCDMABAFNA__BackingField;

	private readonly Dictionary<uint, EFHAFGNGNDK> NNEJJHPIKPJ = new Dictionary<uint, EFHAFGNGNDK>(9);

	private readonly List<GJFGCFOJEOH> PKJDBBMPFPD = new List<GJFGCFOJEOH>(8);

	private bool LKGADBGPDCL;

	private bool CDKKMOONNIC;

	[CompilerGenerated]
	private readonly int KIGAFIKBBFM__BackingField;

	[CompilerGenerated]
	private bool JAOEPMNABDP__BackingField;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public int[] JCKDAHFDIFM
	{
		[CompilerGenerated]
		get
		{
			return GGLFFLBDCDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGLFFLBDCDG__BackingField = value;
		}
	}

	public int MMBJPNLJEAN => BBIBCNNCPOL.MMBJPNLJEAN;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public new StageSide HPMLIOLJFFH
	{
		[CompilerGenerated]
		get
		{
			return HKJMBPOCFAK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HKJMBPOCFAK__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public new NCNLJOAEJGK BHHDFGNPJGE
	{
		[CompilerGenerated]
		get
		{
			return AAPICHJMLEA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AAPICHJMLEA__BackingField = value;
		}
	}

	public ulong EJNJEKKMDMC => JOHBNLCJAFH;

	public ICollection<uint> PPGIAPCPFCP => EJLILJMHNFH;

	public long OLGAMPAGFCE
	{
		[CompilerGenerated]
		get
		{
			return BMPOFLDHALK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BMPOFLDHALK__BackingField = value;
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
		private set
		{
			MEDCBNBNKBJ__BackingField = value;
		}
	}

	public LJDMKEIMDCM GNMPEMELNBJ
	{
		[CompilerGenerated]
		get
		{
			return CCCDMABAFNA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCCDMABAFNA__BackingField = value;
		}
	}

	public bool FNPEKDGCHHJ => ECPHDCOPOIK == 0;

	public new int BNFMIPDHKBK
	{
		[CompilerGenerated]
		get
		{
			return KIGAFIKBBFM__BackingField;
		}
	}

	public new bool CPBHCKIFHKK
	{
		[CompilerGenerated]
		get
		{
			return JAOEPMNABDP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JAOEPMNABDP__BackingField = value;
		}
	}

	public void PEFKMMPFBNA(uint ADGAEJOCILH)
	{
		for (int num = PKJDBBMPFPD.Count - 1; num >= 0; num--)
		{
			GJFGCFOJEOH gJFGCFOJEOH = PKJDBBMPFPD.get_Item(num);
			if (gJFGCFOJEOH.JEPIDDBKLIN == ADGAEJOCILH)
			{
				BCEKBGGLABF.LNHHHKLEAGF(gJFGCFOJEOH.LPKNPCOLKDJ, gJFGCFOJEOH.OJBADDCFKGM);
				PKJDBBMPFPD.RemoveAt(num);
			}
		}
	}

	public void LNPDEAHDGOF(APNGBKIIAJG MFFMPMMLBPE)
	{
		if (MFFMPMMLBPE.PPGIAPCPFCP != null && MFFMPMMLBPE.PPGIAPCPFCP.Count > 0)
		{
			EJLILJMHNFH.Clear();
			EJLILJMHNFH.AddRange(MFFMPMMLBPE.PPGIAPCPFCP);
		}
		ECPHDCOPOIK = MFFMPMMLBPE.ECPHDCOPOIK;
		NIBEIKBFEJA();
	}

	private bool ODIJHFKJGON(GJFGCFOJEOH IOHJFJKCFAP)
	{
		NCNLJOAEJGK nCNLJOAEJGK = NLFNBAOCONH.EFNOKNLJFLE(IOHJFJKCFAP.JEPIDDBKLIN);
		if (nCNLJOAEJGK != null)
		{
			return nCNLJOAEJGK.BEKHOLNEJPB == IOHJFJKCFAP.CFCEILEOJIB;
		}
		return false;
	}

	public void JMMKHBCAAID(uint OFOAMMBLHFG)
	{
		LJDMKEIMDCM dataById = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(OFOAMMBLHFG);
		if (dataById.AKGLKHCFCON > GNMPEMELNBJ.AKGLKHCFCON)
		{
			GNMPEMELNBJ = dataById;
			IMPGDICMJNE();
		}
	}

	private void IMPGDICMJNE()
	{
		string[] array = GNMPEMELNBJ.FBFPNAIKKAC.DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
		int num = ((!string.IsNullOrEmpty(GNMPEMELNBJ.FBFPNAIKKAC)) ? array.Length : 0);
		JCKDAHFDIFM = new int[num];
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				JCKDAHFDIFM[i] = int.Parse(array[i]);
			}
		}
	}

	public void IOGJJLLIANI()
	{
		if (!BBIBCNNCPOL.ONNJFJKGKBA)
		{
			BBIBCNNCPOL.BKKHANNGOJB();
		}
	}

	private void OLKCLBBIMOA()
	{
		foreach (GJFGCFOJEOH item in PKJDBBMPFPD)
		{
			BCEKBGGLABF.LNHHHKLEAGF(item.LPKNPCOLKDJ, item.OJBADDCFKGM);
		}
		PKJDBBMPFPD.Clear();
	}

	public DGBHFPIMCAC(MLGCBFDMNPA LBAGFFMFJLC, EOCNHCBHJFJ BCLHOEEIHEF, CBKMGCONGGK FIOGJLENCCB, FEEBKCEFLHH EIGDNKPHKAF)
		: base(LBAGFFMFJLC, FIOGJLENCCB.GPNEDNDNELJ, FIOGJLENCCB.PPGIAPCPFCP[0], EIGDNKPHKAF)
	{
		BCEKBGGLABF = BCLHOEEIHEF;
		HPMLIOLJFFH = (StageSide)FIOGJLENCCB.HPMLIOLJFFH;
		ECPHDCOPOIK = FIOGJLENCCB.ECPHDCOPOIK;
		OLGAMPAGFCE = FIOGJLENCCB.OLGAMPAGFCE;
		EJLILJMHNFH = new List<uint>(FIOGJLENCCB.PPGIAPCPFCP);
		GNMPEMELNBJ = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(FIOGJLENCCB.FDGBMNHFJAL);
		KIGAFIKBBFM__BackingField = Unique.MEKONCAOKFG(GPNEDNDNELJ).Area;
	}

	public bool NKOLNMOCJEL(List<int> ANPBFAICEFH, out ELNBFNLJBJE EBCHDDMHHCG)
	{
		int[] array = JCKDAHFDIFM;
		foreach (int num in array)
		{
			bool flag = false;
			ELNBFNLJBJE dataById = LKPKEOCIFAI.IHHKGJNKFLP.GetDataById(num);
			for (int j = 0; j < ANPBFAICEFH.Count; j++)
			{
				if (KEGKMFKDOFH.IFJABGMAMOB(dataById.LHAGANMAHNH, ANPBFAICEFH.get_Item(j)))
				{
					flag = true;
				}
			}
			if (flag)
			{
				EBCHDDMHHCG = dataById;
				return true;
			}
		}
		EBCHDDMHHCG = null;
		return false;
	}

	private bool KIDBBJBENJC(uint HBHJPAJAFIH)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.JEGKFCOOABH != null && Singleton<OGNDAJIEOHA>.Instance.JEGKFCOOABH.GPNEDNDNELJ == HBHJPAJAFIH)
		{
			return false;
		}
		foreach (GJFGCFOJEOH item in BCEKBGGLABF.GMPGNOIAOIJ)
		{
			if (item.JEPIDDBKLIN == HBHJPAJAFIH)
			{
				return false;
			}
		}
		return !PEIMNEINELE.PHOLBPNDNGM.BEPLNHDONMN(HBHJPAJAFIH);
	}

	public void BGEOHDGJPOC()
	{
		PPGIAPCPFCP.Clear();
		ECPHDCOPOIK = 0;
		OLKCLBBIMOA();
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		OLKCLBBIMOA();
	}

	public void NIBEIKBFEJA(bool ABGIDPCIHHI = true)
	{
		bool flag = DOIAAKIFOEE.HGLFLOIKNKO && LKGADBGPDCL && !CPBHCKIFHKK;
		if (!ABGIDPCIHHI && CDKKMOONNIC == flag)
		{
			return;
		}
		CDKKMOONNIC = flag;
		if (flag)
		{
			for (int num = PKJDBBMPFPD.Count - 1; num >= 0; num--)
			{
				GJFGCFOJEOH iOHJFJKCFAP = PKJDBBMPFPD.get_Item(num);
				if (!EJLILJMHNFH.Contains(iOHJFJKCFAP.JEPIDDBKLIN) || !KIDBBJBENJC(iOHJFJKCFAP.JEPIDDBKLIN) || !ODIJHFKJGON(iOHJFJKCFAP))
				{
					BCEKBGGLABF.LNHHHKLEAGF(iOHJFJKCFAP.LPKNPCOLKDJ, iOHJFJKCFAP.OJBADDCFKGM);
					PKJDBBMPFPD.RemoveAt(num);
				}
			}
			for (int i = 0; i < EJLILJMHNFH.Count; i++)
			{
				OEDBCOIFDNH CS_0024_003C_003E8__locals7 = new OEDBCOIFDNH();
				CS_0024_003C_003E8__locals7.gridID = EJLILJMHNFH.get_Item(i);
				if (!NLFNBAOCONH.BJLHJLFKMMM(CS_0024_003C_003E8__locals7.gridID) || !NLFNBAOCONH.NDINPIDCIKK(CS_0024_003C_003E8__locals7.gridID) || !KIDBBJBENJC(CS_0024_003C_003E8__locals7.gridID) || PKJDBBMPFPD.Exists((GJFGCFOJEOH e) => e.JEPIDDBKLIN == CS_0024_003C_003E8__locals7.gridID))
				{
					continue;
				}
				for (int num2 = 0; num2 < GNMPEMELNBJ.CMMCFNBMNNI.Count; num2++)
				{
					string text = GNMPEMELNBJ.CMMCFNBMNNI[num2];
					if (!string.IsNullOrEmpty(text))
					{
						EFHAFGNGNDK eFHAFGNGNDK = BCEKBGGLABF.LDHBLDALELJ(text);
						NCNLJOAEJGK nCNLJOAEJGK = NLFNBAOCONH.EFNOKNLJFLE(CS_0024_003C_003E8__locals7.gridID);
						Vector3 vector = nCNLJOAEJGK.DNDDFBCEICN;
						float num3 = FOPLKIKKCGG.BFGOCOCOBBP(GNMPEMELNBJ.CMMCFNBMNNI.Count, num2);
						eFHAFGNGNDK.BMPKMJAHGJB = new Vector3(vector.x + num3, vector.y + 0.7f, vector.z);
						eFHAFGNGNDK.OJCMHBFMPAM = Vector3.one;
						PKJDBBMPFPD.Add(new GJFGCFOJEOH
						{
							JEPIDDBKLIN = CS_0024_003C_003E8__locals7.gridID,
							OJBADDCFKGM = eFHAFGNGNDK,
							CFCEILEOJIB = nCNLJOAEJGK.BEKHOLNEJPB,
							LPKNPCOLKDJ = text
						});
					}
				}
			}
		}
		else
		{
			OLKCLBBIMOA();
		}
	}

	public void GHLGOHAFBLD(long KNEHBFOAOCN, LJDMKEIMDCM CLHFBNFMDCG, int INBILDCDOKM = -1)
	{
		GNMPEMELNBJ = CLHFBNFMDCG;
		int num = -1;
		if (!string.IsNullOrEmpty(CLHFBNFMDCG.OGKGNKKCLBC))
		{
			string[] array = CLHFBNFMDCG.OGKGNKKCLBC.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			if (array.Length > 1)
			{
				num = int.Parse(array[1]);
			}
		}
		BBIBCNNCPOL = new FDKGCJJJIKE
		{
			IMMLAELBCLA = CLHFBNFMDCG.IHCHOJFOAAJ,
			MMBJPNLJEAN = ((INBILDCDOKM != -1) ? INBILDCDOKM : num)
		};
	}

	public void DAMCEKHPADA(bool DOPNDNCHIAB)
	{
		LKGADBGPDCL = DOPNDNCHIAB;
		NIBEIKBFEJA(ABGIDPCIHHI: false);
	}

	public void EGFKKIKLMID(NCNLJOAEJGK AHPBDLGGLLM)
	{
		BHHDFGNPJGE = AHPBDLGGLLM;
	}

	public void OEMCKBPIGAB()
	{
		IMPGDICMJNE();
	}
}
