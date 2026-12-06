using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOJBOMCPJMN
{
	private enum CJMEBDALDGO
	{
		None = 0,
		CanReceive = 2,
		Complete = 3
	}

	private IJHHMIELNKL ILIEJECHCID;

	private CJMEBDALDGO HOEPENOLMLG;

	private MJHJCPICCOD GLDNHPMNLLD;

	private static readonly int IBNGOMEDHEE = Animator.StringToHash("Light");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform BJBMLPGCAHJ;

	private RectTransform HDNOCBKKKCH;

	private GFButton FFMKONOGMHJ;

	private RectTransform CAFNCFCJCMD;

	private RectTransform LMHIFIAEHPA;

	private Animator IIELBLPBLKC;

	private Image DJHMPCLCEPJ;

	private Image NAMGEHAAGAI;

	public void PKBKGFGNFBL(IJHHMIELNKL ILIEJECHCID)
	{
		this.ILIEJECHCID = ILIEJECHCID;
		ALECGJNLLNK.text = ILIEJECHCID.KKGEHCPMFDC.ToString();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FKKHFNPNKLA();
		};
		GEGAOBODHOE();
	}

	public void GEGAOBODHOE()
	{
		bool flag = Singleton<CAJOFAFDGAI>.Instance.PENEELOKGPC() >= ILIEJECHCID.KKGEHCPMFDC;
		BJBMLPGCAHJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		HDNOCBKKKCH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		if (flag)
		{
			if (!Singleton<CAJOFAFDGAI>.Instance.IPLBONLPFBP(ILIEJECHCID.BJHIGAPDGBP))
			{
				HDNOCBKKKCH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BNHHBLBBLGG(CJMEBDALDGO.CanReceive);
			}
			else
			{
				BJBMLPGCAHJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BNHHBLBBLGG(CJMEBDALDGO.Complete);
			}
		}
		else
		{
			BNHHBLBBLGG(CJMEBDALDGO.None);
		}
		if ((bool)CAFNCFCJCMD)
		{
			CAFNCFCJCMD.gameObject.KLCJCELOAKB(flag);
		}
		if ((bool)LMHIFIAEHPA)
		{
			LMHIFIAEHPA.gameObject.KLCJCELOAKB(!flag);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void BEJLMONJKII(GameObject PJIBLJBPEAO)
	{
		FKKHFNPNKLA();
	}

	private void FJLFJKAEDHF(bool OPMPBOJOIKJ)
	{
		HHCMEIJLIEG.JGBLACDHCJO lCHDHKPOFMB = new HHCMEIJLIEG.JGBLACDHCJO(ILIEJECHCID.BAAFFGEDLBK, OPMPBOJOIKJ);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAutumnChrGiveRewardDialog, lCHDHKPOFMB);
	}

	private void BNHHBLBBLGG(CJMEBDALDGO DCNCKLOKFJM)
	{
		if (HOEPENOLMLG != DCNCKLOKFJM)
		{
			HOEPENOLMLG = DCNCKLOKFJM;
			if (HOEPENOLMLG == CJMEBDALDGO.CanReceive)
			{
				IIELBLPBLKC.SetTrigger(IBNGOMEDHEE);
			}
		}
	}

	private void FKKHFNPNKLA()
	{
		if (Singleton<CAJOFAFDGAI>.Instance.PENEELOKGPC() >= ILIEJECHCID.KKGEHCPMFDC)
		{
			if (!Singleton<CAJOFAFDGAI>.Instance.IPLBONLPFBP(ILIEJECHCID.BJHIGAPDGBP))
			{
				Singleton<CAJOFAFDGAI>.Instance.PNPKENKONFB(ILIEJECHCID.BJHIGAPDGBP, (int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<CAJOFAFDGAI>.Instance.LPMJBJNIIGE();
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					}
				});
			}
			else
			{
				FJLFJKAEDHF(OPMPBOJOIKJ: true);
			}
		}
		else
		{
			FJLFJKAEDHF(OPMPBOJOIKJ: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BJBMLPGCAHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinished");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		CAFNCFCJCMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgComplete");
		LMHIFIAEHPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNone");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		DJHMPCLCEPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_OpenIcon");
		NAMGEHAAGAI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FinishIcon");
	}

	public LOJBOMCPJMN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DJHMPCLCEPJ.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/AutumnRerun", "Img_ChrGivePanel_Gift");
		NAMGEHAAGAI.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Sprites/Activity/ChrGive/AutumnRerun", "Img_ChrGivePanel_Gift");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}
}
