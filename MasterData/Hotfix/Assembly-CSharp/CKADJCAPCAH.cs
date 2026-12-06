using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CKADJCAPCAH
{
	private int COACHGFPJNP;

	private uint MABIBBNENIO;

	private uint JDELLKJPCJH;

	private Action<int, bool> DALNIJFAHFB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDCPGBEMNGD;

	private Text LDIMAGLOLCN;

	private GFButton NILJJOGEGOD;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HDNOCBKKKCH;

	private Animator OAAMMLGBMBH;

	public void PKBKGFGNFBL(uint JBMMCODIEGF, int ICDCFGDBEGH, Action<int, bool> OBCBPFPFOEO, uint JDOAEINPJFL)
	{
		MABIBBNENIO = JBMMCODIEGF;
		COACHGFPJNP = ICDCFGDBEGH;
		DALNIJFAHFB = OBCBPFPFOEO;
		JDELLKJPCJH = JDOAEINPJFL;
		if (LKPKEOCIFAI.OKJEICMMHNM.GetDataById(MABIBBNENIO) != null)
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(802705, COACHGFPJNP + 1);
		}
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DALNIJFAHFB?.Invoke(COACHGFPJNP, arg2: true);
		};
		MAIFJPCNBGP();
		DAICJNFOHJJ();
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void BILNDKEKBPH(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke(COACHGFPJNP, arg2: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CKADJCAPCAH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDCPGBEMNGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DecoDay");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		OAAMMLGBMBH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterRecordTopItemV2");
	}

	public void DAICJNFOHJJ()
	{
		if (!Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, MABIBBNENIO))
		{
			OAAMMLGBMBH.SetInteger("State", 1);
			return;
		}
		bool flag = Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, MABIBBNENIO);
		bool flag2 = Singleton<BNCAOIBMLMO>.Instance.PFGLEFBBEPG(JDELLKJPCJH, MABIBBNENIO);
		if (flag & flag2)
		{
			OAAMMLGBMBH.SetInteger("State", 2);
		}
		else
		{
			OAAMMLGBMBH.SetInteger("State", 0);
		}
	}

	public void GHFBIPNAGJM(bool NMBFAHLNFFF)
	{
		NILJJOGEGOD.interactable = NMBFAHLNFFF;
	}

	public void MAIFJPCNBGP()
	{
		HDNOCBKKKCH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		if (Singleton<BNCAOIBMLMO>.Instance.DBPHNOBGOEE(JDELLKJPCJH, MABIBBNENIO))
		{
			if (!Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, MABIBBNENIO) && BNCAOIBMLMO.NCALNEMIPMI(JDELLKJPCJH, MABIBBNENIO) == 0)
			{
				HDNOCBKKKCH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			if (Singleton<BNCAOIBMLMO>.Instance.OFKEPFDBLNP(JDELLKJPCJH, MABIBBNENIO) && !Singleton<BNCAOIBMLMO>.Instance.PFGLEFBBEPG(JDELLKJPCJH, MABIBBNENIO))
			{
				HDNOCBKKKCH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
		}
	}
}
