using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class HGEHPKLBIDM : Singleton<HGEHPKLBIDM>
{
	[CompilerGenerated]
	private sealed class KLKFKNNAOCP
	{
		public uint gunId;

		public KLKFKNNAOCP()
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

		internal void ODELNFPKKPF(int ret)
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301070u, gunId);
			}
		}
	}

	[CompilerGenerated]
	private sealed class LDKMBHMKEPP
	{
		public uint gunId;

		internal void APHDJIELJIK(int ret)
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301072u, gunId);
			}
		}

		public LDKMBHMKEPP()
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

	private void IFCKDMNLIPC(BONHAEMLBAI DCAPJGFNDFA)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DCAPJGFNDFA.OMPKIALFHKL);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.ELENAKCGOHK(DCAPJGFNDFA.GEHDGIPELJC);
			eOICOPLMKAL.JBJDOJKKFHL();
		}
		Singleton<JPNCPBHPNLA>.Instance.ADKEGHOAFCJ();
		Singleton<MessageSystemEx>.Instance.SendMessage(301111u, DCAPJGFNDFA.OMPKIALFHKL);
	}

	public void ABFJGPLBCGL(long GLMHFKJLMDP, FPMEMJGMAJF LBMGENDDBAI = null)
	{
		OHDMJADIAMH oHDMJADIAMH = new OHDMJADIAMH();
		oHDMJADIAMH.OMPKIALFHKL = (uint)GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oHDMJADIAMH, LBMGENDDBAI);
	}

	public LCCFGMEDLMG KDCJODBPCIM(long JJDBINEHHEK)
	{
		if (JJDBINEHHEK <= 0)
		{
			return null;
		}
		LCCFGMEDLMG lCCFGMEDLMG = LKPKEOCIFAI.KFBBMGEDFHP.GetDataById(JJDBINEHHEK, ignoreEmpty: true);
		if (lCCFGMEDLMG == null)
		{
			int index = (int)LKPKEOCIFAI.KFBBMGEDFHP.Count - 1;
			lCCFGMEDLMG = LKPKEOCIFAI.KFBBMGEDFHP.GetDataByIndex(index);
		}
		return lCCFGMEDLMG;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BONHAEMLBAI>(AFKDMDMGOAJ.MsgScGunUpgrade, IFCKDMNLIPC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PPFKIFPGKFB>(AFKDMDMGOAJ.MsgScGunLevelUp, CBIPJGEHHHM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PHPKOEDPBAK>(AFKDMDMGOAJ.MsgScGunClassUpdate, LDPAGIPOOHM);
	}

	public bool IAJEAFBLOHF()
	{
		return Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.GunUpgrade);
	}

	public void IMEHIFNGFAL(uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LDKMBHMKEPP CS_0024_003C_003E8__locals3 = new LDKMBHMKEPP();
		CS_0024_003C_003E8__locals3.gunId = GLMHFKJLMDP;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301072u, CS_0024_003C_003E8__locals3.gunId);
			}
		}));
		HOCDBMIGKIP hOCDBMIGKIP = new HOCDBMIGKIP();
		hOCDBMIGKIP.OMPKIALFHKL = CS_0024_003C_003E8__locals3.gunId;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hOCDBMIGKIP, JJKNCOLEFOO);
	}

	public bool EIGFPBFMGNH(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"gunId:{GLMHFKJLMDP} 不存在!");
			return false;
		}
		uint fEAHIKAGNMM = Math.Min(eOICOPLMKAL.LNAPAONAFNB, Singleton<AccountNetCmdHandler>.Instance.GetLevel());
		return IHKJMAOKMFO(GLMHFKJLMDP, fEAHIKAGNMM, PPOJMAGOLPL: false);
	}

	public bool FLHJDEMNJOP(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return false;
		}
		if (eOICOPLMKAL.JDIGKDIDPMG)
		{
			return false;
		}
		if (eOICOPLMKAL.FGLKPJPEMMP())
		{
			return false;
		}
		if (eOICOPLMKAL.CBLHHMLLKCE != eOICOPLMKAL.LNAPAONAFNB)
		{
			return false;
		}
		foreach (KeyValuePair<uint, uint> item in eOICOPLMKAL.PBAAJKLCKNC.LGIBKMJCLAD)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L) < value)
			{
				return false;
			}
		}
		return true;
	}

	public bool IHKJMAOKMFO(uint GLMHFKJLMDP, uint FEAHIKAGNMM, bool PPOJMAGOLPL = true)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"gunId:{GLMHFKJLMDP} 不存在!");
			return false;
		}
		if (FEAHIKAGNMM > eOICOPLMKAL.PAIIBDGGDDO)
		{
			return false;
		}
		if (FEAHIKAGNMM > eOICOPLMKAL.LNAPAONAFNB)
		{
			return false;
		}
		if (FEAHIKAGNMM > LKPKEOCIFAI.NFHGNKKDPII.ELODJGDGFKM)
		{
			return false;
		}
		if (PPOJMAGOLPL)
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.BCHDMGGDIOE();
			uint num2 = 0u;
			for (int i = eOICOPLMKAL.JJDBINEHHEK + 1; i <= FEAHIKAGNMM; i++)
			{
				DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(i);
				if (dataById != null)
				{
					num2 += dataById.GOLBJICPKEE;
					if (num < num2 - eOICOPLMKAL.LDGIGHCJCIM)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BONHAEMLBAI>(AFKDMDMGOAJ.MsgScGunUpgrade, IFCKDMNLIPC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PPFKIFPGKFB>(AFKDMDMGOAJ.MsgScGunLevelUp, CBIPJGEHHHM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PHPKOEDPBAK>(AFKDMDMGOAJ.MsgScGunClassUpdate, LDPAGIPOOHM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PNJBOFLONEI>(AFKDMDMGOAJ.MsgScActicityResetWeaponOrGun, OHMPLKKCBEJ);
	}

	public bool IJBIJNLJNMH(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"gunId:{GLMHFKJLMDP} 不存在!");
			return false;
		}
		uint fEAHIKAGNMM = Math.Min(eOICOPLMKAL.LNAPAONAFNB, Singleton<AccountNetCmdHandler>.Instance.GetLevel());
		return IHKJMAOKMFO(GLMHFKJLMDP, fEAHIKAGNMM);
	}

	public int MIGNLDNEMJJ(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"gunId:{GLMHFKJLMDP} 不存在!");
			return 0;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.BCHDMGGDIOE();
		uint num2 = Math.Min(eOICOPLMKAL.LNAPAONAFNB, eOICOPLMKAL.PAIIBDGGDDO);
		uint num3 = 0u;
		for (int i = eOICOPLMKAL.JJDBINEHHEK + 1; i <= num2; i++)
		{
			DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(i);
			if (dataById != null)
			{
				num3 += dataById.GOLBJICPKEE;
				if (num < num3)
				{
					return i - 1;
				}
			}
		}
		return (int)num2;
	}

	private void LDPAGIPOOHM(PHPKOEDPBAK DCAPJGFNDFA)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DCAPJGFNDFA.OMPKIALFHKL);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.DGHOLEFPGHK(DCAPJGFNDFA.PMLLHAMHPFL);
			eOICOPLMKAL.JBJDOJKKFHL();
		}
		Singleton<JPNCPBHPNLA>.Instance.ADKEGHOAFCJ();
	}

	public void NENHKMFJCPG(uint GLMHFKJLMDP, uint FEAHIKAGNMM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KLKFKNNAOCP CS_0024_003C_003E8__locals3 = new KLKFKNNAOCP();
		CS_0024_003C_003E8__locals3.gunId = GLMHFKJLMDP;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int ret) =>
		{
			if (ret != -1000002)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301070u, CS_0024_003C_003E8__locals3.gunId);
			}
		}));
		OGDFMFKAMDK oGDFMFKAMDK = new OGDFMFKAMDK();
		oGDFMFKAMDK.OMPKIALFHKL = CS_0024_003C_003E8__locals3.gunId;
		oGDFMFKAMDK.CBLHHMLLKCE = FEAHIKAGNMM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oGDFMFKAMDK, JJKNCOLEFOO);
	}

	public void HIEEPMPIBJD()
	{
	}

	private void CBIPJGEHHHM(PPFKIFPGKFB DCAPJGFNDFA)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DCAPJGFNDFA.OMPKIALFHKL);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error("没有找到对应的GunCmdData!");
			return;
		}
		eOICOPLMKAL.MFCOPDGEHDM(DCAPJGFNDFA.CBLHHMLLKCE);
		eOICOPLMKAL.MCGCJJOGBIO(DCAPJGFNDFA.LDGIGHCJCIM);
		eOICOPLMKAL.JBJDOJKKFHL();
		Singleton<JPNCPBHPNLA>.Instance.ADKEGHOAFCJ();
	}

	private void OHMPLKKCBEJ(PNJBOFLONEI BPNAMLNEDMJ)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(BPNAMLNEDMJ.OMPKIALFHKL);
		if (eOICOPLMKAL != null)
		{
			eOICOPLMKAL.MFCOPDGEHDM(1u);
			eOICOPLMKAL.MCGCJJOGBIO(0u);
			eOICOPLMKAL.DGHOLEFPGHK(1u);
			eOICOPLMKAL.DHANAGEHHOM.EGJNBIMCHIK.Clear();
			eOICOPLMKAL.DHANAGEHHOM.BBKKODBGECB = false;
			eOICOPLMKAL.IOBHAMHPDID();
			eOICOPLMKAL.JBJDOJKKFHL();
			for (int i = 0; i < eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.Count; i++)
			{
				eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL[i] = 0u;
			}
			eOICOPLMKAL.DHANAGEHHOM.HEBPKOOKFJM = null;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Barracks");
			Singleton<JPNCPBHPNLA>.Instance.ADKEGHOAFCJ();
			DMAIBPDOCDD.PLFEPCEOJHB.DIGFNBCNIMJ(BPNAMLNEDMJ.OMPKIALFHKL, BPNAMLNEDMJ.LBGCJMLAJBK);
			Singleton<JGOFFJBHLNJ>.Instance.DIGFNBCNIMJ(BPNAMLNEDMJ.OMPKIALFHKL, BPNAMLNEDMJ.LBGCJMLAJBK);
		}
		if (BPNAMLNEDMJ.HOHEFNPLCLH != 0)
		{
			Singleton<KOBBPNOHLFJ>.Instance.JHAEIECOHMO(BPNAMLNEDMJ.HOHEFNPLCLH);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29027u, null);
	}

	public bool FECKALODODI(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"gunId:{GLMHFKJLMDP} 不存在!");
			return false;
		}
		return IHKJMAOKMFO(GLMHFKJLMDP, eOICOPLMKAL.PBAAJKLCKNC.MJIONNECADD);
	}
}
