using System.Runtime.CompilerServices;
using CommonFrameWork;
using ProtoCsmsg;

public class BGLJBHADDFN : INCLPOCEGID
{
	[CompilerGenerated]
	private sealed class APIKPDMOOOJ
	{
		public HNOIJIAPLAD stageData;

		public APIKPDMOOOJ()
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

		internal bool JGCAAKECAGN(int raidNum)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(stageData.MFLGAMGFFAL, 0L) < raidNum * stageData.KLAEPHABIBA)
			{
				if (stageData.MFLGAMGFFAL == 2)
				{
					Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
				}
				else
				{
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(stageData.MFLGAMGFFAL);
					if (dataById == null)
					{
						return false;
					}
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(194006, dataById.LOFOELMBDBM.EFBNCCHMFCE));
				}
				return false;
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
			return true;
		}
	}

	private uint JBNLGMDCFFI;

	private uint IPOPMAMCKGL;

	private uint PAPNJOHELJJ;

	private bool IKEHOOHHIMD;

	public string FDEKOEECKGB()
	{
		CNIHEGJDDHA cNIHEGJDDHA = AJCPPBPLIMA();
		if (cNIHEGJDDHA == null)
		{
			return string.Empty;
		}
		if (!Singleton<MGAKAMGODCN>.Instance.JHDOICONKEJ(cNIHEGJDDHA, out var EHLKBLKIECO))
		{
			return string.Empty;
		}
		return EHLKBLKIECO;
	}

	public OJKLJBHFLLF PJKHDKCDLGM()
	{
		return Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PAPNJOHELJJ);
	}

	private void JCIAHONNLGG(int HHKGPIFHNFE)
	{
		HNOIJIAPLAD hNOIJIAPLAD = AFEFBLCNOHI();
		if (hNOIJIAPLAD == null)
		{
			return;
		}
		Singleton<MCBNKCBKKMC>.Instance.PMBAFKCJLEC(hNOIJIAPLAD.BJHIGAPDGBP, (uint)HHKGPIFHNFE, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
				{
					NHGFCGPKFNB = NHGFCGPKFNB
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
			}
		});
	}

	private void NHGFCGPKFNB()
	{
		//IL_000c: Invalid comparison between Unknown and F4
		_ = 740631078;
		if ((float)/*Error near IL_000e: Stack underflow*/ >= 9.826605E-10f)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_000f: Unknown opcode: 0xE1*/;
	}

	public HNOIJIAPLAD AFEFBLCNOHI()
	{
		CNIHEGJDDHA cNIHEGJDDHA = AJCPPBPLIMA();
		if (cNIHEGJDDHA == null)
		{
			return null;
		}
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(cNIHEGJDDHA.AKLDKDNDKIP);
	}

	public bool ICFHOFOHAOH()
	{
		return true;
	}

	public bool LCDODAEMNPL()
	{
		HNOIJIAPLAD hNOIJIAPLAD = AFEFBLCNOHI();
		if (hNOIJIAPLAD == null)
		{
			return false;
		}
		OJKLJBHFLLF oJKLJBHFLLF = PJKHDKCDLGM();
		StageOther fAGMGGJEEDO = ((INCLPOCEGID)this).MKIKKPPHLFC();
		uint num = 0u;
		uint num2 = 0u;
		if (oJKLJBHFLLF.IGAHIEELFOG <= 0 && hNOIJIAPLAD.AEKEJJMGOAH != 0)
		{
			num = hNOIJIAPLAD.AEKEJJMGOAH;
			num2 = hNOIJIAPLAD.PNGLPEHOINE;
		}
		else
		{
			num = hNOIJIAPLAD.IMEAODHGMCO;
			num2 = hNOIJIAPLAD.JNELCBJGAKC;
		}
		if (num == 101)
		{
			if (!Singleton<KPCJJPMADCP>.Instance.AEHDEMEDFMI((int)num2, JMOONBCMPME: false))
			{
				return false;
			}
		}
		else if (!Singleton<KPCJJPMADCP>.Instance.MIBOCMEPHAL((int)num2, (int)num))
		{
			return false;
		}
		if (IKEHOOHHIMD)
		{
			Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(hNOIJIAPLAD, oJKLJBHFLLF, 0u, GOLHHIBEAII: false, fAGMGGJEEDO);
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(hNOIJIAPLAD, oJKLJBHFLLF, IPOPMAMCKGL, GOLHHIBEAII: false, fAGMGGJEEDO);
		}
		return true;
	}

	[CompilerGenerated]
	private void JAKPOMKOHMJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO.PDGJBGCPCDD())
		{
			GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
			{
				NHGFCGPKFNB = NHGFCGPKFNB
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
		}
	}

	public BGLJBHADDFN(uint JBNLGMDCFFI, uint IPOPMAMCKGL, bool IKEHOOHHIMD = false)
	{
		this.JBNLGMDCFFI = JBNLGMDCFFI;
		this.IPOPMAMCKGL = IPOPMAMCKGL;
		PAPNJOHELJJ = AJCPPBPLIMA()?.AKLDKDNDKIP ?? 0;
		this.IKEHOOHHIMD = IKEHOOHHIMD;
	}

	public bool IGEOKNILOCF()
	{
		CNIHEGJDDHA cNIHEGJDDHA = AJCPPBPLIMA();
		if (cNIHEGJDDHA == null)
		{
			return false;
		}
		string EHLKBLKIECO;
		return !Singleton<MGAKAMGODCN>.Instance.JHDOICONKEJ(cNIHEGJDDHA, out EHLKBLKIECO, JBNLGMDCFFI);
	}

	public void BBHGCOOAMNI()
	{
		APIKPDMOOOJ CS_0024_003C_003E8__locals11 = new APIKPDMOOOJ();
		CS_0024_003C_003E8__locals11.stageData = AFEFBLCNOHI();
		if (CS_0024_003C_003E8__locals11.stageData == null || !Singleton<KPCJJPMADCP>.Instance.PPDCBHLDMGC(CS_0024_003C_003E8__locals11.stageData))
		{
			return;
		}
		HDPFNLOBAJL.OFDKEAHPHBP oFDKEAHPHBP = new HDPFNLOBAJL.OFDKEAHPHBP();
		oFDKEAHPHBP.BNPENNEIKKM = 1u;
		uint num = (uint)Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals11.stageData.MFLGAMGFFAL, 0L);
		if (num == 0)
		{
			num = 1u;
		}
		oFDKEAHPHBP.HGJGEMBKLLL = CS_0024_003C_003E8__locals11.stageData.PAPJDGEPNMB == 14;
		oFDKEAHPHBP.MDOLOIJLDHE = num;
		oFDKEAHPHBP.BFJLACHNEHM = CS_0024_003C_003E8__locals11.stageData.MFLGAMGFFAL;
		oFDKEAHPHBP.BFLFFCKNHKG = CS_0024_003C_003E8__locals11.stageData.KLAEPHABIBA;
		oFDKEAHPHBP.HOLNGGADBOO = JCIAHONNLGG;
		oFDKEAHPHBP.KPFOMAHDJOL = true;
		oFDKEAHPHBP.KCPMDLDAPKL = (int raidNum) =>
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals11.stageData.MFLGAMGFFAL, 0L) < raidNum * CS_0024_003C_003E8__locals11.stageData.KLAEPHABIBA)
			{
				if (CS_0024_003C_003E8__locals11.stageData.MFLGAMGFFAL == 2)
				{
					Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
				}
				else
				{
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals11.stageData.MFLGAMGFFAL);
					if (dataById == null)
					{
						return false;
					}
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(194006, dataById.LOFOELMBDBM.EFBNCCHMFCE));
				}
				return false;
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
			return true;
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDialog, oFDKEAHPHBP);
	}

	public StageOther MKIKKPPHLFC()
	{
		StageOther result = null;
		if (Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(JBNLGMDCFFI))
		{
			result = new StageOther
			{
				HeroChapter = new GNFFBFNENGG
				{
					HLGOBEKGCCA = JBNLGMDCFFI,
					BMHJNOCAMED = true,
					BAOEPAKCDLP = Singleton<AccountNetCmdHandler>.Instance.GetLevel()
				}
			};
		}
		return result;
	}

	public CNIHEGJDDHA AJCPPBPLIMA()
	{
		return LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL);
	}
}
