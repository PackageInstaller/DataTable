using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NCOLLGIOMGE
{
	private enum DHPPPKBHPBP
	{
		None = 0,
		CanReceive = 2,
		Complete = 3
	}

	private INPNOHPAEKC ILIEJECHCID;

	private DHPPPKBHPBP HOEPENOLMLG;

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

	private void FJLFJKAEDHF(bool OPMPBOJOIKJ)
	{
		JPAOCPEFLMB lCHDHKPOFMB = new JPAOCPEFLMB(ILIEJECHCID.BAAFFGEDLBK, OPMPBOJOIKJ);
		if (ILIEJECHCID.IJHFJNJANJL == 1001 || ILIEJECHCID.IJHFJNJANJL == 1002)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIClukaySkinQuestRewardDialog, lCHDHKPOFMB);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrGiveRewardDialog, lCHDHKPOFMB);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FKKHFNPNKLA()
	{
		if (Singleton<MMDKDKCBNDC>.Instance.PENEELOKGPC() >= ILIEJECHCID.IGIJMHFIDOM)
		{
			if (!Singleton<MMDKDKCBNDC>.Instance.IPLBONLPFBP(ILIEJECHCID.IHCHOJFOAAJ))
			{
				Singleton<MMDKDKCBNDC>.Instance.CBKAFMJMDBI(ILIEJECHCID.IHCHOJFOAAJ, (int ret) =>
				{
					if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
					{
						Singleton<MMDKDKCBNDC>.Instance.LPMJBJNIIGE();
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

	public NCOLLGIOMGE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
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

	public void GEGAOBODHOE()
	{
		bool flag = Singleton<MMDKDKCBNDC>.Instance.PENEELOKGPC() >= ILIEJECHCID.IGIJMHFIDOM;
		BJBMLPGCAHJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		HDNOCBKKKCH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		if (flag)
		{
			if (!Singleton<MMDKDKCBNDC>.Instance.IPLBONLPFBP(ILIEJECHCID.IHCHOJFOAAJ))
			{
				HDNOCBKKKCH.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BNHHBLBBLGG(DHPPPKBHPBP.CanReceive);
			}
			else
			{
				BJBMLPGCAHJ.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				BNHHBLBBLGG(DHPPPKBHPBP.Complete);
			}
		}
		else
		{
			BNHHBLBBLGG(DHPPPKBHPBP.None);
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

	private void BNHHBLBBLGG(DHPPPKBHPBP DCNCKLOKFJM)
	{
		if (HOEPENOLMLG != DCNCKLOKFJM)
		{
			HOEPENOLMLG = DCNCKLOKFJM;
			if (HOEPENOLMLG == DHPPPKBHPBP.CanReceive)
			{
				IIELBLPBLKC.SetTrigger(IBNGOMEDHEE);
			}
		}
	}

	public void PKBKGFGNFBL(INPNOHPAEKC ILIEJECHCID)
	{
		this.ILIEJECHCID = ILIEJECHCID;
		ALECGJNLLNK.text = ILIEJECHCID.IGIJMHFIDOM.ToString();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FKKHFNPNKLA();
		};
		GEGAOBODHOE();
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void BEJLMONJKII(GameObject PJIBLJBPEAO)
	{
		FKKHFNPNKLA();
	}
}
