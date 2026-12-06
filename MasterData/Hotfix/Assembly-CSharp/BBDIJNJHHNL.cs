using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBDIJNJHHNL
{
	private IHCDJNCOPJI BPNEIOEJLPG = IHCDJNCOPJI.None;

	private uint HEHKKJEEAGM;

	private uint OACGGBPEEIH;

	private List<Transform> HILMHCGFBPC = new List<Transform>();

	private Transform AGDFMIPGEHJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LGIJLGKEHGO;

	private Image GCLAMIDCKEG;

	private Animator EOBHELMIIEL;

	private ScrollListChild NFOGLFEOGKJ;

	private Image EKGKGMEMMGK;

	private Image KIIALOMGHOM;

	private RectTransform MNPFLMBDKEK;

	public uint FFEKGHBPMJC => HEHKKJEEAGM;

	public void HANEFCHDJFJ()
	{
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		IHCDJNCOPJI iHCDJNCOPJI = mHJIIPMGNOD.ELJEGNEHKJD(HEHKKJEEAGM);
		if (BPNEIOEJLPG != iHCDJNCOPJI)
		{
			switch (iHCDJNCOPJI)
			{
			case IHCDJNCOPJI.Locked:
				EOBHELMIIEL.SetInteger("Switch", 0);
				break;
			case IHCDJNCOPJI.Unlocked:
				EOBHELMIIEL.SetInteger("Switch", 1);
				break;
			case IHCDJNCOPJI.CanEnable:
				EOBHELMIIEL.SetInteger("Switch", 2);
				break;
			case IHCDJNCOPJI.Enabled:
			case IHCDJNCOPJI.CanUpgrade:
				EOBHELMIIEL.SetInteger("Switch", (BPNEIOEJLPG == IHCDJNCOPJI.CanEnable) ? 3 : 4);
				break;
			}
			BPNEIOEJLPG = iHCDJNCOPJI;
		}
		AGDFMIPGEHJ.KJKHOEOBEPE(iHCDJNCOPJI == IHCDJNCOPJI.CanEnable || iHCDJNCOPJI == IHCDJNCOPJI.CanUpgrade);
		EOBHELMIIEL.SetBool("LightLoop", iHCDJNCOPJI == IHCDJNCOPJI.CanEnable || iHCDJNCOPJI == IHCDJNCOPJI.CanUpgrade || iHCDJNCOPJI == IHCDJNCOPJI.Unlocked);
		uint num = (mHJIIPMGNOD.IBGHGNDLIEE.TryGetValue(HEHKKJEEAGM, out var value) ? value : 0u);
		if (num > OACGGBPEEIH)
		{
			EOBHELMIIEL.SetTrigger("LvUp");
		}
		OACGGBPEEIH = num;
		for (uint num2 = 1u; num2 <= HILMHCGFBPC.Count; num2++)
		{
			HILMHCGFBPC.get_Item((int)(num2 - 1)).GetComponent<TextImgColorList>().JPMGGLICMPB((num2 > num) ? 1 : 0);
		}
		LGIJLGKEHGO.interactable = GCMBFNJBAPD.EHJKHBJPGFH != HEHKKJEEAGM;
	}

	public void LCOBBBDGKOL(uint EGKGCKCLHHJ)
	{
		HEHKKJEEAGM = EGKGCKCLHHJ;
		GGKCKLIDHPP gGKCKLIDHPP = Singleton<MHJIIPMGNOD>.Instance.HIDCCMBLHGM(EGKGCKCLHHJ, 1u);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/ES/Talent/" + gGKCKLIDHPP.AEBKKCMDGII);
		KIIALOMGHOM.sprite = GCLAMIDCKEG.sprite;
		EOHJCFAAIBG(EGKGCKCLHHJ);
		OACGGBPEEIH = (Singleton<MHJIIPMGNOD>.Instance.IBGHGNDLIEE.TryGetValue(EGKGCKCLHHJ, out var value) ? value : 0u);
		HANEFCHDJFJ();
	}

	public BBDIJNJHHNL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGDFMIPGEHJ = NFOGLFEOGKJ.GHHMGPGKEBD();
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			GCMBFNJBAPD gCMBFNJBAPD = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GCMBFNJBAPD>(LODPNJFOIBN.UIESOutsideTalentPanelV2);
			if (gCMBFNJBAPD != null)
			{
				gCMBFNJBAPD.LPIEOEAHMAG(HEHKKJEEAGM);
				if (gCMBFNJBAPD.JKBHJFJLNBG(IIOABMACGMK.position))
				{
					gCMBFNJBAPD.MPPHOPHJMEN(IIOABMACGMK);
				}
			}
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		NFOGLFEOGKJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RedPoint");
		EKGKGMEMMGK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Dot");
		KIIALOMGHOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconMask");
		MNPFLMBDKEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpList");
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
	{
		GCMBFNJBAPD gCMBFNJBAPD = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GCMBFNJBAPD>(LODPNJFOIBN.UIESOutsideTalentPanelV2);
		if (gCMBFNJBAPD != null)
		{
			gCMBFNJBAPD.LPIEOEAHMAG(HEHKKJEEAGM);
			if (gCMBFNJBAPD.JKBHJFJLNBG(IIOABMACGMK.position))
			{
				gCMBFNJBAPD.MPPHOPHJMEN(IIOABMACGMK);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void EOHJCFAAIBG(uint EGKGCKCLHHJ)
	{
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		uint num = mHJIIPMGNOD.MBEJHPOHMJI(EGKGCKCLHHJ);
		if (num == 1)
		{
			num = 0u;
		}
		uint num2 = (mHJIIPMGNOD.IBGHGNDLIEE.TryGetValue(EGKGCKCLHHJ, out var value) ? value : 0u);
		Transform transform = EKGKGMEMMGK.transform;
		transform.gameObject.SetActive(value: false);
		for (uint num3 = 1u; num3 <= num; num3++)
		{
			int num4 = (int)(num3 - 1);
			Transform transform2;
			if (num4 < HILMHCGFBPC.Count)
			{
				transform2 = HILMHCGFBPC.get_Item(num4);
			}
			else
			{
				transform2 = Object.Instantiate(transform, MNPFLMBDKEK);
				HILMHCGFBPC.Add(transform2);
			}
			transform2.gameObject.SetActive(value: true);
			transform2.GetComponent<TextImgColorList>().JPMGGLICMPB((num3 > num2) ? 1 : 0);
		}
		for (int i = (int)num; i < HILMHCGFBPC.Count; i++)
		{
			HILMHCGFBPC.get_Item(i).gameObject.SetActive(value: false);
		}
	}
}
