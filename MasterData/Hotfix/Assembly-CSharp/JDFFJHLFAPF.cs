using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDFFJHLFAPF
{
	private List<GameObject> MAIONADOPEH = new List<GameObject>();

	private List<MJHJCPICCOD> AOKBLENKION = new List<MJHJCPICCOD>();

	public KMLIAFHDACG DMLAAAJAFLL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private RectTransform MMCHBCCBLJP;

	private Button NMLEDDFACCG;

	private RectTransform GMJGMENDLDL;

	private RectTransform MDJMMBLOMJP;

	private RectTransform BNPPHGGBLOF;

	private RectTransform CNADEPEPMNC;

	private RectTransform JLBLDNOCPGP;

	private RectTransform GNMDEMAPHGN;

	private ScrollListChild FAALMOIFKAC;

	public Button PBPIIFHIJDK => NMLEDDFACCG;

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < AOKBLENKION.Count; i++)
		{
			AOKBLENKION.get_Item(i).MHEEICBDOEE();
		}
		AOKBLENKION.Clear();
		for (int j = 0; j < MAIONADOPEH.Count; j++)
		{
			Object.Destroy(MAIONADOPEH.get_Item(j));
		}
		MAIONADOPEH.Clear();
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	public void PKBKGFGNFBL(KMLIAFHDACG DMLAAAJAFLL)
	{
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		ACHMCPDFFNM.text = DMLAAAJAFLL.BFMLOLHOLPC.EFBNCCHMFCE;
		GNMDEMAPHGN.gameObject.SetActive(value: false);
		GMJGMENDLDL.gameObject.SetActive(value: false);
		for (int i = 0; i < DMLAAAJAFLL.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (AOKBLENKION.Count > i)
			{
				mJHJCPICCOD = AOKBLENKION.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				mJHJCPICCOD.HOODHEPCCMM.SetAsLastSibling();
				AOKBLENKION.Add(mJHJCPICCOD);
			}
			AOKBLENKION.get_Item(i).HOODHEPCCMM.gameObject.SetActive(value: true);
			mJHJCPICCOD.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(DMLAAAJAFLL.MJBEIBBKNIN.OMLJOLDNBOE[i]), (int)DMLAAAJAFLL.MJBEIBBKNIN.DNKINNAGKKE[i], 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
		if (AOKBLENKION.Count > DMLAAAJAFLL.MJBEIBBKNIN.OMLJOLDNBOE.Count)
		{
			for (int j = DMLAAAJAFLL.MJBEIBBKNIN.OMLJOLDNBOE.Count; j < DMLAAAJAFLL.MJBEIBBKNIN.OMLJOLDNBOE.Count; j++)
			{
				AOKBLENKION.get_Item(j).HOODHEPCCMM.gameObject.SetActive(value: false);
			}
		}
		MAIONADOPEH.get_Item(0).SetActive(DMLAAAJAFLL.MJBEIBBKNIN.OMLJOLDNBOE.Count < 2);
		MAIONADOPEH.get_Item(1).SetActive(DMLAAAJAFLL.MJBEIBBKNIN.OMLJOLDNBOE.Count < 1);
		uint jDHFDOCGBMJ = 42u;
		Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(jDHFDOCGBMJ, DMLAAAJAFLL.IHCHOJFOAAJ);
		int num = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(jDHFDOCGBMJ, DMLAAAJAFLL.IHCHOJFOAAJ);
		bool flag = num == 1;
		bool flag2 = num == 2;
		MMCHBCCBLJP.gameObject.SetActive(num == 0);
		if (flag)
		{
			GNMDEMAPHGN.gameObject.SetActive(value: true);
		}
		else if (flag2)
		{
			GMJGMENDLDL.gameObject.SetActive(value: true);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		MMCHBCCBLJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		BNPPHGGBLOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mScrollItem_Atom");
		CNADEPEPMNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyRewardSlot1");
		JLBLDNOCPGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmptyRewardSlot2");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public JDFFJHLFAPF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MAIONADOPEH.Add(BNPPHGGBLOF.GetChild(0).gameObject);
		MAIONADOPEH.Add(BNPPHGGBLOF.GetChild(1).gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
