using System.Runtime.CompilerServices;
using CommonFrameWork;

public class DMLMJPMDEHP : global::PHEDIINGBNG<OGKANLBKDPP>
{
	private const string MKOAPFHOOAG = "ES/Main/ESMainQuestFailItem.prefab";

	private const float MBHOPDHCPBK = 3f;

	private EPHNCGHPGPJ AJEIKDPGGEK;

	private AJKNCHEJGEA FGBAIAFHDOK;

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

	public override void MHEEICBDOEE()
	{
		BNMIMODLHDJ();
		AJEIKDPGGEK?.MHEEICBDOEE();
		AJEIKDPGGEK = null;
		base.MHEEICBDOEE();
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "ES/Main/ESMainQuestFailItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		if (!(HKHNLOMKDMN == null))
		{
			HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform, worldPositionStays: false);
			NBDCJEFOPML = HKHNLOMKDMN.transform;
			AJEIKDPGGEK = new EPHNCGHPGPJ(NBDCJEFOPML);
			AJEIKDPGGEK.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public override bool FJCKNDEFDKB(OGKANLBKDPP DMLAAAJAFLL)
	{
		if (!AFFJPPPMDLD || DMLAAAJAFLL == null)
		{
			return false;
		}
		FGBAIAFHDOK?.OFCHJEBIIKP();
		AJEIKDPGGEK.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(80066), DMLAAAJAFLL.PNFAMLODCCC);
		AJEIKDPGGEK.PADJHECFOCO();
		FGBAIAFHDOK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object NAPOICNDPCB) =>
		{
			BNMIMODLHDJ();
		});
		return true;
	}

	[CompilerGenerated]
	private void DCNBGMFLNGK(object NAPOICNDPCB)
	{
		BNMIMODLHDJ();
	}

	public override void BNMIMODLHDJ()
	{
		FGBAIAFHDOK?.OFCHJEBIIKP();
		FGBAIAFHDOK = null;
		if (HKHNLOMKDMN != null)
		{
			AJEIKDPGGEK?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public DMLMJPMDEHP(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}
}
