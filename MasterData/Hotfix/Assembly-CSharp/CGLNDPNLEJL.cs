using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CGLNDPNLEJL
{
	private Action<CGLNDPNLEJL> DNJMLKCNFAO;

	private HEGCPBKNPCI NPCCBAOBGJA;

	public IFDEINKBFDD MJIOEDAMNJH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild HKDMMOINGKK;

	private Image FDDLDACIDGD;

	private Image JLAOPHIJGLJ;

	private Image HJJFKAAPBBD;

	private RectTransform NGAHDLCHJLE;

	private RectTransform NABPEJGNHFA;

	private RectTransform NDKDJMEBOGA;

	private RectTransform GJJCMBEKNHA;

	public uint OMPKIALFHKL => MJIOEDAMNJH.OMPKIALFHKL;

	public CGLNDPNLEJL(Transform NMMILDIJDLE)
	{
		CABFAEFNFJI(NMMILDIJDLE);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = MJCEGMDHBFN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HKDMMOINGKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_DormLoveVow");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		GJJCMBEKNHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotOwned");
	}

	private void MJCEGMDHBFN(GameObject PJIBLJBPEAO)
	{
		DNJMLKCNFAO(this);
	}

	public void PKBKGFGNFBL(IFDEINKBFDD KHPNDKKKENF, Action<CGLNDPNLEJL> DNJMLKCNFAO)
	{
		MJIOEDAMNJH = KHPNDKKKENF;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(KHPNDKKKENF.KOPEKKOAHAD);
		string text = dataById.NKJEENJHGMG.EFBNCCHMFCE;
		DCLHIBHKHKB.text = text ?? "";
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(KHPNDKKKENF.KOPEKKOAHAD);
		string text2 = dataById.CLPIBAHMDDP;
		bool flag = eOICOPLMKAL != null;
		if (eOICOPLMKAL != null)
		{
			text2 = ((Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(eOICOPLMKAL.IHCHOJFOAAJ) != null && eOICOPLMKAL.DDPHOIPCKLG != null) ? eOICOPLMKAL.DDPHOIPCKLG : dataById.CLPIBAHMDDP);
			if (text2.Contains("Dorm"))
			{
				text2 = dataById.CLPIBAHMDDP;
			}
		}
		Sprite sprite = APCFNMEIDEM.MGDHICNJGFG(text2 + "UP");
		JLAOPHIJGLJ.sprite = sprite;
		bool flag2 = Singleton<COGHNFFEMCF>.Instance.FONGCBLMMJL(KHPNDKKKENF.KOPEKKOAHAD);
		if (flag2)
		{
			JLAOPHIJGLJ.color = OGHFECDKBND.JPDCCPKBBJJ("FFFFFF");
			if (eOICOPLMKAL != null)
			{
				if (NPCCBAOBGJA == null)
				{
					NPCCBAOBGJA = new HEGCPBKNPCI(HKDMMOINGKK.GHHMGPGKEBD());
				}
				NPCCBAOBGJA.AGHHMENBCAK(IDJOLHPECMD: true);
				NPCCBAOBGJA.PKBKGFGNFBL(eOICOPLMKAL);
			}
		}
		else if (!flag)
		{
			DCLHIBHKHKB.text = text ?? "";
		}
		else
		{
			if (NPCCBAOBGJA != null)
			{
				NPCCBAOBGJA.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			JLAOPHIJGLJ.color = new Color(103f / 255f, 113f / 255f, 115f / 255f, 246f / 255f);
			DCLHIBHKHKB.color = new Color(DCLHIBHKHKB.color.r, DCLHIBHKHKB.color.g, DCLHIBHKHKB.color.b, 0.5f);
			if (eOICOPLMKAL == null)
			{
				string text3 = $"<color=#FF5E41>{HOMJKCMHFCE.OEFJKLGKDEC(800610)}</color>";
				ALECGJNLLNK.text = text3;
			}
		}
		GJJCMBEKNHA.KJKHOEOBEPE(!flag);
		NGAHDLCHJLE.KJKHOEOBEPE(!flag2 & flag);
		NABPEJGNHFA.KJKHOEOBEPE(flag2 || !flag);
		Color color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		HJJFKAAPBBD.color = color;
		this.DNJMLKCNFAO = DNJMLKCNFAO;
	}

	public void MHEEICBDOEE()
	{
		if (NPCCBAOBGJA != null)
		{
			NPCCBAOBGJA.MHEEICBDOEE();
		}
		MJIOEDAMNJH = null;
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void ABDJHMBFMBN(bool NGADOECMJMP)
	{
		FFMKONOGMHJ.interactable = NGADOECMJMP;
	}
}
