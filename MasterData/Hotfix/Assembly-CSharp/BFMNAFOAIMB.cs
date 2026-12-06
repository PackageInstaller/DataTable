using System;

internal sealed class BFMNAFOAIMB
{
	private struct APHCHNLBPKN
	{
		public GMFPCIJEOHH NBIIGLDBKCP;

		public bool HHFGPPMJLCJ;
	}

	private const string OBMPCABEPHF = "[VolumeTrigger]";

	private readonly APCAADKLEPJ CLGHABBPLBO = new APCAADKLEPJ();

	private readonly APHCHNLBPKN[] ACNOEINEABL = new APHCHNLBPKN[16];

	private int JPDIBEIBHJE;

	private bool LLKCIADJMJE;

	internal bool AMJFKEMGCPG => LLKCIADJMJE;

	private bool KGCAKNEOCGF(GMFPCIJEOHH BKAAJALFCPE, bool NJHOOKGFIDN)
	{
		if (JPDIBEIBHJE >= ACNOEINEABL.Length)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] listener pending op full: cap={0} target={1}", ACNOEINEABL.Length, APCAADKLEPJ.APFFCLMCJAH(BKAAJALFCPE));
			return false;
		}
		ACNOEINEABL[JPDIBEIBHJE].NBIIGLDBKCP = BKAAJALFCPE;
		ACNOEINEABL[JPDIBEIBHJE].HHFGPPMJLCJ = NJHOOKGFIDN;
		JPDIBEIBHJE++;
		return true;
	}

	internal bool LDLOOKIHCMO(GMFPCIJEOHH BKAAJALFCPE)
	{
		if (BKAAJALFCPE == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] add listener failed: handler=null");
			return false;
		}
		if (BKAAJALFCPE.Method != null && BKAAJALFCPE.Method.Name.IndexOf('<') >= 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] listener is lambda, remove will not match: target={0}", APCAADKLEPJ.APFFCLMCJAH(BKAAJALFCPE));
		}
		if (LLKCIADJMJE)
		{
			return KGCAKNEOCGF(BKAAJALFCPE, NJHOOKGFIDN: true);
		}
		return CLGHABBPLBO.LDLOOKIHCMO(BKAAJALFCPE);
	}

	internal void DPKIFEBIKEK()
	{
		LLKCIADJMJE = true;
	}

	private bool FEPEDAIIAGG(GMFPCIJEOHH BKAAJALFCPE)
	{
		for (int i = 0; i < JPDIBEIBHJE; i++)
		{
			if (!ACNOEINEABL[i].HHFGPPMJLCJ && ACNOEINEABL[i].NBIIGLDBKCP == BKAAJALFCPE)
			{
				return true;
			}
		}
		return false;
	}

	internal void NIJCKENBIHJ()
	{
		for (int i = 0; i < JPDIBEIBHJE; i++)
		{
			ACNOEINEABL[i].NBIIGLDBKCP = null;
		}
		JPDIBEIBHJE = 0;
		LLKCIADJMJE = false;
		CLGHABBPLBO.NIJCKENBIHJ();
	}

	internal bool BPHECINOEEH(GMFPCIJEOHH BKAAJALFCPE)
	{
		if (BKAAJALFCPE == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] remove listener failed: handler=null");
			return false;
		}
		if (LLKCIADJMJE)
		{
			return KGCAKNEOCGF(BKAAJALFCPE, NJHOOKGFIDN: false);
		}
		return CLGHABBPLBO.BPHECINOEEH(BKAAJALFCPE);
	}

	internal void CIHOBLAFLGL()
	{
		LLKCIADJMJE = false;
		for (int i = 0; i < JPDIBEIBHJE; i++)
		{
			if (ACNOEINEABL[i].HHFGPPMJLCJ)
			{
				CLGHABBPLBO.LDLOOKIHCMO(ACNOEINEABL[i].NBIIGLDBKCP);
			}
			else
			{
				CLGHABBPLBO.BPHECINOEEH(ACNOEINEABL[i].NBIIGLDBKCP);
			}
			ACNOEINEABL[i].NBIIGLDBKCP = null;
		}
		JPDIBEIBHJE = 0;
	}

	internal void HEKHPDNAFMB(in CFAJBBPKGDM KIEJJIILIIG)
	{
		if (HLPNBCJEGLJ.CJENJAHAGFD)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.VolumeTrigger);
		}
		int num = CLGHABBPLBO.PLOJGEPEHHL;
		for (int i = 0; i < num; i++)
		{
			GMFPCIJEOHH gMFPCIJEOHH = CLGHABBPLBO.GMBACJEEACH(i);
			if (gMFPCIJEOHH != null && (JPDIBEIBHJE <= 0 || !FEPEDAIIAGG(gMFPCIJEOHH)))
			{
				try
				{
					gMFPCIJEOHH(in KIEJJIILIIG);
				}
				catch (Exception kBPOAHCNKOE)
				{
					ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] handler throw: id={0} target={1} err={2}", KIEJJIILIIG.NKADKGAMLLJ, APCAADKLEPJ.APFFCLMCJAH(gMFPCIJEOHH), kBPOAHCNKOE);
				}
			}
		}
	}
}
