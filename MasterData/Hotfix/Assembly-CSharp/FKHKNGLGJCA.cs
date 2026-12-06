using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class FKHKNGLGJCA : MHENBDMLMAE
{
	public GEDOJPFMCMG CBIJMMCFJHF;

	private RectTransform EDCCLABFKIF;

	private RectTransform FGEEBCJFJGA;

	private PNKNHPBGGFG NHKIJGDPKLJ;

	private Vector3 JECMCMLEGAO;

	private BOJFGPGNBNC LHBEJACNLHF;

	private string JCDDCPNGHPF;

	private static readonly Vector3 EGDKGBFCICF = new Vector3(0f, 0.5f, 0f);

	public bool MPLEMOLEAPP = true;

	[CompilerGenerated]
	private bool HPEHKCOIHEH__BackingField = true;

	[CompilerGenerated]
	private HMAAGFEGPAC MLODAAHGHNG__BackingField;

	public GEDOJPFMCMG MEPGNAHLAMK => CBIJMMCFJHF;

	public bool APILLHCGNJF
	{
		[CompilerGenerated]
		get
		{
			return HPEHKCOIHEH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HPEHKCOIHEH__BackingField = value;
		}
	}

	public HMAAGFEGPAC IKADPDJLBIN
	{
		[CompilerGenerated]
		get
		{
			return MLODAAHGHNG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MLODAAHGHNG__BackingField = value;
		}
	}

	public virtual void DACBMJGCAPK()
	{
		if (IKADPDJLBIN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IKADPDJLBIN.EEICGDNBCHC.gameObject);
			IKADPDJLBIN = null;
		}
	}

	public void FPNPPHIPMGF(bool DIFGLDKONEM, bool GJNONNLBMBE = false)
	{
		IKADPDJLBIN.FPNPPHIPMGF(DIFGLDKONEM, GJNONNLBMBE);
	}

	public void PKCIKMMAODB(Camera NKAPEHMHMDB, bool PEFHFIHFKCH, Camera CHDILGJOOFN, Canvas HIGLIEHAPOC, bool GJNONNLBMBE = false)
	{
		if (IKADPDJLBIN == null)
		{
			return;
		}
		BOJFGPGNBNC lHBEJACNLHF = LHBEJACNLHF;
		if (lHBEJACNLHF != null)
		{
			APILLHCGNJF = lHBEJACNLHF.GENHMNKEKID;
			if (NHKIJGDPKLJ == null)
			{
				NHKIJGDPKLJ = lHBEJACNLHF.MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
			}
			if (NHKIJGDPKLJ != null && NHKIJGDPKLJ.MLLNNPOCEDM != null)
			{
				Vector3 vector = NHKIJGDPKLJ.OPADFCOKLIM + EGDKGBFCICF;
				IKADPDJLBIN.CGANCIBEJML(APILLHCGNJF);
				_ = NKAPEHMHMDB.transform;
				if ((PEFHFIHFKCH || (vector - JECMCMLEGAO).magnitude > 0.01f) | GJNONNLBMBE)
				{
					IKFEKJOELCN(vector, NKAPEHMHMDB, CHDILGJOOFN, HIGLIEHAPOC);
					JECMCMLEGAO = vector;
				}
				IKADPDJLBIN.FANJFGBMDJN(NKAPEHMHMDB, MPLEMOLEAPP);
			}
			else
			{
				IKADPDJLBIN.FPNPPHIPMGF(JMIBAFKJDJF: false, GJNONNLBMBE: false);
			}
		}
		else
		{
			IKADPDJLBIN.FPNPPHIPMGF(JMIBAFKJDJF: false, GJNONNLBMBE: false);
		}
	}

	protected void IKFEKJOELCN(Vector3 HIBJHKBGELE, Camera NKAPEHMHMDB, Camera CHDILGJOOFN, Canvas HIGLIEHAPOC)
	{
		if (FGEEBCJFJGA != null && CHDILGJOOFN != null && EDCCLABFKIF != null)
		{
			if (HIGLIEHAPOC != null)
			{
				HNPDKPBBNJF.FEKOJFEJNMA(CHDILGJOOFN, HIBJHKBGELE, HIGLIEHAPOC.transform as RectTransform, FGEEBCJFJGA, NKAPEHMHMDB);
			}
		}
		else if (NKAPEHMHMDB != null)
		{
			IKADPDJLBIN.EEICGDNBCHC.position = NKAPEHMHMDB.WorldToScreenPoint(HIBJHKBGELE);
		}
	}

	public void Clear()
	{
	}

	public void LPGHBBNLIFA(GEDOJPFMCMG IOJPEFJHEJM, HMAAGFEGPAC KPNJGDEJHMJ)
	{
		CBIJMMCFJHF = IOJPEFJHEJM;
		IKADPDJLBIN = KPNJGDEJHMJ;
		if (IOJPEFJHEJM.AEMIODFJKKJ is BOJFGPGNBNC)
		{
			LHBEJACNLHF = (BOJFGPGNBNC)IOJPEFJHEJM.AEMIODFJKKJ;
		}
		if (IKADPDJLBIN.EEICGDNBCHC.parent != null)
		{
			EDCCLABFKIF = IKADPDJLBIN.EEICGDNBCHC.parent.GetComponent<RectTransform>();
		}
		FGEEBCJFJGA = IKADPDJLBIN.EEICGDNBCHC.GetComponent<RectTransform>();
		if (IOJPEFJHEJM is HPHKNEEAIHA hPHKNEEAIHA)
		{
			IKADPDJLBIN.MHCBHMHCEJC(hPHKNEEAIHA.HHKDFLPHHAJ.IAELMNIGCLG);
		}
		IKADPDJLBIN.OINEFCMHPIM("EnemyName_" + CBIJMMCFJHF.HCDICJNFFIK + CBIJMMCFJHF.GPNEDNDNELJ);
	}
}
