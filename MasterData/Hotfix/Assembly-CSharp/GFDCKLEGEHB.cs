using CommonFrameWork;
using GF2.FixedMath;

public class GFDCKLEGEHB : LBLOGPKEDLI
{
	public enum LGGLAJMJCBP
	{
		Default,
		Wait1,
		Wait2,
		Wait3,
		Wait4,
		Complete
	}

	private uint PHKLNKJGBKE;

	public GGKKAGALENO MDOEPDEILIN;

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override void ABBBNCGFAON()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(877, this);
	}

	public override void GGHJDMHBNOE()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	public GFDCKLEGEHB(BDMBBEEBBJP CLIKMHMGOEF)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 53;
		/*Error near IL_0004: Unknown opcode: 0xEC*/;
	}

	private bool JFFKGPFNJJG()
	{
		return fix64.EMJMCILLGIE(fix64.MEKONCAOKFG(FPBFKNMHPJF.HJDOGMMOIGF.EDOBMDCJEDJ.JOMNHGCPBGE()), FPBFKNMHPJF.HJDOGMMOIGF.AMNPHCPLPPJ);
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		MDOEPDEILIN = GGKKAGALENO.MBJEKCKOAJM(JCHFKGHKDAF);
	}

	public override void GEBLNEFJAEG(int DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
		switch (DCNCKLOKFJM)
		{
		case 2:
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(877, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
			break;
		case 5:
			if (MAOHHLJACDI.AIPDJMCNPCP())
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(903436));
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(877, this);
			}
			break;
		}
	}

	public override void FKLDFEAANNH(uint INBEPFFJIJG)
	{
		PHKLNKJGBKE = INBEPFFJIJG;
	}

	public void PHAPEFLJIJM(AKJIOJFGFDE HEPMBFDHCHE)
	{
		if (PHKLNKJGBKE >= MDOEPDEILIN.EBIIFENCKDE)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903435));
			return;
		}
		if (!HEPMBFDHCHE.IBBMHJNHDDI.get_Item(0).GGGBDIJMKJM())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903434));
			return;
		}
		if (JFFKGPFNJJG())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903455));
			return;
		}
		JCFBEKBMEJI.MJPCBDEJIBN.MDLMBDMEMMI(MAOHHLJACDI.EJNJEKKMDMC, HEPMBFDHCHE.BPLLBFJMJIC, 1u, (int ret) =>
		{
			if (ret != -1000001)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903458));
			}
		});
	}
}
