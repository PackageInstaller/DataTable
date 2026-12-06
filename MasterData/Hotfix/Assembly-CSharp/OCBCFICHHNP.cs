using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class OCBCFICHHNP : global::IDMLPJNFGGC<OCBCFICHHNP>
{
	public enum JPDAGMJEIEK
	{
		None,
		Stage1,
		Stage2,
		Stage3,
		Stage4,
		Stage5
	}

	[CompilerGenerated]
	private sealed class BNDKBNGIIDC
	{
		public OCBCFICHHNP _003C_003E4__this;

		public uint actId;

		public FPMDJLMPLGK msg;

		public BNDKBNGIIDC()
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

		internal void HLHNBOKKDGA(int ret)
		{
			if (ret == -1000001 && _003C_003E4__this.BIDGLCGOCAE.ContainsKey(actId))
			{
				CGJBEIGOBCP cGJBEIGOBCP = _003C_003E4__this.BIDGLCGOCAE.get_Item(actId);
				cGJBEIGOBCP.BOKPPOCKPGF = msg.DMLJAMJDABL;
				if (cGJBEIGOBCP.BOKPPOCKPGF == 0)
				{
					cGJBEIGOBCP.GBGIGJENIDF = msg.NGNIICJHAGL;
				}
				cGJBEIGOBCP.LHPKCJAFKOL = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(42000u, null);
			}
		}
	}

	private Dictionary<uint, CGJBEIGOBCP> BIDGLCGOCAE = new Dictionary<uint, CGJBEIGOBCP>();

	public void DOEEDPEBBEK(uint JDOAEINPJFL, uint PAPNJOHELJJ)
	{
		NPAFHONJKKP nPAFHONJKKP = ILGOFOHGOJN(JDOAEINPJFL, PAPNJOHELJJ);
		if (nPAFHONJKKP == null)
		{
			LoggerHelper.Error($"stageId {PAPNJOHELJJ} invalid!");
			return;
		}
		KOOOIMJGKPG dKMPBDOFJNA = new KOOOIMJGKPG
		{
			KPHCPDGPJBC = JDOAEINPJFL,
			JHKHAEHOJHN = nPAFHONJKKP.BJHIGAPDGBP
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public void HFPPJBLCPEP(PGJILCKAHKL FJIJPJEHALB)
	{
		if (FJIJPJEHALB != null && BIDGLCGOCAE != null && BIDGLCGOCAE.ContainsKey(FJIJPJEHALB.KPHCPDGPJBC))
		{
			BIDGLCGOCAE.get_Item(FJIJPJEHALB.KPHCPDGPJBC).CAIHDJMMINK = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(42002u, null);
		}
	}

	public override void PDMONGPIPCG()
	{
	}

	public void ADJNJIHACEE(uint JDOAEINPJFL, uint PAPNJOHELJJ)
	{
		NPAFHONJKKP nPAFHONJKKP = ILGOFOHGOJN(JDOAEINPJFL, PAPNJOHELJJ);
		if (nPAFHONJKKP == null)
		{
			LoggerHelper.Error($"stageId {PAPNJOHELJJ} invalid!");
			return;
		}
		FPMDJLMPLGK dKMPBDOFJNA = new FPMDJLMPLGK
		{
			KPHCPDGPJBC = JDOAEINPJFL,
			JHKHAEHOJHN = nPAFHONJKKP.BJHIGAPDGBP,
			MLGJHHCLGFF = false
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ret) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(42001u, null);
		});
	}

	public uint GBJDEAKKHOL(uint BBADBPKMNDA)
	{
		LKPKEOCIFAI.BPIIDDJNMMF.GetDataById(BBADBPKMNDA);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (uint num2 = 1u; num2 <= 5; num2++)
		{
			NPAFHONJKKP nPAFHONJKKP = ILGOFOHGOJN(BBADBPKMNDA, num2);
			if (nPAFHONJKKP != null && num >= nPAFHONJKKP.ACFFDNHHDGH && num < nPAFHONJKKP.EIDLLAIHCCC)
			{
				NPAFHONJKKP nPAFHONJKKP2 = ILGOFOHGOJN(BBADBPKMNDA, num2 + 1);
				if (nPAFHONJKKP2 == null || num < nPAFHONJKKP2.ACFFDNHHDGH || num >= nPAFHONJKKP2.EIDLLAIHCCC)
				{
					return nPAFHONJKKP.FGFDEEDIBAO;
				}
				if (CFGAHDFEKDO(BBADBPKMNDA, nPAFHONJKKP2.IHCHOJFOAAJ))
				{
					return nPAFHONJKKP2.FGFDEEDIBAO;
				}
				if (num2 == 4 && LPPPICEANJO(BBADBPKMNDA))
				{
					return nPAFHONJKKP2.FGFDEEDIBAO;
				}
				return nPAFHONJKKP.FGFDEEDIBAO;
			}
		}
		return 0u;
	}

	public void ONDBCGHAEAE(ILOOCCAPOFP FJIJPJEHALB)
	{
		if (FJIJPJEHALB != null && BIDGLCGOCAE != null && BIDGLCGOCAE.ContainsKey(FJIJPJEHALB.KPHCPDGPJBC))
		{
			CGJBEIGOBCP cGJBEIGOBCP = BIDGLCGOCAE.get_Item(FJIJPJEHALB.KPHCPDGPJBC);
			if (cGJBEIGOBCP.OMAEPBGOGGC == null)
			{
				cGJBEIGOBCP.OMAEPBGOGGC = new HashSet<uint>();
			}
			cGJBEIGOBCP.OMAEPBGOGGC.Add(FJIJPJEHALB.JHKHAEHOJHN);
		}
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool OHBOILPDENG(uint OMBILOIJOBB)
	{
		NPAFHONJKKP nPAFHONJKKP = ILGOFOHGOJN(OMBILOIJOBB, 5u);
		if (nPAFHONJKKP == null)
		{
			LoggerHelper.Error("cake show data miss stage 5 config!");
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < nPAFHONJKKP.ACFFDNHHDGH || num >= nPAFHONJKKP.EIDLLAIHCCC)
		{
			return false;
		}
		return !LPPPICEANJO(OMBILOIJOBB);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void FCJANODCMOJ()
	{
	}

	public override void PLHFJANIKPL()
	{
	}

	public override void COOBIHKCEOJ(uint JDOAEINPJFL)
	{
		PFOKBGGJFCF dKMPBDOFJNA = new PFOKBGGJFCF
		{
			KPHCPDGPJBC = JDOAEINPJFL
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AABFMKPGOMA>(AFKDMDMGOAJ.MsgScActivityCakeGetInfo, MGPMMBFHIEI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ILOOCCAPOFP>(AFKDMDMGOAJ.MsgScActivityCakeClaimReward, ONDBCGHAEAE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PGJILCKAHKL>(AFKDMDMGOAJ.MsgScActivityCakeGacha, HFPPJBLCPEP);
	}

	public bool LPPPICEANJO(uint BBADBPKMNDA)
	{
		if (!BIDGLCGOCAE.ContainsKey(BBADBPKMNDA))
		{
			return false;
		}
		return BIDGLCGOCAE.get_Item(BBADBPKMNDA).CAIHDJMMINK;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override string JCMFDADMGFG()
	{
		return string.Empty;
	}

	public bool MODCOKHPAMP(uint BBADBPKMNDA)
	{
		if (!BIDGLCGOCAE.ContainsKey(BBADBPKMNDA))
		{
			return false;
		}
		return BIDGLCGOCAE.get_Item(BBADBPKMNDA).LHPKCJAFKOL;
	}

	public NPAFHONJKKP ILGOFOHGOJN(uint BBADBPKMNDA, uint PAPNJOHELJJ)
	{
		INOIJJGCJOI dataById = LKPKEOCIFAI.BPIIDDJNMMF.GetDataById(BBADBPKMNDA);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			NPAFHONJKKP dataById2 = LKPKEOCIFAI.IIIOBKMOLBK.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null && dataById2.FGFDEEDIBAO == PAPNJOHELJJ)
			{
				return dataById2;
			}
		}
		return null;
	}

	public void OLHNHGJHOAL(uint JDOAEINPJFL, uint PAPNJOHELJJ, string EFAOABPGIJN)
	{
		BNDKBNGIIDC CS_0024_003C_003E8__locals16 = new BNDKBNGIIDC();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.actId = JDOAEINPJFL;
		NPAFHONJKKP nPAFHONJKKP = ILGOFOHGOJN(CS_0024_003C_003E8__locals16.actId, PAPNJOHELJJ);
		if (nPAFHONJKKP == null)
		{
			LoggerHelper.Error($"stageId {PAPNJOHELJJ} invalid!");
			return;
		}
		CS_0024_003C_003E8__locals16.msg = new FPMDJLMPLGK
		{
			KPHCPDGPJBC = CS_0024_003C_003E8__locals16.actId,
			JHKHAEHOJHN = nPAFHONJKKP.BJHIGAPDGBP,
			MLGJHHCLGFF = true,
			DMLJAMJDABL = 0u
		};
		AJKKAJPOGEP dataById = LKPKEOCIFAI.ANJPJMEAAKK.GetDataById(CS_0024_003C_003E8__locals16.actId);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				JGPBLKIEMNA dataById2 = LKPKEOCIFAI.ABACNEOJFEO.GetDataById(dataById.BJHIGAPDGBP[i]);
				if (JPKBLHJDOAI.MEKONCAOKFG(dataById2.NEBJKHLAPOI) == EFAOABPGIJN)
				{
					CS_0024_003C_003E8__locals16.msg.DMLJAMJDABL = dataById2.BJHIGAPDGBP;
				}
			}
		}
		if (CS_0024_003C_003E8__locals16.msg.DMLJAMJDABL == 0)
		{
			CS_0024_003C_003E8__locals16.msg.NGNIICJHAGL = EFAOABPGIJN;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(CS_0024_003C_003E8__locals16.msg, (int ret) =>
		{
			if (ret == -1000001 && CS_0024_003C_003E8__locals16._003C_003E4__this.BIDGLCGOCAE.ContainsKey(CS_0024_003C_003E8__locals16.actId))
			{
				CGJBEIGOBCP cGJBEIGOBCP = CS_0024_003C_003E8__locals16._003C_003E4__this.BIDGLCGOCAE.get_Item(CS_0024_003C_003E8__locals16.actId);
				cGJBEIGOBCP.BOKPPOCKPGF = CS_0024_003C_003E8__locals16.msg.DMLJAMJDABL;
				if (cGJBEIGOBCP.BOKPPOCKPGF == 0)
				{
					cGJBEIGOBCP.GBGIGJENIDF = CS_0024_003C_003E8__locals16.msg.NGNIICJHAGL;
				}
				cGJBEIGOBCP.LHPKCJAFKOL = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(42000u, null);
			}
		});
	}

	public bool PPMGLENPLHL(uint OMBILOIJOBB)
	{
		uint num = GBJDEAKKHOL(OMBILOIJOBB);
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		switch (num)
		{
		case 1u:
			return true;
		case 2u:
		{
			NPAFHONJKKP nPAFHONJKKP2 = ILGOFOHGOJN(OMBILOIJOBB, 1u);
			if (nPAFHONJKKP2 == null)
			{
				return false;
			}
			return num2 >= nPAFHONJKKP2.EIDLLAIHCCC;
		}
		case 3u:
		{
			NPAFHONJKKP nPAFHONJKKP = ILGOFOHGOJN(OMBILOIJOBB, 2u);
			if (nPAFHONJKKP == null)
			{
				return false;
			}
			return num2 >= nPAFHONJKKP.EIDLLAIHCCC;
		}
		default:
			return false;
		}
	}

	public override void HIEEPMPIBJD()
	{
		BIDGLCGOCAE?.Clear();
	}

	public bool CFGAHDFEKDO(uint BBADBPKMNDA, uint CHGNEONBCHJ)
	{
		if (!BIDGLCGOCAE.ContainsKey(BBADBPKMNDA))
		{
			return false;
		}
		CGJBEIGOBCP cGJBEIGOBCP = BIDGLCGOCAE.get_Item(BBADBPKMNDA);
		if (cGJBEIGOBCP.OMAEPBGOGGC == null || !cGJBEIGOBCP.OMAEPBGOGGC.Contains(CHGNEONBCHJ))
		{
			return false;
		}
		return true;
	}

	public string MCJEPPJMPPA(uint BBADBPKMNDA)
	{
		if (!BIDGLCGOCAE.ContainsKey(BBADBPKMNDA))
		{
			return string.Empty;
		}
		CGJBEIGOBCP cGJBEIGOBCP = BIDGLCGOCAE.get_Item(BBADBPKMNDA);
		if (cGJBEIGOBCP.BOKPPOCKPGF != 0)
		{
			JGPBLKIEMNA dataById = LKPKEOCIFAI.ABACNEOJFEO.GetDataById(cGJBEIGOBCP.BOKPPOCKPGF);
			if (dataById != null)
			{
				return dataById.NEBJKHLAPOI.EFBNCCHMFCE;
			}
		}
		return cGJBEIGOBCP.GBGIGJENIDF;
	}

	public void MGPMMBFHIEI(AABFMKPGOMA FJIJPJEHALB)
	{
		if (FJIJPJEHALB == null || FJIJPJEHALB.CCBIKPHFFFF == null)
		{
			return;
		}
		if (BIDGLCGOCAE == null)
		{
			BIDGLCGOCAE = new Dictionary<uint, CGJBEIGOBCP>();
		}
		CGJBEIGOBCP cGJBEIGOBCP = new CGJBEIGOBCP
		{
			JDOAEINPJFL = FJIJPJEHALB.KPHCPDGPJBC,
			LHPKCJAFKOL = FJIJPJEHALB.CCBIKPHFFFF.OELLHDILCAI,
			GBGIGJENIDF = FJIJPJEHALB.CCBIKPHFFFF.NGNIICJHAGL,
			OMAEPBGOGGC = new HashSet<uint>(),
			BOKPPOCKPGF = FJIJPJEHALB.CCBIKPHFFFF.DMLJAMJDABL,
			CAIHDJMMINK = FJIJPJEHALB.CCBIKPHFFFF.COBCIHAMJFP
		};
		foreach (uint item in FJIJPJEHALB.CCBIKPHFFFF.FEGFKGIBEBO)
		{
			cGJBEIGOBCP.OMAEPBGOGGC.Add(item);
		}
		BIDGLCGOCAE.set_Item(FJIJPJEHALB.KPHCPDGPJBC, cGJBEIGOBCP);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AABFMKPGOMA>(AFKDMDMGOAJ.MsgScActivityCakeGetInfo, MGPMMBFHIEI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILOOCCAPOFP>(AFKDMDMGOAJ.MsgScActivityCakeClaimReward, ONDBCGHAEAE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGJILCKAHKL>(AFKDMDMGOAJ.MsgScActivityCakeGacha, HFPPJBLCPEP);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
