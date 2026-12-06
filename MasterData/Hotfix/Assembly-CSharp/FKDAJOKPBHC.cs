using System;
using System.Collections.Generic;
using System.Reflection;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using MICASDK;

public class FKDAJOKPBHC : Singleton<FKDAJOKPBHC>
{
	private void DBALFBBCPMC(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	public void OPENIHFCBKD()
	{
		if (!LDLAKDAGEPP())
		{
			return;
		}
		try
		{
			MethodInfo method = typeof(PlatformLoginManager).GetMethod("SignInGooglePlayGameService", BindingFlags.Instance | BindingFlags.Public);
			if (!(method == null))
			{
				method.Invoke(Singlet<PlatformLoginManager>.Instance, null);
			}
		}
		catch (Exception)
		{
		}
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!LDLAKDAGEPP() || LKPKEOCIFAI.JFGJPNNAIGB == null)
		{
			return;
		}
		List<POHANAFGAHE> list = LKPKEOCIFAI.JFGJPNNAIGB.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			POHANAFGAHE pOHANAFGAHE = list.get_Item(i);
			if (pOHANAFGAHE != null)
			{
				string nADDIBDPKEK = pOHANAFGAHE.PODOJACIOPM;
				if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(pOHANAFGAHE.IHCHOJFOAAJ))
				{
					MFMIJELPBLI(nADDIBDPKEK);
				}
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(6000u, KEAAKOABPKC);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, DBALFBBCPMC);
	}

	public bool LDLAKDAGEPP()
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(NCKLJKNEGLD.NDMMJPJEKOO.GoogleAchievement) < 1)
		{
			return false;
		}
		if (KBEBLHEANKM.LHPJEEKKJCE() && !KBEBLHEANKM.BAJCCPMCAIN() && Singlet<PlatformLoginManager>.Instance.AccountAgent is MicaAndroidAccountAgent)
		{
			try
			{
				if (typeof(PlatformLoginManager).GetMethod("UnlockAchievement", BindingFlags.Instance | BindingFlags.Public) == null)
				{
					return false;
				}
				return true;
			}
			catch (Exception)
			{
			}
		}
		return false;
	}

	private void KEAAKOABPKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!LDLAKDAGEPP() || DKMPBDOFJNA == null || !(DKMPBDOFJNA.PGLIFEADPLM is uint) || !(DKMPBDOFJNA.NGKDJOAJPGD is uint) || LKPKEOCIFAI.JFGJPNNAIGB == null)
		{
			return;
		}
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		uint num2 = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num != 1)
		{
			return;
		}
		POHANAFGAHE dataById = LKPKEOCIFAI.JFGJPNNAIGB.GetDataById(num2, ignoreEmpty: true);
		if (dataById != null)
		{
			string nADDIBDPKEK = dataById.PODOJACIOPM;
			if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.IHCHOJFOAAJ))
			{
				MFMIJELPBLI(nADDIBDPKEK);
			}
		}
	}

	public void MFMIJELPBLI(string NADDIBDPKEK)
	{
		if (!LDLAKDAGEPP())
		{
			return;
		}
		try
		{
			MethodInfo method = typeof(PlatformLoginManager).GetMethod("UnlockAchievement", BindingFlags.Instance | BindingFlags.Public);
			if (!(method == null))
			{
				method.Invoke(Singlet<PlatformLoginManager>.Instance, new object[1] { NADDIBDPKEK.ToString() });
			}
		}
		catch (Exception)
		{
		}
	}

	public void BCFPBHNMAOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6000u, KEAAKOABPKC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, DBALFBBCPMC);
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((uint)DKMPBDOFJNA.PGLIFEADPLM != 10)
		{
			return;
		}
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		POHANAFGAHE dataById = LKPKEOCIFAI.JFGJPNNAIGB.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			string nADDIBDPKEK = dataById.PODOJACIOPM;
			if (Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.IHCHOJFOAAJ))
			{
				MFMIJELPBLI(nADDIBDPKEK);
			}
		}
	}
}
