using CommonFrameWork;
using DarkSpace;
using UnityEngine;

public class BPDHONFPFEO : ACLOOMKNCEL
{
	private LKLOCECGHBK JFBOPDPJMIN;

	private Material HDAEBOFMDEF;

	private MeshRenderer FNPKJPHMCAI;

	private DzMeshAlphaSet BMEPLEBJMCK;

	private Color FKDENLFMNHO;

	private Color NHDKOGHPFPM;

	private bool GFDABLKFBKG;

	public bool JMIBAFKJDJF;

	private float CCKHCDELPPB = 0.5f;

	public bool FEHHHBCLAGL(bool FJCKNDEFDKB, bool CBDICPDKFOP)
	{
		if (JMIBAFKJDJF == FJCKNDEFDKB)
		{
			return false;
		}
		FCHGPGONDMM(FJCKNDEFDKB, CBDICPDKFOP);
		return true;
	}

	public bool KBEGHLAJKGJ(bool BBIDFCCAKMM, bool CBDICPDKFOP = false)
	{
		if (GFDABLKFBKG == BBIDFCCAKMM)
		{
			return false;
		}
		NKKEJDKGIKJ(BBIDFCCAKMM);
		return true;
	}

	public void MMOFNLJHFOH()
	{
		//IL_0007: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0009: Stack underflow*/ >= 5.3259653E-05f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void COCCLEAJMNK()
	{
		CBBBACEDFIK();
		GFDABLKFBKG = false;
		JMIBAFKJDJF = false;
	}

	protected override void MHEEICBDOEE()
	{
		FNPKJPHMCAI = null;
		HDAEBOFMDEF = null;
		GFDABLKFBKG = false;
		JMIBAFKJDJF = false;
	}

	private void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		GFDABLKFBKG = BBIDFCCAKMM;
		if (HKIAHPPIIPP)
		{
			if (GFDABLKFBKG)
			{
				FNPKJPHMCAI.material.SetFloat("_BloomIntensity", 2f);
			}
			else
			{
				FNPKJPHMCAI.material.SetFloat("_BloomIntensity", 1f);
			}
		}
	}

	private void FCHGPGONDMM(bool FJCKNDEFDKB, bool CBDICPDKFOP)
	{
		JMIBAFKJDJF = FJCKNDEFDKB;
		if (!HKIAHPPIIPP)
		{
			return;
		}
		if ((null != BMEPLEBJMCK) & FJCKNDEFDKB)
		{
			if (CBDICPDKFOP)
			{
				BMEPLEBJMCK.APDDJBDOJNI(0f, 1f, CCKHCDELPPB);
			}
			else
			{
				BMEPLEBJMCK.Reset();
			}
		}
		FPNPPHIPMGF(FJCKNDEFDKB);
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		LLJMDMEOLKJ.transform.SetParent(DarkGameRoot.Ins.CoverRoot.transform);
		LLJMDMEOLKJ.transform.position = JFBOPDPJMIN.LPNFECJHPAN;
		LLJMDMEOLKJ.transform.rotation = JFBOPDPJMIN.ENLOJFHHJKE;
		string oICLNGFHCKK = "CoverEffect_FullCover_Safe_DZ";
		HDAEBOFMDEF = CKABOMNFOLJ.EOOJPPCBNLE<Material>(Singleton<JIHMNDGPNMF>.Instance.GCFKELOLGEJ(oICLNGFHCKK));
		FNPKJPHMCAI = BJELBPNBMGF.HFDJAMHIMAA<MeshRenderer>(LLJMDMEOLKJ.transform, "CoverImg");
		BMEPLEBJMCK = LLJMDMEOLKJ.GetComponentInChildren<DzMeshAlphaSet>();
		FNPKJPHMCAI.material = HDAEBOFMDEF;
		FNPKJPHMCAI.material.SetColor("_TintColor", new Color(FKDENLFMNHO.r, FKDENLFMNHO.g, FKDENLFMNHO.b, 0.8f));
		FCHGPGONDMM(JMIBAFKJDJF, JMIBAFKJDJF);
		NKKEJDKGIKJ(GFDABLKFBKG);
	}

	public BPDHONFPFEO(LKLOCECGHBK CLIKMHMGOEF)
	{
		JFBOPDPJMIN = CLIKMHMGOEF;
		BEDLNMOFOIA = "Assets/_UI/Combat/Effect/Cover/CoverEffect.prefab";
		ColorUtility.TryParseHtmlString("#4EC6F1", out FKDENLFMNHO);
		ColorUtility.TryParseHtmlString("#FF1700", out NHDKOGHPFPM);
	}
}
