using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class EDAIMMMNBCO : JEMOHMDKCNI
{
	public Transform[] PGAJNNAPOPE;

	public int BDLCPACMBJP = 5;

	public GunEffectSetting PIAJNPEDJKJ;

	private uint CHPBMFDFCOK;

	[CompilerGenerated]
	private DPAAPGDMIKK GGLDJBLHIIC__BackingField;

	[CompilerGenerated]
	private ReplaceableModel FHCIMEFFADL__BackingField;

	private NFGEJCIDBOK MBFHCHPLFMK;

	private GameObject CBKBKCNANHJ;

	public DPAAPGDMIKK DPAAPGDMIKK
	{
		[CompilerGenerated]
		get
		{
			return GGLDJBLHIIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGLDJBLHIIC__BackingField = value;
		}
	}

	public ReplaceableModel EHAGMICJKNO
	{
		[CompilerGenerated]
		get
		{
			return FHCIMEFFADL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHCIMEFFADL__BackingField = value;
		}
	}

	public void FDPJPCONLPM(uint FPCNONMLGJO)
	{
		PIAJNPEDJKJ = FNBPEMFDKOM.GGIKAPJFCNL<GunEffectSetting>();
		CHPBMFDFCOK = FPCNONMLGJO;
		PIAJNPEDJKJ.HDPIPHPJHBL(NMBFAHLNFFF: true, CHPBMFDFCOK);
	}

	public void BPCMGOPACGG()
	{
		EHAGMICJKNO = FNBPEMFDKOM.GetComponent<ReplaceableModel>();
		OCPKOJOMJJE.AABFLHBICFC(FNBPEMFDKOM, 0, DPAAPGDMIKK);
	}

	public void MOLKLIFPKMC(uint IAILEOGEMGE, Dictionary<uint, uint> HGOOMFOMHFE, int CLNHKOKMOEG = 0, ReplaceableModel.NCAMMDGGFNF KGNOMAOHIJI = ReplaceableModel.NCAMMDGGFNF.Fight, bool? PKADNNLDGKN = null)
	{
		if (HGOOMFOMHFE != null && HGOOMFOMHFE.Count != 0)
		{
			EHAGMICJKNO = FNBPEMFDKOM.GetComponent<ReplaceableModel>();
			DPAAPGDMIKK bLBAOLKJKLI = DPAAPGDMIKK.IJCJHOBGOLM(IAILEOGEMGE, HGOOMFOMHFE.HFIOGCOCBPK(IAILEOGEMGE), KGNOMAOHIJI);
			if (PKADNNLDGKN.HasValue)
			{
				bLBAOLKJKLI.PKADNNLDGKN = PKADNNLDGKN.Value;
			}
			OCPKOJOMJJE.AABFLHBICFC(FNBPEMFDKOM, CLNHKOKMOEG, bLBAOLKJKLI);
		}
	}

	protected override void HGNLOOCFFKE(Transform BBLMDLANAKJ)
	{
		base.HGNLOOCFFKE(BBLMDLANAKJ);
		PGAJNNAPOPE = new Transform[BDLCPACMBJP];
		for (int i = 0; i < BDLCPACMBJP; i++)
		{
			PGAJNNAPOPE[i] = ABNIHCPIOEC.OPEBDNBGOKO(CIENNEBFEHB.OIHEGFCFBPG, BBLMDLANAKJ.gameObject, ABNIHCPIOEC.MJHDGBMEOKK.Part_HitPoint, i);
		}
	}

	protected override DPAAPGDMIKK MNCGGLPHFII()
	{
		return DPAAPGDMIKK;
	}

	public void LNALFBKLEBA(bool DOPNDNCHIAB, NFGEJCIDBOK OKMDNHONMDM = NFGEJCIDBOK.Common)
	{
		if (!(PIAJNPEDJKJ == null))
		{
			if (!DOPNDNCHIAB)
			{
				MBFHCHPLFMK |= OKMDNHONMDM;
			}
			else
			{
				MBFHCHPLFMK &= ~OKMDNHONMDM;
			}
			bool lHAKAMMMCHM = MBFHCHPLFMK == NFGEJCIDBOK.None;
			PIAJNPEDJKJ.LNALFBKLEBA(lHAKAMMMCHM);
		}
	}

	public override void KGOMPKAFNJO()
	{
		base.KGOMPKAFNJO();
		if (KLFLCLAAAAC == KLFLCLAAAAC.eGun && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.MLOGJMAEHBN)
		{
			CBKBKCNANHJ = Singleton<JIHMNDGPNMF>.Instance.GBNCFEAHFNK();
			CBKBKCNANHJ.transform.SetParent(CGALHNDBCOK, worldPositionStays: false);
			CBKBKCNANHJ.transform.localPosition = Vector3.zero;
		}
	}

	protected override GameObject EHNKLLOKPBM(OHMJJOBIMHE KJLDMPIDMEC, KLFLCLAAAAC PAPJDGEPNMB)
	{
		GameObject gameObject = base.EHNKLLOKPBM(KJLDMPIDMEC, PAPJDGEPNMB);
		Animator component = gameObject.GetComponent<Animator>();
		CODPONIKPAG(component, KJLDMPIDMEC);
		PIAJNPEDJKJ = gameObject.GetComponent<GunEffectSetting>();
		MBFHCHPLFMK = NFGEJCIDBOK.None;
		return gameObject;
	}

	public void OFDCHKDHHIF(DPAAPGDMIKK JADDBLEJOEA)
	{
		DPAAPGDMIKK = JADDBLEJOEA;
	}

	public override void ACEIALCAGCA(float FFABEPFMOEI)
	{
		PPLFOJFOEFD.JENMMJFKBCO = FFABEPFMOEI;
	}

	public void JMDDNNJMOKK(int LKHDFPKNDDL)
	{
		if (EHAGMICJKNO != null)
		{
			ICAOELBHGKJ();
		}
	}

	public override void GCOIBHGFMOC(bool MNNGPDJEIKF = true)
	{
		base.GCOIBHGFMOC(MNNGPDJEIKF);
		if (EHAGMICJKNO != null)
		{
			EHAGMICJKNO.MPAKJOFPDHC();
			EHAGMICJKNO.GCOIBHGFMOC();
		}
		if (CBKBKCNANHJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CBKBKCNANHJ);
			CBKBKCNANHJ = null;
		}
	}

	public void HMFJFAGJNEL()
	{
		if (!CKNJAEIGGBO)
		{
			ICAOELBHGKJ();
			if (ONIDKPLJLLL != null && ONIDKPLJLLL.BGNKCEJAIIK != 0)
			{
				ONIDKPLJLLL.MIDBDJDJHBJ(0f, 0f, ONIDKPLJLLL.BGNKCEJAIIK, 0u, IEKENHGJGHD: true);
			}
		}
	}

	public void DHABGMCKAIB(bool LGNOPCPENII)
	{
		if (!(PIAJNPEDJKJ == null))
		{
			PIAJNPEDJKJ.HDPIPHPJHBL(LGNOPCPENII, CHPBMFDFCOK);
		}
	}

	public EDAIMMMNBCO(FOLIEOFGDCF AJCECMHHPDG)
		: base(AJCECMHHPDG)
	{
	}

	public override void ACCGEHLMDBC()
	{
		base.ACCGEHLMDBC();
		MBFHCHPLFMK = NFGEJCIDBOK.None;
		if (CBKBKCNANHJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CBKBKCNANHJ);
			CBKBKCNANHJ = null;
		}
	}
}
