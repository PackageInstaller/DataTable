using System;
using System.Collections.Generic;
using LitJson;

public static class JAABFBAOOHH
{
	private static double JFPKBMOADHD(JsonData NECKPKCEBJM)
	{
		if (NECKPKCEBJM == null)
		{
			return 0.0;
		}
		if (NECKPKCEBJM.IsDouble)
		{
			return (double)NECKPKCEBJM;
		}
		if (NECKPKCEBJM.IsInt)
		{
			return (int)NECKPKCEBJM;
		}
		if (NECKPKCEBJM.IsLong)
		{
			return (long)NECKPKCEBJM;
		}
		return 0.0;
	}

	private static BKEDGDGJAAP.COCPCFDKMPI FPAMMHBANDM(BJDGLBJDJMD EGDBNFCGDDA, PHKIDNIIPKM NJMDCCEBGMC)
	{
		BKEDGDGJAAP.COCPCFDKMPI cOCPCFDKMPI = EGDBNFCGDDA?.HAJOBPNFCDA;
		if (cOCPCFDKMPI == null)
		{
			return new BKEDGDGJAAP.COCPCFDKMPI
			{
				NEFHLLBFFFJ = (NJMDCCEBGMC ?? FKDKHAPECOI.IMEHFOJFKKB)
			};
		}
		return new BKEDGDGJAAP.COCPCFDKMPI
		{
			HCFEIIEPDDO = cOCPCFDKMPI.HCFEIIEPDDO,
			IJGFJKIMOJI = cOCPCFDKMPI.IJGFJKIMOJI,
			DNLNOIMJBCN = cOCPCFDKMPI.DNLNOIMJBCN,
			NEFHLLBFFFJ = (cOCPCFDKMPI.NEFHLLBFFFJ ?? NJMDCCEBGMC ?? FKDKHAPECOI.IMEHFOJFKKB),
			HJHLAKMMHNK = cOCPCFDKMPI.HJHLAKMMHNK,
			IDGGHAKJEDP = cOCPCFDKMPI.IDGGHAKJEDP
		};
	}

	private static int HPFOPOEAIIK(GLCOBLDMFIF DJDJEPMCFMI, GOJJBOINIAO KJLDMPIDMEC, IServiceProvider HPAFDLBKJEA, HGMDAIPMIGB EFHOAJBOFEE, PHKIDNIIPKM EGGMLHAMKEM)
	{
		if (KJLDMPIDMEC.JPGCABHEJKD == null || KJLDMPIDMEC.JPGCABHEJKD.MNCNDKDKOML == null)
		{
			return 0;
		}
		JHOIHDNJFEO jHOIHDNJFEO = DJDJEPMCFMI.MKCMKPIAOBP();
		for (int i = 0; i < KJLDMPIDMEC.JPGCABHEJKD.MNCNDKDKOML.Count; i++)
		{
			BICNNMIAPMH bICNNMIAPMH = KJLDMPIDMEC.JPGCABHEJKD.MNCNDKDKOML.get_Item(i);
			long aBKJENFFECL = bICNNMIAPMH.JJEIJPAPPME;
			string text = bICNNMIAPMH.BFPICDLAILC;
			JsonData eANBKMBGOBJ = bICNNMIAPMH.DMEFHLHADKL;
			int num = EFHOAJBOFEE.BMKDJHJDHHA(text, HPAFDLBKJEA, eANBKMBGOBJ, out var BKAAJALFCPE, EGGMLHAMKEM);
			if (num != 0 || BKAAJALFCPE == null)
			{
				EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiStackLoader ErrCreateHandler: handlerType='{text}', rc={num}");
				return -64;
			}
			jHOIHDNJFEO.HBADCEFODGB(aBKJENFFECL, BKAAJALFCPE);
		}
		return 0;
	}

