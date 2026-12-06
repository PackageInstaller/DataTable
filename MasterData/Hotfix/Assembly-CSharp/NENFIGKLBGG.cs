using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NENFIGKLBGG
{
	private uint BOLCECIMJBG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform CGBANOOPEDK;

	private RectTransform OLEPEEFLBDH;

	private GFButton BLEDMIPCNFN;

	public NENFIGKLBGG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BLEDMIPCNFN).onClick = (GameObject BPHHALPPCME) =>
		{
			if (BOLCECIMJBG != 0)
			{
				Singleton<ELCLECKEIGP>.Instance.APBCIGJPJPA(BOLCECIMJBG);
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(OLEPEEFLBDH).onClick = (GameObject o) =>
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(808036));
		};
		NEKENOLFAJM(INKLLJLDMCA: false);
	}

	public void NEKENOLFAJM(bool INKLLJLDMCA)
	{
		CGBANOOPEDK.KJKHOEOBEPE(!INKLLJLDMCA);
		OLEPEEFLBDH.KJKHOEOBEPE(INKLLJLDMCA);
	}

	public void PKBKGFGNFBL(uint KFAFBIIBHCC)
	{
		BOLCECIMJBG = KFAFBIIBHCC;
		CDNHHGOMKJE dataById = LKPKEOCIFAI.IMIGILKJJHB.GetDataById(KFAFBIIBHCC);
		Text aLECGJNLLNK = ALECGJNLLNK;
		JPKBLHJDOAI jPKBLHJDOAI = dataById?.BPCEINKGLMD;
		aLECGJNLLNK.text = ((jPKBLHJDOAI != null) ? JPKBLHJDOAI.MEKONCAOKFG(jPKBLHJDOAI) : "");
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject BPHHALPPCME)
	{
		if (BOLCECIMJBG != 0)
		{
			Singleton<ELCLECKEIGP>.Instance.APBCIGJPJPA(BOLCECIMJBG);
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CGBANOOPEDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnPlay");
		OLEPEEFLBDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnLock");
		BLEDMIPCNFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnPlay");
	}
}
