using System;
using System.Collections.Generic;
using CommonFrameWork;

public static class FPPNJLAHMNC
{
	private static Dictionary<uint, Func<OOEDOMCFFAM, OPJOLOFPLIJ>> IKKKDDIOHBP = new Dictionary<uint, Func<OOEDOMCFFAM, OPJOLOFPLIJ>>
	{
		{ 1u, IELCDALNHPB },
		{ 2u, DPDDMIKCIIB },
		{ 3u, MIFMCGEBLEE },
		{ 4u, CFHBBCEEEMK },
		{ 6u, BOOEGNJDFLB },
		{ 7u, KBFHLGEOEBO },
		{ 8u, AHKOMJCFPCJ },
		{ 9u, AFGFHLAHDNO }
	};

	private static OPJOLOFPLIJ MIFMCGEBLEE(OOEDOMCFFAM OHOBGIGFMNL)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private static OPJOLOFPLIJ AFGFHLAHDNO(OOEDOMCFFAM OHOBGIGFMNL)
	{
		if (Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(OHOBGIGFMNL.ICEADEAOIJM) != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(OHOBGIGFMNL.ICEADEAOIJM);
			if (num < dataById.DNCKMICLJBI || num > dataById.IPCCHGPGMFC)
			{
				return OPJOLOFPLIJ.Purchase;
			}
			return OPJOLOFPLIJ.JumpTo;
		}
		return OPJOLOFPLIJ.UnlockTips;
	}

	private static OPJOLOFPLIJ DPDDMIKCIIB(OOEDOMCFFAM OHOBGIGFMNL)
	{
		/*Error: Invalid branch target*/;
	}

	private static OPJOLOFPLIJ AHKOMJCFPCJ(OOEDOMCFFAM OHOBGIGFMNL)
	{
		if (Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(OHOBGIGFMNL.ICEADEAOIJM) != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(OHOBGIGFMNL.ICEADEAOIJM);
			if (num < dataById.DNCKMICLJBI || num > dataById.IPCCHGPGMFC)
			{
				return OPJOLOFPLIJ.UnlockTips;
			}
			return OPJOLOFPLIJ.JumpTo;
		}
		return OPJOLOFPLIJ.UnlockTips;
	}

	private static OPJOLOFPLIJ KBFHLGEOEBO(OOEDOMCFFAM OHOBGIGFMNL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(OHOBGIGFMNL.ICEADEAOIJM);
		if (lDLDDKKCPLH != null)
		{
			if (lDLDDKKCPLH.KFLGEBPKECI() == GMALPIDMFKE.BargainActivity)
			{
				return OPJOLOFPLIJ.SkinBargainActivity;
			}
			if (lDLDDKKCPLH.PJCOINFBAFE)
			{
				return OPJOLOFPLIJ.JumpTo;
			}
			return OPJOLOFPLIJ.Purchase;
		}
		return OPJOLOFPLIJ.UnlockTips;
	}

	private static OPJOLOFPLIJ CFHBBCEEEMK(OOEDOMCFFAM OHOBGIGFMNL)
	{
		/*Error: Read out of bounds.*/;
	}

	private static OPJOLOFPLIJ IELCDALNHPB(OOEDOMCFFAM OHOBGIGFMNL)
	{
		return OPJOLOFPLIJ.DefaultUnlock;
	}

	private static OPJOLOFPLIJ BOOEGNJDFLB(OOEDOMCFFAM OHOBGIGFMNL)
	{
		if (Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(OHOBGIGFMNL.ICEADEAOIJM) != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(OHOBGIGFMNL.ICEADEAOIJM);
			if (num < dataById.DNCKMICLJBI || num > dataById.IPCCHGPGMFC)
			{
				return OPJOLOFPLIJ.Purchase;
			}
			return OPJOLOFPLIJ.UnlockTips;
		}
		return OPJOLOFPLIJ.UnlockTips;
	}

	public static OPJOLOFPLIJ DKHJPPIBPFM(OOEDOMCFFAM OHOBGIGFMNL)
	{
		if (IKKKDDIOHBP.TryGetValue(OHOBGIGFMNL.GCGALJKGBCI, out var value))
		{
			return value(OHOBGIGFMNL);
		}
		return OPJOLOFPLIJ.None;
	}
}
