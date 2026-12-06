using GF2.Data;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CMMLIPOHEPF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text GCLONJHBHCB;

	private Text GCOAFIOCDJL;

	private RectTransform NNLNKJELOHN;

	private RectTransform LBJAMBJGDIO;

	private ScrollListChild FAALMOIFKAC;

	private string HNFHDGIOPMF(double IMBDBDFDNLH)
	{
		IMBDBDFDNLH /= 10.0;
		IMBDBDFDNLH = math.floor(IMBDBDFDNLH * 10.0 + 0.5) / 10.0;
		return IMBDBDFDNLH.ToString("0.0") + "%";
	}

	public void HMDCFFBDPMH(DevelopProperty NKDPKJDDACC, double GACAPDGGFPB, double ODDJFLOFBKC, int JFDBEBMJNEE)
	{
		DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(NKDPKJDDACC.ToString());
		if (dOJMNCEFIOO != null)
		{
			DCLHIBHKHKB.text = dOJMNCEFIOO.JNBNDPLPCHO.EFBNCCHMFCE;
			if (dOJMNCEFIOO.PEHPKKFOKGN == 2)
			{
				GCLONJHBHCB.text = HNFHDGIOPMF(GACAPDGGFPB);
				GCOAFIOCDJL.text = HNFHDGIOPMF(ODDJFLOFBKC);
			}
			else
			{
				GCLONJHBHCB.text = GACAPDGGFPB.ToString("0.0");
				GCOAFIOCDJL.text = ODDJFLOFBKC.ToString("0.0");
			}
		}
	}

	public void NJBKCLNCDEE(DevelopProperty NKDPKJDDACC, int JGHFMFGANDP)
	{
		DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(NKDPKJDDACC.ToString());
		if (dOJMNCEFIOO != null)
		{
			if (dOJMNCEFIOO.PEHPKKFOKGN == 2)
			{
				ALECGJNLLNK.text = dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE + "+" + HNFHDGIOPMF(JGHFMFGANDP);
			}
			else
			{
				ALECGJNLLNK.text = dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE + "+" + JGHFMFGANDP;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCLONJHBHCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBefore");
		GCOAFIOCDJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow");
		NNLNKJELOHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NumRight");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB)
	{
		if (HBBIHLOGEDB)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
		IIOABMACGMK = null;
	}

	public void FCHGPGONDMM(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CMMLIPOHEPF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
