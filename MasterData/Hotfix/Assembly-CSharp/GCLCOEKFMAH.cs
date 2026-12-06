using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCLCOEKFMAH
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	private Action LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private Image GCLAMIDCKEG;

	private RectTransform ABDALNLHEPI;

	private RectTransform ODDAPEMABAE;

	private Text ALECGJNLLNK;

	private ClickResponseComponent BBFNGCHBDKD;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public GCLCOEKFMAH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke();
		});
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BBFNGCHBDKD = EBPOFLJGDIC.GMBACJEEACH<ClickResponseComponent>("mClickResponseComponent_Cast");
	}

	public void EALLLAMAINK(bool JCKLKPMBLED)
	{
		ABDALNLHEPI.KJKHOEOBEPE(JCKLKPMBLED);
		ODDAPEMABAE.KJKHOEOBEPE(!JCKLKPMBLED);
		GCLAMIDCKEG.KJKHOEOBEPE(!JCKLKPMBLED);
		BHMBNPHKLKN.enabled = !JCKLKPMBLED;
		BBFNGCHBDKD.raycastTarget = !JCKLKPMBLED;
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke();
	}

	public void GFLBMHNJPDB(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, uint INBEPFFJIJG = 0u, Action JJKNCOLEFOO = null)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		bool flag = BJHIGAPDGBP == 0;
		LDPLGBPOENO lDPLGBPOENO = null;
		if (!flag)
		{
			lDPLGBPOENO = LKPKEOCIFAI.MHKIOEJMGMG.GetDataById(BJHIGAPDGBP);
			if (lDPLGBPOENO == null)
			{
				flag = true;
			}
		}
		EALLLAMAINK(flag);
		NKKEJDKGIKJ(GFDABLKFBKG: false);
		if (flag)
		{
			LCFOKDFLPPJ = null;
			return;
		}
		LCFOKDFLPPJ = JJKNCOLEFOO;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.BILHHAGEHAO(lDPLGBPOENO.IDCPLKBJNPM);
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
	}
}
