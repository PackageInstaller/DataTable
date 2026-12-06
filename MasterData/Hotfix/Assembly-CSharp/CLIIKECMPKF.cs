using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CLIIKECMPKF : FMABEJIKOKB, DAOMBDEIFKC, IAOOPEPOJDO, GEPNBLDKMLJ
{
	public class BLLGCPGALEH
	{
		public readonly BDMBBEEBBJP LNKJCPAPCKK;

		public BLLGCPGALEH(CLIIKECMPKF NLGGDEEMDJJ)
		{
			LNKJCPAPCKK = NLGGDEEMDJJ.GIHKAGKCKEL;
		}
	}

	private readonly JCKPLGDOFHB NEEBPPIPBBP;

	private int LNMLCLDNBHK;

	private AMHIENBGEMD MKKIKLFGCBK;

	[CompilerGenerated]
	private PMHLCLKODFC JPOBBJGLAKA__BackingField;

	public PMHLCLKODFC BOPNCMBBFII
	{
		[CompilerGenerated]
		get
		{
			return JPOBBJGLAKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPOBBJGLAKA__BackingField = value;
		}
	}

	public JCHOHHNPDKG GLEGEKDHFAO => BOPNCMBBFII?.LNIBOOHEIAD;

	public CLIIKECMPKF(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		NEEBPPIPBBP = GIHKAGKCKEL.ENJLGCDCFFB<JCKPLGDOFHB>();
		MKKIKLFGCBK = ICLLBBIKDNF.NKHJDIIHDIE(GIHKAGKCKEL);
	}

	public override void Init()
	{
		GIHKAGKCKEL.EFNIKCHMADF.LPPAJJGAGKC(global::ADHEAPEAPHH<uint>.MEKONCAOKFG(NEEBPPIPBBP.BFNMHCFDELN), KEPKGPJDHAP.FromInit);
		BOPNCMBBFII = PMHLCLKODFC.AGNJJNCMIHB(GIHKAGKCKEL);
		MKKIKLFGCBK?.LPGHBBNLIFA(this);
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	public override void Destroy()
	{
		NEEBPPIPBBP.NIJCKENBIHJ();
	}

	public void OLJMHPDBNNA(AAICLHCNDMK JJHIEGJDPCP, uint DCNCKLOKFJM)
	{
		NEEBPPIPBBP.OLJMHPDBNNA(JJHIEGJDPCP, DCNCKLOKFJM);
	}

	public void AOGJIJDLONC(int DCNCKLOKFJM)
	{
		JCHOHHNPDKG jCHOHHNPDKG = BOPNCMBBFII.LNIBOOHEIAD;
		if (BOPNCMBBFII.CFDOAINLGKB(DCNCKLOKFJM, out var DCNCKLOKFJM2) && jCHOHHNPDKG != DCNCKLOKFJM2)
		{
			if (jCHOHHNPDKG == null)
			{
				BOPNCMBBFII.Start(DCNCKLOKFJM2.GetType());
			}
			else
			{
				BOPNCMBBFII.OBOONDNMPED(DCNCKLOKFJM2.GetType());
			}
		}
	}

	public bool EGGGHJBPPBC<TEnum1>(params TEnum1[] AGJGCDIDOIH) where TEnum1 : Enum
	{
		if (AGJGCDIDOIH == null)
		{
			return false;
		}
		if (BOPNCMBBFII == null || BOPNCMBBFII.GIHKAGKCKEL == null || BOPNCMBBFII.GIHKAGKCKEL.EFNIKCHMADF == null)
		{
			return false;
		}
		for (int i = 0; i < AGJGCDIDOIH.Length; i++)
		{
			TEnum1 val = AGJGCDIDOIH[i];
			if (!BOPNCMBBFII.GIHKAGKCKEL.EFNIKCHMADF.EGGGHJBPPBC(val.GetHashCode()))
			{
				return false;
			}
		}
		return true;
	}

	public void PLFHHKNEOLC()
	{
		MKKIKLFGCBK?.NFCAHJIPIME();
	}

	public void LPPAJJGAGKC(uint DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
		if (MKKIKLFGCBK != null)
		{
			DCNCKLOKFJM = MKKIKLFGCBK.BCPBFLCINEC(DCNCKLOKFJM, LIGNEHLDCCF);
		}
		if (global::ADHEAPEAPHH<uint>.MEKONCAOKFG(NEEBPPIPBBP.BFNMHCFDELN) != DCNCKLOKFJM || LIGNEHLDCCF != KEPKGPJDHAP.FromUpdate)
		{
			(Dictionary<int, string>, Dictionary<int, string>) pLDNADKNAIA = NEEBPPIPBBP.LPPAJJGAGKC(DCNCKLOKFJM, LIGNEHLDCCF);
			GELNKHJMHLA(pLDNADKNAIA, LIGNEHLDCCF);
			GIHKAGKCKEL.IKGMFACKCPA(new JHBBJCFBLBE
			{
				FJLCJIEGCKC = GNGCBBDALLC.StateChange,
				BGHNGDJOPPC = KBCCFPEPHBO.MEKONCAOKFG(DCNCKLOKFJM),
				MLFAICGELIL = KBCCFPEPHBO.MEKONCAOKFG((int)LIGNEHLDCCF)
			});
		}
	}

	public bool EGGGHJBPPBC<TEnum1>(TEnum1 AGJGCDIDOIH) where TEnum1 : Enum
	{
		return BOPNCMBBFII?.GIHKAGKCKEL?.EFNIKCHMADF?.EGGGHJBPPBC(AGJGCDIDOIH.GetHashCode()) ?? false;
	}

	private void JLEIOIKHPIH(int DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
		MKKIKLFGCBK?.IGNGIOFDHNP(DCNCKLOKFJM, LIGNEHLDCCF);
		if (BOPNCMBBFII == null)
		{
			return;
		}
		if (!NEEBPPIPBBP.IDDOEJLJPML && BOPNCMBBFII.CFDOAINLGKB(DCNCKLOKFJM, out var DCNCKLOKFJM2))
		{
			DCNCKLOKFJM2.FAHBAIGEDHJ(BOPNCMBBFII, null);
		}
		BOPNCMBBFII?.GIHKAGKCKEL?.GCKMBLNNGPO.DJGIEFHKCNL((PLMCIBMJPLP stateChange, int _state, bool _isFromServer) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0006: Stack underflow*/)[/*Error near IL_0006: Stack underflow*/] = ((ushort[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/];
			/*Error near IL_0006: Invalid branch target*/;
		}, DCNCKLOKFJM, BOPNCMBBFII.GIHKAGKCKEL.EFNIKCHMADF.IJHAPBNHPNI);
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		MKKIKLFGCBK?.ECEHICEBJCD(ref BLBAOLKJKLI);
	}

	public bool DDHEDJIHBGM<TEnum1>(params TEnum1[] AGJGCDIDOIH) where TEnum1 : Enum
	{
		if (AGJGCDIDOIH == null)
		{
			return false;
		}
		if (BOPNCMBBFII == null || BOPNCMBBFII.GIHKAGKCKEL == null || BOPNCMBBFII.GIHKAGKCKEL.EFNIKCHMADF == null)
		{
			return false;
		}
		for (int i = 0; i < AGJGCDIDOIH.Length; i++)
		{
			TEnum1 val = AGJGCDIDOIH[i];
			if (BOPNCMBBFII.GIHKAGKCKEL.EFNIKCHMADF.EGGGHJBPPBC(val.GetHashCode()))
			{
				return true;
			}
		}
		return false;
	}

	private void CMGCBGMGINE(int DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
		MKKIKLFGCBK?.HGLMKPDCGPC(DCNCKLOKFJM, LIGNEHLDCCF);
		if (BOPNCMBBFII == null)
		{
			return;
		}
		if (!NEEBPPIPBBP.IDDOEJLJPML && BOPNCMBBFII.CFDOAINLGKB(DCNCKLOKFJM, out var DCNCKLOKFJM2))
		{
			DCNCKLOKFJM2.GDFIIIIBNKO(BOPNCMBBFII);
		}
		BOPNCMBBFII.GIHKAGKCKEL.GCKMBLNNGPO.DJGIEFHKCNL((PLMCIBMJPLP stateChange, int _state, bool _isFromServer) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0006: Stack underflow*/)[/*Error near IL_0006: Stack underflow*/] = ((short[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/];
			/*Error near IL_0006: Invalid branch target*/;
		}, DCNCKLOKFJM, BOPNCMBBFII.GIHKAGKCKEL.EFNIKCHMADF.IJHAPBNHPNI);
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		if (NEEBPPIPBBP.EAODIHKNKFP)
		{
			float aANEOANGHGB = ((LNMLCLDNBHK == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
			BOPNCMBBFII.Update(Time.deltaTime, aANEOANGHGB);
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.Visible && NEEBPPIPBBP.KCHDLOLPGKE && KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC) && BOPNCMBBFII.LNIBOOHEIAD != null && BOPNCMBBFII.LNIBOOHEIAD is HBGILDLLGDO hBGILDLLGDO)
		{
			hBGILDLLGDO.ALILBCKNEIJ();
		}
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		MKKIKLFGCBK?.ANNAMAKHFOD(ref BLBAOLKJKLI);
	}

	public bool PJBALPBOEOD<TEnum2>(TEnum2 AGJGCDIDOIH) where TEnum2 : Enum
	{
		return AGJGCDIDOIH.GetHashCode() == global::ADHEAPEAPHH<uint>.MEKONCAOKFG(NEEBPPIPBBP.BFNMHCFDELN);
	}

	private void GELNKHJMHLA((Dictionary<int, string> enterChange, Dictionary<int, string> LeaveChange) PLDNADKNAIA, KEPKGPJDHAP LIGNEHLDCCF)
	{
		if (BOPNCMBBFII == null)
		{
			return;
		}
		if (PLDNADKNAIA.LeaveChange != null)
		{
			foreach (KeyValuePair<int, string> item in PLDNADKNAIA.LeaveChange)
			{
				int key = item.Key;
				JLEIOIKHPIH(key, LIGNEHLDCCF);
			}
		}
		if (PLDNADKNAIA.enterChange != null)
		{
			foreach (KeyValuePair<int, string> item2 in PLDNADKNAIA.enterChange)
			{
				int key2 = item2.Key;
				CMGCBGMGINE(key2, LIGNEHLDCCF);
			}
		}
		PLFHHKNEOLC();
	}
}
