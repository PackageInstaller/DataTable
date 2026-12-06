using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public class OBELBMJDFIB : EJPIMCCPBIG
{
	[CompilerGenerated]
	private sealed class EMHBDGEFOKP
	{
		public uint weaponId;

		public uint displayShardId;

		public EMHBDGEFOKP()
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

		internal void EMAEOJPJPKP()
		{
			KIKJEEJENJG(weaponId, displayShardId);
		}
	}

	private readonly List<uint> BLFJDHJLIFO = new List<uint>();

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		IAEGFDDPPGP iAEGFDDPPGP = OHLLHOPBMBI.OGEEDJOICFN;
		if (iAEGFDDPPGP == null)
		{
			return false;
		}
		for (int i = 0; i < iAEGFDDPPGP.OLDCFFCHHMK.Count; i++)
		{
			_ = iAEGFDDPPGP.OLDCFFCHHMK[i];
		}
		for (int j = 0; j < iAEGFDDPPGP.OKPCKGMKLHJ.Count; j++)
		{
			_ = iAEGFDDPPGP.OKPCKGMKLHJ[j];
		}
		if (LDIKKALICGJ)
		{
			CKELFJDNFHI(iAEGFDDPPGP);
		}
		else
		{
			ECPIBPNNPGB(iAEGFDDPPGP);
		}
		return true;
	}

	private void CKELFJDNFHI(IAEGFDDPPGP OHLLHOPBMBI)
	{
		IJDPKFLPOED iJDPKFLPOED = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<IJDPKFLPOED>();
		if (iJDPKFLPOED == null)
		{
			LoggerHelper.Error("[DarKovShard] 首次全量到达时 DarKovPlayerModule 尚未创建");
		}
		else
		{
			iJDPKFLPOED.CKELFJDNFHI(OHLLHOPBMBI.LENNGJOLFLO);
		}
	}

	private static bool FHHLHMIIDAN(IReadOnlyList<uint> NGEEBJOALLH, out uint EICKOKPLAJM, out uint BFFFOJFDIFM)
	{
		EICKOKPLAJM = Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD();
		BFFFOJFDIFM = 0u;
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById?.EFFEMOKMGEH == null || dataById.EFFEMOKMGEH.Count == 0 || NGEEBJOALLH == null)
		{
			return false;
		}
		for (int num = NGEEBJOALLH.Count - 1; num >= 0; num--)
		{
			for (int i = 0; i < dataById.EFFEMOKMGEH.Count; i++)
			{
				if (NGEEBJOALLH.get_Item(num) == dataById.EFFEMOKMGEH[i])
				{
					BFFFOJFDIFM = NGEEBJOALLH.get_Item(num);
					return true;
				}
			}
		}
		return false;
	}

	private bool HANPGMPONFL(IReadOnlyList<uint> NGEEBJOALLH, Action PNBGIHKAGOM)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		DDNJKCJGEKB dDNJKCJGEKB = DMAIBPDOCDD.CINPAIOLNBD;
		if (nOIBENINIII == null || dDNJKCJGEKB == null || NGEEBJOALLH == null || NGEEBJOALLH.Count == 0)
		{
			return false;
		}
		uint[] array = new uint[NGEEBJOALLH.Count];
		for (int i = 0; i < NGEEBJOALLH.Count; i++)
		{
			array[i] = NGEEBJOALLH.get_Item(i);
		}
		GLPOFEKIJNM oIPNMIIEPGM = new GLPOFEKIJNM
		{
			MGMLFPBAKDG = array,
			IBEOOLBAGLA = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI,
			NPBJLBJAAOK = nOIBENINIII.COAJIAIFHLN.KJHBGFCCFCE,
			KKGEHCPMFDC = nOIBENINIII,
			KNGEEAGMJOE = PNBGIHKAGOM
		};
		ALBKEPNGEFN CBFDFEGPHDG;
		return dDNJKCJGEKB.JNKMEMGLAID(PKCCHEMPLAH.FamousGunShardDrop, oIPNMIIEPGM, out CBFDFEGPHDG);
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void ECPIBPNNPGB(IAEGFDDPPGP OHLLHOPBMBI)
	{
		EMHBDGEFOKP CS_0024_003C_003E8__locals4 = new EMHBDGEFOKP();
		IJDPKFLPOED iJDPKFLPOED = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<IJDPKFLPOED>();
		if (iJDPKFLPOED == null)
		{
			LoggerHelper.Error("[DarKovShard] 增量到达时 DarKovPlayerModule 尚未创建");
		}
		else
		{
			if (iJDPKFLPOED.ECPIBPNNPGB(OHLLHOPBMBI.LENNGJOLFLO, BLFJDHJLIFO) <= 0)
			{
				return;
			}
			bool flag = FHHLHMIIDAN(BLFJDHJLIFO, out CS_0024_003C_003E8__locals4.weaponId, out CS_0024_003C_003E8__locals4.displayShardId);
			Action action = null;
			if (flag)
			{
				action = () =>
				{
					KIKJEEJENJG(CS_0024_003C_003E8__locals4.weaponId, CS_0024_003C_003E8__locals4.displayShardId);
				};
			}
			if (!HANPGMPONFL(BLFJDHJLIFO, action))
			{
				action?.Invoke();
			}
		}
	}

	private static void KIKJEEJENJG(uint EICKOKPLAJM, uint OKIEOHGDNME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMainWeaponReceiveDialog, new JKKMFKEACJD.GOBJIPIBJBD
		{
			HOHEFNPLCLH = EICKOKPLAJM,
			MLDOOLDLOHK = OKIEOHGDNME
		});
	}
}
