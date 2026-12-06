using System;
using CommonFrameWork;
using Google.Protobuf;
using LogEngine;
using UnityEngine;

public class EAEKNAHJFJK<TMessageRes> where TMessageRes : class, IMessage
{
	public float LKICNMFCGLG = 5f;

	public float ALOOAHPEFHI = 5f;

	public float ADHHDBJPJII = 15f;

	private float EDLBKBHFFCK = -1f;

	private float DKGGDCINAHK = -1f;

	private float APCDGHOENEI;

	private bool CJENCKDGJAM;

	private bool HGECBLIBFPB;

	private bool GDHOEAJBLFD;

	private bool BJOCDONIKOC;

	private AJKNCHEJGEA DDJIOEELIKP;

	private AJKNCHEJGEA JODDKGLJMAM;

	private Func<bool> GLOJPKNAECB;

	private Func<bool> AIMJKGGCLPN;

	public bool GABIINNFGKN => BJOCDONIKOC;

	private void JHBDEENLANO()
	{
		DKGGDCINAHK = Time.realtimeSinceStartup;
		HGECBLIBFPB = false;
		CJENCKDGJAM = false;
		JODDKGLJMAM?.OFCHJEBIIKP();
		DDJIOEELIKP?.OFCHJEBIIKP();
		DDJIOEELIKP = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(ALOOAHPEFHI, CMHOFBFGILH);
	}

	public bool KHMLKCHJBDP()
	{
		return CJENCKDGJAM;
	}

	public bool NBPCNALIAKC()
	{
		if (HGECBLIBFPB && !BJOCDONIKOC && !CJENCKDGJAM)
		{
			return AHHPAILEFCC();
		}
		return false;
	}

	private void POLIFCJAHJO()
	{
		DDJIOEELIKP?.OFCHJEBIIKP();
		DDJIOEELIKP = null;
		JODDKGLJMAM?.OFCHJEBIIKP();
		JODDKGLJMAM = null;
	}

	public void PADJHECFOCO(bool BAPMBEOFPLN = true)
	{
		BJOCDONIKOC = false;
		if (BAPMBEOFPLN)
		{
			HGECBLIBFPB = false;
			CJENCKDGJAM = false;
		}
	}

	private void GLLHDKHAJOI(object IMBDBDFDNLH)
	{
		if (AHHPAILEFCC())
		{
			DOEGJIBLCOE.PLGDOJJPNPJ("心跳断网");
			CJENCKDGJAM = true;
		}
	}

	public void GJJIKFDBEEA(bool KOIOGLNOFPH = false)
	{
		try
		{
			if ((KOIOGLNOFPH || !(Time.unscaledTime - EDLBKBHFFCK <= LKICNMFCGLG)) && LNHFKDPACMK())
			{
				Func<bool> gLOJPKNAECB = GLOJPKNAECB;
				if (gLOJPKNAECB != null && gLOJPKNAECB())
				{
					EDLBKBHFFCK = Time.unscaledTime;
				}
				AJNNPCAKFBD();
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	private bool LNHFKDPACMK()
	{
		if (CJENCKDGJAM)
		{
			return false;
		}
		if (BJOCDONIKOC)
		{
			return false;
		}
		return AHHPAILEFCC();
	}

	public void FANBMNGPLKC()
	{
		BJOCDONIKOC = true;
		POLIFCJAHJO();
	}

	private void CMHOFBFGILH(object IMBDBDFDNLH)
	{
		if (AHHPAILEFCC())
		{
			POLIFCJAHJO();
			HGECBLIBFPB = true;
			DOEGJIBLCOE.PLGDOJJPNPJ("心跳超时");
			JODDKGLJMAM = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(ADHHDBJPJII, GLLHDKHAJOI);
		}
	}

	public void ANCPEMKMHNA(TMessageRes GHKBODMCNCP)
	{
		if (GHKBODMCNCP == null)
		{
			CMHOFBFGILH(null);
			return;
		}
		POLIFCJAHJO();
		if (!(0f >= ALOOAHPEFHI))
		{
			JHBDEENLANO();
			DOEGJIBLCOE.PLGDOJJPNPJ("从服务器 接收心跳");
		}
	}

	private bool AHHPAILEFCC()
	{
		if (AIMJKGGCLPN == null)
		{
			return true;
		}
		return AIMJKGGCLPN();
	}

	public void CDMLGPHDLGG(Func<bool> JMGENMJJNMC)
	{
		GLOJPKNAECB = JMGENMJJNMC;
	}

	public bool BJPOINCHHIL()
	{
		if (CJENCKDGJAM)
		{
			return !BJOCDONIKOC;
		}
		return false;
	}

	public void PCHDMFHOALF(Func<bool> ELENMLNPJCP)
	{
		GLOJPKNAECB = null;
	}

	public void HPNADAFMNJF(Func<bool> ELENMLNPJCP)
	{
		AIMJKGGCLPN = ELENMLNPJCP;
	}

	private void AJNNPCAKFBD()
	{
		if ((DDJIOEELIKP == null || DDJIOEELIKP.LLLONELJNAG) && LNHFKDPACMK())
		{
			DDJIOEELIKP?.OFCHJEBIIKP();
			DDJIOEELIKP = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(ALOOAHPEFHI + 20f, CMHOFBFGILH);
		}
	}
}
