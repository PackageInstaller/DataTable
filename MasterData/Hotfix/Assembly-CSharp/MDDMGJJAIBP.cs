using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MDDMGJJAIBP
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EHCMNFFFKPK;

	private RectTransform JLBKLGJILPO;

	private Animator EOBHELMIIEL;

	private Image LBHEJMDLBEI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EHCMNFFFKPK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Option");
		JLBKLGJILPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Popular");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
	}

	public MDDMGJJAIBP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void JCPAMPBACBB(CFOGLNCPGHF DMLAAAJAFLL, OJDEJMLFBJN NDPOONIEMHK, int LMOJOLOLOCJ)
	{
		AGHHMENBCAK(NDPOONIEMHK.HDDDFMNPHDD.Count > LMOJOLOLOCJ);
		if (NDPOONIEMHK.HDDDFMNPHDD.Count <= LMOJOLOLOCJ)
		{
			return;
		}
		uint num = NDPOONIEMHK.HDDDFMNPHDD[LMOJOLOLOCJ];
		if (LMOJOLOLOCJ == 0)
		{
			EHCMNFFFKPK.text = NDPOONIEMHK.HKPNEIEPGOF.EFBNCCHMFCE;
		}
		if (LMOJOLOLOCJ == 1)
		{
			EHCMNFFFKPK.text = NDPOONIEMHK.EODNFGEALAM.EFBNCCHMFCE;
		}
		if (LMOJOLOLOCJ == 2)
		{
			EHCMNFFFKPK.text = NDPOONIEMHK.ENCPOGELHHH.EFBNCCHMFCE;
		}
		DMLAAAJAFLL.PNMKGBPCOEM.TryGetValue(num, out var value);
		bool jLDANEKNAAH = true;
		foreach (KeyValuePair<uint, ulong> item in DMLAAAJAFLL.PNMKGBPCOEM)
		{
			if (item.Value > value)
			{
				jLDANEKNAAH = false;
			}
		}
		JLBKLGJILPO.KJKHOEOBEPE(jLDANEKNAAH);
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		EOBHELMIIEL.SetBool("Sel", num == DMLAAAJAFLL.BNGMEMKFBKJ);
		string text = "";
		if (LMOJOLOLOCJ == 0)
		{
			text = NDPOONIEMHK.ABMLBCGGJEH;
		}
		if (LMOJOLOLOCJ == 1)
		{
			text = NDPOONIEMHK.EEJLBAIBKED;
		}
		if (LMOJOLOLOCJ == 2)
		{
			text = NDPOONIEMHK.ACBCOBMCLGE;
		}
		if (!string.IsNullOrEmpty(text))
		{
			uint gLMHFKJLMDP = uint.Parse(text.Split(':')[0]);
			LBHEJMDLBEI.sprite = APCFNMEIDEM.CDALNEDOMKA(gLMHFKJLMDP);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
