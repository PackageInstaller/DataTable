using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAOFGILBEPF : IOBHBNNDEEP
{
	public Action HCCCGKJEDEJ;

	public Action HGEJGKCEIFF;

	public Action<Vector2> IFCMNBEKGGF;

	public Action<bool> FGIJEBMGILK;

	private Vector2 DIKAGIHNDDI;

	private bool MOHLOEBEPNK;

	private readonly GFButton OOCJHDHMJIJ;

	private Image GCLAMIDCKEG;

	private RectTransform KOFCDPBAJLF;

	private Text DBGNAILJMBM;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform NPNAHJFCGMJ;

	private RectTransform IGBBDOHGEAO;

	public override string MOLMKCBPIAH => "Reload";

	public void OMACGNHBLON(bool BBIDFCCAKMM)
	{
		FGIJEBMGILK?.Invoke(BBIDFCCAKMM);
	}

	public void BGBLOJJIMBM(bool ECACABAAFDJ)
	{
		IGBBDOHGEAO.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void OKHHPCNMIAC()
	{
		HCCCGKJEDEJ?.Invoke();
	}

	public void CAKNNDEKJIL(bool JCKLKPMBLED)
	{
		GCLAMIDCKEG.KJKHOEOBEPE(!JCKLKPMBLED);
		KOFCDPBAJLF.KJKHOEOBEPE(!JCKLKPMBLED);
		OBOEPKHJEBJ.KJKHOEOBEPE(JCKLKPMBLED);
		NPNAHJFCGMJ.KJKHOEOBEPE(JCKLKPMBLED);
	}

	public void MGMEGBDKEPF()
	{
		MOHLOEBEPNK = false;
		HGEJGKCEIFF?.Invoke();
	}

	public void FFFOHIHDJDN(string MGGLMBMIOLE)
	{
		if (!(DBGNAILJMBM == null))
		{
			DBGNAILJMBM.text = MGGLMBMIOLE;
		}
	}

	public void JINJIGPGHJA(bool ECACABAAFDJ)
	{
		OOCJHDHMJIJ.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public override Type OCJLBJGBANC()
	{
		if (PLDDPIBLMPD.ABHPGHMLOBE)
		{
			return typeof(KPOEDAMPCFA);
		}
		if (APGOKLDHEBD())
		{
			return typeof(BABMOJINMKF);
		}
		return typeof(DLKDOBEDEFM);
	}

	public void LDPDJCPDIKK(Vector2 IGMLPMEPABC)
	{
		if (!MOHLOEBEPNK)
		{
			MOHLOEBEPNK = true;
			DIKAGIHNDDI = IGMLPMEPABC;
		}
		else
		{
			Vector2 vector = IGMLPMEPABC - DIKAGIHNDDI;
			DIKAGIHNDDI = IGMLPMEPABC;
			IFCMNBEKGGF?.Invoke(new Vector2(vector.x, 0f - vector.y));
		}
	}

	public void EEJDOIGGGLF()
	{
		PDOCNHDPILG.DDKFNNNCHPN(new KOFFBNHDFKM(new IDFCKGJCCBC
		{
			ENMNKBIPHDM = HOMJKCMHFCE.OEFJKLGKDEC(2003029)
		}));
	}

	public FAOFGILBEPF(GFButton ILBHDFODPJI)
	{
		OOCJHDHMJIJ = ILBHDFODPJI;
		LuaBindingNew component = ILBHDFODPJI.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Image>("mImg_Icon", out GCLAMIDCKEG);
		component.DEEGNNPPAOH<RectTransform>("mTrans_LVRoot", out KOFCDPBAJLF);
		component.DEEGNNPPAOH<Text>("mText_LV", out DBGNAILJMBM);
		component.DEEGNNPPAOH<RectTransform>("mTrans_None", out OBOEPKHJEBJ);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Sign", out NPNAHJFCGMJ);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Forbid", out IGBBDOHGEAO);
	}

	public override bool EHICIBDHHFP()
	{
		return true;
	}

	public override string[] IIPICIKGKGI()
	{
		checked
		{
			_ = (uint)/*Error: Stack underflow*/;
			/*Error near IL_0002: Unknown opcode: 0xE1*/;
		}
	}

	public void KDIKMKCDOBL(uint CCFNJIAIHMB)
	{
		NPNAHJFCGMJ.KJKHOEOBEPE(CCFNJIAIHMB == 0);
	}

	public bool APGOKLDHEBD()
	{
		return (DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.HPMHAMDGPII?.JMPFMEIHELG)?.HMJGALHBBFB("Throwing") ?? false;
	}
}
