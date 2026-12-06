public static class ACICDLHOIDK
{
	private static AIHDDAHOKDH FDLNLFMDEBB;

	private static uint DHFEMJCNGHH;

	public static uint IAHMBKEDGPN
	{
		get
		{
			uint num = ((FDLNLFMDEBB != null) ? FDLNLFMDEBB.IAHMBKEDGPN : 0u);
			if (num != 0)
			{
				DHFEMJCNGHH = num;
				return num;
			}
			return DHFEMJCNGHH;
		}
	}

	public static uint NMFNPIGLCCI
	{
		get
		{
			if (FDLNLFMDEBB == null)
			{
				return 0u;
			}
			return FDLNLFMDEBB.IAHMBKEDGPN;
		}
	}

	public static uint MPECJJEOJEI => FDLNLFMDEBB?.MPECJJEOJEI ?? 0;

	public static bool JPIOLBMADLL(out uint OHIEAEDCIGB)
	{
		OHIEAEDCIGB = 0u;
		if (FDLNLFMDEBB != null)
		{
			return FDLNLFMDEBB.JPIOLBMADLL(out OHIEAEDCIGB);
		}
		return false;
	}

	public static bool EOIDOHOJADJ(out uint OKCEHEAJJHK)
	{
		OKCEHEAJJHK = 0u;
		if (FDLNLFMDEBB != null)
		{
			return FDLNLFMDEBB.EOIDOHOJADJ(out OKCEHEAJJHK);
		}
		return false;
	}

	internal static bool EGABMEKMOIM(uint MAGNOBPIFHH, uint JONLMFICEPD, uint FNKFCANHCLA, bool DNFIMKOGBLP)
	{
		if (FDLNLFMDEBB != null)
		{
			return FDLNLFMDEBB.EGABMEKMOIM(MAGNOBPIFHH, JONLMFICEPD, FNKFCANHCLA, DNFIMKOGBLP);
		}
		return false;
	}

	public static uint DILHPBGPPMH(long JMFBHFILGKD, uint COJODHHOBAE)
	{
		if (JMFBHFILGKD <= 0 || COJODHHOBAE == 0)
		{
			return 0u;
		}
		ulong num = (ulong)(JMFBHFILGKD + COJODHHOBAE - 1) / (ulong)COJODHHOBAE;
		if (num <= uint.MaxValue)
		{
			return (uint)num;
		}
		return uint.MaxValue;
	}

	public static uint LDPHIOALKNJ(uint OHIEAEDCIGB)
	{
		return FDLNLFMDEBB?.LDPHIOALKNJ(OHIEAEDCIGB) ?? OHIEAEDCIGB;
	}

	public static uint IDLNIOJGKJA(long OPAAEPLMINM)
	{
		uint num = IAHMBKEDGPN;
		if (OPAAEPLMINM > 0 && num != 0)
		{
			return (uint)((ulong)OPAAEPLMINM / (ulong)num);
		}
		return 0u;
	}

	public static bool EENBCLNCBGL(out double OHIEAEDCIGB)
	{
		OHIEAEDCIGB = 0.0;
		if (FDLNLFMDEBB != null)
		{
			return FDLNLFMDEBB.EENBCLNCBGL(out OHIEAEDCIGB);
		}
		return false;
	}

	internal static void HLEKAOCMGDP()
	{
		FDLNLFMDEBB?.HLEKAOCMGDP();
	}

	public static uint DILHPBGPPMH(long JMFBHFILGKD)
	{
		return DILHPBGPPMH(JMFBHFILGKD, IAHMBKEDGPN);
	}

	public static uint CBMMNJHIOLH(uint FEJNILNCPEL, uint BHPNAHLMIHE)
	{
		if (!NKPPALFJDKH(FEJNILNCPEL, BHPNAHLMIHE))
		{
			return BHPNAHLMIHE - FEJNILNCPEL;
		}
		return 0u;
	}

	internal static void DNGOOEBKGBL(AIHDDAHOKDH FCCOCILHOGN)
	{
		FDLNLFMDEBB = FCCOCILHOGN;
	}

	internal static bool KAKLBLPMMNN(uint MAGNOBPIFHH, uint JONLMFICEPD, bool DNFIMKOGBLP)
	{
		if (FDLNLFMDEBB != null)
		{
			return FDLNLFMDEBB.KAKLBLPMMNN(MAGNOBPIFHH, JONLMFICEPD, DNFIMKOGBLP);
		}
		return false;
	}

	internal static bool PJDEKOAFLFD(uint MAGNOBPIFHH, uint FNKFCANHCLA, bool DNFIMKOGBLP)
	{
		if (FDLNLFMDEBB != null)
		{
			return FDLNLFMDEBB.PJDEKOAFLFD(MAGNOBPIFHH, FNKFCANHCLA, DNFIMKOGBLP);
		}
		return false;
	}

	public static void ENMHCAFNDJA()
	{
		FDLNLFMDEBB?.ENMHCAFNDJA();
	}

	public static bool NKPPALFJDKH(uint ECBCNGFNLMP, uint IEELGIJIDAL)
	{
		return !MGKENBOMABJ(ECBCNGFNLMP, IEELGIJIDAL);
	}

	public static void FIFLFDBBAJA(uint MAGNOBPIFHH)
	{
		FDLNLFMDEBB?.FIFLFDBBAJA(MAGNOBPIFHH);
	}

	public static bool MGKENBOMABJ(uint ECBCNGFNLMP, uint IEELGIJIDAL)
	{
		return (int)(ECBCNGFNLMP - IEELGIJIDAL) < 0;
	}
}
