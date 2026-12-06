using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using ProtoCsmsg;

public class JCFFAFKNLBB : INCLPOCEGID
{
	[CompilerGenerated]
	private sealed class GMNKGADECCH
	{
		public HNOIJIAPLAD stageData;

		public JCFFAFKNLBB _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__2;

		public GMNKGADECCH()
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

		internal void IPNOCEPPEKN(int ret)
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
				GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
				{
					NHGFCGPKFNB = _003C_003E4__this.LAAGKPDHIFL
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
			}
		}

		internal void GOLPFJGGEED(int raidTimes)
		{
			Singleton<MCBNKCBKKMC>.Instance.PMBAFKCJLEC(stageData.BJHIGAPDGBP, (uint)raidTimes, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
					GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
					{
						NHGFCGPKFNB = _003C_003E4__this.LAAGKPDHIFL
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
				}
			});
		}

		internal bool JGCAAKECAGN(int raidNum)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(stageData.MFLGAMGFFAL, 0L) < raidNum * stageData.KLAEPHABIBA)
			{
				if (stageData.MFLGAMGFFAL == 101)
				{
					if (raidNum <= 0)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
						return false;
					}
					Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(stageData.KLAEPHABIBA * (uint)raidNum);
					return false;
				}
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(stageData.MFLGAMGFFAL);
				if (dataById == null)
				{
					return false;
				}
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(194006, dataById.LOFOELMBDBM.EFBNCCHMFCE));
				return false;
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
			return true;
		}
	}

	private uint OAENJCJJELG;

	private uint GEBDPIOBLEE;

	private uint HELGGKNPENJ;

	public HNOIJIAPLAD AFEFBLCNOHI()
	{
		LDEKHMNHICJ dataById = LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(HELGGKNPENJ);
		if (dataById == null)
		{
			return null;
		}
		return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.FGFDEEDIBAO);
	}

	public string FDEKOEECKGB()
	{
		if (Singleton<NBEEPPJNIOP>.Instance.IMPGHCAPJFD(OAENJCJJELG, HELGGKNPENJ, out var _))
		{
			return string.Empty;
		}
		return Singleton<NBEEPPJNIOP>.Instance.FDEKOEECKGB(OAENJCJJELG, HELGGKNPENJ);
	}

	public bool LCDODAEMNPL()
	{
		HNOIJIAPLAD dMLAAAJAFLL = AFEFBLCNOHI();
		OJKLJBHFLLF hBPIDIGCCAA = PJKHDKCDLGM();
		StageOther fAGMGGJEEDO = ((INCLPOCEGID)this).MKIKKPPHLFC();
		Singleton<FBMILMFLJFI>.Instance.DKONPHBLKKB(dMLAAAJAFLL, hBPIDIGCCAA, fAGMGGJEEDO);
		return true;
	}

	private StageOther LLGNKMDGKEB()
	{
		return new StageOther
		{
			Pazzle = new GLCGFPICOKO
			{
				FHIJJKLFAHG = GEBDPIOBLEE
			}
		};
	}

	StageOther INCLPOCEGID.MKIKKPPHLFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in LLGNKMDGKEB
		return this.LLGNKMDGKEB();
	}

	public void PKBKGFGNFBL(uint OAENJCJJELG, uint GEBDPIOBLEE, uint HELGGKNPENJ)
	{
		this.OAENJCJJELG = OAENJCJJELG;
		this.GEBDPIOBLEE = GEBDPIOBLEE;
		this.HELGGKNPENJ = HELGGKNPENJ;
	}

	public bool ICFHOFOHAOH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public JCFFAFKNLBB()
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

	public CNIHEGJDDHA AJCPPBPLIMA()
	{
		/*Error: Read out of bounds.*/;
	}

	public void BBHGCOOAMNI()
	{
		GMNKGADECCH CS_0024_003C_003E8__locals18 = new GMNKGADECCH();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.stageData = AFEFBLCNOHI();
		if (CS_0024_003C_003E8__locals18.stageData == null || !Singleton<KPCJJPMADCP>.Instance.PPDCBHLDMGC(CS_0024_003C_003E8__locals18.stageData))
		{
			return;
		}
		if (!Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(CS_0024_003C_003E8__locals18.stageData.JNELCBJGAKC))
		{
			Singleton<KPCJJPMADCP>.Instance.AHNOCEECOBO();
			return;
		}
		HDPFNLOBAJL.OFDKEAHPHBP oFDKEAHPHBP = new HDPFNLOBAJL.OFDKEAHPHBP();
		oFDKEAHPHBP.BNPENNEIKKM = 1u;
		uint num = 1u;
		num = ((CS_0024_003C_003E8__locals18.stageData.MFLGAMGFFAL != 101) ? ((uint)Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(CS_0024_003C_003E8__locals18.stageData.MFLGAMGFFAL, KAFGHMIAFED: true, 0L) / CS_0024_003C_003E8__locals18.stageData.KLAEPHABIBA) : ((uint)HOMJKCMHFCE.JFPKFJBPMFL(101u) / CS_0024_003C_003E8__locals18.stageData.KLAEPHABIBA));
		if (num == 0)
		{
			num = 1u;
		}
		oFDKEAHPHBP.MDOLOIJLDHE = num;
		oFDKEAHPHBP.BFJLACHNEHM = CS_0024_003C_003E8__locals18.stageData.MFLGAMGFFAL;
		oFDKEAHPHBP.BFLFFCKNHKG = CS_0024_003C_003E8__locals18.stageData.KLAEPHABIBA;
		oFDKEAHPHBP.KCPMDLDAPKL = (int raidNum) =>
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals18.stageData.MFLGAMGFFAL, 0L) < raidNum * CS_0024_003C_003E8__locals18.stageData.KLAEPHABIBA)
			{
				if (CS_0024_003C_003E8__locals18.stageData.MFLGAMGFFAL == 101)
				{
					if (raidNum <= 0)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(601));
						return false;
					}
					Singleton<KPCJJPMADCP>.Instance.BDBJILMGCHD(CS_0024_003C_003E8__locals18.stageData.KLAEPHABIBA * (uint)raidNum);
					return false;
				}
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals18.stageData.MFLGAMGFFAL);
				if (dataById == null)
				{
					return false;
				}
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(194006, dataById.LOFOELMBDBM.EFBNCCHMFCE));
				return false;
			}
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
			return true;
		};
		oFDKEAHPHBP.HOLNGGADBOO = (int raidTimes) =>
		{
			Singleton<MCBNKCBKKMC>.Instance.PMBAFKCJLEC(CS_0024_003C_003E8__locals18.stageData.BJHIGAPDGBP, (uint)raidTimes, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRaidDialog);
					GANEKDACNAK lCHDHKPOFMB = new GANEKDACNAK
					{
						NHGFCGPKFNB = CS_0024_003C_003E8__locals18._003C_003E4__this.LAAGKPDHIFL
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDuringPanelV2, lCHDHKPOFMB);
				}
			});
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRaidDialog, oFDKEAHPHBP);
	}

	public bool IGEOKNILOCF()
	{
		string EIDDALLNDMF;
		return Singleton<NBEEPPJNIOP>.Instance.IMPGHCAPJFD(OAENJCJJELG, HELGGKNPENJ, out EIDDALLNDMF);
	}

	public OJKLJBHFLLF PJKHDKCDLGM()
	{
		LDEKHMNHICJ dataById = LKPKEOCIFAI.DBHJCKNNKKC.GetDataById(HELGGKNPENJ);
		if (dataById == null)
		{
			return null;
		}
		return Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.FGFDEEDIBAO);
	}

	private void LAAGKPDHIFL()
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0007: Stack underflow*/ <= 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}, EGNEOBEKBEO: false, KGLOKKNMGBF: true));
		Singleton<MessageSystemEx>.Instance.SendMessage(1137u, null);
	}
}
