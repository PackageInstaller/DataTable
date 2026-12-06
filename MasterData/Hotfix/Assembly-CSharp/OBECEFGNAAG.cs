using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public abstract class OBECEFGNAAG : JGJBDCBPIIK
{
	protected Camera IGDNDKGPKKB;

	protected Transform LOECHPPJFDH;

	protected bool CLKIJEHIALP;

	protected bool EBBCNKJMMLK;

	protected bool GMCJLKGGHIN;

	protected Vector2 AIHMIHPAGJK;

	protected Vector2 BKKJOBAKPOL;

	public void MPOAKOBGLAA()
	{
		if (!GMCJLKGGHIN)
		{
			GMCJLKGGHIN = true;
			Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickPointerUp, AABKBDMJANA);
			Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickPointerDown, BODJKGJNCML);
			Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickChanged, BJBMHPDPNIE);
		}
	}

	public void BJBMHPDPNIE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((IBDMHNIPKOL)IHIJNGMLPPK.PGLIFEADPLM == IBDMHNIPKOL.Move)
		{
			BKKJOBAKPOL = (Vector2)IHIJNGMLPPK.NGKDJOAJPGD;
		}
		else if ((IBDMHNIPKOL)IHIJNGMLPPK.PGLIFEADPLM == IBDMHNIPKOL.Shoot)
		{
			AIHMIHPAGJK = (Vector2)IHIJNGMLPPK.NGKDJOAJPGD;
		}
	}

	public void BODJKGJNCML(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((IBDMHNIPKOL)IHIJNGMLPPK.PGLIFEADPLM == IBDMHNIPKOL.Move)
		{
			EBBCNKJMMLK = true;
		}
		else if ((IBDMHNIPKOL)IHIJNGMLPPK.PGLIFEADPLM == IBDMHNIPKOL.Shoot)
		{
			CLKIJEHIALP = true;
		}
	}

	public abstract Vector2 EBEFCAFCHKO();

	public void PHLHJPABECN()
	{
		if (GMCJLKGGHIN)
		{
			GMCJLKGGHIN = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickPointerUp, AABKBDMJANA);
			Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickPointerDown, BODJKGJNCML);
			Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickChanged, BJBMHPDPNIE);
		}
	}

	public abstract Vector2 COGAKODJFEK();

	public void AABKBDMJANA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((IBDMHNIPKOL)IHIJNGMLPPK.PGLIFEADPLM == IBDMHNIPKOL.Move)
		{
			EBBCNKJMMLK = false;
			BKKJOBAKPOL = Vector2.zero;
		}
		else if ((IBDMHNIPKOL)IHIJNGMLPPK.PGLIFEADPLM == IBDMHNIPKOL.Shoot)
		{
			CLKIJEHIALP = false;
		}
	}

	public virtual void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		Vector2 pEHFLCOLBON = COGAKODJFEK();
		Vector2 nFCIPBMPPDE = EBEFCAFCHKO();
		Singleton<LLDABKLNGOM>.Instance.GADAEMMGMDC(nFCIPBMPPDE, pEHFLCOLBON);
	}

	public OBECEFGNAAG(Camera NBKOHMKKJII, Transform ODFJOMAILPE)
	{
		IGDNDKGPKKB = NBKOHMKKJII;
		LOECHPPJFDH = ODFJOMAILPE;
		MPOAKOBGLAA();
	}

	public void ELOIOHGEOKB(Transform ODFJOMAILPE)
	{
		LOECHPPJFDH = ODFJOMAILPE;
	}
}
