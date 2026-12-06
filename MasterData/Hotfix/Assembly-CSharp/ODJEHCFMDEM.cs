using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODJEHCFMDEM
{
	[CompilerGenerated]
	private sealed class IEFEHOHMMHB
	{
		public Action callback;

		public IEFEHOHMMHB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void IONALCKIEOG(GameObject go)
		{
			callback?.Invoke();
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LBHEJMDLBEI;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private GFButton IBLKJPFNKJE;

	private RectTransform OMCDJIODJFH;

	private RectTransform FHPEOJADOGE;

	public ODJEHCFMDEM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IBLKJPFNKJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Select");
		OMCDJIODJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTagIce");
		FHPEOJADOGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTagFire");
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, Action JJKNCOLEFOO)
	{
		IEFEHOHMMHB CS_0024_003C_003E8__locals2 = new IEFEHOHMMHB();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		LBHEJMDLBEI.sprite = DLPLGNHPJKE.CPIBOGHCJNB(GLMHFKJLMDP);
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GLMHFKJLMDP);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		GAPBBEOBNKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool jLDANEKNAAH = Singleton<IKLGPGLPCHM>.Instance.NDHKIHFJDAJ(GLMHFKJLMDP, CNCMMPAFKON.Fire);
		FHPEOJADOGE.KJKHOEOBEPE(jLDANEKNAAH);
		bool jLDANEKNAAH2 = Singleton<IKLGPGLPCHM>.Instance.NDHKIHFJDAJ(GLMHFKJLMDP, CNCMMPAFKON.Ice);
		OMCDJIODJFH.KJKHOEOBEPE(jLDANEKNAAH2);
		ButtonEventTriggerListener.GMBACJEEACH(IBLKJPFNKJE).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}
}
