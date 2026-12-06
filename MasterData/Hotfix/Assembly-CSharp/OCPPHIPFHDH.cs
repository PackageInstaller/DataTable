using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCPPHIPFHDH
{
	private JEPANPMDMCK OIAPNLFMIFI;

	private uint FPFOLIDNJCA;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PKEPNPFENMG;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private GFButton OJEJPILBBFA;

	private RectTransform BLDJJFDKDJN;

	public void MHEEICBDOEE()
	{
		OIAPNLFMIFI?.MHEEICBDOEE();
		FHFFPEKHGMJ();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		OJEJPILBBFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DispatchRecommendItem");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
	}

	private void NEKNJFDNGGJ(uint JDIOPLGDMBD)
	{
		MNNHBKHCNLN dataById = LKPKEOCIFAI.JCEDOBBPLIN.GetDataById(JDIOPLGDMBD);
		JLANDIPLNBF.text = ((dataById != null) ? dataById.CBAFKGNGINN.EFBNCCHMFCE : string.Empty);
	}

	public OCPPHIPFHDH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1854u, KJDJKDHFLLI);
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, uint JDIOPLGDMBD)
	{
		FPFOLIDNJCA = GLMHFKJLMDP;
		ILPPGLBPLAA(GLMHFKJLMDP);
		NEKNJFDNGGJ(JDIOPLGDMBD);
		PEFEECLIDJG();
		OJEJPILBBFA.enabled = false;
	}

	private void KJDJKDHFLLI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool active = ((List<uint>)DKMPBDOFJNA.NGKDJOAJPGD).Contains(FPFOLIDNJCA);
		BLDJJFDKDJN.gameObject.SetActive(active);
	}

	private void ILPPGLBPLAA(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		Transform iIHMKDNGOAA = PKEPNPFENMG.GHHMGPGKEBD();
		OIAPNLFMIFI = new JEPANPMDMCK(iIHMKDNGOAA);
		OIAPNLFMIFI.PKBKGFGNFBL(dataById);
		OIAPNLFMIFI.COGMGLANOMN(IDJOLHPECMD: false);
		OIAPNLFMIFI.GAMHCHLKMLK(IDJOLHPECMD: false);
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
	}

	private void FHFFPEKHGMJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1854u, KJDJKDHFLLI);
	}
}