	public static int FEAJPHDHFKC(string FBIHLBMACFJ, OFMDOHEEMJN JHOPEJHNPNC, IServiceProvider HPAFDLBKJEA, PHEEPCOGGGB FAPBHCGKGLH, IBOIEAAPEMO IEPCCPMJILD, MJIEIJDPCHK JIJMKGMGLFO, HGMDAIPMIGB OKMDKKPKAEG, out GLCOBLDMFIF GLEDBAMEPNB, BJDGLBJDJMD EGDBNFCGDDA = null)
	{
		GLEDBAMEPNB = null;
		PHKIDNIIPKM pHKIDNIIPKM = EGDBNFCGDDA?.NEFHLLBFFFJ ?? FKDKHAPECOI.IMEHFOJFKKB;
		if (string.IsNullOrWhiteSpace(FBIHLBMACFJ))
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrEmptyData: file path is empty");
			return -1;
		}
		if (JHOPEJHNPNC == null)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrNullTextLoader");
			return -66;
		}
		try
		{
			int num = JHOPEJHNPNC.HCNACLAIJAB(FBIHLBMACFJ, out var EFAOABPGIJN);
			if (num != 0 || string.IsNullOrWhiteSpace(EFAOABPGIJN))
			{
				pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiStackLoader ErrReadFile: path='{FBIHLBMACFJ}', rc={num}");
				return -4;
			}
			return GONEHHHGHCC(EFAOABPGIJN, HPAFDLBKJEA, FAPBHCGKGLH, IEPCCPMJILD, JIJMKGMGLFO, OKMDKKPKAEG, out GLEDBAMEPNB, EGDBNFCGDDA);
		}
		catch
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrReadFile: path='" + FBIHLBMACFJ + "'");
			return -4;
		}
	}

	private static int FDPPGEIMOJE(string MCKHOKCGENJ, out GOJJBOINIAO KJLDMPIDMEC)
	{
		KJLDMPIDMEC = null;
		JsonData jsonData;
		try
		{
			jsonData = JsonMapper.ToObject(MCKHOKCGENJ);
		}
		catch
		{
			return -3;
		}
		KJLDMPIDMEC = new GOJJBOINIAO();
		if (jsonData.Keys.Contains("stack_metadata"))
		{
			JsonData jsonData2 = jsonData.get_Item("stack_metadata");
			KJLDMPIDMEC.OMFHCIGBJBO = new HDFDDIDIEGP
			{
				MOLMKCBPIAH = jsonData2.GKOKDJMCOKM("name"),
				IAFJDOGNNLM = jsonData2.GKOKDJMCOKM("version"),
				CBKAMNBKFLA = jsonData2.GKOKDJMCOKM("description"),
				BBAHGKAGBAH = (jsonData2.Keys.Contains("default_tick_rate_hz") ? JFPKBMOADHD(jsonData2.get_Item("default_tick_rate_hz")) : 0.0),
				CEMFDFLCFGK = jsonData2.GKOKDJMCOKM("exported_at")
			};
		}
		if (jsonData.Keys.Contains("long_term_stack"))
		{
			JsonData jsonData3 = jsonData.get_Item("long_term_stack");
			KJLDMPIDMEC.AGJLFIGJNJB = new EJPFDJDOGME();
			if (jsonData3.Keys.Contains("default_tasks"))
			{
				JsonData jsonData4 = jsonData3.get_Item("default_tasks");
				if (jsonData4.IsArray)
				{
					for (int i = 0; i < jsonData4.Count; i++)
					{
						string text = jsonData4.get_Item(i).GKOKDJMCOKM("type");
						if (string.IsNullOrWhiteSpace(text))
						{
							return -60;
						}
						text = text.Trim();
						string text2 = jsonData4.get_Item(i).GKOKDJMCOKM("bt_key");
						if (!string.IsNullOrWhiteSpace(text2))
						{
							text2 = text2.Trim();
						}
						string text3 = jsonData4.get_Item(i).GKOKDJMCOKM("script_key");
						if (!string.IsNullOrWhiteSpace(text3))
						{
							text3 = text3.Trim();
						}
						KJLDMPIDMEC.AGJLFIGJNJB.KNJMHKMEILJ.Add(new CGOPKJCDAEH
						{
							NLCEOGLCJCH = text,
							BNEELIFBEAK = text3,
							NBOCKHCPLML = text2
						});
					}
				}
			}
		}
		if (jsonData.Keys.Contains("monitor"))
		{
			JsonData jsonData5 = jsonData.get_Item("monitor");
			KJLDMPIDMEC.JPGCABHEJKD = new GJOAFHLBAPL();
			if (jsonData5.Keys.Contains("registrations"))
			{
				JsonData jsonData6 = jsonData5.get_Item("registrations");
				if (jsonData6.IsArray)
				{
					for (int j = 0; j < jsonData6.Count; j++)
					{
						JsonData jsonData7 = jsonData6.get_Item(j);
						KJLDMPIDMEC.JPGCABHEJKD.MNCNDKDKOML.Add(new BICNNMIAPMH
						{
							JJEIJPAPPME = jsonData7.BEMNPIJJLHN("event_type"),
							BFPICDLAILC = jsonData7.GKOKDJMCOKM("handler_type"),
							DMEFHLHADKL = (jsonData7.Keys.Contains("handler_params") ? jsonData7.get_Item("handler_params") : null)
						});
					}
				}
			}
		}
		return 0;
	}

	private static int JPHBCHPILPN(GOJJBOINIAO KJLDMPIDMEC)
	{
		if (KJLDMPIDMEC == null)
		{
			return -3;
		}
		if (KJLDMPIDMEC.OMFHCIGBJBO == null || string.IsNullOrWhiteSpace(KJLDMPIDMEC.OMFHCIGBJBO.MOLMKCBPIAH))
		{
			return -54;
		}
		if (KJLDMPIDMEC.AGJLFIGJNJB == null)
		{
			return -55;
		}
		if (KJLDMPIDMEC.AGJLFIGJNJB.KNJMHKMEILJ == null)
		{
			KJLDMPIDMEC.AGJLFIGJNJB.KNJMHKMEILJ = new List<CGOPKJCDAEH>();
		}
		for (int i = 0; i < KJLDMPIDMEC.AGJLFIGJNJB.KNJMHKMEILJ.Count; i++)
		{
			CGOPKJCDAEH cGOPKJCDAEH = KJLDMPIDMEC.AGJLFIGJNJB.KNJMHKMEILJ.get_Item(i);
			if (string.Equals(cGOPKJCDAEH.NLCEOGLCJCH, "bt", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(cGOPKJCDAEH.NBOCKHCPLML))
			{
				return -57;
			}
			if (string.Equals(cGOPKJCDAEH.NLCEOGLCJCH, "script", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(cGOPKJCDAEH.BNEELIFBEAK))
			{
				return -58;
			}
		}
		if (KJLDMPIDMEC.JPGCABHEJKD != null && KJLDMPIDMEC.JPGCABHEJKD.MNCNDKDKOML != null)
		{
			for (int j = 0; j < KJLDMPIDMEC.JPGCABHEJKD.MNCNDKDKOML.Count; j++)
			{
				if (string.IsNullOrWhiteSpace(KJLDMPIDMEC.JPGCABHEJKD.MNCNDKDKOML.get_Item(j).BFPICDLAILC))
				{
					return -59;
				}
			}
		}
		return 0;
	}

	private static int BGHOFEHMJHI(GLCOBLDMFIF DJDJEPMCFMI, GOJJBOINIAO KJLDMPIDMEC, IServiceProvider HPAFDLBKJEA, PHEEPCOGGGB FAPBHCGKGLH, IBOIEAAPEMO IEPCCPMJILD, MJIEIJDPCHK JIJMKGMGLFO, BKEDGDGJAAP.COCPCFDKMPI NJJJCFPKFAB, PHKIDNIIPKM EGGMLHAMKEM)
	{
		List<CGOPKJCDAEH> list = KJLDMPIDMEC.AGJLFIGJNJB.KNJMHKMEILJ;
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			CGOPKJCDAEH cGOPKJCDAEH = list.get_Item(num);
			string text = (cGOPKJCDAEH.NLCEOGLCJCH ?? "").Trim().ToLowerInvariant();
			if (!(text == "bt"))
			{
				if (!(text == "script"))
				{
					EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrInvalidTaskType: type='" + text + "'");
					return -61;
				}
				JsonData eANBKMBGOBJ = new JsonData { ["script_key"] = cGOPKJCDAEH.BNEELIFBEAK };
				LLFAHCMBBCK lLFAHCMBBCK = JIJMKGMGLFO.FAFJONBEKHG(HPAFDLBKJEA, eANBKMBGOBJ);
				if (lLFAHCMBBCK == null)
				{
					EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrCreateScriptTask: script_key='" + cGOPKJCDAEH.BNEELIFBEAK + "'");
					return -65;
				}
				IJAEPLAONKP cALAGKJPPDG = new IJAEPLAONKP(cGOPKJCDAEH.BNEELIFBEAK, lLFAHCMBBCK);
				DJDJEPMCFMI.JIIAFPHALLO().DKFGGMGIDHM(cALAGKJPPDG);
			}
			else
			{
				string text2 = cGOPKJCDAEH.NBOCKHCPLML;
				if (IEPCCPMJILD.GMBACJEEACH(text2, out var MCKHOKCGENJ) != 0 || string.IsNullOrWhiteSpace(MCKHOKCGENJ))
				{
					EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrGetBtConfig: bt_key='" + text2 + "'");
					return -62;
				}
				int num2 = BKEDGDGJAAP.PNJENMEMLGE(HPAFDLBKJEA, MCKHOKCGENJ, FAPBHCGKGLH, out var DJDJEPMCFMI2, NJJJCFPKFAB);
				if (num2 != 0 || DJDJEPMCFMI2 == null)
				{
					EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiStackLoader ErrLoadBt: bt_key='{text2}', rc={num2}");
					return -63;
				}
				GKMMMLBGIHK cALAGKJPPDG2 = new GKMMMLBGIHK(text2, DJDJEPMCFMI2);
				DJDJEPMCFMI.JIIAFPHALLO().DKFGGMGIDHM(cALAGKJPPDG2);
			}
		}
		return 0;
	}

	public static int GONEHHHGHCC(string MCKHOKCGENJ, IServiceProvider HPAFDLBKJEA, PHEEPCOGGGB FAPBHCGKGLH, IBOIEAAPEMO IEPCCPMJILD, MJIEIJDPCHK JIJMKGMGLFO, HGMDAIPMIGB EFHOAJBOFEE, out GLCOBLDMFIF GLEDBAMEPNB, BJDGLBJDJMD EGDBNFCGDDA = null)
	{
		GLEDBAMEPNB = null;
		PHKIDNIIPKM pHKIDNIIPKM = EGDBNFCGDDA?.NEFHLLBFFFJ ?? FKDKHAPECOI.IMEHFOJFKKB;
		if (string.IsNullOrWhiteSpace(MCKHOKCGENJ))
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrEmptyData: json is empty");
			return -1;
		}
		if (HPAFDLBKJEA == null)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrNullServiceProvider");
			return -50;
		}
		if (FAPBHCGKGLH == null)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrNullRegistry");
			return -2;
		}
		if (IEPCCPMJILD == null)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrNullBtProvider");
			return -51;
		}
		if (JIJMKGMGLFO == null)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrNullScriptTaskRegistry");
			return -53;
		}
		if (EFHOAJBOFEE == null)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, "AiStackLoader ErrNullEventHandlerRegistry");
			return -52;
		}
		if (EGDBNFCGDDA == null)
		{
			EGDBNFCGDDA = new BJDGLBJDJMD();
		}
		BKEDGDGJAAP.COCPCFDKMPI cOCPCFDKMPI = FPAMMHBANDM(EGDBNFCGDDA, pHKIDNIIPKM);
		int num = FDPPGEIMOJE(MCKHOKCGENJ, out var KJLDMPIDMEC);
		if (num != 0)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiStackLoader parse failed: rc={num}");
			return num;
		}
		int num2 = JPHBCHPILPN(KJLDMPIDMEC);
		if (num2 != 0)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"AiStackLoader validate failed: rc={num2}");
			return num2;
		}
		OICLDMBMFLD cPFGFMEPNMH = new OICLDMBMFLD();
		OICLDMBMFLD gMLDGDPJPGC = new OICLDMBMFLD();
		DDCJMIHCJIP jKOHKCLIJFC = new DDCJMIHCJIP();
		GLCOBLDMFIF gLCOBLDMFIF = new GLCOBLDMFIF(cPFGFMEPNMH, gMLDGDPJPGC, jKOHKCLIJFC, null, null, null, pHKIDNIIPKM, cOCPCFDKMPI.DNLNOIMJBCN);
		int num3 = BGHOFEHMJHI(gLCOBLDMFIF, KJLDMPIDMEC, HPAFDLBKJEA, FAPBHCGKGLH, IEPCCPMJILD, JIJMKGMGLFO, cOCPCFDKMPI, pHKIDNIIPKM);
		if (num3 != 0)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Debug, $"AiStackLoader LoadLongTermTasks failed: rc={num3}");
			return num3;
		}
		int num4 = HPFOPOEAIIK(gLCOBLDMFIF, KJLDMPIDMEC, HPAFDLBKJEA, EFHOAJBOFEE, pHKIDNIIPKM);
		if (num4 != 0)
		{
			pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Debug, $"AiStackLoader RegisterMonitorHandlers failed: rc={num4}");
			return num4;
		}
		GLEDBAMEPNB = gLCOBLDMFIF;
		pHKIDNIIPKM.CMHFCBLMKEL(AAILEJPJKEC.Info, "AiStackLoader ok: stack='" + KJLDMPIDMEC.OMFHCIGBJBO?.MOLMKCBPIAH + "'");
		return 0;
	}
}
