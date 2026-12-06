using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGKKOCIJFKI
{
	private DHINCIELGNC MFDFOIHKJFL;

	private readonly List<Transform> MHCEGDPIIPA = new List<Transform>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Image GBPKIOJKBPO;

	private RectTransform FHNOBODPJFH;

	private RectTransform AKENNDOBGNO;

	private Image GAJFCMEIAEL;

	private RectTransform HDNOCBKKKCH;

	private RectTransform KLLOINMOCDA;

	private UICountdown LGCCOGGCKIC;

	private RectTransform AJCDCKOANLC;

	private Text CHKADGJKMBK;

	public HGKKOCIJFKI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void DCDIEHKEMLI(GameObject PJIBLJBPEAO)
	{
		CFHIPHDPNFF();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		FHNOBODPJFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CostItem");
		AKENNDOBGNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpGost");
		GAJFCMEIAEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ActivtyPic");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		KLLOINMOCDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLimitTime");
		LGCCOGGCKIC = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_LimitTime");
		AJCDCKOANLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefreshTime");
		CHKADGJKMBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshTime");
	}

	public void PKBKGFGNFBL(DHINCIELGNC OHOMHJMHJFB)
	{
		MFDFOIHKJFL = OHOMHJMHJFB;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(MFDFOIHKJFL.MOLMKCBPIAH);
		CNGJNMCOAHL();
		CAHHANAPPPC(LAPECPONGPF: true);
		FMKHKIJEMLN();
		LIECKMJFODD();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CFHIPHDPNFF();
		};
	}

	private void CNGJNMCOAHL()
	{
		if (MFDFOIHKJFL.HADLJHNHFNC != 0)
		{
			GBPKIOJKBPO.gameObject.SetActive(value: false);
			GAJFCMEIAEL.gameObject.SetActive(value: true);
			GAJFCMEIAEL.sprite = APCFNMEIDEM.DJPIJMGCPPB("RecentActivitie", MFDFOIHKJFL.BCOCAKLHABK);
		}
		else
		{
			GBPKIOJKBPO.gameObject.SetActive(value: true);
			GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("Store/Barter", MFDFOIHKJFL.BCOCAKLHABK);
			GAJFCMEIAEL.gameObject.SetActive(value: false);
		}
	}

	private void LIECKMJFODD()
	{
		if (MFDFOIHKJFL.HADLJHNHFNC != 0)
		{
			HDNOCBKKKCH.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(MFDFOIHKJFL.HADLJHNHFNC));
		}
		else
		{
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
	}

	private void NGOGNOKEMDK(bool CEDIIINDDMP)
	{
		if (CEDIIINDDMP)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(130004u, null);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CFHIPHDPNFF()
	{
		PMHNEKNEIIC.AOHHKJIGLMJ(MFDFOIHKJFL);
	}

	private void CAHHANAPPPC(bool LAPECPONGPF)
	{
		if (MFDFOIHKJFL == null)
		{
			return;
		}
		if (MFDFOIHKJFL.DDPHLCLMCJM == 0)
		{
			if (LAPECPONGPF)
			{
				KLLOINMOCDA.gameObject.SetActive(value: false);
				AJCDCKOANLC.gameObject.SetActive(value: false);
			}
		}
		else if (MFDFOIHKJFL.DDPHLCLMCJM == 1)
		{
			if (LAPECPONGPF)
			{
				KLLOINMOCDA.gameObject.SetActive(MFDFOIHKJFL.JIPCEGJDGIF > 0);
				AJCDCKOANLC.gameObject.SetActive(value: false);
				LGCCOGGCKIC.GMBABDPHHIL(MFDFOIHKJFL.JIPCEGJDGIF);
				LGCCOGGCKIC.LANABCFKEAD(NGOGNOKEMDK);
			}
		}
		else
		{
			KLLOINMOCDA.gameObject.SetActive(value: false);
			AJCDCKOANLC.gameObject.SetActive(value: true);
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(MFDFOIHKJFL.NGLFBDAEJCB);
			CHKADGJKMBK.text = HOMJKCMHFCE.OEFJKLGKDEC(106313, lDLDDKKCPLH.HFAIABHFDIN);
		}
	}

	private void FMKHKIJEMLN()
	{
		if (MFDFOIHKJFL.BBIPLPPPFFN.Length == 0)
		{
			AKENNDOBGNO.gameObject.SetActive(value: false);
			return;
		}
		AKENNDOBGNO.gameObject.SetActive(value: true);
		if (MHCEGDPIIPA.Count == 0)
		{
			MHCEGDPIIPA.Add(FHNOBODPJFH);
		}
		for (int i = 0; i < MFDFOIHKJFL.BBIPLPPPFFN.Length; i++)
		{
			if (i >= MHCEGDPIIPA.Count)
			{
				MHCEGDPIIPA.Add(Object.Instantiate(FHNOBODPJFH.gameObject, AKENNDOBGNO).transform);
			}
			uint num = MFDFOIHKJFL.BBIPLPPPFFN[i];
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(num, MDNIILLFDAD: false, 0L);
			MHCEGDPIIPA.get_Item(i).Find("GrpIcon/ImgIcon").gameObject.GetComponent<Image>().sprite = APCFNMEIDEM.JDOODAFMHIC(num);
			MHCEGDPIIPA.get_Item(i).Find("Text_CostNewNum").gameObject.GetComponent<Text>().text = num2.ToString();
		}
	}

	public void Update()
	{
		CAHHANAPPPC(LAPECPONGPF: false);
	}
}
