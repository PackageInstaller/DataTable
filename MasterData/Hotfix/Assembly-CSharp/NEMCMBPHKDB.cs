using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NEMCMBPHKDB
{
	public PLLDEKBIMMH DMLAAAJAFLL;

	public HCPMEFFIMNA HCPOADIFHII;

	[CompilerGenerated]
	private int DBPKDBLANHM__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image CKGMOEGALKN;

	private GFButton FFMKONOGMHJ;

	private RectTransform EAKMIDEBFMN;

	private Image GIIMGEDNKEP;

	private RectTransform NPLLJJNHHAA;

	private Text BCGOJBIAFFK;

	private Image EPIPGDOLPGC;

	private RectTransform BCCPCJLMDGP;

	private RectTransform IMMJFLDAPLO;

	private RectTransform OPMCAAFEACI;

	private Text INFDEOJJGED;

	private Text JCBLFGPKLKL;

	private RectTransform DHFBODKIKHC;

	public GFButton NIALENCKBPJ => FFMKONOGMHJ;

	public int FAFFJAMCEKH
	{
		[CompilerGenerated]
		get
		{
			return DBPKDBLANHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBPKDBLANHM__BackingField = value;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		GIIMGEDNKEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Quality");
		NPLLJJNHHAA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StepNum");
		BCGOJBIAFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StepNum");
		EPIPGDOLPGC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StepIcon");
		BCCPCJLMDGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lost");
		IMMJFLDAPLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Down");
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
		INFDEOJJGED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UpNum");
		JCBLFGPKLKL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DownNum");
		DHFBODKIKHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpForbid");
	}

	public NEMCMBPHKDB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (EAKMIDEBFMN != null)
		{
			EAKMIDEBFMN.gameObject.SetActive(GFDABLKFBKG);
		}
		if (FFMKONOGMHJ != null)
		{
			FFMKONOGMHJ.interactable = !GFDABLKFBKG;
		}
	}

	public void PKBKGFGNFBL(PLLDEKBIMMH DMLAAAJAFLL, MBEMPBFAGAM PNKNDMNEGDK, EGFPNOOBJKL ELBANEKBNJJ, JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.KEMIPLBBEKO GONBBCOBHHE)
	{
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		HCPOADIFHII = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(DMLAAAJAFLL.AIGDKNCFJMJ[0]);
		DCLHIBHKHKB.text = HCPOADIFHII.LOFOELMBDBM.EFBNCCHMFCE;
		FAFFJAMCEKH = 0;
		if (PNKNDMNEGDK.DLDPNDMADOL != 0)
		{
			FAFFJAMCEKH = Mathf.CeilToInt((float)(DMLAAAJAFLL.LJIKGLFJAPD * PNKNDMNEGDK.DLDPNDMADOL) / 100f);
		}
		BCCPCJLMDGP.gameObject.JMHGAPHAOEO(GONBBCOBHHE.APILFIADOAO.Contains(DMLAAAJAFLL.IHCHOJFOAAJ));
		if (Singleton<HNODGCDADKL>.Instance.PDEDIOGAIFD != null && Singleton<HNODGCDADKL>.Instance.PDEDIOGAIFD.PPDKBKHHELE != null)
		{
			foreach (KeyValuePair<int, int> item in Singleton<HNODGCDADKL>.Instance.PDEDIOGAIFD.PPDKBKHHELE.CJKKKKOHLEE)
			{
				if (item.Value == 0)
				{
					FAFFJAMCEKH = Mathf.CeilToInt((float)(FAFFJAMCEKH * item.Key) / 100f);
					continue;
				}
				int num = GONBBCOBHHE.AHAJGMLIJFK.IndexOf(DMLAAAJAFLL.IHCHOJFOAAJ);
				if (item.Value > num)
				{
					FAFFJAMCEKH = Mathf.CeilToInt((float)(FAFFJAMCEKH * item.Key) / 100f);
				}
			}
			foreach (KeyValuePair<int, int> item2 in Singleton<HNODGCDADKL>.Instance.PDEDIOGAIFD.PPDKBKHHELE.NEJBHKGJJJD)
			{
				if (item2.Value > GONBBCOBHHE.APILFIADOAO.Count && item2.Value > GONBBCOBHHE.APILFIADOAO.Count)
				{
					FAFFJAMCEKH = Mathf.CeilToInt((float)(FAFFJAMCEKH * item2.Key) / 100f);
				}
			}
		}
		FAFFJAMCEKH = ((FAFFJAMCEKH >= 0) ? FAFFJAMCEKH : 0);
		OPMCAAFEACI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		IMMJFLDAPLO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BCGOJBIAFFK.text = FAFFJAMCEKH.ToString();
		if (Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA < FAFFJAMCEKH)
		{
			BCGOJBIAFFK.color = new Color(215f / 255f, 84f / 255f, 84f / 255f);
		}
		else
		{
			BCGOJBIAFFK.color = new Color(1f, 1f, 1f);
		}
		CKGMOEGALKN.sprite = APCFNMEIDEM.IIJIOGDLGDF(HCPOADIFHII.HJANMMINPGN);
		EPIPGDOLPGC.sprite = APCFNMEIDEM.IIJIOGDLGDF(ELBANEKBNJJ.NPFDCMCMNDA);
		if (FAFFJAMCEKH > DMLAAAJAFLL.LJIKGLFJAPD)
		{
			int num2 = Mathf.CeilToInt((float)((FAFFJAMCEKH - DMLAAAJAFLL.LJIKGLFJAPD) / DMLAAAJAFLL.LJIKGLFJAPD) * 100f);
			INFDEOJJGED.text = $"+{num2}%";
			OPMCAAFEACI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else if (FAFFJAMCEKH < DMLAAAJAFLL.LJIKGLFJAPD)
		{
			int num3 = Mathf.CeilToInt((float)((DMLAAAJAFLL.LJIKGLFJAPD - FAFFJAMCEKH) / DMLAAAJAFLL.LJIKGLFJAPD) * 100f);
			JCBLFGPKLKL.text = $"-{num3}%";
			IMMJFLDAPLO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		bool flag = Singleton<HNODGCDADKL>.Instance.AGEHAEGLIKC(DMLAAAJAFLL.IHCHOJFOAAJ, out var _, HBIDGALKIGH: true);
		DHFBODKIKHC.KJKHOEOBEPE(!flag);
	}
}
