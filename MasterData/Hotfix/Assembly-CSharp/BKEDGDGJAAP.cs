using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using LitJson;

public static class BKEDGDGJAAP
{
	private sealed class LJLOJLNBJKL
	{
		private sealed class PGDPMCDKOML : BPIGECPAGPF
		{
			public PGDPMCDKOML()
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

			public KJDPLLNIBGE AMAINBNGKAK(ENDHLKKDEPG JDNMKPCKAOB)
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		private readonly IServiceProvider LAGPNGPMPJB;

		private readonly PHEEPCOGGGB JGAICOJFJBC;

		private readonly CEJFFOIOEOF HMFABKAPLKJ;

		private readonly IReadOnlyDictionary<string, LGKODGIGKAF> GBFDGLCHEBG;

		private readonly Dictionary<string, HMDCIHOCKPM> CEKLJKPLJAP = new Dictionary<string, HMDCIHOCKPM>(StringComparer.Ordinal);

		private readonly Dictionary<string, KJACHEJHFFE> CPNHMLEBBLI = new Dictionary<string, KJACHEJHFFE>(StringComparer.Ordinal);

		private readonly Dictionary<string, string> FCNDDEEFEPE = new Dictionary<string, string>(StringComparer.Ordinal);

		private readonly Dictionary<string, bool> ONGCMFJNBGM = new Dictionary<string, bool>(StringComparer.Ordinal);

		private readonly HashSet<string> EIIEDMPLDAC = new HashSet<string>(StringComparer.Ordinal);

		private static readonly BPIGECPAGPF NOFIAEDKOEB = new PGDPMCDKOML();

