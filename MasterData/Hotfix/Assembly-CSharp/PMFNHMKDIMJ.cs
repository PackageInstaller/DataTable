using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMFNHMKDIMJ
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private uint FFEKBIMOLKK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator EOBHELMIIEL;

	private Image GBPKIOJKBPO;

	private RectTransform HDNOCBKKKCH;

	private RectTransform MBMCIEDOFJP;

	private Text DLCBEJDPNPA;

	private Text MMCICOFCDMP;

	private RectTransform BGHHOILFLGN;

	private Text GMNLIDOBBNA;

	private Text FCNOEHDGHMA;

	private RectTransform NGAHDLCHJLE;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void OOBMAFNFHCM()
	{
		IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
		if (iKNJDCOHGPN.KDLMMKDBNIE.HFLAODIJFNJ(FFEKBIMOLKK))
		{
			NGAHDLCHJLE.gameObject.SetActive(value: false);
			HDNOCBKKKCH.gameObject.SetActive(iKNJDCOHGPN.KDLMMKDBNIE.IPFEKCBKCPK(FFEKBIMOLKK));
		}
		else
		{
			NGAHDLCHJLE.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
	}

	public PMFNHMKDIMJ(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LFOBCGNGCPB;
	}

	public void PKBKGFGNFBL(NKBILMBBIKL DMLAAAJAFLL)
	{
		FFEKBIMOLKK = DMLAAAJAFLL.BJHIGAPDGBP;
		if (DMLAAAJAFLL.PBEJLPDBFKO == 2)
		{
			BGHHOILFLGN.gameObject.SetActive(value: true);
			GMNLIDOBBNA.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
			FCNOEHDGHMA.text = (DMLAAAJAFLL.IHCHOJFOAAJ % 100).ToString();
			MBMCIEDOFJP.gameObject.SetActive(value: false);
		}
		else
		{
			MBMCIEDOFJP.gameObject.SetActive(value: true);
			DLCBEJDPNPA.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
			MMCICOFCDMP.text = (DMLAAAJAFLL.IHCHOJFOAAJ % 100).ToString();
			BGHHOILFLGN.gameObject.SetActive(value: false);
		}
		GBPKIOJKBPO.sprite = APCFNMEIDEM.INFDKHBCLGO(DMLAAAJAFLL.HJANMMINPGN);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		DLCBEJDPNPA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameNormal");
		MMCICOFCDMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNormal");
		BGHHOILFLGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Final");
		GMNLIDOBBNA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameFinal");
		FCNOEHDGHMA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumFinal");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		if (!IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.HFLAODIJFNJ(FFEKBIMOLKK))
		{
			NKBILMBBIKL dataById = LKPKEOCIFAI.DGNPEIAHDAM.GetDataById(FFEKBIMOLKK);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(dataById.GIJJAKIBKHF.EFBNCCHMFCE);
			}
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2HandbookEndingDetailPanel, FFEKBIMOLKK);
		}
	}
}
