using System.Collections.Generic;

public static class GPBBPPJKCEH
{
	private static readonly Dictionary<uint, int> NOFPCCCEKCJ = new Dictionary<uint, int>();

	public static void INCCHFDKFDN(in HIHIFAFGBPG FJCFFBEJDFK, in HIHIFAFGBPG NDAPCHJMBGA, int LIIAEDJDEMG)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	public static void DBMBFPEJJLN(NOIBENINIII AGFOOEIJDHF, uint KOKKEMABOMA)
	{
		if (AGFOOEIJDHF != null && AGFOOEIJDHF.BINOPALHLCI)
		{
			HBFKLIACNPM.EILDHPIAOFK((int)KOKKEMABOMA);
		}
	}

	public static void DLEDHIDIKFL(NOIBENINIII OCFPBMHKNFO, NOIBENINIII IMJEPJKHLDA, int IKDMFJLNNHA)
	{
		if (IKDMFJLNNHA > 0 && OCFPBMHKNFO != null && OCFPBMHKNFO.EOOGFICNNAN == GAOIAFMJJNA.ProjectileEntity && IMJEPJKHLDA != null && IMJEPJKHLDA.BINOPALHLCI)
		{
			HBFKLIACNPM.JFGPNDALJBK(0, IKDMFJLNNHA);
		}
	}

