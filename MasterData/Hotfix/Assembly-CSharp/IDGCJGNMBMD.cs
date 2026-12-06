using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDGCJGNMBMD
{
	private int GBFDGLCHEBG;

	private Action LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text PDBODOOLDOD;

	private RectTransform HDNOCBKKKCH;

	private Animator BDOHHLOOFPP;

	public void PKBKGFGNFBL(int JFDBEBMJNEE)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		OOBMAFNFHCM();
	}

	public void MKHOMKGKKHK(bool IDJOLHPECMD)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public void GHFBIPNAGJM(bool NGADOECMJMP)
	{
		BHMBNPHKLKN.interactable = NGADOECMJMP;
	}

	public IDGCJGNMBMD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BDOHHLOOFPP.keepAnimatorControllerStateOnDisable = true;
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject BPHHALPPCME) =>
		{
			if (FIEHEFLOKAA(out var CKHELPNANHC))
			{
				PDOCNHDPILG.DLPJCGHFIBL(CKHELPNANHC);
			}
			else
			{
				LCFOKDFLPPJ?.Invoke();
			}
		};
		MKHOMKGKKHK(IDJOLHPECMD: false);
		GHFBIPNAGJM(NGADOECMJMP: true);
	}

	public void OOBMAFNFHCM()
	{
		bool flag = FIEHEFLOKAA(out var _);
		ILNKJDLPCLL(flag);
		bool iDJOLHPECMD = false;
		uint num = Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK;
		if (!flag && num != 0)
		{
			if (GBFDGLCHEBG == 0)
			{
				foreach (ELCLECKEIGP.FMNHLNNEMIO item in Singleton<ELCLECKEIGP>.Instance.JJKGJFHCBOC())
				{
					if (item.BFNMHCFDELN == ELCLECKEIGP.KFIEOPFFIDK.Unlocked && !Singleton<ELCLECKEIGP>.Instance.JBGGMDCNIFB(item.BJHIGAPDGBP))
					{
						iDJOLHPECMD = true;
						break;
					}
				}
			}
			else
			{
				foreach (ELCLECKEIGP.DJHIIOKMHGH item2 in Singleton<ELCLECKEIGP>.Instance.JNBGFPPIGCD())
				{
					if (item2.BFNMHCFDELN == ELCLECKEIGP.KFIEOPFFIDK.Unlocked && !Singleton<ELCLECKEIGP>.Instance.LBPMEPMJCDC(item2.BJHIGAPDGBP))
					{
						iDJOLHPECMD = true;
						break;
					}
				}
			}
		}
		MKHOMKGKKHK(iDJOLHPECMD);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject BPHHALPPCME)
	{
		if (FIEHEFLOKAA(out var CKHELPNANHC))
		{
			PDOCNHDPILG.DLPJCGHFIBL(CKHELPNANHC);
		}
		else
		{
			LCFOKDFLPPJ?.Invoke();
		}
	}

	private bool FIEHEFLOKAA(out string CKHELPNANHC)
	{
		CKHELPNANHC = string.Empty;
		if (GBFDGLCHEBG == 1)
		{
			return !Singleton<ELCLECKEIGP>.Instance.MPANDBJCJAO(out CKHELPNANHC);
		}
		return false;
	}

	public void NACJGPJCCJF(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	public void ILNKJDLPCLL(bool INKLLJLDMCA)
	{
		BDOHHLOOFPP.SetBool("Bool", INKLLJLDMCA);
	}
}
