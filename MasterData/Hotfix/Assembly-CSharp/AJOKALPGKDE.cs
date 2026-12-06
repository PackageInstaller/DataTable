using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJOKALPGKDE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private RectTransform IJOMEACFEBG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		IJOMEACFEBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconWarn");
	}

	public AJOKALPGKDE(Transform NMMILDIJDLE, Transform LFKLGBPNKOF, Transform IIFNEBFEMAN = null)
	{
		if (null == IIFNEBFEMAN)
		{
			IIFNEBFEMAN = Object.Instantiate(LFKLGBPNKOF, NMMILDIJDLE, worldPositionStays: false);
		}
		CABFAEFNFJI(IIFNEBFEMAN);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void AONJLCPNJDK(uint DONIJOKCEHD)
	{
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		if (kNILHBPDLDO != null)
		{
			JLANDIPLNBF.text = kNILHBPDLDO.IOAPGLKFCIM;
		}
		IJOMEACFEBG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
