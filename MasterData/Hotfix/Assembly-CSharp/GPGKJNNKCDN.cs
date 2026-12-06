using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPGKJNNKCDN
{
	public uint FPFOLIDNJCA;

	public Dictionary<IDAHHPMGNIM, float> JPCDKDEOKMG;

	private LGICEMKCLFD DODILFHKDFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text OIGMLNLLFPA;

	private Text HNJKNIDOJKG;

	private Text PKGCOPLOJHG;

	private Text MDBNFAOKBDB;

	private Text MMGEFFOJAFC;

	private Text NODNPLAHKGP;

	private ScrollListChild EFJLFCOFBCC;

	private SmoothMask LADJJFAADOI;

	private SmoothMask HGGOOGAJNEF;

	private SmoothMask HDCECMKIDLI;

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, Dictionary<IDAHHPMGNIM, float> DMLAAAJAFLL)
	{
		FPFOLIDNJCA = GLMHFKJLMDP;
		JPCDKDEOKMG = DMLAAAJAFLL;
		BEHPBOPBKPF();
		FNFAMMOPNCC();
		MIAOPIMOLGJ();
		GMAPGJJGBLN();
	}

	public GPGKJNNKCDN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OIGMLNLLFPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttackPercent");
		HNJKNIDOJKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttackNum");
		PKGCOPLOJHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DamagePercent");
		MDBNFAOKBDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DamageNum");
		MMGEFFOJAFC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HpPercent");
		NODNPLAHKGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HpNum");
		EFJLFCOFBCC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChrList");
		LADJJFAADOI = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_AttackBar");
		HGGOOGAJNEF = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_DamageBar");
		HDCECMKIDLI = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_HpBar");
	}

	private void GMAPGJJGBLN()
	{
		int num = Mathf.RoundToInt(JPCDKDEOKMG.get_Item(IDAHHPMGNIM.Heal));
		int num2 = DLPLGNHPJKE.INILLKBDFCP(IDAHHPMGNIM.Heal);
		float num3 = DLPLGNHPJKE.CKAJGNACIPA(FPFOLIDNJCA, IDAHHPMGNIM.Heal);
		NODNPLAHKGP.text = CPCHHGOFGPK.GBNNCEMEJID(num);
		if (num2 == 0)
		{
			MMGEFFOJAFC.text = "0%";
			HDCECMKIDLI.FillAmount = 0f;
		}
		else
		{
			MMGEFFOJAFC.text = $"{num3}%";
			HDCECMKIDLI.FillAmount = (float)num / (float)num2;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FNFAMMOPNCC()
	{
		int num = Mathf.RoundToInt(JPCDKDEOKMG.get_Item(IDAHHPMGNIM.Damage));
		int num2 = DLPLGNHPJKE.INILLKBDFCP(IDAHHPMGNIM.Damage);
		float num3 = DLPLGNHPJKE.CKAJGNACIPA(FPFOLIDNJCA, IDAHHPMGNIM.Damage);
		HNJKNIDOJKG.text = CPCHHGOFGPK.GBNNCEMEJID(num);
		if (num2 == 0)
		{
			OIGMLNLLFPA.text = "0%";
			LADJJFAADOI.FillAmount = 0f;
		}
		else
		{
			OIGMLNLLFPA.text = $"{num3}%";
			LADJJFAADOI.FillAmount = (float)num / (float)num2;
		}
	}

	private void MIAOPIMOLGJ()
	{
		int num = Mathf.RoundToInt(JPCDKDEOKMG.get_Item(IDAHHPMGNIM.TakeDamage));
		int num2 = DLPLGNHPJKE.INILLKBDFCP(IDAHHPMGNIM.TakeDamage);
		float num3 = DLPLGNHPJKE.CKAJGNACIPA(FPFOLIDNJCA, IDAHHPMGNIM.TakeDamage);
		MDBNFAOKBDB.text = CPCHHGOFGPK.GBNNCEMEJID(num);
		if (num2 == 0)
		{
			PKGCOPLOJHG.text = "0%";
			HGGOOGAJNEF.FillAmount = 0f;
		}
		else
		{
			PKGCOPLOJHG.text = $"{num3}%";
			HGGOOGAJNEF.FillAmount = (float)num / (float)num2;
		}
	}

	private void BEHPBOPBKPF()
	{
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(FPFOLIDNJCA);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		if (DODILFHKDFB == null)
		{
			DODILFHKDFB = new LGICEMKCLFD(EFJLFCOFBCC.GHHMGPGKEBD());
		}
		DODILFHKDFB.PKBKGFGNFBL(dataById);
	}
}
