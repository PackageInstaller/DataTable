using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class MJKMFEBCKDJ
{
	private OGNDAJIEOHA PEIMNEINELE;

	private bool CHODGICLOIO;

	public void EKIHJPGDCNI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint kKGHFGOJGPJ = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		uint eBIKBKEKOHI = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		INAHGFPNGCO(kKGHFGOJGPJ, eBIKBKEKOHI);
	}

	public void CPJAMHHFLDL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint num = ((IHIJNGMLPPK.JOKJKBCBJAG("SubStageIndex") != null) ? ((uint)IHIJNGMLPPK.JOKJKBCBJAG("SubStageIndex")) : 0u);
		if (num == 0)
		{
			return;
		}
		uint num2 = ((IHIJNGMLPPK.JOKJKBCBJAG("BindOriginalSpawnEventId") != null) ? ((uint)IHIJNGMLPPK.JOKJKBCBJAG("BindOriginalSpawnEventId")) : 0u);
		uint num3 = ((IHIJNGMLPPK.JOKJKBCBJAG("BindSpawnEnemy2MainFieldEventId") != null) ? ((uint)IHIJNGMLPPK.JOKJKBCBJAG("BindSpawnEnemy2MainFieldEventId")) : 0u);
		uint iMBDBDFDNLH = ((IHIJNGMLPPK.JOKJKBCBJAG("HintId") != null) ? ((uint)IHIJNGMLPPK.JOKJKBCBJAG("HintId")) : 0u);
		uint iMBDBDFDNLH2 = (uint)IHIJNGMLPPK.JOKJKBCBJAG("EventId");
		int bKEGDIHKPMH = (int)IHIJNGMLPPK.JOKJKBCBJAG("CountDown");
		StageSide gIFOENHFMNF = (StageSide)IHIJNGMLPPK.JOKJKBCBJAG("CountDownStageSide");
		List<GEHLNJOEFPL> list = (List<GEHLNJOEFPL>)IHIJNGMLPPK.PGLIFEADPLM;
		BACCHCMECOO bACCHCMECOO = new BACCHCMECOO
		{
			BKEGDIHKPMH = bKEGDIHKPMH,
			GIFOENHFMNF = gIFOENHFMNF
		};
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(num2);
		if (dataById?.BDFMJMGIKBO?.PCBBLBAGLCP != null)
		{
			bACCHCMECOO.PIGFGAIDFML.AddRange(dataById.BDFMJMGIKBO.PCBBLBAGLCP);
		}
		IBNMKMMAJFP dataById2 = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(num3);
		if (dataById2?.BDFMJMGIKBO?.PCBBLBAGLCP != null)
		{
			bACCHCMECOO.KKOACCDDJOC.AddRange(dataById2.BDFMJMGIKBO.PCBBLBAGLCP);
		}
		foreach (GEHLNJOEFPL item in list)
		{
			bACCHCMECOO.JCDDOMMMMBH.Add(item.MGHIEECMJPG);
		}
		bACCHCMECOO.NKADKGAMLLJ = iMBDBDFDNLH2;
		bACCHCMECOO.OMAGEDCLDGI = num3;
		bACCHCMECOO.MOMEFAKPFBL = iMBDBDFDNLH;
		bACCHCMECOO.BNFMIPDHKBK = num;
		if (PEIMNEINELE.PACOKBOOLNI.TryGetValue(num, out var value))
		{
			value.CADJFFJNGBG.Add(bACCHCMECOO);
		}
		else
		{
			HJOAHIHDJEL hJOAHIHDJEL = new HJOAHIHDJEL();
			hJOAHIHDJEL.CADJFFJNGBG.Add(bACCHCMECOO);
			PEIMNEINELE.PACOKBOOLNI.set_Item(num, hJOAHIHDJEL);
		}
		Singleton<OGNDAJIEOHA>.Instance.JLKKHPJHGGG.Add(bACCHCMECOO);
		bACCHCMECOO.JGHOMMNALCB = (uint)(PEIMNEINELE.PACOKBOOLNI.get_Item(num).CADJFFJNGBG.Count - 1);
		if (CHODGICLOIO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101225u, num, bACCHCMECOO);
		}
	}

	private void BLDAMJKMICJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		StageSide stageSide = (StageSide)DKMPBDOFJNA.PGLIFEADPLM;
		if ((int)DKMPBDOFJNA.NGKDJOAJPGD == 1)
		{
			return;
		}
		foreach (KeyValuePair<uint, HJOAHIHDJEL> item in PEIMNEINELE.PACOKBOOLNI)
		{
			List<BACCHCMECOO> cADJFFJNGBG = item.Value.CADJFFJNGBG;
			for (int num = cADJFFJNGBG.Count - 1; num >= 0; num--)
			{
				if (cADJFFJNGBG.get_Item(num).GIFOENHFMNF == stageSide && --cADJFFJNGBG.get_Item(num).BKEGDIHKPMH == 0)
				{
					BACCHCMECOO cBJNHMPKKCN = cADJFFJNGBG.get_Item(num);
					cADJFFJNGBG.RemoveAt(num);
					OEDJGNGIACP(item.Key, cBJNHMPKKCN);
				}
			}
		}
	}

	public void ANKLAAHEOHG()
	{
		CHODGICLOIO = true;
	}

	public void PADAOGPMOMD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint kKGHFGOJGPJ = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		uint num = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		foreach (KeyValuePair<uint, HJOAHIHDJEL> item in PEIMNEINELE.PACOKBOOLNI)
		{
			List<JNAHGINFAAC> eAHBDDKAPNC = item.Value.EAHBDDKAPNC;
			for (int num2 = eAHBDDKAPNC.Count - 1; num2 >= 0; num2--)
			{
				if (eAHBDDKAPNC.get_Item(num2).NKADKGAMLLJ == num)
				{
					JNAHGINFAAC jNAHGINFAAC = eAHBDDKAPNC.get_Item(num2);
					eAHBDDKAPNC.RemoveAt(num2);
					uint cMIJCFHPPEM = jNAHGINFAAC.BOEJKPDMCBH;
					NLMPBNPEMJL dataById = LKPKEOCIFAI.AECDJNKGGLH.GetDataById((int)jNAHGINFAAC.MOMEFAKPFBL);
					if (dataById != null)
					{
						cMIJCFHPPEM = dataById.BOEJKPDMCBH;
					}
					Singleton<MAJJPHNKMKL>.Instance.CIBFCNOAAFI(kKGHFGOJGPJ, cMIJCFHPPEM);
					OEDJGNGIACP(item.Key, jNAHGINFAAC);
				}
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(602u, CPJAMHHFLDL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101219u, PNHJHBLACOO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(728u, PADAOGPMOMD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(25u, BLDAMJKMICJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(603u, AKHPEJCILNB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(727u, EKIHJPGDCNI);
		CHODGICLOIO = false;
	}

	private void INAHGFPNGCO(uint KKGHFGOJGPJ, uint EBIKBKEKOHI)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue(KKGHFGOJGPJ, out var value))
		{
			foreach (JNAHGINFAAC item in value.EAHBDDKAPNC)
			{
				if (item.NKADKGAMLLJ == EBIKBKEKOHI)
				{
					return;
				}
			}
		}
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(EBIKBKEKOHI);
		uint kOHHPOAAGGL = dataById.GOGAFNOKFPC.KOHHPOAAGGL;
		uint gGLGBOPDCIJ = dataById.GOGAFNOKFPC.GGLGBOPDCIJ;
		uint mOMEFAKPFBL = dataById.GOGAFNOKFPC.MOMEFAKPFBL;
		JNAHGINFAAC jNAHGINFAAC = new JNAHGINFAAC();
		jNAHGINFAAC.BNAOLELPDNP = kOHHPOAAGGL;
		jNAHGINFAAC.BOEJKPDMCBH = gGLGBOPDCIJ;
		jNAHGINFAAC.MOMEFAKPFBL = mOMEFAKPFBL;
		jNAHGINFAAC.NKADKGAMLLJ = EBIKBKEKOHI;
		if (!Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue(KKGHFGOJGPJ, out var _))
		{
			Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.set_Item(KKGHFGOJGPJ, new HJOAHIHDJEL());
		}
		HJOAHIHDJEL hJOAHIHDJEL = Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.get_Item(KKGHFGOJGPJ);
		jNAHGINFAAC.JGHOMMNALCB = (uint)hJOAHIHDJEL.EAHBDDKAPNC.Count;
		Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.get_Item(KKGHFGOJGPJ).EAHBDDKAPNC.Add(jNAHGINFAAC);
		if (CHODGICLOIO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101227u, KKGHFGOJGPJ, jNAHGINFAAC);
		}
	}

	private void EAJPNLJIKLJ(uint KKGHFGOJGPJ)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue(KKGHFGOJGPJ, out var value))
		{
			for (int i = 0; i < value.CADJFFJNGBG.Count; i++)
			{
				value.CADJFFJNGBG.get_Item(i).JGHOMMNALCB = (uint)i;
			}
			for (int j = 0; j < value.EAHBDDKAPNC.Count; j++)
			{
				value.EAHBDDKAPNC.get_Item(j).JGHOMMNALCB = (uint)j;
			}
		}
	}

	public MJKMFEBCKDJ()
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

	private void PNHJHBLACOO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (int)DKMPBDOFJNA.PGLIFEADPLM;
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		foreach (KeyValuePair<uint, HJOAHIHDJEL> item in PEIMNEINELE.PACOKBOOLNI)
		{
			List<BACCHCMECOO> cADJFFJNGBG = item.Value.CADJFFJNGBG;
			for (int num2 = cADJFFJNGBG.Count - 1; num2 >= 0; num2--)
			{
				if (cADJFFJNGBG.get_Item(num2).OMAGEDCLDGI == num)
				{
					BACCHCMECOO bACCHCMECOO = cADJFFJNGBG.get_Item(num2);
					cADJFFJNGBG.RemoveAt(num2);
					Singleton<OGNDAJIEOHA>.Instance.JLKKHPJHGGG.Remove(bACCHCMECOO);
					OEDJGNGIACP(item.Key, bACCHCMECOO);
				}
			}
			List<JNAHGINFAAC> eAHBDDKAPNC = item.Value.EAHBDDKAPNC;
			for (int num3 = eAHBDDKAPNC.Count - 1; num3 >= 0; num3--)
			{
				if (eAHBDDKAPNC.get_Item(num3).NKADKGAMLLJ == num)
				{
					JNAHGINFAAC cBJNHMPKKCN = eAHBDDKAPNC.get_Item(num3);
					eAHBDDKAPNC.RemoveAt(num3);
					OEDJGNGIACP(item.Key, cBJNHMPKKCN);
				}
			}
		}
	}

	public void LPGHBBNLIFA(OGNDAJIEOHA LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		Singleton<MessageSystemEx>.Instance.AddListener(602u, CPJAMHHFLDL);
		Singleton<MessageSystemEx>.Instance.AddListener(101219u, PNHJHBLACOO);
		Singleton<MessageSystemEx>.Instance.AddListener(728u, PADAOGPMOMD);
		Singleton<MessageSystemEx>.Instance.AddListener(25u, BLDAMJKMICJ);
		Singleton<MessageSystemEx>.Instance.AddListener(603u, AKHPEJCILNB);
		Singleton<MessageSystemEx>.Instance.AddListener(727u, EKIHJPGDCNI);
	}

	private void AKHPEJCILNB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
		uint num2 = ((IHIJNGMLPPK.JOKJKBCBJAG("TriggerId") != null) ? ((uint)IHIJNGMLPPK.JOKJKBCBJAG("TriggerId")) : 0u);
		if (num2 == 0 || num == 0)
		{
			return;
		}
		for (int num3 = Singleton<OGNDAJIEOHA>.Instance.JLKKHPJHGGG.Count - 1; num3 >= 0; num3--)
		{
			BACCHCMECOO bACCHCMECOO = Singleton<OGNDAJIEOHA>.Instance.JLKKHPJHGGG.get_Item(num3);
			if (bACCHCMECOO.KKOACCDDJOC.Contains(num) && bACCHCMECOO.OMAGEDCLDGI == num2)
			{
				uint cMIJCFHPPEM = 0u;
				NLMPBNPEMJL dataById = LKPKEOCIFAI.AECDJNKGGLH.GetDataById((int)bACCHCMECOO.MOMEFAKPFBL);
				if (dataById != null)
				{
					cMIJCFHPPEM = dataById.BOEJKPDMCBH;
				}
				bACCHCMECOO.KKOACCDDJOC.Remove(num);
				if (bACCHCMECOO.KKOACCDDJOC.Count == 0)
				{
					Singleton<OGNDAJIEOHA>.Instance.JLKKHPJHGGG.RemoveAt(num3);
				}
				Singleton<MAJJPHNKMKL>.Instance.CIBFCNOAAFI(bACCHCMECOO.BNFMIPDHKBK, cMIJCFHPPEM);
				break;
			}
		}
	}

	private void OEDJGNGIACP(uint KKGHFGOJGPJ, EKDDLKBHOIF CBJNHMPKKCN)
	{
		EAJPNLJIKLJ(KKGHFGOJGPJ);
		if (CHODGICLOIO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101226u, KKGHFGOJGPJ, CBJNHMPKKCN);
		}
	}
}
