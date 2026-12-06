using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEDNOHPGLMO
{
	[CompilerGenerated]
	private sealed class IDMHNKAIJOH
	{
		public CEDNOHPGLMO _003C_003E4__this;

		public LDLDDKKCPLH data;

		public FPMEMJGMAJF _003C_003E9__1;

		public IDMHNKAIJOH()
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

		internal void AHJGIHDPLNG(int errorCode)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 532)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				_003C_003E4__this.OOBMAFNFHCM();
			}
		}

		internal void IONALCKIEOG(GameObject go)
		{
			if (_003C_003E4__this.LIBJHDKCLGM.LCHJEDDDPLP == 0)
			{
				Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(data.IHCHOJFOAAJ, (int errorCode) =>
				{
					KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
					if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 532)
					{
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						_003C_003E4__this.OOBMAFNFHCM();
					}
				});
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
			}
		}
	}

	private LDLDDKKCPLH JPCDKDEOKMG;

	private KHLHEMECDPM LIBJHDKCLGM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text DCLHIBHKHKB;

	private Image GBPKIOJKBPO;

	private Text EHJJHDDOCPM;

	private RectTransform EGGJMPNKFKB;

	private RectTransform PAJBPDNKPLL;

	private Text ALECGJNLLNK;

	private RectTransform MJDLCEHFFEP;

	private RectTransform FGHGENDFLMK;

	public void JBPKCCPHNCO(LDLDDKKCPLH DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			IIOABMACGMK.gameObject.SetActive(value: false);
			return;
		}
		IIOABMACGMK.gameObject.SetActive(value: true);
		JPCDKDEOKMG = DMLAAAJAFLL;
		LIBJHDKCLGM = DMLAAAJAFLL.NDNLKANMBJF();
		if (LIBJHDKCLGM.LCHJEDDDPLP == 0)
		{
			EHJJHDDOCPM.text = DMLAAAJAFLL.NPAELKKBLIA();
		}
		else
		{
			EHJJHDDOCPM.text = DMLAAAJAFLL.LJIKGLFJAPD.ToString();
		}
		BHMBNPHKLKN.interactable = false;
		DCLHIBHKHKB.text = LIBJHDKCLGM.LOFOELMBDBM.EFBNCCHMFCE;
		GBPKIOJKBPO.sprite = APCFNMEIDEM.DGNEOIEKCHD(LIBJHDKCLGM.HJANMMINPGN);
		OOBMAFNFHCM();
	}

	public void PKBKGFGNFBL(LDLDDKKCPLH DMLAAAJAFLL)
	{
		IDMHNKAIJOH CS_0024_003C_003E8__locals6 = new IDMHNKAIJOH();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.data = DMLAAAJAFLL;
		JBPKCCPHNCO(CS_0024_003C_003E8__locals6.data);
		BHMBNPHKLKN.interactable = true;
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals6._003C_003E4__this.LIBJHDKCLGM.LCHJEDDDPLP == 0)
			{
				Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(CS_0024_003C_003E8__locals6.data.IHCHOJFOAAJ, (int errorCode) =>
				{
					KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
					if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 532)
					{
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						CS_0024_003C_003E8__locals6._003C_003E4__this.OOBMAFNFHCM();
					}
				});
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
			}
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OOBMAFNFHCM()
	{
		FGHGENDFLMK.gameObject.SetActive(value: false);
		if (JPCDKDEOKMG.JFJCAGEAKFK != 0)
		{
			if (LIBJHDKCLGM.GBMNGHHEMOC.Count > 0)
			{
				foreach (KeyValuePair<uint, uint> item in LIBJHDKCLGM.GBMNGHHEMOC)
				{
					ALECGJNLLNK.text = "+" + item.Value + ((LKPKEOCIFAI.MBKHPJMFDEC.EPNBCNNBCHI != 0) ? ("(" + HOMJKCMHFCE.OEFJKLGKDEC((int)(106044 + item.Key)) + ")") : "");
				}
			}
			EGGJMPNKFKB.gameObject.SetActive(value: false);
			MJDLCEHFFEP.gameObject.SetActive(LIBJHDKCLGM.GBMNGHHEMOC.Count > 0);
			PAJBPDNKPLL.gameObject.SetActive(LIBJHDKCLGM.GBMNGHHEMOC.Count > 0);
			return;
		}
		foreach (KeyValuePair<uint, uint> item2 in LIBJHDKCLGM.EMFCOKOFPJI)
		{
			ALECGJNLLNK.text = "+" + item2.Value + ((LKPKEOCIFAI.MBKHPJMFDEC.EPNBCNNBCHI != 0) ? ("(" + HOMJKCMHFCE.OEFJKLGKDEC((int)(106044 + item2.Key)) + ")") : "");
		}
		EGGJMPNKFKB.gameObject.SetActive(LIBJHDKCLGM.EMFCOKOFPJI.Count > 0);
		FGHGENDFLMK.gameObject.SetActive(LIBJHDKCLGM.EMFCOKOFPJI.Count > 0);
		MJDLCEHFFEP.gameObject.SetActive(value: false);
		PAJBPDNKPLL.gameObject.SetActive(LIBJHDKCLGM.EMFCOKOFPJI.Count > 0);
	}

	public void MHEEICBDOEE()
	{
	}

	public CEDNOHPGLMO(Transform NMMILDIJDLE)
	{
		string oICLNGFHCKK = "StoreExchange/Btn_StoreCreditItem.prefab";
		GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false), NMMILDIJDLE);
		MHCKECCEIAH.CDGBJPIFIIN(gameObject.gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		EGGJMPNKFKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Double");
		PAJBPDNKPLL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtraText");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MJDLCEHFFEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Extra");
		FGHGENDFLMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OnlyOne");
	}
}
