using System.Runtime.CompilerServices;
using GF.DarKov;
using UnityEngine;

public class ONLHGOEEJGA : LBDJCGMCLHL
{
	public string OIHEGFCFBPG;

	public BJDKAJNLCPA HNMAKIIFAMF;

	public DPAAPGDMIKK DPAAPGDMIKK;

	public string KGCABGMIPPL;

	public bool NFENKKHLBOM = true;

	public MBOJDGNMEIC CFHMCJADMKG;

	public bool IODODMBCHPI = true;

	public bool MECENKIFGMH;

	public string MEACDNGFDLE;

	public string AMCJJGEMPGE;

	public string FDKNLFLKCIM;

	[CompilerGenerated]
	private bool ODMLBDLEAAA__BackingField;

	public readonly global::GENBBHIBOKB<MBKAAMJMAKE> LOKAEJNPPEO = new global::GENBBHIBOKB<MBKAAMJMAKE>();

	public float GFDLNOHIOOF;

	public Vector3 JIBGLCCCIDA;

	private Vector3 CCDGHOMAGJO = Vector3.zero;

	private Vector3 PEJECABPEOF = Vector3.zero;

	public bool DCHECNHPBFK
	{
		[CompilerGenerated]
		get
		{
			return ODMLBDLEAAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODMLBDLEAAA__BackingField = value;
		}
	}

	public Vector3 IMLIPDGHFHP
	{
		get
		{
			if (CCDGHOMAGJO == Vector3.zero)
			{
				BJDKAJNLCPA hNMAKIIFAMF = HNMAKIIFAMF;
				CCDGHOMAGJO = ((hNMAKIIFAMF == null) ? ((Vector3?)null) : (hNMAKIIFAMF.JCKANLNOLGO?.BEEEBCFONMP.DABFGEAIMIC() / 1000f)) ?? Vector3.one;
			}
			return CCDGHOMAGJO;
		}
	}

	public Vector3 NNCEHEMCCAM
	{
		get
		{
			if (PEJECABPEOF == Vector3.zero)
			{
				BJDKAJNLCPA hNMAKIIFAMF = HNMAKIIFAMF;
				PEJECABPEOF = ((hNMAKIIFAMF == null) ? ((Vector3?)null) : (hNMAKIIFAMF.JCKANLNOLGO?.BEEEBCFONMP.DABFGEAIMIC() / 1000f)) ?? Vector3.one;
			}
			return PEJECABPEOF;
		}
	}

	public void DJGCOCPGBBE(BJDKAJNLCPA CBJNHMPKKCN)
	{
		HNMAKIIFAMF = CBJNHMPKKCN;
		CCDGHOMAGJO = Vector3.zero;
		PEJECABPEOF = Vector3.zero;
	}

	public void LPNKEIGIBCF()
	{
		LPNKEIGIBCF(0u);
	}

	public bool FHIFGJBKDJI(MBKAAMJMAKE PKLGAOKENDO)
	{
		return LOKAEJNPPEO.IJPBNGKKNBN(PKLGAOKENDO);
	}

	public void KPMHBENFBAN(Vector3 NLEPJEHDPIN)
	{
		CCDGHOMAGJO = NLEPJEHDPIN;
	}

	public override void NIJCKENBIHJ()
	{
		LOKAEJNPPEO.PIBEJPHFOJI();
		DCHECNHPBFK = false;
	}

	public bool EBJCFCICKLL()
	{
		if (HNMAKIIFAMF == null || CFHMCJADMKG == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(CFHMCJADMKG.KDILHCGDOAC()))
		{
			return false;
		}
		return true;
	}

	public bool MBOBHPNJIPA(MBKAAMJMAKE PKLGAOKENDO)
	{
		return !LOKAEJNPPEO.IJPBNGKKNBN(PKLGAOKENDO);
	}

	public override void GGMBBFPLMHH()
	{
	}

	public void LPNKEIGIBCF(uint KAADGAMFEPM)
	{
		LOKAEJNPPEO.PIBEJPHFOJI();
		DCHECNHPBFK = false;
		if (string.IsNullOrEmpty(FDKNLFLKCIM))
		{
			return;
		}
		DarkovEnemyBehaviourForbidConfig darkovEnemyBehaviourForbidConfig = PBBDCHLHEGL.EOOJPPCBNLE<DarkovEnemyBehaviourForbidConfig>(FDKNLFLKCIM);
		if (darkovEnemyBehaviourForbidConfig == null)
		{
			return;
		}
		DCHECNHPBFK = darkovEnemyBehaviourForbidConfig.DCHECNHPBFK(KAADGAMFEPM);
		if (darkovEnemyBehaviourForbidConfig.Forbids == null)
		{
			return;
		}
		foreach (MBKAAMJMAKE forbid in darkovEnemyBehaviourForbidConfig.Forbids)
		{
			if (forbid != MBKAAMJMAKE.None)
			{
				LOKAEJNPPEO.HHMAJHLPDKB(forbid);
			}
		}
	}
}