	private static bool IDMGDALNPMK(EFCOCGGDIFI GPCMDMHHFIH, uint KOKKEMABOMA)
	{
		List<HIHIFAFGBPG> list = GPCMDMHHFIH.BFGKPJFFPDE();
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).AFFJPPPMDLD && list.get_Item(i).KOKKEMABOMA == KOKKEMABOMA)
			{
				return true;
			}
		}
		return false;
	}

	public unsafe static void GGMBBFPLMHH()
	{
		checked
		{
			if ((int)(*unchecked((double*)(nint)/*Error near IL_0001: Stack underflow*/)) != 0)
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
		}
	}

	public static bool ABKFFIJOABF(LJGMKDNDGDC KIEJJIILIIG, int MDGKPNMCALN)
	{
		if (KIEJJIILIIG == LJGMKDNDGDC.SprintEnter)
		{
			FNHMGGCMMBG fNHMGGCMMBG = (PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL)?.HPMHAMDGPII;
			if (fNHMGGCMMBG != null && fNHMGGCMMBG.JMPFMEIHELG != null && fNHMGGCMMBG.JMPFMEIHELG.HMJGALHBBFB<MPAINPPFELE>())
			{
				return !fNHMGGCMMBG.JMPFMEIHELG.HMJGALHBBFB("RunStopping");
			}
			return false;
		}
		if (MDGKPNMCALN <= 0)
		{
			return false;
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null)
		{
			return false;
		}
		switch (KIEJJIILIIG)
		{
		case LJGMKDNDGDC.ItemEquipped:
			if (!IDMGDALNPMK(eFCOCGGDIFI, (uint)MDGKPNMCALN))
			{
				return FGBKCCBMDND(eFCOCGGDIFI, (uint)MDGKPNMCALN);
			}
			return true;
		case LJGMKDNDGDC.ItemAcquired:
		case LJGMKDNDGDC.AmmoAcquired:
			if (!DAGPDIBEEPI(eFCOCGGDIFI, (uint)MDGKPNMCALN) && !IDMGDALNPMK(eFCOCGGDIFI, (uint)MDGKPNMCALN))
			{
				return FGBKCCBMDND(eFCOCGGDIFI, (uint)MDGKPNMCALN);
			}
			return true;
		default:
			return false;
		}
	}

	public static void NFHOANBNHBK(in HIHIFAFGBPG FJCFFBEJDFK, in HIHIFAFGBPG NDAPCHJMBGA)
	{
		if (FJCFFBEJDFK.AFFJPPPMDLD)
		{
			NOFPCCCEKCJ.TryGetValue(FJCFFBEJDFK.KOKKEMABOMA, out var value);
			NOFPCCCEKCJ.set_Item(FJCFFBEJDFK.KOKKEMABOMA, value - FJCFFBEJDFK.INBEPFFJIJG);
		}
		if (NDAPCHJMBGA.AFFJPPPMDLD)
		{
			NOFPCCCEKCJ.TryGetValue(NDAPCHJMBGA.KOKKEMABOMA, out var value2);
			NOFPCCCEKCJ.set_Item(NDAPCHJMBGA.KOKKEMABOMA, value2 + NDAPCHJMBGA.INBEPFFJIJG);
		}
	}

	private static bool FGBKCCBMDND(EFCOCGGDIFI GPCMDMHHFIH, uint KOKKEMABOMA)
	{
		IFKGKJIPCAB iFKGKJIPCAB = GPCMDMHHFIH.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null || iFKGKJIPCAB.HJNCMEELAJD == null)
		{
			return false;
		}
		for (int i = 0; i < iFKGKJIPCAB.HJNCMEELAJD.Count; i++)
		{
			GIHFNBDILEJ gIHFNBDILEJ = iFKGKJIPCAB.HJNCMEELAJD.get_Item(i);
			if (gIHFNBDILEJ != null && gIHFNBDILEJ.KMKJGJPBKMG.AFFJPPPMDLD && gIHFNBDILEJ.KMKJGJPBKMG.KOKKEMABOMA == KOKKEMABOMA)
			{
				return true;
			}
		}
		return false;
	}

	public static void ANBBBJNFOKI(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null && AGFOOEIJDHF.BINOPALHLCI)
		{
			HBFKLIACNPM.MNDNMNAAFIP();
		}
	}

	private static void NGOHGBDEHAD(uint KOKKEMABOMA, int CCFNJIAIHMB)
	{
		if (KOKBDCEHJKG.JKICELBNAPJ(KOKKEMABOMA))
		{
			HBFKLIACNPM.EJKNGBKKGMH((int)KOKKEMABOMA, CCFNJIAIHMB);
		}
	}

	public static void GFAPNMMEGOO(bool PHAKLJLMPGA)
	{
		if (!PHAKLJLMPGA && NOFPCCCEKCJ.Count > 0)
		{
			foreach (KeyValuePair<uint, int> item in NOFPCCCEKCJ)
			{
				if (item.Value > 0)
				{
					HBFKLIACNPM.MGOEAHFLCOI((int)item.Key, item.Value);
					NGOHGBDEHAD(item.Key, item.Value);
				}
			}
		}
		NOFPCCCEKCJ.Clear();
	}

	private static bool AIBHEJOJANJ(List<AIKPJLGPDMI> NFKHNKCGMMP, uint KOKKEMABOMA)
	{
		if (NFKHNKCGMMP == null)
		{
			return false;
		}
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			AIKPJLGPDMI aIKPJLGPDMI = NFKHNKCGMMP.get_Item(i);
			if (aIKPJLGPDMI != null && aIKPJLGPDMI.HLBEMDFFEFE.AFFJPPPMDLD && aIKPJLGPDMI.HLBEMDFFEFE.KOKKEMABOMA == KOKKEMABOMA)
			{
				return true;
			}
		}
		return false;
	}

	public static void AGOAADBOENA(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null && AGFOOEIJDHF.BINOPALHLCI)
		{
			HBFKLIACNPM.CDJMIECELNA();
		}
	}

	public unsafe static void PALNCDFIDBH()
	{
		checked
		{
			if ((int)(*unchecked((double*)(nint)/*Error near IL_0001: Stack underflow*/)) != 0)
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
		}
	}

	public static void KDAPEBLJJDP(NOIBENINIII BDMJAHKAFJH)
	{
		if (BDMJAHKAFJH == null)
		{
			return;
		}
		if (BDMJAHKAFJH.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity)
		{
			HBFKLIACNPM.EHPLNAHOEID((int)(BDMJAHKAFJH.LCJGEJKPIFD?.GIBDKHGPEMH ?? 0));
		}
		else
		{
			if (BDMJAHKAFJH.EOOGFICNNAN != GAOIAFMJJNA.InterationEntity)
			{
				return;
			}
			CGKHNJMOKCF cGKHNJMOKCF = BDMJAHKAFJH.ENJLGCDCFFB<CGKHNJMOKCF>();
			if (cGKHNJMOKCF == null)
			{
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.InteractProbe) || IAFIIOHONGP.MKAAGLIIIPI("InteractProbe.DeathNotifyDataMissing"))
				{
					ICGIBJMKKJL.JDBICMFCDPD("[InteractProbe] interact death notify dropped, interact data missing");
				}
				return;
			}
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.InteractProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[InteractProbe] interact death finished configId={cGKHNJMOKCF.NBFMAIGCMHB}" + $" depotId={cGKHNJMOKCF.KDILAFCPNBE}");
			}
			HBFKLIACNPM.BFEALFINCPP((int)cGKHNJMOKCF.NBFMAIGCMHB, (int)cGKHNJMOKCF.KDILAFCPNBE);
		}
	}

	public static void JHKNAGJEEEC(in HIHIFAFGBPG FJCFFBEJDFK, in HIHIFAFGBPG NDAPCHJMBGA, int JJEEDNLFBOH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	private static bool DAGPDIBEEPI(EFCOCGGDIFI GPCMDMHHFIH, uint KOKKEMABOMA)
	{
		IFKGKJIPCAB iFKGKJIPCAB = GPCMDMHHFIH.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null)
		{
			return false;
		}
		if (!AIBHEJOJANJ(iFKGKJIPCAB.EDCLJKGNOLE, KOKKEMABOMA))
		{
			return AIBHEJOJANJ(iFKGKJIPCAB.OGMLKCMLGDM, KOKKEMABOMA);
		}
		return true;
	}

	public static void PNCNLMBEFHO(NOIBENINIII AGFOOEIJDHF, uint AFGIIBLMMGI, uint LMLEKCDDHDC, uint LOLCHHKOLIP)
	{
		if (AGFOOEIJDHF.BINOPALHLCI)
		{
			HBFKLIACNPM.DNNCBLIAHJE((int)AFGIIBLMMGI, (int)LMLEKCDDHDC, (int)LOLCHHKOLIP);
		}
	}

	public static void FEJHPKGOKOK(NOIBENINIII NOIDFEFDALM, NOIBENINIII OLIOHPIGCIM)
	{
		if (NOIDFEFDALM == null || OLIOHPIGCIM == null || !OLIOHPIGCIM.BINOPALHLCI)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.InteractProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[InteractProbe] interact notify dropped interaction={NOIDFEFDALM != null}" + $" holder={OLIOHPIGCIM != null} master={OLIOHPIGCIM?.BINOPALHLCI ?? false}");
			}
			return;
		}
		CGKHNJMOKCF cGKHNJMOKCF = NOIDFEFDALM.ENJLGCDCFFB<CGKHNJMOKCF>();
		if (cGKHNJMOKCF == null)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.InteractProbe) || IAFIIOHONGP.MKAAGLIIIPI("InteractProbe.NotifyDataMissing"))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[InteractProbe] interact notify dropped, interact data missing");
			}
			return;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.InteractProbe))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[InteractProbe] interact finished configId={cGKHNJMOKCF.NBFMAIGCMHB}" + $" depotId={cGKHNJMOKCF.KDILAFCPNBE}");
		}
		HBFKLIACNPM.BFEALFINCPP((int)cGKHNJMOKCF.NBFMAIGCMHB, (int)cGKHNJMOKCF.KDILAFCPNBE);
	}
}
