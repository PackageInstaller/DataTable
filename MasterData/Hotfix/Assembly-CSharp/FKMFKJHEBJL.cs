using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.UI;

public static class FKMFKJHEBJL
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GPNEMKLHPIP
	{
		public Text rangeText;

		public Text rangeWideText;
	}

	private static BCMOLLNFFII[] HFAPJKGCKNN = new BCMOLLNFFII[4]
	{
		BCMOLLNFFII.Dir_Forward,
		BCMOLLNFFII.Dir_Back,
		BCMOLLNFFII.Dir_Left,
		BCMOLLNFFII.Dir_Right
	};

	public static bool OBCICLFLBNK(GEDOJPFMCMG MJCGECFOFLP, HKGPJAKNMDP PAICNDDONKG, bool CFDJMKCJFAP = false)
	{
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GNHCPMOBOMB(MJCGECFOFLP.HPMLIOLJFFH, list);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is HCMEGELGGDA { LADOMFNPHAO: false } hCMEGELGGDA && !(hCMEGELGGDA is BALGKLDJEIK { ABNKINHJJGO: false }) && (!CFDJMKCJFAP || !hCMEGELGGDA.OHAAPMNAEPF))
			{
				BHJKFCLIGPC bHJKFCLIGPC = new BHJKFCLIGPC(MJCGECFOFLP.GPNEDNDNELJ, MJCGECFOFLP.BHHDFGNPJGE.GPNEDNDNELJ, PAICNDDONKG);
				bHJKFCLIGPC.MLCBIPNBJLE(new HBLOAPNMMHD(hCMEGELGGDA.GPNEDNDNELJ, KJJGJOKJEMG.eRole));
				if (bHJKFCLIGPC.ECEGGFLPAOC)
				{
					global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
					return true;
				}
			}
		}
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
		return false;
	}

	public static int CBKEMCLAKBG(uint CMIJCFHPPEM, int LMAJOIJDLBO = 0)
	{
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
		if (dataById != null && dataById.KCCEHKCOOHL > 0)
		{
			return dataById.KCCEHKCOOHL;
		}
		return FLPKFDLFCGA(CMIJCFHPPEM, LMAJOIJDLBO);
	}

	public static BHJKFCLIGPC EIGLMCHNHHK(HKGPJAKNMDP PAICNDDONKG, GEDOJPFMCMG PLKKMOJMPPO, HBLOAPNMMHD IEELGIJIDAL)
	{
		if (PAICNDDONKG == null)
		{
			return null;
		}
		BHJKFCLIGPC bHJKFCLIGPC = new BHJKFCLIGPC(PLKKMOJMPPO.GPNEDNDNELJ, PLKKMOJMPPO.BHHDFGNPJGE.GPNEDNDNELJ, PAICNDDONKG);
		bHJKFCLIGPC.MLCBIPNBJLE(IEELGIJIDAL);
		return bHJKFCLIGPC;
	}

	public static void GADAFHDBFHG(uint MHNEDBJJAJC, int JJDBINEHHEK, List<OEDHFKOHAFO.GKEFFGMGNHM> LKALAAJENMF)
	{
		if (LKALAAJENMF == null)
		{
			return;
		}
		LKALAAJENMF.Clear();
		HHKDFLPHHAJ hHKDFLPHHAJ = MFJLKAKPKAO(MHNEDBJJAJC, JJDBINEHHEK);
		if (hHKDFLPHHAJ == null)
		{
			return;
		}
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		if (hNOIJIAPLAD != null)
		{
			HHJMIOFNAOC gGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(hNOIJIAPLAD.DABMILPHGHA);
			uint kEEAGBEFHPI = HOMJKCMHFCE.EIKGADHLCDF(MHNEDBJJAJC, gGOAFPJADHM);
			foreach (uint item in Singleton<BAOMMGKLFOI>.Instance.FADELLDMFDB(kEEAGBEFHPI))
			{
				JJPGNMNLICG(LKALAAJENMF, item, BMFPEGIEJLN: false, OEJGDMDLELF: true);
			}
		}
		JJPGNMNLICG(LKALAAJENMF, hHKDFLPHHAJ.FJOOHIGDMOB, BMFPEGIEJLN: true);
		for (int i = 0; i < hHKDFLPHHAJ.LCOIOMAKEDO.Count; i++)
		{
			JJPGNMNLICG(LKALAAJENMF, hHKDFLPHHAJ.LCOIOMAKEDO.get_Item(i));
		}
		JJPGNMNLICG(LKALAAJENMF, hHKDFLPHHAJ.DNMLOLFKAHF);
		for (int j = 0; j < hHKDFLPHHAJ.HEENKKEOHHD.Count; j++)
		{
			JJPGNMNLICG(LKALAAJENMF, hHKDFLPHHAJ.HEENKKEOHHD.get_Item(j));
		}
		JJPGNMNLICG(LKALAAJENMF, hHKDFLPHHAJ.PPDNNMDMBMH);
		JJPGNMNLICG(LKALAAJENMF, hHKDFLPHHAJ.IDBEOJLBKAG);
		for (int k = 0; k < LKALAAJENMF.Count; k++)
		{
			if (!LKALAAJENMF.get_Item(k).MDOEPDEILIN.DBLGJEGIIDD())
			{
				LKALAAJENMF.RemoveAt(k);
				k--;
			}
		}
		LKALAAJENMF.Sort((OEDHFKOHAFO.GKEFFGMGNHM a, OEDHFKOHAFO.GKEFFGMGNHM b) => a.MDOEPDEILIN.OMFMEJFDJAP - b.MDOEPDEILIN.OMFMEJFDJAP);
	}

	public static void HAPICFANANA(Text EIOOLAHPEFF, Text IAIHHEDPIKC, HOOKCBGHHLC LKALAAJENMF, int FHHHHHIMABG, int LNEABCGEHLO, (int, int)[] EJPEBFLLLEB = null)
	{
		GPNEMKLHPIP gPNEMKLHPIP = default;
		gPNEMKLHPIP.rangeText = EIOOLAHPEFF;
		gPNEMKLHPIP.rangeWideText = IAIHHEDPIKC;
		GCBPHKHPKBE gCBPHKHPKBE = LKALAAJENMF.IICKLJABBIB(new HOOKCBGHHLC.EFINDNGGCDC(FHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH((uint)LNEABCGEHLO), EJPEBFLLLEB));
		if (gCBPHKHPKBE.BOHCDIIMOKC != 0)
		{
			KEPAOAKAMAI(gCBPHKHPKBE.BOHCDIIMOKC, gCBPHKHPKBE.GJFGIAIOLKJ, ref gPNEMKLHPIP);
		}
		else
		{
			KEPAOAKAMAI(LKALAAJENMF.ACOOEENMFPF, LKALAAJENMF.AOEMDNHICCL, ref gPNEMKLHPIP);
		}
		if (gCBPHKHPKBE.CGAOMKMPNCE != 0)
		{
			GNGLDJDMIGL(gCBPHKHPKBE.CGAOMKMPNCE, gCBPHKHPKBE.DEIINNJKLLM, true, ref gPNEMKLHPIP);
		}
		else
		{
			GNGLDJDMIGL(LKALAAJENMF.HFMEINEPBBE, LKALAAJENMF.GCMPOAKJKEI, false, ref gPNEMKLHPIP);
		}
	}

	public static List<int> IPPGDILDPGC(int JBCELGIHLDJ)
	{
		List<int> list = new List<int>(2);
		int num = 0;
		for (int num2 = 1; num2 <= JBCELGIHLDJ; num2 <<= 1)
		{
			if ((JBCELGIHLDJ & num2) != 0)
			{
				list.Add(num2);
			}
			num++;
		}
		return list;
	}

	public static int FLPKFDLFCGA(uint CMIJCFHPPEM, int LMAJOIJDLBO = 0)
	{
		int num = 0;
		HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(CMIJCFHPPEM);
		if (hOOKCBGHHLC != null)
		{
			num = hOOKCBGHHLC.GCKKBKIHPHM;
		}
		if (num == 1 && LMAJOIJDLBO > 0)
		{
			num = LMAJOIJDLBO;
		}
		return num;
	}

	public static bool DHMIDPMMCHF(HOOKCBGHHLC LKALAAJENMF, GEDOJPFMCMG DJKCIMOBOCM, out int JDIOPLGDMBD, out int NGBOGOGCBDD)
	{
		JDIOPLGDMBD = -1;
		NGBOGOGCBDD = 0;
		if (DJKCIMOBOCM == null || LKALAAJENMF.EFBHPJFJBMC == null || LKALAAJENMF.EFBHPJFJBMC.Length == 0)
		{
			return false;
		}
		if (!(DJKCIMOBOCM is FEAOJHGABFL fEAOJHGABFL))
		{
			return false;
		}
		int[] array = LKALAAJENMF.EFBHPJFJBMC;
		foreach (int num in array)
		{
			if (num > 0)
			{
				FPJOLKOMCBK fPJOLKOMCBK = fEAOJHGABFL.JLDFADONOKJ(num);
				if (fPJOLKOMCBK != null && !fPJOLKOMCBK.LADOMFNPHAO)
				{
					JDIOPLGDMBD = num;
					NGBOGOGCBDD = fPJOLKOMCBK.NGPABPFGPOL;
					return true;
				}
			}
		}
		return false;
	}

	public static bool HKOIIHCJPPC(List<uint> DNBGBAGEJLG, List<int> EHFMLOBEGFC, ref int CCFNJIAIHMB)
	{
		bool result = true;
		foreach (int item in EHFMLOBEGFC)
		{
			if (!DNBGBAGEJLG.Contains((uint)item))
			{
				result = false;
				break;
			}
		}
		CCFNJIAIHMB = EHFMLOBEGFC.Count;
		return result;
	}

	public static Color CPHMFKINONE(HOOKCBGHHLC LKALAAJENMF, GEDOJPFMCMG IOJPEFJHEJM = null)
	{
		Color result = Color.white;
		if (IOJPEFJHEJM != null)
		{
			if (IOJPEFJHEJM.HPMLIOLJFFH == StageSide.Player2 || IOJPEFJHEJM.HPMLIOLJFFH == StageSide.Player3)
			{
				result = BJELBPNBMGF.DGMJEHPLIAO(LKPKEOCIFAI.CJBBBNEDPJE.ODJPMGAFOFI);
			}
			else if (IOJPEFJHEJM.HPMLIOLJFFH == StageSide.Player1 || IOJPEFJHEJM.HPMLIOLJFFH == StageSide.Player4)
			{
				result = BJELBPNBMGF.DGMJEHPLIAO(LKPKEOCIFAI.CJBBBNEDPJE.PGOJGADIHIG);
			}
		}
		else if ((LKALAAJENMF.LCHEENAAGGA & 1) != 0L || (LKALAAJENMF.LCHEENAAGGA & 8) != 0L)
		{
			result = BJELBPNBMGF.DGMJEHPLIAO(LKPKEOCIFAI.CJBBBNEDPJE.ODJPMGAFOFI);
		}
		else if ((LKALAAJENMF.LCHEENAAGGA & 2) != 0L || (LKALAAJENMF.LCHEENAAGGA & 4) != 0L)
		{
			result = BJELBPNBMGF.DGMJEHPLIAO(LKPKEOCIFAI.CJBBBNEDPJE.PGOJGADIHIG);
		}
		return result;
	}

	public static string KBGHPMDONAK(HOOKCBGHHLC LKALAAJENMF, uint GHOANJEJADK = 0u, int EIGDNKPHKAF = 1)
	{
		string result = "";
		if (!string.IsNullOrEmpty(LKALAAJENMF.GEGFPOOFMCO.MNFBBKPAHGO))
		{
			return LKALAAJENMF.GEGFPOOFMCO.MNFBBKPAHGO;
		}
		string[] array = LKALAAJENMF.PLDNADKNAIA.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		foreach (string text in array)
		{
			if (text.Length == 0)
			{
				continue;
			}
			string[] array2 = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array2.Length <= 1 || int.Parse(array2[0]) != 2)
			{
				continue;
			}
			int result3;
			if (array2.Length > 4 && int.TryParse(array2[4], out var result2))
			{
				IList<int> list = null;
				switch (EIGDNKPHKAF)
				{
				case 1:
					Debug.LogError($"压制伤害组配置错误，请检查相关配置！maker table Id:{GHOANJEJADK} skill Id :{LKALAAJENMF.BJHIGAPDGBP}");
					return result;
				case 2:
				{
					HLNADPBABED dataById2 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(GHOANJEJADK, ignoreEmpty: true);
					if (dataById2 != null)
					{
						list = dataById2.FKLIACPKNLC;
					}
					MODJOHAABAE dataById3 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(GHOANJEJADK, ignoreEmpty: true);
					if (dataById3 != null)
					{
						list = dataById3.FKLIACPKNLC;
					}
					KIGIFPPMDJM dataById4 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(GHOANJEJADK, ignoreEmpty: true);
					if (dataById4 != null)
					{
						list = dataById4.FKLIACPKNLC;
					}
					break;
				}
				case 3:
				{
					HFJGCOAAHHK dataById = LKPKEOCIFAI.MJJMACOEBCN.GetDataById(GHOANJEJADK);
					if (dataById != null)
					{
						list = dataById.FKLIACPKNLC;
					}
					break;
				}
				case 4:
					Debug.LogError($"压制伤害组配置错误，请检查相关配置！maker table Id:{GHOANJEJADK} skill Id :{LKALAAJENMF.BJHIGAPDGBP}");
					return result;
				}
				if (list != null && list.Count > 0 && result2 - 1 < list.Count)
				{
					result = list.get_Item(result2 - 1).ToString();
				}
			}
			else if (int.TryParse(array2[1], out result3))
			{
				result = result3.ToString();
			}
			break;
		}
		return result;
	}

	private static void JJPGNMNLICG(List<OEDHFKOHAFO.GKEFFGMGNHM> JPFCMHEDDEJ, HOOKCBGHHLC IMBDBDFDNLH, bool BMFPEGIEJLN)
	{
		if (JPFCMHEDDEJ != null && IMBDBDFDNLH != null)
		{
			JPFCMHEDDEJ.Add(new OEDHFKOHAFO.GKEFFGMGNHM(IMBDBDFDNLH, BMFPEGIEJLN));
		}
	}

	public static bool IDKBOAAIMOL(GEDOJPFMCMG MJCGECFOFLP, HKGPJAKNMDP PAICNDDONKG)
	{
		bool result = false;
		if (MJCGECFOFLP != null)
		{
			List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
			List<GEDOJPFMCMG> list2 = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(MJCGECFOFLP.HPMLIOLJFFH, list2);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HBFHFLNPJLO(MJCGECFOFLP.HPMLIOLJFFH, list);
			foreach (GEDOJPFMCMG item in list)
			{
				list2.Add(item);
			}
			for (int i = 0; i < list2.Count; i++)
			{
				GEDOJPFMCMG gEDOJPFMCMG = list2.get_Item(i);
				if (!gEDOJPFMCMG.LADOMFNPHAO && !(gEDOJPFMCMG is BALGKLDJEIK { ABNKINHJJGO: false }))
				{
					BHJKFCLIGPC bHJKFCLIGPC = new BHJKFCLIGPC(MJCGECFOFLP.GPNEDNDNELJ, MJCGECFOFLP.BHHDFGNPJGE.GPNEDNDNELJ, PAICNDDONKG);
					bHJKFCLIGPC.MLCBIPNBJLE(new HBLOAPNMMHD(PAPJDGEPNMB: NLBEPDOOAID.HGMNMKINKCG(gEDOJPFMCMG), IHCHOJFOAAJ: gEDOJPFMCMG.GPNEDNDNELJ));
					if (bHJKFCLIGPC.ECEGGFLPAOC)
					{
						result = true;
						break;
					}
				}
			}
			global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
			global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list2);
		}
		return result;
	}

	public static int ADBFNHKMKGG(uint CMIJCFHPPEM)
	{
		int result = -1;
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
		if (dataById != null)
		{
			result = dataById.AIAADCCANCH;
		}
		return result;
	}

	public static int CBKEMCLAKBG(uint CMIJCFHPPEM, GEDOJPFMCMG IOJPEFJHEJM)
	{
		JGLEJONPJJG dKCCIKDMMLJ;
		if ((dKCCIKDMMLJ = IOJPEFJHEJM) != null)
		{
			LKPKEOCIFAI.FHDAGNCLMFK(CMIJCFHPPEM);
			int num = dKCCIKDMMLJ.IAFFJKPCINO(CMIJCFHPPEM, FLPKFDLFCGA(CMIJCFHPPEM, IOJPEFJHEJM), HMHJGGHPKBG: true, NMEFCOJNBKG: true);
			if (num > 0)
			{
				return num;
			}
		}
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
		if (dataById != null && dataById.KCCEHKCOOHL > 0)
		{
			return dataById.KCCEHKCOOHL;
		}
		return FLPKFDLFCGA(CMIJCFHPPEM, IOJPEFJHEJM);
	}

	public static bool DDNLCGMNMNO(HOOKCBGHHLC DMLAAAJAFLL)
	{
		string[] array = DMLAAAJAFLL.BODFFHBGOKO.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		uint num = 0u;
		if (array.Length == 3)
		{
			num = uint.Parse(array[2]);
		}
		return num != 0;
	}

	public static string OGEJGNJBJII(uint CMIJCFHPPEM, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, (int, int)[] EJPEBFLLLEB = null)
	{
		string BFMLOLHOLPC = "";
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		int fHHHHHIMABG = ((Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null) ? Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH : 0);
		if (dataById == null)
		{
			return BFMLOLHOLPC;
		}
		string[] array = dataById.BLIKAPHDBMJ(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)LNEABCGEHLO, EJPEBFLLLEB)).Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array2.Length < 2)
			{
				continue;
			}
			string s = array2[0];
			string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (!int.TryParse(s, out var result))
			{
				continue;
			}
			int num = int.Parse(array3[0]);
			switch (result)
			{
			case 0:
				if (num == -1)
				{
					if (array3.Length >= 3)
					{
						uint aBNGDBLPMBD = uint.Parse(array3[1]);
						int jANHBPLIPCA = int.Parse(array3[2]);
						DAKGHNIBIOL(ref BFMLOLHOLPC, CMIJCFHPPEM, aBNGDBLPMBD, jANHBPLIPCA, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH);
					}
				}
				else
				{
					AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num);
					if (dataById2 != null)
					{
						BFMLOLHOLPC = BFMLOLHOLPC + Environment.NewLine + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(90000), dataById2.MOLMKCBPIAH.EFBNCCHMFCE, dataById2.CBKAMNBKFLA.EFBNCCHMFCE);
					}
				}
				break;
			case 1:
				BFMLOLHOLPC = BFMLOLHOLPC + Environment.NewLine + HOMJKCMHFCE.OEFJKLGKDEC(num);
				break;
			}
		}
		return BFMLOLHOLPC;
	}

	public static int CIKNAPGFBME(uint AINPKHLOLNM, uint EDPIKFDJCKG)
	{
		MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(AINPKHLOLNM, ignoreEmpty: true);
		HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(EDPIKFDJCKG, ignoreEmpty: true);
		if (dataById != null && dataById2 != null)
		{
			string[] array = dataById2.PLDNADKNAIA.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int i = 0; i < array.Length; i++)
			{
				if (!int.TryParse(array[i], out var result))
				{
					continue;
				}
				foreach (uint item in dataById.OKIEGDMKKBL)
				{
					HLNADPBABED dataById3 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(item);
					if (dataById3 == null)
					{
						continue;
					}
					foreach (uint item2 in dataById3.ODPBAFHHPOP)
					{
						if (item2 == result)
						{
							return result;
						}
					}
					if (dataById3.AGOHCPGMALE == result)
					{
						return result;
					}
				}
			}
		}
		return 0;
	}

	public static void DAKGHNIBIOL(ref string BFMLOLHOLPC, uint CMIJCFHPPEM, uint ABNGDBLPMBD, int JANHBPLIPCA, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1)
	{
		bool flag = false;
		if (ECPLMNIMDGH == StageSide.Player2)
		{
			flag = true;
			DNBGBAGEJLG = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		}
		if (DNBGBAGEJLG != null)
		{
			HBMJJEJGOAJ dataById = LKPKEOCIFAI.HAIFGJKCOHF.GetDataById(ABNGDBLPMBD);
			LFKFPBOFHDL lFKFPBOFHDL = null;
			int num = 0;
			for (int num2 = dataById.BJHIGAPDGBP.Count - 1; num2 >= 0; num2--)
			{
				LFKFPBOFHDL dataById2 = LKPKEOCIFAI.OEEFANGDFFD.GetDataById(dataById.BJHIGAPDGBP[num2]);
				if (dataById2 != null && dataById2.NLNIODAMACF == ABNGDBLPMBD)
				{
					int CCFNJIAIHMB = 0;
					if (HKOIIHCJPPC(DNBGBAGEJLG, dataById2.NCNICNLOGDF, ref CCFNJIAIHMB) && CCFNJIAIHMB >= num)
					{
						num = CCFNJIAIHMB;
						lFKFPBOFHDL = dataById2;
					}
				}
			}
			if (lFKFPBOFHDL != null)
			{
				if (ECPLMNIMDGH == StageSide.Player2 && LNEABCGEHLO == 0)
				{
					LNEABCGEHLO = ABNGDBLPMBD * 100 + 1;
				}
				int num3 = -1;
				if (!string.IsNullOrEmpty(lFKFPBOFHDL.EEFPHMEGNJB))
				{
					List<int> pAKFKLDBJNK = lFKFPBOFHDL.PAKFKLDBJNK;
					for (int i = 0; i < pAKFKLDBJNK.Count; i++)
					{
						if (pAKFKLDBJNK.get_Item(i) == LNEABCGEHLO)
						{
							num3 = i;
						}
					}
				}
				else
				{
					num3 = 0;
				}
				if (num3 >= 0)
				{
					List<MPPHCKGIHCF> gNCIIBBOCBA = lFKFPBOFHDL.GNCIIBBOCBA;
					if (gNCIIBBOCBA.Count > num3)
					{
						MPPHCKGIHCF mPPHCKGIHCF = gNCIIBBOCBA.get_Item(num3);
						if (mPPHCKGIHCF.HFEFEINFMKI.Length >= JANHBPLIPCA)
						{
							int num4 = mPPHCKGIHCF.HFEFEINFMKI[JANHBPLIPCA - 1];
							AMOLJFDNBBA dataById3 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num4);
							if (dataById3 != null)
							{
								BFMLOLHOLPC = BFMLOLHOLPC + Environment.NewLine + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(90000), dataById3.MOLMKCBPIAH.EFBNCCHMFCE, dataById3.CBKAMNBKFLA.EFBNCCHMFCE);
							}
						}
					}
				}
				else
				{
					Debug.LogError($"仅提示填表用：buffShareLimit表中找不到天赋对应的 skillID：{CMIJCFHPPEM} gunGrade：{LNEABCGEHLO}");
				}
			}
		}
		if (flag)
		{
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(DNBGBAGEJLG);
		}
	}

	public static bool JMKPLJBNIHC(int KPIFLDECOPI, int NLLDPGGOKDB)
	{
		if (KPIFLDECOPI == 0 || NLLDPGGOKDB == 0)
		{
			return false;
		}
		EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(KPIFLDECOPI, ignoreEmpty: true);
		if (dataById == null || dataById.GJBFKJANHCI != 1)
		{
			return false;
		}
		EAEGOBPPEJE dataById2 = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(NLLDPGGOKDB, ignoreEmpty: true);
		if (dataById2 == null || dataById2.GJBFKJANHCI != 3)
		{
			return false;
		}
		return true;
	}

	public static uint MHBEOLGJOKP(uint AINPKHLOLNM, uint DIGAMFDNPEO)
	{
		MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(AINPKHLOLNM, ignoreEmpty: true);
		if (dataById != null)
		{
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			list.Clear();
			foreach (uint item in dataById.ODPBAFHHPOP)
			{
				list.Add(item);
			}
			list.Add(dataById.KOPGIMBDJJB);
			foreach (uint item2 in list)
			{
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item2, ignoreEmpty: true);
				if (dataById2 == null)
				{
					continue;
				}
				string[] array = dataById2.PLDNADKNAIA.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result) && result == DIGAMFDNPEO)
					{
						return item2;
					}
				}
			}
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		}
		return 0u;
	}

	public static string EFNLGEADBIC(uint CMIJCFHPPEM, bool PIICEPJKBHJ = false, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, bool HDOJJLEPBFK = true, int GPAIPPMAFDA = 0, (int, int)[] EJPEBFLLLEB = null)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return "";
		}
		int fHHHHHIMABG = ((Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null) ? Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH : GPAIPPMAFDA);
		HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(LNEABCGEHLO), EJPEBFLLLEB);
		string text;
		if (PIICEPJKBHJ)
		{
			text = dataById.BNILPHEBHJE(jJHIEGJDPCP).EFBNCCHMFCE;
		}
		else
		{
			text = dataById.AOGICOKKCMM(jJHIEGJDPCP).EFBNCCHMFCE;
			if (HDOJJLEPBFK)
			{
				string text2 = OGEJGNJBJII(CMIJCFHPPEM, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, EJPEBFLLLEB);
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + Environment.NewLine + text2;
				}
			}
		}
		return text;
	}

	public static bool IKGMDJIAFJO(uint CMIJCFHPPEM)
	{
		return LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(CMIJCFHPPEM, ignoreEmpty: true) != null;
	}

	public static void LJFFMCFOPHK(GEDOJPFMCMG DJKCIMOBOCM, out (int, int)[] EJPEBFLLLEB)
	{
		EJPEBFLLLEB = null;
		if (DJKCIMOBOCM == null || !(DJKCIMOBOCM is FEAOJHGABFL { DIKIAIPKKEG: { Count: not 0 } readOnlyList }))
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>(readOnlyList.Count);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = readOnlyList.get_Item(i);
			if (fPJOLKOMCBK != null && !fPJOLKOMCBK.LADOMFNPHAO)
			{
				list.Add((fPJOLKOMCBK.MCECGOJNAPA, fPJOLKOMCBK.NGPABPFGPOL));
			}
		}
		if (list.Count > 0)
		{
			EJPEBFLLLEB = list.ToArray();
		}
	}

	public static bool GDHAEMKFFLI(int JDIOPLGDMBD, FEAOJHGABFL DJKCIMOBOCM)
	{
		EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		if (dataById == null || dataById.GJBFKJANHCI == 0)
		{
			return false;
		}
		EAGPBEKLDOI dataById2 = LKPKEOCIFAI.MBOJCEHAOHB.GetDataById(dataById.GJBFKJANHCI);
		if (dataById2 == null || dataById2.PAPJDGEPNMB != 1)
		{
			return false;
		}
		foreach (FPJOLKOMCBK item in DJKCIMOBOCM.DIKIAIPKKEG)
		{
			if (item.OOFNHKBPKHK == null || item.OOFNHKBPKHK.GJBFKJANHCI == 3)
			{
				return true;
			}
		}
		return false;
	}

	private static void JJPGNMNLICG(List<OEDHFKOHAFO.GKEFFGMGNHM> JPFCMHEDDEJ, uint KDLOGDNAJHF, bool BMFPEGIEJLN = false, bool OEJGDMDLELF = false)
	{
		if (JPFCMHEDDEJ != null && KDLOGDNAJHF != 0)
		{
			HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(KDLOGDNAJHF);
			if (hOOKCBGHHLC != null)
			{
				JPFCMHEDDEJ.Add(new OEDHFKOHAFO.GKEFFGMGNHM(hOOKCBGHHLC, BMFPEGIEJLN, OEJGDMDLELF));
			}
		}
	}

	public static Vector3 FCDIMNHOKNH(float DJDHECIDACN)
	{
		float f = DJDHECIDACN * ((float)Math.PI / 180f);
		float x = Mathf.Sin(f);
		float z = Mathf.Cos(f);
		return new Vector3(x, 0f, z);
	}

	public static bool LAMGAPAFOLM(int CECHBIBLHJB)
	{
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(CECHBIBLHJB, ignoreEmpty: true);
		if (dataById != null)
		{
			if (dataById.IGODHGLMPKI == 0)
			{
				return dataById.KBOGEFAKMDB.Count > 0;
			}
			return true;
		}
		return false;
	}

	public static string HILLBIENGDC(uint IHADGKONDPK, string MLLLHMMFCLJ, string HEJBIIJOEAM)
	{
		new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L);
		List<EEEDIEHKNPC.BuffDetailInfo> list = CMNDLKAAKIB(MLLLHMMFCLJ, HEJBIIJOEAM);
		string format = "<keyword={1}>{0}</keyword>";
		List<string> list2 = new List<string>();
		foreach (EEEDIEHKNPC.BuffDetailInfo item in list)
		{
			string arg = Convert.ToBase64String(CIGNDCKJLMF.EEILOPOLBKL(item));
			list2.Add(string.Format(format, item.Name, arg));
		}
		string result = "";
		try
		{
			object[] args = list2.ToArray();
			result = string.Format(MLLLHMMFCLJ, args);
		}
		catch (Exception value)
		{
			Debug.LogError($"策划测试用:出错cellId: {IHADGKONDPK} descStr {MLLLHMMFCLJ} result长度 {list2.Count}");
			Console.WriteLine(value);
		}
		return result;
	}

	public static uint LDODJGAAAHN(JPIBEPHOMCD IJIGNHJKKIC, FEAOJHGABFL OLIOHPIGCIM, int KHHMKPDJKPG)
	{
		CLLPPPOHJCM cLLPPPOHJCM = OLIOHPIGCIM.HECIANNKDEB(0u, KHHMKPDJKPG, EJFEMFMGODJ: false, BBJMOBPCKLB: true);
		if (cLLPPPOHJCM == null)
		{
			return 0u;
		}
		GEDOJPFMCMG gEDOJPFMCMG = IJIGNHJKKIC.FCEHIPINJJN(cLLPPPOHJCM.OLGAMPAGFCE);
		if (gEDOJPFMCMG == null)
		{
			foreach (HCMEGELGGDA item in IJIGNHJKKIC.IJELEMFGGKK())
			{
				if (item.GPNEDNDNELJ == cLLPPPOHJCM.OLGAMPAGFCE)
				{
					gEDOJPFMCMG = item;
					break;
				}
			}
		}
		if (gEDOJPFMCMG == null)
		{
			Debug.LogError("物件放的技能，maker不存在，buffId = " + KHHMKPDJKPG + " MakerId = " + cLLPPPOHJCM.OLGAMPAGFCE);
			return 0u;
		}
		return gEDOJPFMCMG.FHLLOFEAJDN;
	}

	public static string GCFGFDPMHFF(uint CMIJCFHPPEM, bool PIICEPJKBHJ = false, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1)
	{
		string aHNGDJFGGCL = EFNLGEADBIC(CMIJCFHPPEM, PIICEPJKBHJ, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, HDOJJLEPBFK: false);
		EEEDIEHKNPC eEEDIEHKNPC = new EEEDIEHKNPC(LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, 0L);
		eEEDIEHKNPC.HFJKIOJDCEP(CMIJCFHPPEM);
		return EOICOPLMKAL.JGDNDCLHBNO(CMIJCFHPPEM, aHNGDJFGGCL, eEEDIEHKNPC);
	}

	public static bool JIFHKCGOLCH(GEDOJPFMCMG MJCGECFOFLP, HKGPJAKNMDP PAICNDDONKG)
	{
		HOOKCBGHHLC hOOKCBGHHLC = PAICNDDONKG.OHJJNCNJCCN;
		bool flag = false;
		if (hOOKCBGHHLC.GEGBBEHOGAB)
		{
			flag |= IDKBOAAIMOL(MJCGECFOFLP, PAICNDDONKG);
		}
		if (hOOKCBGHHLC.LIIKCLJGIPC)
		{
			flag |= OBCICLFLBNK(MJCGECFOFLP, PAICNDDONKG);
		}
		if (hOOKCBGHHLC.PHOIOIIFILL)
		{
			flag = true;
		}
		if (hOOKCBGHHLC.IIJDDKLAGPB)
		{
			flag = POBIKAILNBP(MJCGECFOFLP, PAICNDDONKG);
		}
		if (hOOKCBGHHLC.AHMOMJHBDLN)
		{
			flag = true;
		}
		if (hOOKCBGHHLC.MCFMKKCDEAN)
		{
			flag = OBCICLFLBNK(MJCGECFOFLP, PAICNDDONKG, CFDJMKCJFAP: true);
		}
		return flag;
	}

	public static int BJPBIOPKPNI(uint CMIJCFHPPEM)
	{
		int num = 0;
		HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(CMIJCFHPPEM);
		if (hOOKCBGHHLC != null)
		{
			num = hOOKCBGHHLC.JMPIFFCAGBG;
			if (num <= 0)
			{
				Dictionary<uint, HOOKCBGHHLC.NEJIHNOMHJB> dictionary = hOOKCBGHHLC.LNLMNCEIODF;
				if (dictionary != null)
				{
					foreach (KeyValuePair<uint, HOOKCBGHHLC.NEJIHNOMHJB> item in dictionary)
					{
						HOOKCBGHHLC hOOKCBGHHLC2 = LKPKEOCIFAI.FHDAGNCLMFK(item.Value.GPAOPDMHHFH);
						if (hOOKCBGHHLC2 != null)
						{
							num = hOOKCBGHHLC2.JMPIFFCAGBG;
							if (num > 0)
							{
								break;
							}
						}
					}
				}
			}
		}
		return num;
	}

	public static List<int> BPFEGBLBAOL(string JBCELGIHLDJ)
	{
		string[] array = JBCELGIHLDJ.Split(',');
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!(text == string.Empty) && int.TryParse(text, out var result) && result != 0)
			{
				list.Add(result);
			}
		}
		return list;
	}

	public static bool AJFMCPGENHO(this HOOKCBGHHLC LKALAAJENMF)
	{
		OGOKBIACALD dataById = LKPKEOCIFAI.KOFLFMKIHNI.GetDataById(LKALAAJENMF.NDGCIJLPDHM);
		if (dataById != null && dataById.OKIBLDOJHKF.Count > 0)
		{
			return true;
		}
		return false;
	}

	public static bool PEMEHAAFFHB(OAPGPFCGHPA BNNFONMDHPI, Vector3 AFEANGCIHIP)
	{
		if (BNNFONMDHPI == null)
		{
			return false;
		}
		Vector3 vector = BNNFONMDHPI.AEMIODFJKKJ.KEDKDBNFCJF;
		Vector3 to = AFEANGCIHIP - BNNFONMDHPI.AMPNKEIAONA;
		float num = Vector3.SignedAngle(vector, to, Vector3.up);
		int num2 = BNNFONMDHPI.DEGJLAGLPCD.BPDHKHNKLDG;
		int num3 = BNNFONMDHPI.DEGJLAGLPCD.DLHDOAINFIG;
		if ((!Mathf.Approximately(num, num2) && num < (float)num2) || (!Mathf.Approximately(num, num3) && num > (float)num3))
		{
			Debug.LogWarning("BodyPart无法旋转 " + num);
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	internal static void KEPAOAKAMAI(uint FMDDONDECMJ, string IBBFIJAMCDK, ref GPNEMKLHPIP P_2)
	{
		switch (FMDDONDECMJ)
		{
		case 1u:
			P_2.rangeText.text = HOMJKCMHFCE.OEFJKLGKDEC(80018);
			break;
		case 8u:
			P_2.rangeText.text = HOMJKCMHFCE.OEFJKLGKDEC(80019);
			break;
		case 7u:
			P_2.rangeText.text = HOMJKCMHFCE.OEFJKLGKDEC(80060);
			break;
		case 2u:
		{
			string[] array2 = IBBFIJAMCDK.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array2.Length >= 1)
			{
				int num2 = int.Parse(array2[0]);
				P_2.rangeText.text = $"{num2 / 100} × {num2 / 100}";
			}
			break;
		}
		default:
		{
			string[] array = IBBFIJAMCDK.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length > 1)
			{
				int num = int.Parse(array[0]);
				P_2.rangeText.text = $"{num / 100}";
			}
			break;
		}
		}
	}

	public static bool POBIKAILNBP(GEDOJPFMCMG MJCGECFOFLP, HKGPJAKNMDP PAICNDDONKG)
	{
		BHJKFCLIGPC bHJKFCLIGPC = new BHJKFCLIGPC(MJCGECFOFLP.GPNEDNDNELJ, MJCGECFOFLP.BHHDFGNPJGE.GPNEDNDNELJ, PAICNDDONKG);
		bHJKFCLIGPC.MLCBIPNBJLE(new HBLOAPNMMHD(PAPJDGEPNMB: NLBEPDOOAID.HGMNMKINKCG(MJCGECFOFLP), IHCHOJFOAAJ: MJCGECFOFLP.GPNEDNDNELJ));
		return bHJKFCLIGPC.ECEGGFLPAOC;
	}

	public static string JACECIKJPGP(HOOKCBGHHLC DMLAAAJAFLL)
	{
		switch ((DNKCFFFFHPM)DMLAAAJAFLL.IGBJAGHOKMM)
		{
		case DNKCFFFFHPM.eTarget:
			return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80018L).NHIJNFCHPLL);
		case DNKCFFFFHPM.eCircle:
		{
			int[] array = CICBDNJLIBA.KPHHGDBFBEB(DMLAAAJAFLL.AOEMDNHICCL);
			if (array.Length >= 0)
			{
				if (array[0] >= 3000)
				{
					return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80220).NHIJNFCHPLL);
				}
				return string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80054).NHIJNFCHPLL), (float)array[0] / 100f);
			}
			break;
		}
		case DNKCFFFFHPM.eSquare:
		case DNKCFFFFHPM.eCustom:
			return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80016L).NHIJNFCHPLL);
		case DNKCFFFFHPM.eFullMap:
			return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80019L).NHIJNFCHPLL);
		}
		return string.Empty;
	}

	public static int FLPKFDLFCGA(uint CMIJCFHPPEM, GEDOJPFMCMG IOJPEFJHEJM)
	{
		int lMAJOIJDLBO = 0;
		if (IOJPEFJHEJM != null && IOJPEFJHEJM.GOOJKACKHMK != null && IOJPEFJHEJM.GOOJKACKHMK.JKBFIAPPDKF != null)
		{
			lMAJOIJDLBO = IOJPEFJHEJM.GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM;
		}
		if (IOJPEFJHEJM is HPHKNEEAIHA hPHKNEEAIHA)
		{
			lMAJOIJDLBO = hPHKNEEAIHA.HHKDFLPHHAJ.GCKKBKIHPHM;
		}
		return FLPKFDLFCGA(CMIJCFHPPEM, lMAJOIJDLBO);
	}

	public static bool OKHOICOHOCK(GEDOJPFMCMG DJKCIMOBOCM, uint CMIJCFHPPEM)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return false;
		}
		if (DJKCIMOBOCM == null)
		{
			return true;
		}
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list.Clear();
		foreach (HKGPJAKNMDP item2 in DJKCIMOBOCM.OCJLCBGAEFH())
		{
			int item = item2.OHJJNCNJCCN.GEGFPOOFMCO.KJJBJIMBILB;
			if (item2.OHJJNCNJCCN.GEGFPOOFMCO.KJJBJIMBILB > 0 && !list.Contains(item))
			{
				list.Add(item);
			}
		}
		List<int> list2 = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list2.Clear();
		if (dataById != null && DJKCIMOBOCM != null)
		{
			foreach (FPJOLKOMCBK item3 in DJKCIMOBOCM.DIKIAIPKKEG)
			{
				foreach (int item4 in list)
				{
					if (item3.MCECGOJNAPA > 0 && item3.MCECGOJNAPA == item4 && !list2.Contains(item4))
					{
						list2.Add(item4);
					}
				}
			}
		}
		bool result = false;
		if (list2.Count > 0)
		{
			foreach (int item5 in list2)
			{
				if (dataById.DBLGJEGIIDD(item5))
				{
					result = true;
				}
			}
		}
		else
		{
			result = dataById.DBLGJEGIIDD();
		}
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list2);
		return result;
	}

	public static bool CNDBAKECDPF(OGOKBIACALD PAICNDDONKG, out NAMLFGPIBPA NECIDELINBC)
	{
		NECIDELINBC = NAMLFGPIBPA.None;
		if (PAICNDDONKG == null)
		{
			return false;
		}
		if (PAICNDDONKG.OKIBLDOJHKF.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < PAICNDDONKG.OKIBLDOJHKF.Count; i++)
		{
			if (PAICNDDONKG.NHGHFOOABHC[i] == 1 && Enum.TryParse<NAMLFGPIBPA>(PAICNDDONKG.OKIBLDOJHKF[i], out var result))
			{
				NECIDELINBC = result;
				break;
			}
		}
		return true;
	}

	public static bool DPIKGEHKBHB(BHJKFCLIGPC PPGAIENCJIM, GEDOJPFMCMG MJCGECFOFLP)
	{
		if (MJCGECFOFLP.HPMLIOLJFFH != StageSide.Player1)
		{
			return false;
		}
		if (PPGAIENCJIM != null)
		{
			List<KNLFOJIAFEI> list = global::CBJBMMNFNCJ<List<KNLFOJIAFEI>>.BPNNBLKPKGL();
			PPGAIENCJIM.DJKBKFPEAIC(list);
			foreach (KNLFOJIAFEI item in list)
			{
				if (!item.JOEHCBDOCIB || item.KAJHAJDJJJN == null)
				{
					continue;
				}
				HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(item.GPNEDNDNELJ);
				List<AKMOPIFGKBB> list2 = global::CBJBMMNFNCJ<List<AKMOPIFGKBB>>.BPNNBLKPKGL();
				PPGAIENCJIM.AHKJAANCABO(list2, DDAAHEBOOGH: true);
				foreach (long item2 in item.KAJHAJDJJJN)
				{
					bool flag = false;
					foreach (AKMOPIFGKBB item3 in list2)
					{
						if (item3.NLCEOGLCJCH == KJJGJOKJEMG.eRole && MJCGECFOFLP.GPNEDNDNELJ == item2)
						{
							flag = true;
						}
					}
					if (flag && !hCMEGELGGDA.KHJNDMJFLDB && FEIGEFKHBMM.OOGGGLJHJKG(MJCGECFOFLP.HPMLIOLJFFH, hCMEGELGGDA.HPMLIOLJFFH))
					{
						return true;
					}
				}
				global::CBJBMMNFNCJ<List<AKMOPIFGKBB>>.ReleaseGlobal(list2);
			}
			global::CBJBMMNFNCJ<List<KNLFOJIAFEI>>.ReleaseGlobal(list);
		}
		return false;
	}

	public static fixV3 FCDIMNHOKNH(fix64 DJDHECIDACN)
	{
		fix64 mDLJCPCEJCM = fix64.EPKDOJLJKKD(DJDHECIDACN, fix64.MEKONCAOKFG((float)Math.PI / 180f));
		fix64 mDLJCPCEJCM2 = fix64.GKIGLBAEGCI(mDLJCPCEJCM);
		fix64 dMDHHKAKIGL = fix64.EPKHNKHGELH(mDLJCPCEJCM);
		return new fixV3(mDLJCPCEJCM2, fix64.MEKONCAOKFG(0f), dMDHHKAKIGL);
	}

	public static bool PIECOLKJIJA(GEDOJPFMCMG NDAJIJLLPDN, GEDOJPFMCMG IEELGIJIDAL, NCNLJOAEJGK HCOHOPBMPLC, HKGPJAKNMDP PAICNDDONKG)
	{
		if (!PAICNDDONKG.OHJJNCNJCCN.IIJDDKLAGPB && NDAJIJLLPDN.GPNEDNDNELJ == IEELGIJIDAL.GPNEDNDNELJ)
		{
			return false;
		}
		if (NDAJIJLLPDN is OAPGPFCGHPA { DEGJLAGLPCD: var hLNADPBABED } oAPGPFCGHPA && (hLNADPBABED == null || hLNADPBABED.OLGHHLPPAMF != 0))
		{
			BCMOLLNFFII[] hFAPJKGCKNN = HFAPJKGCKNN;
			foreach (BCMOLLNFFII mAFGBGEHLBJ in hFAPJKGCKNN)
			{
				NCNLJOAEJGK nCNLJOAEJGK = oAPGPFCGHPA.HKAEIBGLFBN(mAFGBGEHLBJ);
				if (nCNLJOAEJGK != null && PAICNDDONKG.NPIDAGJAJMK(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM, IEELGIJIDAL, IEELGIJIDAL.BHHDFGNPJGE, nCNLJOAEJGK, NDAJIJLLPDN.HCPKAHOHHNO))
				{
					return true;
				}
			}
			return false;
		}
		return PAICNDDONKG.NPIDAGJAJMK(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM, IEELGIJIDAL, IEELGIJIDAL.BHHDFGNPJGE, HCOHOPBMPLC, NDAJIJLLPDN.HCPKAHOHHNO);
	}

	public static List<uint> JBNKGCGKFIK(int JDIOPLGDMBD)
	{
		List<uint> list = new List<uint>();
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		if (dataById.IGODHGLMPKI != 0)
		{
			list.Add(dataById.IGODHGLMPKI);
		}
		foreach (uint item in dataById.KBOGEFAKMDB)
		{
			AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null && dataById2.IGODHGLMPKI != 0)
			{
				list.Add(dataById2.IGODHGLMPKI);
			}
		}
		return list;
	}

	[CompilerGenerated]
	internal static void GNGLDJDMIGL(uint FJGNLLKNIHD, string BJHKEJIMFII, bool EFDIEAOEGJM, ref GPNEMKLHPIP P_3)
	{
		switch (FJGNLLKNIHD)
		{
		case 1u:
			P_3.rangeWideText.text = HOMJKCMHFCE.OEFJKLGKDEC(80016);
			break;
		case 8u:
			P_3.rangeWideText.text = HOMJKCMHFCE.OEFJKLGKDEC(80019);
			break;
		case 7u:
			P_3.rangeWideText.text = HOMJKCMHFCE.OEFJKLGKDEC(80060);
			break;
		case 2u:
		{
			string[] array2 = BJHKEJIMFII.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array2.Length > 1)
			{
				int num2 = int.Parse(array2[0]);
				int.Parse(array2[1]);
				P_3.rangeWideText.text = $"{num2 / 100} × {num2 / 100}";
			}
			break;
		}
		default:
		{
			string[] array = BJHKEJIMFII.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length > 1)
			{
				int num = int.Parse(array[0]);
				P_3.rangeWideText.text = $"{num / 100}";
			}
			break;
		}
		}
	}

	public static HHKDFLPHHAJ MFJLKAKPKAO(uint MHNEDBJJAJC, int JJDBINEHHEK)
	{
		HHKDFLPHHAJ hHKDFLPHHAJ = null;
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNEDBJJAJC, ignoreEmpty: true);
		if (dataById != null)
		{
			hHKDFLPHHAJ = new FEFOOLPNOHD();
			hHKDFLPHHAJ.PKBKGFGNFBL(dataById, JJDBINEHHEK);
		}
		MODJOHAABAE dataById2 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(MHNEDBJJAJC, ignoreEmpty: true);
		if (dataById2 != null)
		{
			hHKDFLPHHAJ = new NEIFOMEECMH();
			hHKDFLPHHAJ.PKBKGFGNFBL(dataById2, JJDBINEHHEK);
		}
		return hHKDFLPHHAJ;
	}

	public static bool OKHOICOHOCK(List<int> OFKJCOMBKIO, uint CMIJCFHPPEM, List<int> HFEFEINFMKI)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list.Clear();
		foreach (int item2 in OFKJCOMBKIO)
		{
			HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item2, ignoreEmpty: true);
			if (dataById2 != null)
			{
				int item = dataById2.GEGFPOOFMCO.KJJBJIMBILB;
				if (dataById2.GEGFPOOFMCO.KJJBJIMBILB > 0 && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		List<int> list2 = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		list2.Clear();
		if (HFEFEINFMKI != null)
		{
			foreach (int item3 in HFEFEINFMKI)
			{
				foreach (int item4 in list)
				{
					if (item3 > 0 && item3 == item4 && !list2.Contains(item4))
					{
						list2.Add(item4);
					}
				}
			}
		}
		bool result = false;
		if (list2.Count > 0)
		{
			foreach (int item5 in list2)
			{
				if (dataById.DBLGJEGIIDD(item5))
				{
					result = true;
				}
			}
		}
		else
		{
			result = dataById.DBLGJEGIIDD();
		}
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list2);
		return result;
	}

	public static List<EEEDIEHKNPC.BuffDetailInfo> CMNDLKAAKIB(string MLLLHMMFCLJ, string HEJBIIJOEAM)
	{
		string BFMLOLHOLPC = MLLLHMMFCLJ;
		List<EEEDIEHKNPC.BuffDetailInfo> list = new List<EEEDIEHKNPC.BuffDetailInfo>();
		string[] array = HEJBIIJOEAM.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (array.Length == 1 && string.IsNullOrEmpty(array[0]))
		{
			return list;
		}
		for (int i = 0; i < array.Length; i++)
		{
			uint jDIOPLGDMBD = 0u;
			string lOFOELMBDBM = "";
			string pMFCCJJFPCF = "";
			bool gKHIJJPDAGD = false;
			uint lCPCHEOGNBE = 0u;
			string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array2.Length >= 2)
			{
				string s = array2[0];
				string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (int.TryParse(s, out var result))
				{
					int num = int.Parse(array3[0]);
					switch (result)
					{
					case 0:
					{
						if (num == -1)
						{
							if (array3.Length >= 3)
							{
								uint aBNGDBLPMBD = uint.Parse(array3[1]);
								int jANHBPLIPCA = int.Parse(array3[2]);
								DAKGHNIBIOL(ref BFMLOLHOLPC, 0u, aBNGDBLPMBD, jANHBPLIPCA);
							}
							break;
						}
						AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num);
						if (dataById2 != null)
						{
							jDIOPLGDMBD = (uint)num;
							lOFOELMBDBM = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
							pMFCCJJFPCF = dataById2.CBKAMNBKFLA.EFBNCCHMFCE;
						}
						break;
					}
					case 1:
					{
						jDIOPLGDMBD = 0u;
						AHJIMGAIABH dataById = LKPKEOCIFAI.BJBDPEHLHCN.GetDataById(num);
						if (dataById != null)
						{
							lOFOELMBDBM = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
							pMFCCJJFPCF = dataById.CBKAMNBKFLA.EFBNCCHMFCE;
							lCPCHEOGNBE = (uint)num;
						}
						else
						{
							pMFCCJJFPCF = HOMJKCMHFCE.OEFJKLGKDEC(num);
						}
						gKHIJJPDAGD = true;
						break;
					}
					}
				}
			}
			EEEDIEHKNPC.BuffDetailInfo item = new EEEDIEHKNPC.BuffDetailInfo(jDIOPLGDMBD, lOFOELMBDBM, pMFCCJJFPCF, null, gKHIJJPDAGD, 0u, null, StageSide.Player1, lCPCHEOGNBE, 0L);
			list.Add(item);
		}
		return list;
	}

	public static bool HIMKDBGMELJ(OGOKBIACALD NEKEFPEAEID)
	{
		if (NEKEFPEAEID != null && NEKEFPEAEID.JJMKOPMCGAM)
		{
			return true;
		}
		return false;
	}

	public static bool GLHHCLDNIIE(out APGPNMKLKHB PGNGAOJMPEF)
	{
		PGNGAOJMPEF = HOMJKCMHFCE.PHJGHEGGGIH(11L);
		return true;
	}

	public static int LHLJLJLLGLG(uint CMIJCFHPPEM, GEDOJPFMCMG IOJPEFJHEJM = null, uint OHOIIMPNHJB = 0u)
	{
		JGLEJONPJJG dKCCIKDMMLJ;
		if ((dKCCIKDMMLJ = IOJPEFJHEJM) != null)
		{
			HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(CMIJCFHPPEM);
			if (dKCCIKDMMLJ.ACKFDOFCHAI(hOOKCBGHHLC, out var GHDHJFENBDE, NMEFCOJNBKG: true, hOOKCBGHHLC.JMPIFFCAGBG))
			{
				return GHDHJFENBDE;
			}
		}
		int num = ADBFNHKMKGG((OHOIIMPNHJB == 0) ? CMIJCFHPPEM : OHOIIMPNHJB);
		if (num < 0)
		{
			return BJPBIOPKPNI(CMIJCFHPPEM);
		}
		return num;
	}
}
