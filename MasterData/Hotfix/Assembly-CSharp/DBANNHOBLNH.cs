using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBANNHOBLNH
{
	private Action LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JDHONFBEKIM;

	private RectTransform IGJNGMHMGDD;

	private RectTransform CCIMJAPFHCK;

	private RectTransform OBOEPKHJEBJ;

	private GFButton FFMKONOGMHJ;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		IGJNGMHMGDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LoveVow");
		CCIMJAPFHCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotLoveVow");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public DBANNHOBLNH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke();
		};
	}

	public void ILPPGLBPLAA(uint GLMHFKJLMDP)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(GLMHFKJLMDP);
		if (eOICOPLMKAL?.GNJKHHNHNDO != null)
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			IGJNGMHMGDD.KJKHOEOBEPE(eOICOPLMKAL.GNJKHHNHNDO.HJHIMCMNHJD);
			CCIMJAPFHCK.KJKHOEOBEPE(!eOICOPLMKAL.GNJKHHNHNDO.HJHIMCMNHJD);
			JDHONFBEKIM.text = eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP.ToString();
		}
		else
		{
			OBOEPKHJEBJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			IGJNGMHMGDD.KJKHOEOBEPE(JLDANEKNAAH: false);
			CCIMJAPFHCK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke();
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