		private int FMPMCDIJEOJ(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.BHHGAOODPKH == null || string.IsNullOrWhiteSpace(KEPDNCAPPMD.BHHGAOODPKH.NLCEOGLCJCH))
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingActionType: node='" + IHCHOJFOAAJ + "'");
				return -16;
			}
			int num = IPCKBGKDEDB(KEPDNCAPPMD.BHHGAOODPKH, out var EKKHGACDHMG);
			if (num != 0)
			{
				return num;
			}
			BJHFHJNLJJI bJHFHJNLJJI = new BJHFHJNLJJI(HMFABKAPLKJ, EKKHGACDHMG, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)bJHFHJNLJJI);
			CPNHMLEBBLI.set_Item(IHCHOJFOAAJ, EKKHGACDHMG);
			NMHIDLMLBHE = bJHFHJNLJJI;
			return 0;
		}

		private int NNJBGIEAAJO(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count == 0)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingChildren: node='" + IHCHOJFOAAJ + "', type='selector'");
				return -15;
			}
			HMDCIHOCKPM[] array = new HMDCIHOCKPM[KEPDNCAPPMD.CEDNHAHGMLL.Count];
			for (int i = 0; i < KEPDNCAPPMD.CEDNHAHGMLL.Count; i++)
			{
				string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(i);
				int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
				if (num != 0)
				{
					return num;
				}
				int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
				if (num2 != 0)
				{
					return num2;
				}
				array[i] = NMHIDLMLBHE2;
			}
			MKCNDKLPFKF mKCNDKLPFKF = new MKCNDKLPFKF(array, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)mKCNDKLPFKF);
			NMHIDLMLBHE = mKCNDKLPFKF;
			return 0;
		}

		private int OIGKLJIIBGG(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			IFCDBKAEGKD iFCDBKAEGKD = KEPDNCAPPMD.AMAINBNGKAK;
			if (iFCDBKAEGKD == null || string.IsNullOrWhiteSpace(iFCDBKAEGKD.NLCEOGLCJCH))
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingConditionDecoratorType: node='" + IHCHOJFOAAJ + "'");
				return -23;
			}
			int num = BGCFIILOLMC(iFCDBKAEGKD, out var NBFLHGBNAPM);
			if (num != 0)
			{
				return num;
			}
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: condition_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num2 = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num3 != 0)
			{
				return num3;
			}
			PCHPLHNBGNI pCHPLHNBGNI = new PCHPLHNBGNI(HMFABKAPLKJ, NBFLHGBNAPM, NMHIDLMLBHE2, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)pCHPLHNBGNI);
			NMHIDLMLBHE = pCHPLHNBGNI;
			return 0;
		}

		private int FEGEJGDDOJM(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: fail_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num != 0)
			{
				return num;
			}
			int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num2 != 0)
			{
				return num2;
			}
			PKBOFLHCDCN pKBOFLHCDCN = new PKBOFLHCDCN(NMHIDLMLBHE2, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)pKBOFLHCDCN);
			NMHIDLMLBHE = pKBOFLHCDCN;
			return 0;
		}

		public int KPAPABGKINC(string IHCHOJFOAAJ, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			MBKEKIKNCJD(IHCHOJFOAAJ);
			if (CEKLJKPLJAP.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				NMHIDLMLBHE = value;
				return 0;
			}
			if (ONGCMFJNBGM.TryGetValue(IHCHOJFOAAJ, out var value2) & value2)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrCycleDetected: node='" + IHCHOJFOAAJ + "'");
				return -13;
			}
			ONGCMFJNBGM.set_Item(IHCHOJFOAAJ, true);
			try
			{
				if (!GBFDGLCHEBG.TryGetValue(IHCHOJFOAAJ, out var value3))
				{
					HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrUnknownNodeId: id='" + IHCHOJFOAAJ + "'");
					return -14;
				}
				int result;
				switch (value3.IHAAMANEKNM)
				{
				case "action":
					result = FMPMCDIJEOJ(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "condition":
					result = CDBOOHMNGIB(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "selector":
					result = NNJBGIEAAJO(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "sequence":
					result = FLMLAHDNPDJ(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "parallel":
					result = JAIECFCEOBD(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "utility_selector":
					result = EFHKMEJOPLI(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "condition_decorator":
					result = OIGKLJIIBGG(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "cooldown_decorator":
					result = MHHPAGLDELJ(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "delay_decorator":
					result = MENLPKMIBAI(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "invert_decorator":
					result = IPKGOAOIKIG(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "succ_decorator":
					result = AFHBOGAMOMI(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "fail_decorator":
					result = FEGEJGDDOJM(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "repeat_decorator":
					result = OOEHKEPJDAE(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "always_running_decorator":
					result = MNCBKLJPOGP(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "optional_decorator":
					result = EHGFHFOCDOH(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				case "run_once_in_life_time_decorator":
					result = HKPBOJOJAFD(IHCHOJFOAAJ, value3, out NMHIDLMLBHE);
					break;
				default:
					HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrUnsupportedNodeType: node='" + IHCHOJFOAAJ + "', type='" + value3.IHAAMANEKNM + "'");
					return -19;
				}
				return result;
			}
			finally
			{
				ONGCMFJNBGM.Remove(IHCHOJFOAAJ);
			}
		}

		private void MBKEKIKNCJD(string IHCHOJFOAAJ)
		{
			EIIEDMPLDAC.Add(IHCHOJFOAAJ);
		}

		public int OFEDBHEALBM(out HMDCIHOCKPM NMHIDLMLBHE)
		{
			int num = KPAPABGKINC("root", out NMHIDLMLBHE);
			if (num != 0)
			{
				return num;
			}
			return LJEGECDOILF();
		}

		private int EFHKMEJOPLI(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count == 0)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingChildren: node='" + IHCHOJFOAAJ + "', type='utility_selector'");
				return -15;
			}
			IJPLBCLNBEL[] array = new IJPLBCLNBEL[KEPDNCAPPMD.CEDNHAHGMLL.Count];
			for (int i = 0; i < KEPDNCAPPMD.CEDNHAHGMLL.Count; i++)
			{
				string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(i);
				int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
				if (num != 0)
				{
					return num;
				}
				int num2 = EPLIBHHMFDG(text, out var NMHIDLMLBHE2);
				if (num2 != 0)
				{
					return num2;
				}
				array[i] = NMHIDLMLBHE2;
			}
			JsonData jsonData = KEPDNCAPPMD.HFIFLMOMLHJ;
			long num3 = KEPDNCAPPMD.JIELGGGFMHP;
			if (num3 == 0L && jsonData != null)
			{
				num3 = jsonData.BEMNPIJJLHN("switch_delta");
			}
			long lMLIGMKNNFO = ((num3 > 0) ? num3 : 0);
			IDFDFDHJKCH iDFDFDHJKCH = new IDFDFDHJKCH(HMFABKAPLKJ, array, lMLIGMKNNFO, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)iDFDFDHJKCH);
			NMHIDLMLBHE = iDFDFDHJKCH;
			return 0;
		}

		private int JAIECFCEOBD(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count == 0)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingChildren: node='" + IHCHOJFOAAJ + "', type='parallel'");
				return -15;
			}
			HMDCIHOCKPM[] array = new HMDCIHOCKPM[KEPDNCAPPMD.CEDNHAHGMLL.Count];
			for (int i = 0; i < KEPDNCAPPMD.CEDNHAHGMLL.Count; i++)
			{
				string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(i);
				int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
				if (num != 0)
				{
					return num;
				}
				int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
				if (num2 != 0)
				{
					return num2;
				}
				array[i] = NMHIDLMLBHE2;
			}
			int bNHHLOCGDPF = -1;
			JsonData jsonData = KEPDNCAPPMD.HFIFLMOMLHJ;
			if (jsonData != null && jsonData.IsObject && jsonData.Keys.Contains("primary_index"))
			{
				bNHHLOCGDPF = (int)jsonData.BEMNPIJJLHN("primary_index");
			}
			FOIGJFOKOGD fOIGJFOKOGD = new FOIGJFOKOGD(array, bNHHLOCGDPF, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)fOIGJFOKOGD);
			NMHIDLMLBHE = fOIGJFOKOGD;
			return 0;
		}

		private int OIGHJCEAMCK(IFCDBKAEGKD LNGFPOLKLOJ, out MLDEKKGCFHG LLMJBLCIHEN)
		{
			LLMJBLCIHEN = null;
			string text = LNGFPOLKLOJ.NLCEOGLCJCH ?? string.Empty;
			JsonData eANBKMBGOBJ = LNGFPOLKLOJ.POEEBJLJJLP ?? new JsonData();
			int num = JGAICOJFJBC.JGHEDGEEGGI(LAGPNGPMPJB, text, eANBKMBGOBJ, out var HMPGACADKNP, HMFABKAPLKJ.NEFHLLBFFFJ);
			if (num != 0)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrCreateUtility: type='{text}', rc={num}");
				return -22;
			}
			LLMJBLCIHEN = HMPGACADKNP;
			return 0;
		}

		private int BGCFIILOLMC(IFCDBKAEGKD LNGFPOLKLOJ, out BPIGECPAGPF NBFLHGBNAPM)
		{
			NBFLHGBNAPM = null;
			string text = LNGFPOLKLOJ.NLCEOGLCJCH ?? string.Empty;
			JsonData eANBKMBGOBJ = LNGFPOLKLOJ.POEEBJLJJLP ?? new JsonData();
			int num = JGAICOJFJBC.DMIFLEEGBLH(LAGPNGPMPJB, text, eANBKMBGOBJ, out var NBFLHGBNAPM2, HMFABKAPLKJ.NEFHLLBFFFJ);
			if (num != 0)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrCreateCondition: type='{text}', rc={num}");
				return -21;
			}
			NBFLHGBNAPM = NBFLHGBNAPM2;
			return 0;
		}

		private int IPKGOAOIKIG(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: invert_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num != 0)
			{
				return num;
			}
			int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num2 != 0)
			{
				return num2;
			}
			ALPHJGGCMMI aLPHJGGCMMI = new ALPHJGGCMMI(NMHIDLMLBHE2, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)aLPHJGGCMMI);
			NMHIDLMLBHE = aLPHJGGCMMI;
			return 0;
		}

		private int EHGFHFOCDOH(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			IFCDBKAEGKD iFCDBKAEGKD = KEPDNCAPPMD.AMAINBNGKAK;
			if (iFCDBKAEGKD == null || string.IsNullOrWhiteSpace(iFCDBKAEGKD.NLCEOGLCJCH))
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingOptionalDecoratorType: node='" + IHCHOJFOAAJ + "'");
				return -29;
			}
			int num = BGCFIILOLMC(iFCDBKAEGKD, out var NBFLHGBNAPM);
			if (num != 0)
			{
				return num;
			}
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: optional_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num2 = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num3 != 0)
			{
				return num3;
			}
			ECDGFKLPMKH eCDGFKLPMKH = new ECDGFKLPMKH(HMFABKAPLKJ, NBFLHGBNAPM, NMHIDLMLBHE2, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)eCDGFKLPMKH);
			NMHIDLMLBHE = eCDGFKLPMKH;
			return 0;
		}

		private int EEOKMBFKIOH(JsonData DMLAAAJAFLL, out long COLGOKAFGIG, out int IKBHFLPPHIB, out long NMNFDNLNICH, out KJDPLLNIBGE JHCNKIBCOKD)
		{
			COLGOKAFGIG = 0L;
			IKBHFLPPHIB = 0;
			NMNFDNLNICH = 0L;
			JHCNKIBCOKD = KJDPLLNIBGE.RUNNING;
			if (DMLAAAJAFLL == null || !DMLAAAJAFLL.IsObject || !DMLAAAJAFLL.Keys.Contains("delay_min_ms"))
			{
				return -30;
			}
			if (!LDGDCEMPDGI(DMLAAAJAFLL, "delay_min_ms", out var EDMOGIMDFGK) || EDMOGIMDFGK < 0.0)
			{
				return -31;
			}
			double EDMOGIMDFGK2 = EDMOGIMDFGK;
			if (DMLAAAJAFLL.Keys.Contains("delay_max_ms") && !LDGDCEMPDGI(DMLAAAJAFLL, "delay_max_ms", out EDMOGIMDFGK2))
			{
				return -31;
			}
			if (EDMOGIMDFGK2 < EDMOGIMDFGK)
			{
				return -31;
			}
			double EDMOGIMDFGK3 = 0.0;
			if (DMLAAAJAFLL.Keys.Contains("reset_ms") && !LDGDCEMPDGI(DMLAAAJAFLL, "reset_ms", out EDMOGIMDFGK3))
			{
				return -31;
			}
			if (DMLAAAJAFLL.Keys.Contains("wait_status"))
			{
				string a = DMLAAAJAFLL.GKOKDJMCOKM("wait_status");
				if (string.Equals(a, "running", StringComparison.Ordinal))
				{
					JHCNKIBCOKD = KJDPLLNIBGE.RUNNING;
				}
				else
				{
					if (!string.Equals(a, "fail", StringComparison.Ordinal))
					{
						return -31;
					}
					JHCNKIBCOKD = KJDPLLNIBGE.FAIL;
				}
			}
			long num = HMFABKAPLKJ.KFFDPKCLPJH?.OGFJJJNPFAM() ?? 0;
			if (num <= 0)
			{
				return -31;
			}
			COLGOKAFGIG = (long)Math.Round(EDMOGIMDFGK / 1000.0 * (double)num);
			IKBHFLPPHIB = (int)Math.Round(EDMOGIMDFGK2 - EDMOGIMDFGK);
			NMNFDNLNICH = ((EDMOGIMDFGK3 > 0.0) ? ((long)Math.Round(EDMOGIMDFGK3 / 1000.0 * (double)num)) : 0);
			return 0;
		}

		private int MHHPAGLDELJ(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: cooldown_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			JsonData jsonData = KEPDNCAPPMD.BCODDKCPLHH;
			if (!AEMGLPNMOGA(jsonData, out var HBCAPAPLHEM))
			{
				if (jsonData == null || !jsonData.IsObject || !jsonData.Keys.Contains("cooldown_ms"))
				{
					HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingCooldown: node='" + IHCHOJFOAAJ + "'");
					return -25;
				}
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrInvalidCooldown: node='" + IHCHOJFOAAJ + "'");
				return -26;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num != 0)
			{
				return num;
			}
			int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num2 != 0)
			{
				return num2;
			}
			JPABDOLNDCG jPABDOLNDCG = new JPABDOLNDCG(HMFABKAPLKJ, HBCAPAPLHEM, NMHIDLMLBHE2, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)jPABDOLNDCG);
			NMHIDLMLBHE = jPABDOLNDCG;
			return 0;
		}

		private int EPLIBHHMFDG(string IHCHOJFOAAJ, out IJPLBCLNBEL NMHIDLMLBHE)
		{
			NMHIDLMLBHE = default;
			MBKEKIKNCJD(IHCHOJFOAAJ);
			if (!GBFDGLCHEBG.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrUnknownNodeId: utility_candidate='" + IHCHOJFOAAJ + "'");
				return -14;
			}
			if (value.IHAAMANEKNM != "utility_candidate")
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrUnsupportedNodeType: utility_candidate='" + IHCHOJFOAAJ + "', type='" + value.IHAAMANEKNM + "'");
				return -19;
			}
			if (value.OOPCDMFNNIE == null || string.IsNullOrWhiteSpace(value.OOPCDMFNNIE.NLCEOGLCJCH))
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingScoreType: node='" + IHCHOJFOAAJ + "'");
				return -18;
			}
			int num = OIGHJCEAMCK(value.OOPCDMFNNIE, out var LLMJBLCIHEN);
			if (num != 0)
			{
				return num;
			}
			BPIGECPAGPF NBFLHGBNAPM = null;
			if (value.AMAINBNGKAK != null && !string.IsNullOrWhiteSpace(value.AMAINBNGKAK.NLCEOGLCJCH))
			{
				int num2 = BGCFIILOLMC(value.AMAINBNGKAK, out NBFLHGBNAPM);
				if (num2 != 0)
				{
					return num2;
				}
			}
			else
			{
				NBFLHGBNAPM = NOFIAEDKOEB;
			}
			if (value.CEDNHAHGMLL == null || value.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: utility_candidate='{IHCHOJFOAAJ}', count={value.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = value.CEDNHAHGMLL.get_Item(0);
			int num3 = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num4 != 0)
			{
				return num4;
			}
			JsonData jsonData = value.HFIFLMOMLHJ;
			long num5 = value.FFIGKOHPOCG;
			if (num5 <= 0 && jsonData != null)
			{
				num5 = jsonData.BEMNPIJJLHN("min_commit_ms");
			}
			long num6 = HMFABKAPLKJ?.KFFDPKCLPJH?.OGFJJJNPFAM() ?? 0;
			long cDEEKNIMKNP = ((num5 > 0 && num6 > 0) ? (checked(num5 * num6) / 1000) : 0);
			CPNHMLEBBLI.TryGetValue(text, out var value2);
			NMHIDLMLBHE = new IJPLBCLNBEL(HMFABKAPLKJ, LLMJBLCIHEN, NBFLHGBNAPM, NMHIDLMLBHE2, cDEEKNIMKNP, value2, IHCHOJFOAAJ);
			return 0;
		}

		private int CDBOOHMNGIB(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.AMAINBNGKAK == null || string.IsNullOrWhiteSpace(KEPDNCAPPMD.AMAINBNGKAK.NLCEOGLCJCH))
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingConditionType: node='" + IHCHOJFOAAJ + "'");
				return -17;
			}
			int num = BGCFIILOLMC(KEPDNCAPPMD.AMAINBNGKAK, out var NBFLHGBNAPM);
			if (num != 0)
			{
				return num;
			}
			LGPMBMFPGJD lGPMBMFPGJD = new LGPMBMFPGJD(HMFABKAPLKJ, NBFLHGBNAPM, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)lGPMBMFPGJD);
			NMHIDLMLBHE = lGPMBMFPGJD;
			return 0;
		}

		private int HKPBOJOJAFD(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: run_once_in_life_time_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num != 0)
			{
				return num;
			}
			int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num2 != 0)
			{
				return num2;
			}
			DEEGAFGNNON dEEGAFGNNON = new DEEGAFGNNON(HMFABKAPLKJ, NMHIDLMLBHE2, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)dEEGAFGNNON);
			NMHIDLMLBHE = dEEGAFGNNON;
			return 0;
		}

		public LJLOJLNBJKL(IServiceProvider HPAFDLBKJEA, PHEEPCOGGGB FAPBHCGKGLH, CEJFFOIOEOF BHKPBMAIPNM, IReadOnlyDictionary<string, LGKODGIGKAF> JFDBEBMJNEE)
		{
			LAGPNGPMPJB = HPAFDLBKJEA;
			JGAICOJFJBC = FAPBHCGKGLH;
			HMFABKAPLKJ = BHKPBMAIPNM;
			GBFDGLCHEBG = JFDBEBMJNEE;
		}

		private int FLMLAHDNPDJ(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count == 0)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingChildren: node='" + IHCHOJFOAAJ + "', type='sequence'");
				return -15;
			}
			HMDCIHOCKPM[] array = new HMDCIHOCKPM[KEPDNCAPPMD.CEDNHAHGMLL.Count];
			for (int i = 0; i < KEPDNCAPPMD.CEDNHAHGMLL.Count; i++)
			{
				string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(i);
				int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
				if (num != 0)
				{
					return num;
				}
				int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
				if (num2 != 0)
				{
					return num2;
				}
				array[i] = NMHIDLMLBHE2;
			}
			IKDJAOEBJOH iKDJAOEBJOH = new IKDJAOEBJOH(array, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)iKDJAOEBJOH);
			NMHIDLMLBHE = iKDJAOEBJOH;
			return 0;
		}

		private int IPCKBGKDEDB(IFCDBKAEGKD LNGFPOLKLOJ, out KJACHEJHFFE EKKHGACDHMG)
		{
			EKKHGACDHMG = null;
			string text = LNGFPOLKLOJ.NLCEOGLCJCH ?? string.Empty;
			JsonData eANBKMBGOBJ = LNGFPOLKLOJ.POEEBJLJJLP ?? new JsonData();
			int num = JGAICOJFJBC.KJDKBIFNCLI(LAGPNGPMPJB, text, eANBKMBGOBJ, out var EKKHGACDHMG2, HMFABKAPLKJ.NEFHLLBFFFJ);
			if (num != 0)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrCreateAction: type='{text}', rc={num}");
				return -20;
			}
			EKKHGACDHMG = EKKHGACDHMG2;
			return 0;
		}

		private int OOEHKEPJDAE(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: repeat_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num != 0)
			{
				return num;
			}
			int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num2 != 0)
			{
				return num2;
			}
			HCLCCONENCH hCLCCONENCH = new HCLCCONENCH(KEPDNCAPPMD.PFFMJJAMNAA, NMHIDLMLBHE2, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)hCLCCONENCH);
			NMHIDLMLBHE = hCLCCONENCH;
			return 0;
		}

		private static bool LDGDCEMPDGI(JsonData DMLAAAJAFLL, string JJHIEGJDPCP, out double EDMOGIMDFGK)
		{
			EDMOGIMDFGK = 0.0;
			JsonData jsonData = DMLAAAJAFLL.get_Item(JJHIEGJDPCP);
			if (jsonData.IsInt)
			{
				EDMOGIMDFGK = (int)jsonData;
			}
			else if (jsonData.IsLong)
			{
				EDMOGIMDFGK = (long)jsonData;
			}
			else
			{
				if (!jsonData.IsDouble)
				{
					return false;
				}
				EDMOGIMDFGK = (double)jsonData;
			}
			return true;
		}

		private int LJEGECDOILF()
		{
			foreach (KeyValuePair<string, LGKODGIGKAF> item in GBFDGLCHEBG)
			{
				if (!EIIEDMPLDAC.Contains(item.Key))
				{
					HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrUnusedNode: id='" + item.Key + "'");
					return -28;
				}
			}
			return 0;
		}

		private bool AEMGLPNMOGA(JsonData DMLAAAJAFLL, out long HBCAPAPLHEM)
		{
			HBCAPAPLHEM = 0L;
			if (DMLAAAJAFLL == null || !DMLAAAJAFLL.IsObject || !DMLAAAJAFLL.Keys.Contains("cooldown_ms"))
			{
				return false;
			}
			JsonData jsonData = DMLAAAJAFLL.get_Item("cooldown_ms");
			double num;
			if (jsonData.IsInt)
			{
				num = (int)jsonData;
			}
			else if (jsonData.IsLong)
			{
				num = (long)jsonData;
			}
			else
			{
				if (!jsonData.IsDouble)
				{
					return false;
				}
				num = (double)jsonData;
			}
			if (num < 0.0)
			{
				return false;
			}
			long num2 = HMFABKAPLKJ.KFFDPKCLPJH?.OGFJJJNPFAM() ?? 0;
			if (num2 <= 0)
			{
				return false;
			}
			HBCAPAPLHEM = (long)Math.Round(num / 1000.0 * (double)num2);
			return true;
		}

		private int MNCBKLJPOGP(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: always_running_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num != 0)
			{
				return num;
			}
			int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num2 != 0)
			{
				return num2;
			}
			JLIHNHJBDGL jLIHNHJBDGL = new JLIHNHJBDGL(NMHIDLMLBHE2, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)jLIHNHJBDGL);
			NMHIDLMLBHE = jLIHNHJBDGL;
			return 0;
		}

		private int AFHBOGAMOMI(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: succ_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			string text = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num = PEFCEHNBMIO(text, IHCHOJFOAAJ);
			if (num != 0)
			{
				return num;
			}
			int num2 = KPAPABGKINC(text, out var NMHIDLMLBHE2);
			if (num2 != 0)
			{
				return num2;
			}
			LGPPDKJLBOP lGPPDKJLBOP = new LGPPDKJLBOP(NMHIDLMLBHE2, HMFABKAPLKJ, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)lGPPDKJLBOP);
			NMHIDLMLBHE = lGPPDKJLBOP;
			return 0;
		}

		private int PEFCEHNBMIO(string KAGFIEPFBMG, string AINPKHLOLNM)
		{
			if (FCNDDEEFEPE.TryGetValue(KAGFIEPFBMG, out var value) && !string.Equals(value, AINPKHLOLNM, StringComparison.Ordinal))
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrDuplicateChildReference: child='" + KAGFIEPFBMG + "', parent='" + AINPKHLOLNM + "', owner='" + value + "'");
				return -27;
			}
			FCNDDEEFEPE.set_Item(KAGFIEPFBMG, AINPKHLOLNM);
			return 0;
		}

		private int MENLPKMIBAI(string IHCHOJFOAAJ, LGKODGIGKAF KEPDNCAPPMD, out HMDCIHOCKPM NMHIDLMLBHE)
		{
			NMHIDLMLBHE = null;
			if (KEPDNCAPPMD.CEDNHAHGMLL == null || KEPDNCAPPMD.CEDNHAHGMLL.Count != 1)
			{
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiLoader ErrMissingChildren: delay_decorator='{IHCHOJFOAAJ}', count={KEPDNCAPPMD.CEDNHAHGMLL?.Count ?? 0}");
				return -15;
			}
			int num = EEOKMBFKIOH(KEPDNCAPPMD.MHNLELMDLHI, out var COLGOKAFGIG, out var IKBHFLPPHIB, out var NMNFDNLNICH, out var JHCNKIBCOKD);
			if (num != 0)
			{
				string text = ((num == -30) ? "ErrMissingDelay" : "ErrInvalidDelay");
				HMFABKAPLKJ.NEFHLLBFFFJ.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader " + text + ": node='" + IHCHOJFOAAJ + "'");
				return num;
			}
			string text2 = KEPDNCAPPMD.CEDNHAHGMLL.get_Item(0);
			int num2 = PEFCEHNBMIO(text2, IHCHOJFOAAJ);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = KPAPABGKINC(text2, out var NMHIDLMLBHE2);
			if (num3 != 0)
			{
				return num3;
			}
			HCINHIEMJMN hCINHIEMJMN = new HCINHIEMJMN(HMFABKAPLKJ, COLGOKAFGIG, IKBHFLPPHIB, NMNFDNLNICH, JHCNKIBCOKD, NMHIDLMLBHE2, IHCHOJFOAAJ);
			CEKLJKPLJAP.set_Item(IHCHOJFOAAJ, (HMDCIHOCKPM)hCINHIEMJMN);
			NMHIDLMLBHE = hCINHIEMJMN;
			return 0;
		}
	}

	public sealed class COCPCFDKMPI
	{
		[CompilerGenerated]
		private bool PAIMLKCFEOG__BackingField;

		[CompilerGenerated]
		private MKJJGBIFPPL OPMACNPICFP__BackingField;

		[CompilerGenerated]
		private AMINIABJBLC LMEENDDDIKD__BackingField;

		[CompilerGenerated]
		private PHKIDNIIPKM GEFCEGEFDBM__BackingField;

		[CompilerGenerated]
		private Dictionary<string, object> PEBPLPCFIAM__BackingField;

		[CompilerGenerated]
		private bool MMFMHKMNICA__BackingField = true;

		public bool HCFEIIEPDDO
		{
			[CompilerGenerated]
			get
			{
				return PAIMLKCFEOG__BackingField;
			}
			[CompilerGenerated]
			set
			{
				PAIMLKCFEOG__BackingField = value;
			}
		}

		public MKJJGBIFPPL IJGFJKIMOJI
		{
			[CompilerGenerated]
			get
			{
				return OPMACNPICFP__BackingField;
			}
			[CompilerGenerated]
			set
			{
				OPMACNPICFP__BackingField = value;
			}
		}

		public AMINIABJBLC DNLNOIMJBCN
		{
			[CompilerGenerated]
			get
			{
				return LMEENDDDIKD__BackingField;
			}
			[CompilerGenerated]
			set
			{
				LMEENDDDIKD__BackingField = value;
			}
		}

		public PHKIDNIIPKM NEFHLLBFFFJ
		{
			[CompilerGenerated]
			get
			{
				return GEFCEGEFDBM__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GEFCEGEFDBM__BackingField = value;
			}
		}

		public Dictionary<string, object> HJHLAKMMHNK
		{
			[CompilerGenerated]
			get
			{
				return PEBPLPCFIAM__BackingField;
			}
			[CompilerGenerated]
			set
			{
				PEBPLPCFIAM__BackingField = value;
			}
		}

		public bool IDGGHAKJEDP
		{
			[CompilerGenerated]
			get
			{
				return MMFMHKMNICA__BackingField;
			}
			[CompilerGenerated]
			set
			{
				MMFMHKMNICA__BackingField = value;
			}
		}
	}

	private static IFCDBKAEGKD LPJFEKANBHA(JsonData NMHIDLMLBHE, string JJHIEGJDPCP, string BBLEOBKBFMJ)
	{
		if (!NMHIDLMLBHE.Keys.Contains(JJHIEGJDPCP))
		{
			return null;
		}
		JsonData jsonData = NMHIDLMLBHE.get_Item(JJHIEGJDPCP);
		if (jsonData == null || !jsonData.IsObject)
		{
			return null;
		}
		string text = jsonData.GKOKDJMCOKM(BBLEOBKBFMJ);
		if (string.IsNullOrEmpty(text))
		{
			text = jsonData.GKOKDJMCOKM("type");
		}
		return new IFCDBKAEGKD
		{
			NLCEOGLCJCH = text,
			POEEBJLJJLP = (jsonData.Keys.Contains("params") ? jsonData.get_Item("params") : null)
		};
	}

	public static int PJBJKMFNEIJ(IServiceProvider HPAFDLBKJEA, string FBIHLBMACFJ, PHEEPCOGGGB FAPBHCGKGLH, out CEJFFOIOEOF DJDJEPMCFMI, COCPCFDKMPI EGDBNFCGDDA = null)
	{
		DJDJEPMCFMI = null;
		PHKIDNIIPKM pHKIDNIIPKM = EGDBNFCGDDA?.NEFHLLBFFFJ ?? FKDKHAPECOI.IMEHFOJFKKB;
		if (string.IsNullOrWhiteSpace(FBIHLBMACFJ))
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrEmptyData: file path is empty");
			return -1;
		}
		try
		{
			string mCKHOKCGENJ = File.ReadAllText(FBIHLBMACFJ);
			return PNJENMEMLGE(HPAFDLBKJEA, mCKHOKCGENJ, FAPBHCGKGLH, out DJDJEPMCFMI, EGDBNFCGDDA);
		}
		catch
		{
			DJDJEPMCFMI = null;
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrReadFile: path='" + FBIHLBMACFJ + "'");
			return -4;
		}
	}

	private static void CGNEEACHMGF(OENCFIHOHHB KJLDMPIDMEC, COCPCFDKMPI EGDBNFCGDDA)
	{
		if (EGDBNFCGDDA.HJHLAKMMHNK == null || EGDBNFCGDDA.HJHLAKMMHNK.Count == 0)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(EGDBNFCGDDA.HJHLAKMMHNK.Count, StringComparer.Ordinal);
		foreach (KeyValuePair<string, object> item in EGDBNFCGDDA.HJHLAKMMHNK)
		{
			if (item.Key != null)
			{
				dictionary.set_Item(item.Key.Trim().ToLowerInvariant(), item.Value);
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		foreach (LGKODGIGKAF item2 in KJLDMPIDMEC.MNMPCGHEAML)
		{
			if (!string.Equals(item2.IHAAMANEKNM, "action", StringComparison.Ordinal))
			{
				continue;
			}
			JsonData jsonData = item2.BHHGAOODPKH?.POEEBJLJJLP;
			if (jsonData == null || !jsonData.IsObject)
			{
				continue;
			}
			foreach (KeyValuePair<string, object> item3 in dictionary)
			{
				string text = null;
				foreach (string key in jsonData.Keys)
				{
					if (string.Equals(key.Trim().ToLowerInvariant(), item3.Key, StringComparison.Ordinal))
					{
						text = key;
						break;
					}
				}
				if (EGDBNFCGDDA.IDGGHAKJEDP)
				{
					if (text != null)
					{
						jsonData.set_Item(text, PFJDGOKDNKH(item3.Value));
					}
				}
				else
				{
					jsonData.set_Item(text ?? item3.Key, PFJDGOKDNKH(item3.Value));
				}
			}
		}
	}

	public static int PNJENMEMLGE(IServiceProvider HPAFDLBKJEA, string MCKHOKCGENJ, PHEEPCOGGGB FAPBHCGKGLH, out CEJFFOIOEOF DJDJEPMCFMI, COCPCFDKMPI EGDBNFCGDDA = null)
	{
		DJDJEPMCFMI = null;
		PHKIDNIIPKM pHKIDNIIPKM = EGDBNFCGDDA?.NEFHLLBFFFJ ?? FKDKHAPECOI.IMEHFOJFKKB;
		if (string.IsNullOrWhiteSpace(MCKHOKCGENJ))
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrEmptyData: json is empty");
			return -1;
		}
		if (FAPBHCGKGLH == null)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrNullRegistry: registry is null");
			return -2;
		}
		if (EGDBNFCGDDA == null)
		{
			EGDBNFCGDDA = new COCPCFDKMPI();
		}
		int num = FDPPGEIMOJE(MCKHOKCGENJ, out var KJLDMPIDMEC, pHKIDNIIPKM);
		if (num != 0 || KJLDMPIDMEC == null)
		{
			return num;
		}
		CGNEEACHMGF(KJLDMPIDMEC, EGDBNFCGDDA);
		if (KJLDMPIDMEC.MNMPCGHEAML.Count == 0)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrEmptyNodeTable: node_table is empty");
			return -10;
		}
		Dictionary<string, LGKODGIGKAF> dictionary = new Dictionary<string, LGKODGIGKAF>(KJLDMPIDMEC.MNMPCGHEAML.Count, StringComparer.Ordinal);
		foreach (LGKODGIGKAF item in KJLDMPIDMEC.MNMPCGHEAML)
		{
			if (string.IsNullOrWhiteSpace(item.BJHIGAPDGBP))
			{
				pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrEmptyData: node id is empty");
				return -1;
			}
			if (dictionary.ContainsKey(item.BJHIGAPDGBP))
			{
				pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrDuplicateNodeId: id='" + item.BJHIGAPDGBP + "'");
				return -11;
			}
			dictionary.set_Item(item.BJHIGAPDGBP, item);
		}
		if (!dictionary.ContainsKey("root"))
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrMissingRoot: missing root node");
			return -12;
		}
		CEJFFOIOEOF cEJFFOIOEOF = CEJFFOIOEOF.CPHAJOBJLKL(EGDBNFCGDDA.IJGFJKIMOJI, EGDBNFCGDDA.DNLNOIMJBCN, EGDBNFCGDDA.HCFEIIEPDDO, pHKIDNIIPKM);
		int num2 = new LJLOJLNBJKL(HPAFDLBKJEA, FAPBHCGKGLH, cEJFFOIOEOF, dictionary).OFEDBHEALBM(out var NMHIDLMLBHE);
		if (num2 != 0)
		{
			DJDJEPMCFMI = null;
			return num2;
		}
		if (NMHIDLMLBHE == null)
		{
			DJDJEPMCFMI = null;
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrUnknownNodeId: root node build returned null");
			return -14;
		}
		cEJFFOIOEOF.MEEDMDMIPFM = NMHIDLMLBHE;
		DJDJEPMCFMI = cEJFFOIOEOF;
		pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Info, $"AiLoader ok: nodes={KJLDMPIDMEC.MNMPCGHEAML.Count}");
		return 0;
	}

	private static int FDPPGEIMOJE(string MCKHOKCGENJ, out OENCFIHOHHB KJLDMPIDMEC, PHKIDNIIPKM EGGMLHAMKEM)
	{
		KJLDMPIDMEC = null;
		JsonData jsonData;
		try
		{
			jsonData = JsonMapper.ToObject(MCKHOKCGENJ);
		}
		catch
		{
			EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrParseJson: invalid json");
			return -3;
		}
		KJLDMPIDMEC = new OENCFIHOHHB();
		if (jsonData.Keys.Contains("node_table"))
		{
			JsonData jsonData2 = jsonData.get_Item("node_table");
			if (!jsonData2.IsArray)
			{
				EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiLoader ErrParseJson: node_table is not an array");
				return -3;
			}
			for (int i = 0; i < jsonData2.Count; i++)
			{
				JsonData jsonData3 = jsonData2.get_Item(i);
				LGKODGIGKAF item = new LGKODGIGKAF
				{
					BJHIGAPDGBP = jsonData3.GKOKDJMCOKM("id"),
					IHAAMANEKNM = jsonData3.GKOKDJMCOKM("node_type"),
					CEDNHAHGMLL = jsonData3.DDJKEGGDDMJ("children"),
					BHHGAOODPKH = LPJFEKANBHA(jsonData3, "action", "action_type"),
					AMAINBNGKAK = LPJFEKANBHA(jsonData3, "condition", "condition_type"),
					OOPCDMFNNIE = LPJFEKANBHA(jsonData3, "score", "score_type"),
					BCODDKCPLHH = (jsonData3.Keys.Contains("cooldown") ? jsonData3.get_Item("cooldown") : null),
					MHNLELMDLHI = (jsonData3.Keys.Contains("delay") ? jsonData3.get_Item("delay") : null),
					FFIGKOHPOCG = jsonData3.BEMNPIJJLHN("min_commit_ms"),
					JIELGGGFMHP = jsonData3.BEMNPIJJLHN("switch_delta"),
					PFFMJJAMNAA = jsonData3.BEMNPIJJLHN("repeat_time_max"),
					HFIFLMOMLHJ = jsonData3
				};
				KJLDMPIDMEC.MNMPCGHEAML.Add(item);
			}
		}
		return 0;
	}

	private static JsonData PFJDGOKDNKH(object NECKPKCEBJM)
	{
		if (NECKPKCEBJM is JsonData result)
		{
			return result;
		}
		if (NECKPKCEBJM is bool boolean)
		{
			return new JsonData(boolean);
		}
		if (NECKPKCEBJM is long number)
		{
			return new JsonData(number);
		}
		if (NECKPKCEBJM is int number2)
		{
			return new JsonData(number2);
		}
		if (NECKPKCEBJM is double number3)
		{
			return new JsonData(number3);
		}
		if (NECKPKCEBJM is float num)
		{
			return new JsonData(num);
		}
		if (NECKPKCEBJM is string str)
		{
			return new JsonData(str);
		}
		return new JsonData(NECKPKCEBJM?.ToString() ?? string.Empty);
	}
}
