using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class EHBHELEBFKF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text KPPJMBJHOID;

	private Text AGJPLNGDACD;

	private GFButton ALKCLAOIAML;

	private GFButton PAGHGMGDLBE;

	private Transform PNKIHHONPDC;

	private Transform JMNKPIDIBEA;

	private Transform PDBHBAKMHPI;

	private RectTransform DDKJEHBNIIB;

	private Image HBIICEPNCLH;

	private Text AEAEMNGPIFA;

	private Image GCLAMIDCKEG;

	private JHPCIBIEANF IOMJJOIODFH;

	private List<GameObject> BHOPNJHJGIG;

	private GameObject CFPHPBBHNIH;

	private AJKNCHEJGEA LLLMAEJGGMD;

	private void LFIIMMBKCPA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA = 0;
		BNLOBILLBHO();
	}

	private void JJFIFMGOJLK(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (Singleton<IAEHKHOJJGL>.Instance.DEIKMOAGIAN && PlayerComponents.IsLoadFinish)
		{
			num = SingleTon<PlayerComponents>.IMEHFOJFKKB.DDJPHFIBOCN();
			num2 = SingleTon<PlayerComponents>.IMEHFOJFKKB.GANLJOHABEL();
			num3 = SingleTon<PlayerComponents>.IMEHFOJFKKB.CDLNHBMDPCC();
		}
		if (num3 == 0)
		{
			num3 = 1;
		}
		HBIICEPNCLH.fillAmount = (float)num / (float)num3;
		AGJPLNGDACD.text = num2.ToString();
	}

	private void BNLOBILLBHO()
	{
		MGEPCCMJOFM(null);
		_ = Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA / 60;
		_ = Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA % 60;
		AEAEMNGPIFA.text = "0" + HOMJKCMHFCE.OEFJKLGKDEC(50);
		LLLMAEJGGMD = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA = Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA + 1;
			if (Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA >= Singleton<IAEHKHOJJGL>.Instance.GALDBAJOGLN - 10)
			{
				AEAEMNGPIFA.text = "<color=#ff5e41>" + Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA + HOMJKCMHFCE.OEFJKLGKDEC(50) + "</color>";
				GCLAMIDCKEG.color = OGHFECDKBND.JPDCCPKBBJJ("ff5e41");
			}
			else
			{
				AEAEMNGPIFA.text = Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA + HOMJKCMHFCE.OEFJKLGKDEC(50);
				GCLAMIDCKEG.color = Color.white;
			}
			if (Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA == Singleton<IAEHKHOJJGL>.Instance.GALDBAJOGLN)
			{
				Singleton<IAEHKHOJJGL>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AMOHAPGEAIM);
			}
		}, null, Singleton<IAEHKHOJJGL>.Instance.GALDBAJOGLN);
	}

	protected void KJFGJDCLECJ()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KPPJMBJHOID = componentInChildren.GMBACJEEACH<Text>("mText_Title");
		AGJPLNGDACD = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		ALKCLAOIAML = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Setting");
		PAGHGMGDLBE = componentInChildren.GMBACJEEACH<GFButton>("mBtn_MoveArea");
		PNKIHHONPDC = componentInChildren.GMBACJEEACH<Transform>("mTrans_HP");
		JMNKPIDIBEA = componentInChildren.GMBACJEEACH<Transform>("mTrans_HpList");
		PDBHBAKMHPI = componentInChildren.GMBACJEEACH<Transform>("mBtnAction_Mobile");
		DDKJEHBNIIB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Root");
		HBIICEPNCLH = componentInChildren.GMBACJEEACH<Image>("mImg_Bar");
		AEAEMNGPIFA = componentInChildren.GMBACJEEACH<Text>("mText_Time");
		GCLAMIDCKEG = componentInChildren.GMBACJEEACH<Image>("mImg_Icon");
	}

	protected override void JGJOPCJFIDH()
	{
		base.JGJOPCJFIDH();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootPauseDialog);
	}

	private void IPKDKCAADHG(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		int num = (int)IOMJJOIODFH.DFEOLOMNKLF;
		if (PlayerComponents.IsLoadFinish)
		{
			num = SingleTon<PlayerComponents>.IMEHFOJFKKB.BJGCMDALLIH();
			SingleTon<PlayerComponents>.IMEHFOJFKKB.BGAMNFMEMGD();
		}
		for (int i = 0; i < num; i++)
		{
			Transform transform = null;
			if (i >= BHOPNJHJGIG.Count)
			{
				transform = Object.Instantiate(PNKIHHONPDC, JMNKPIDIBEA);
				BHOPNJHJGIG.Add(transform.gameObject);
			}
			else
			{
				transform = BHOPNJHJGIG.get_Item(i).transform;
			}
			transform.gameObject.SetActive(value: true);
		}
		for (int j = num; j < BHOPNJHJGIG.Count; j++)
		{
			if (BHOPNJHJGIG.get_Item(j) != null)
			{
				BHOPNJHJGIG.get_Item(j).SetActive(value: false);
			}
		}
	}

	private void NHCDENKNILC(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootPauseDialog);
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.RefreshHP, IPKDKCAADHG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.CollectExperience, JJFIFMGOJLK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.LoadFinish, JJFIFMGOJLK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.PlayerCompoentLoadFinish, JJFIFMGOJLK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.RestartMiniShootGame, LFIIMMBKCPA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.ClearData, MGEPCCMJOFM);
		Singleton<IAEHKHOJJGL>.Instance.BIBPEPABPKO(OGFIOFDELNG.Running);
		for (int i = 0; i < BHOPNJHJGIG.Count; i++)
		{
			Object.Destroy(BHOPNJHJGIG.get_Item(i));
		}
		BHOPNJHJGIG.Clear();
		MGEPCCMJOFM(null);
	}

	private void MGEPCCMJOFM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
	}

	private new void CADMIGPKNIM()
	{
		IPKDKCAADHG();
	}

	public EHBHELEBFKF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private void FPGMOGLGNKE(object BPHHALPPCME)
	{
		Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA = Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA + 1;
		if (Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA >= Singleton<IAEHKHOJJGL>.Instance.GALDBAJOGLN - 10)
		{
			AEAEMNGPIFA.text = "<color=#ff5e41>" + Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA + HOMJKCMHFCE.OEFJKLGKDEC(50) + "</color>";
			GCLAMIDCKEG.color = OGHFECDKBND.JPDCCPKBBJJ("ff5e41");
		}
		else
		{
			AEAEMNGPIFA.text = Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA + HOMJKCMHFCE.OEFJKLGKDEC(50);
			GCLAMIDCKEG.color = Color.white;
		}
		if (Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA == Singleton<IAEHKHOJJGL>.Instance.GALDBAJOGLN)
		{
			Singleton<IAEHKHOJJGL>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AMOHAPGEAIM);
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(ALKCLAOIAML).onClick = NHCDENKNILC;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		KJFGJDCLECJ();
		EAIELJDFLDI();
		BHOPNJHJGIG = new List<GameObject>();
		IOMJJOIODFH = Singleton<IAEHKHOJJGL>.Instance.IOMJJOIODFH;
		PNKIHHONPDC.gameObject.SetActive(value: false);
		CIBHKKGJLFC();
		CFPHPBBHNIH = new GameObject();
		CFPHPBBHNIH.name = "TextFloatParent";
		CFPHPBBHNIH.transform.SetParent(DDKJEHBNIIB);
		CFPHPBBHNIH.transform.localScale = Vector3.one;
		CFPHPBBHNIH.transform.localPosition = Vector3.zero;
		Singleton<IAEHKHOJJGL>.Instance.OPDFGKGJILJ.PKBKGFGNFBL(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, DDKJEHBNIIB, CFPHPBBHNIH.transform);
		IPKDKCAADHG();
		JJFIFMGOJLK();
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.RefreshHP, IPKDKCAADHG);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.CollectExperience, JJFIFMGOJLK);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.LoadFinish, JJFIFMGOJLK);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.PlayerCompoentLoadFinish, JJFIFMGOJLK);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.RestartMiniShootGame, LFIIMMBKCPA);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.ClearData, MGEPCCMJOFM);
		Singleton<IAEHKHOJJGL>.Instance.BEFFDLDLLHA = 0;
		BNLOBILLBHO();
	}

	private void CIBHKKGJLFC()
	{
		KPPJMBJHOID.text = HOMJKCMHFCE.OEFJKLGKDEC(320000);
		PDBHBAKMHPI.gameObject.SetActive(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
	}
}
