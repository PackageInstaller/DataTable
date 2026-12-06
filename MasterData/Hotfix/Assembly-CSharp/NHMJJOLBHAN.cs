using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class NHMJJOLBHAN : global::PHEDIINGBNG<MDLJFHGGMJE>
{
	private const string MKOAPFHOOAG = "ES/Main/ESMainQuestCompleteItem.prefab";

	private const string CGMNDJPOHCF = "ES/Main/ESMainWeaponQuestCompleteItem.prefab";

	private const float MBHOPDHCPBK = 2.9666667f;

	private POGHDPGDJLA AJEIKDPGGEK;

	private AJKNCHEJGEA FGBAIAFHDOK;

	private Action EIIAEDPEJIH;

	public override bool AFFJPPPMDLD
	{
		get
		{
			if (HKHNLOMKDMN != null)
			{
				return AJEIKDPGGEK != null;
			}
			return false;
		}
	}

	public override bool OFBIOILPPGM
	{
		get
		{
			if (AFFJPPPMDLD)
			{
				return FGBAIAFHDOK != null;
			}
			return false;
		}
	}

	public NHMJJOLBHAN(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	[CompilerGenerated]
	private void PBGDICAHDBG(object NAPOICNDPCB)
	{
		Action eIIAEDPEJIH = EIIAEDPEJIH;
		BNMIMODLHDJ();
		eIIAEDPEJIH?.Invoke();
	}

	private void LPGJJLFBFHO(string IPHKEPIABKB)
	{
		OGJIJAEAKOI = IPHKEPIABKB;
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		if (!(HKHNLOMKDMN == null))
		{
			HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform, worldPositionStays: false);
			NBDCJEFOPML = HKHNLOMKDMN.transform;
			AJEIKDPGGEK = new POGHDPGDJLA(NBDCJEFOPML, IPHKEPIABKB != "ES/Main/ESMainWeaponQuestCompleteItem.prefab");
			AJEIKDPGGEK.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public override bool FJCKNDEFDKB(MDLJFHGGMJE DMLAAAJAFLL)
	{
		if (!AFFJPPPMDLD || DMLAAAJAFLL == null || DMLAAAJAFLL.NHGJFHDBOKM == KLHLNPFLBCH.Weekly || DMLAAAJAFLL.NHGJFHDBOKM == KLHLNPFLBCH.HunterRating)
		{
			return false;
		}
		BNMIMODLHDJ();
		string text = ((DMLAAAJAFLL.NHGJFHDBOKM == KLHLNPFLBCH.FamousGun) ? "ES/Main/ESMainWeaponQuestCompleteItem.prefab" : "ES/Main/ESMainQuestCompleteItem.prefab");
		if (OGJIJAEAKOI != text)
		{
			MHEEICBDOEE();
			LPGJJLFBFHO(text);
			if (!AFFJPPPMDLD)
			{
				return false;
			}
		}
		EIIAEDPEJIH = DMLAAAJAFLL.LCJPHCHEHGO;
		AJEIKDPGGEK.PKBKGFGNFBL(DMLAAAJAFLL.PNFAMLODCCC, DMLAAAJAFLL.NHGJFHDBOKM);
		AJEIKDPGGEK.PADJHECFOCO();
		FGBAIAFHDOK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.9666667f, (object NAPOICNDPCB) =>
		{
			Action eIIAEDPEJIH = EIIAEDPEJIH;
			BNMIMODLHDJ();
			eIIAEDPEJIH?.Invoke();
		});
		return true;
	}

	public override void MHEEICBDOEE()
	{
		BNMIMODLHDJ();
		AJEIKDPGGEK?.MHEEICBDOEE();
		AJEIKDPGGEK = null;
		base.MHEEICBDOEE();
		HKHNLOMKDMN = null;
	}

	protected override void FAGHHFMMNLH()
	{
		LPGJJLFBFHO("ES/Main/ESMainQuestCompleteItem.prefab");
	}

	public override void BNMIMODLHDJ()
	{
		FGBAIAFHDOK?.OFCHJEBIIKP();
		FGBAIAFHDOK = null;
		EIIAEDPEJIH = null;
		if (HKHNLOMKDMN != null)
		{
			AJEIKDPGGEK?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}
}
