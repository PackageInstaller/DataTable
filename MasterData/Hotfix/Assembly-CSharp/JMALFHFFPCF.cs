using System;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;

public class JMALFHFFPCF : FMABEJIKOKB, KJKCOMAABEA
{
	public enum CIIHAIALEDD
	{
		None,
		FadeIn,
		Mask,
		FadeOut
	}

	private float NIIFDJDJMNP;

	private float GHPNFLGBKDD = 0.5f;

	private float MFCLEBPAKIJ = 1f;

	private float MKNABCFNJPM = 0.5f;

	private CIIHAIALEDD BFNJBIIGEFI;

	private MNHBLAKDCPN OAMEOIEEJOC = new MNHBLAKDCPN(3);

	private Action KBEGHMKLOHG;

	public override void Init()
	{
	}

	private void BNBBELHDDJH(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (BFNJBIIGEFI != CIIHAIALEDD.None)
		{
			NIIFDJDJMNP -= PHLIBECGKMO.AEGDKGKFIEC();
			EKPALGJNNIE();
			OFEIFPEDEIF();
			JFDGPGHLCKL();
		}
	}

	void KJKCOMAABEA.GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BNBBELHDDJH
		this.BNBBELHDDJH(PHLIBECGKMO, FFABEPFMOEI);
	}

	public JMALFHFFPCF(BDMBBEEBBJP LHNLBNABPBD)
		: base(LHNLBNABPBD)
	{
	}

	private void OFEIFPEDEIF()
	{
		if (BFNJBIIGEFI == CIIHAIALEDD.Mask && !(NIIFDJDJMNP > 0f))
		{
			BFNJBIIGEFI = CIIHAIALEDD.FadeOut;
			NIIFDJDJMNP = MKNABCFNJPM;
			DMAIBPDOCDD.LHPMBLEIAIJ.EGLEBKIEJDO();
			Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false, MKNABCFNJPM);
		}
	}

	private void JFDGPGHLCKL()
	{
		if (BFNJBIIGEFI == CIIHAIALEDD.FadeOut && !(NIIFDJDJMNP > 0f))
		{
			BFNJBIIGEFI = CIIHAIALEDD.None;
			Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.TeleportShowLoding);
			OAMEOIEEJOC.HOBJOPKIAIN(DMABCFMOFHP: true);
			if (KBEGHMKLOHG != null)
			{
				KBEGHMKLOHG();
				KBEGHMKLOHG = null;
			}
		}
	}

	private void EKPALGJNNIE()
	{
		if (BFNJBIIGEFI != CIIHAIALEDD.FadeIn || NIIFDJDJMNP > 0f)
		{
			return;
		}
		BFNJBIIGEFI = CIIHAIALEDD.Mask;
		NIIFDJDJMNP = MFCLEBPAKIJ;
		GIHKAGKCKEL.KFBECIBMOEF.GBNOEHEOHOI = false;
		if (GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Die))
		{
			return;
		}
		foreach (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF item in Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).FAOKMNEEOFH.NBHMNMMBONM())
		{
			if (item.LLODOHKONNJ.NHKPCEKHMKG != JNOIJGJBJJA.BIGMKLLGLOE())
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(item.LLODOHKONNJ.NHKPCEKHMKG);
			}
		}
	}

	public void Start(Action MPKADOCJKHE = null)
	{
		KBEGHMKLOHG = MPKADOCJKHE;
		GIHKAGKCKEL.KFBECIBMOEF.GBNOEHEOHOI = true;
		OAMEOIEEJOC.DKFGGMGIDHM(IHFBLBCKPEO.DzMainTipsDialog);
		OAMEOIEEJOC.DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		BFNJBIIGEFI = CIIHAIALEDD.FadeIn;
		NIIFDJDJMNP = GHPNFLGBKDD + 0.2f;
		Singleton<KOOODOBOGBA>.Instance.KHMPKLBOKIJ(GMAAODLDPNI: true, GHPNFLGBKDD);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.TeleportShowLoding);
	}

	public override void Destroy()
	{
		KBEGHMKLOHG = null;
	}
}
