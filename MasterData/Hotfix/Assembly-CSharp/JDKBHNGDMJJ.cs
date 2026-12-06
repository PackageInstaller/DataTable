using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDKBHNGDMJJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private Image ELJFFHPDJJJ;

	private Image AKMOFPMJPGL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		ELJFFHPDJJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowMax");
		AKMOFPMJPGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Now");
	}

	public JDKBHNGDMJJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(NJEDNGHNLKB OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(OIAPNLFMIFI.LPPNHNIELOA);
		if (oIJFLKHENML == null)
		{
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OIAPNLFMIFI.LPPNHNIELOA);
		if (dataById != null && dataById.GFEEDLACBNG != 0)
		{
			CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(JFAHKNOBLNL.GHHMGPGKEBD());
			cBCGPNPIKAL.PKBKGFGNFBL(OIAPNLFMIFI.LPPNHNIELOA, 0u, CLAJAFLEIKJ: false, EOONOMEMGFM: false);
			cBCGPNPIKAL.FLKENGBFFPI(OIAPNLFMIFI);
			DCLHIBHKHKB.text = oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE;
			int num = OIAPNLFMIFI.JDCCMEEPBMJ();
			int num2 = OIAPNLFMIFI.JIJPHBCMPGO();
			int num3 = MHJIIPMGNOD.HOHLDNCCMCF(OIAPNLFMIFI);
			if (num3 == 0)
			{
				BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(2005058);
			}
			else
			{
				BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(2005013, $"<color=#d0432d>-{num3}</color>");
			}
			if (num == num2)
			{
				ELJFFHPDJJJ.fillAmount = 0f;
				AKMOFPMJPGL.fillAmount = (float)num2 / (float)dataById.GFEEDLACBNG;
			}
			else
			{
				ELJFFHPDJJJ.fillAmount = (float)num2 / (float)dataById.GFEEDLACBNG;
				AKMOFPMJPGL.fillAmount = (float)num / (float)dataById.GFEEDLACBNG;
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
