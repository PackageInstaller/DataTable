using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;

public class FAKINPMEMMO : KODADNOCELN
{
	private bool CEKAFPAFLKP;

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<uint> list = BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE);
		if (list.Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		int num = ((!Singleton<ELCLECKEIGP>.Instance.HNAFFGBDBGK) ? 1 : 0);
		string gKLHMFMBJBG = "";
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(605L);
		if (dataById != null)
		{
			gKLHMFMBJBG = JPKBLHJDOAI.MEKONCAOKFG(dataById.NCOPNCBIPHH) + $" {num}/1";
		}
		if (list.IndexOf(903u) > -1)
		{
			return new List<JJMMCMGCCEC>
			{
				new JJMMCMGCCEC(this, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
				}, 903u)
			};
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, PJGMCHGLMAD, 605u, gKLHMFMBJBG)
		};
	}

	public FAKINPMEMMO()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ~/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 52 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void PJGMCHGLMAD()
	{
		if (CEKAFPAFLKP)
		{
			return;
		}
		CEKAFPAFLKP = true;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: true);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP((int BPHHALPPCME) =>
			{
				CEKAFPAFLKP = false;
				GKKOCPAFCKM.INIOCEJEDFD lCHDHKPOFMB = new GKKOCPAFCKM.INIOCEJEDFD
				{
					MLLNOBKOFHD = false
				};
				Singleton<ELCLECKEIGP>.Instance.NLFLJONIMII = JNDFOMBONDE;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40044, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: false);
			});
		});
	}

	[CompilerGenerated]
	private void MPIJAJONLIL()
	{
		Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP((int BPHHALPPCME) =>
		{
			CEKAFPAFLKP = false;
			GKKOCPAFCKM.INIOCEJEDFD lCHDHKPOFMB = new GKKOCPAFCKM.INIOCEJEDFD
			{
				MLLNOBKOFHD = false
			};
			Singleton<ELCLECKEIGP>.Instance.NLFLJONIMII = JNDFOMBONDE;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40044, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: false);
		});
	}

	[CompilerGenerated]
	private void BBLLFDBGIAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTutorialInter, this, null);
	}

	[CompilerGenerated]
	private void HCGDGJMLFPD(int BPHHALPPCME)
	{
		CEKAFPAFLKP = false;
		GKKOCPAFCKM.INIOCEJEDFD lCHDHKPOFMB = new GKKOCPAFCKM.INIOCEJEDFD
		{
			MLLNOBKOFHD = false
		};
		Singleton<ELCLECKEIGP>.Instance.NLFLJONIMII = JNDFOMBONDE;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40044, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: false);
	}
}
