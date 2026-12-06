using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DFDGOHLMBAL
{
	public uint DLLNHEHNJLO;

	public PEMMOHFFODA JPCDKDEOKMG;

	public bool HGJCJACOFBD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text KKNPOEAFKNI;

	private GFButton FFMKONOGMHJ;

	private RectTransform HDNOCBKKKCH;

	private Image GCLAMIDCKEG;

	public void BFGDLCJNHGK()
	{
		int num = Singleton<MGBNOPPFPEK>.Instance.MJJLJMCAFIM(JPCDKDEOKMG.IHCHOJFOAAJ);
		int num2 = Singleton<MGBNOPPFPEK>.Instance.HEICNKGACBE(JPCDKDEOKMG.IHCHOJFOAAJ);
		ALECGJNLLNK.text = num.ToString();
		KKNPOEAFKNI.text = "/" + num2;
		HGJCJACOFBD = Singleton<MGBNOPPFPEK>.Instance.HHEMBAKAKHN(JPCDKDEOKMG.IHCHOJFOAAJ);
		HNPDKPBBNJF.BOCNBCKMHOI(HDNOCBKKKCH, HGJCJACOFBD);
	}

	public DFDGOHLMBAL(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Object.Instantiate(NMMILDIJDLE.GetComponent<ScrollListChild>().childItem.gameObject);
		CABFAEFNFJI(gameObject.transform);
		if (NMMILDIJDLE != null)
		{
			MHCKECCEIAH.AEADHDGMMFL(gameObject, NMMILDIJDLE.gameObject);
		}
	}

	public void PKBKGFGNFBL(PEMMOHFFODA DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			DLLNHEHNJLO = DMLAAAJAFLL.BJHIGAPDGBP;
			JPCDKDEOKMG = DMLAAAJAFLL;
			DCLHIBHKHKB.text = DMLAAAJAFLL.GNJJIDLEOAK.EFBNCCHMFCE;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JIKIBDEHGJJ(DMLAAAJAFLL.GPCAEFFCAME);
			BFGDLCJNHGK();
		}
	}

	public void GCOIBHGFMOC()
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
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KKNPOEAFKNI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TotalNum");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void CKJPJBLGFNC()
	{
		HGJCJACOFBD = Singleton<MGBNOPPFPEK>.Instance.HHEMBAKAKHN(JPCDKDEOKMG.IHCHOJFOAAJ);
	}

	public void APHONHMEMJG(bool JJBLGHEKMCD)
	{
		FFMKONOGMHJ.interactable = !JJBLGHEKMCD;
		int num = Singleton<MGBNOPPFPEK>.Instance.MJJLJMCAFIM(JPCDKDEOKMG.IHCHOJFOAAJ);
		int num2 = Singleton<MGBNOPPFPEK>.Instance.HEICNKGACBE(JPCDKDEOKMG.IHCHOJFOAAJ);
		ALECGJNLLNK.text = num.ToString();
		KKNPOEAFKNI.text = "/" + num2;
	}

	public Button BOGPGHEBCNM()
	{
		return FFMKONOGMHJ;
	}
}
