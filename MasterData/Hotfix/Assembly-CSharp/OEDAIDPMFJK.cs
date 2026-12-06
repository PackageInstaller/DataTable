using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using Lobby.World.Interact;
using UnityEngine;

public class OEDAIDPMFJK : PNIJFNJEHDI
{
	private LobbyInteractController LBMHMAJPAPD;

	private IHHBMCADHEK IAEOKKONABM;

	private List<IHHBMCADHEK> JCJPJBMDGIM = new List<IHHBMCADHEK>();

	private List<DNHECEOMGGL> MNIHBILDIMG = new List<DNHECEOMGGL>();

	public IHHBMCADHEK AEAEJFGCDFP => IAEOKKONABM;

	public void ODKANPFPBCN(IHHBMCADHEK KLEKEKBHFIK)
	{
		if (JCJPJBMDGIM.Contains(KLEKEKBHFIK))
		{
			JCJPJBMDGIM.Remove(KLEKEKBHFIK);
		}
	}

	public void HMGAGKNIFFA(DNHECEOMGGL GEEIOAEFEIG)
	{
		if (!MNIHBILDIMG.Contains(GEEIOAEFEIG))
		{
			MNIHBILDIMG.Add(GEEIOAEFEIG);
		}
	}

	public LobbyInteractController MAHIJFAKIAC()
	{
		return LBMHMAJPAPD;
	}

	public override void HDHBPLBCFEH()
	{
		GameObject oCFPBMHKNFO = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PKHPMBECICJ();
		LBMHMAJPAPD = oCFPBMHKNFO.GGIKAPJFCNL<LobbyInteractController>();
		LBMHMAJPAPD.LPGHBBNLIFA();
		HMGAGKNIFFA(LBMHMAJPAPD);
	}

	public void BLPDIPMOJAA(IHHBMCADHEK KNCFMAMBNIP, bool LDAKAGLHNGM = true)
	{
		KNCFMAMBNIP.BLPDIPMOJAA();
		Singleton<FHBNACNALEO>.Instance.KKIPMOPKCPF();
		IAEOKKONABM = null;
		foreach (DNHECEOMGGL item in MNIHBILDIMG)
		{
			item.COPMNFEMLDG();
		}
		if (KNCFMAMBNIP is KODADNOCELN && LDAKAGLHNGM)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41309u, false);
		}
	}

	public void FAHMGCOBOCN(AGHCPJJAOJM JDCNJBCDKIP)
	{
		foreach (DNHECEOMGGL item in MNIHBILDIMG)
		{
			item.FAHMGCOBOCN();
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FPAHJNMANEB();
	}

	public void LPDKJNBGMBI(DNHECEOMGGL GEEIOAEFEIG)
	{
		if (MNIHBILDIMG.Contains(GEEIOAEFEIG))
		{
			MNIHBILDIMG.Remove(GEEIOAEFEIG);
		}
	}

	public void BILJJOLJNMK(KIFAHDCJPML JNDFOMBONDE)
	{
		foreach (DNHECEOMGGL item in MNIHBILDIMG)
		{
			item.BILJJOLJNMK(JNDFOMBONDE);
		}
	}

	public void MKOOGANJHHG(KIFAHDCJPML JNDFOMBONDE)
	{
		foreach (DNHECEOMGGL item in MNIHBILDIMG)
		{
			item.MKOOGANJHHG(JNDFOMBONDE);
		}
	}

	public void DHDENMAEPDJ(IHHBMCADHEK KNCFMAMBNIP)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ODNLJCLKNAI == HJFIHDFHLNM.MFGCJEJKJNM.Interacting)
		{
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HLDPJGJBNNC();
		IAEOKKONABM = KNCFMAMBNIP;
		Singleton<FHBNACNALEO>.Instance.EAAHKCLOMFM();
		KNCFMAMBNIP.DMHKKDLPIBK();
		foreach (DNHECEOMGGL item in MNIHBILDIMG)
		{
			item.COPMNFEMLDG();
		}
		if (KNCFMAMBNIP is KODADNOCELN kODADNOCELN)
		{
			_ = kODADNOCELN.JNDFOMBONDE.ENJFAHGNLKK;
			List<JJMMCMGCCEC> list = KNCFMAMBNIP.NLDHIFCKILC();
			if (list != null && list.Count > 0)
			{
				Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(kODADNOCELN.JNDFOMBONDE, (KLDJMLMACHB)list.get_Item(0).LPKHEECLCMA);
			}
		}
	}

	public void DHFGAIJLBJJ()
	{
		IAEOKKONABM = null;
	}

	public void MLPKLMJEDJL(IHHBMCADHEK KLEKEKBHFIK)
	{
		if (!JCJPJBMDGIM.Contains(KLEKEKBHFIK))
		{
			JCJPJBMDGIM.Add(KLEKEKBHFIK);
		}
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		LBMHMAJPAPD?.CAJFGHGDGID();
	}

	public void NOHOLNGGCOI(AGHCPJJAOJM JDCNJBCDKIP)
	{
		foreach (DNHECEOMGGL item in MNIHBILDIMG)
		{
			item.NOHOLNGGCOI(JDCNJBCDKIP);
		}
	}

	public void KMKOEOJNPEB()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CLJAJIFEIAH(NMBFAHLNFFF: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ResetLeaveState, null, null);
		foreach (DNHECEOMGGL item in MNIHBILDIMG)
		{
			item.FAHMGCOBOCN();
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FPAHJNMANEB();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC()?.MGOOLJEMBGG();
	}
}
