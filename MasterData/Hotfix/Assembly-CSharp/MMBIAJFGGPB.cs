using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMBIAJFGGPB
{
	private uint JDELLKJPCJH;

	private uint GKOHGOCPPHH;

	private bool MKHBFHMJFOK;

	private OIJFLKHENML EOGFJGBDLNP;

	private Action NKMFKDOKDIB;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private string CDEIEAGODPG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image OIAMCGAJGFB;

	private Image MGMLILIPNKK;

	private Component EABBMBCPHCK;

	private Text LILHIFCADLB;

	private CanvasGroup GPDECAHCEJH;

	private RectTransform GIILFALPCEI;

	private Animator KNLOEPNJDIK;

	private Component DMDFFAPJPIB;

	private Component FDFLDICCMEP;

	private RectTransform HDNOCBKKKCH;

	private Text ECBBDDMKFKC;

	private void HGLMGIJFJDH()
	{
		if (OIAMCGAJGFB != null)
		{
			string cLPIBAHMDDP = string.Format(CDEIEAGODPG, GKOHGOCPPHH);
			OIAMCGAJGFB.sprite = APCFNMEIDEM.ELMBHNGLMGJ(cLPIBAHMDDP);
		}
		if (ECBBDDMKFKC != null)
		{
			ECBBDDMKFKC.text = GKOHGOCPPHH.ToString();
		}
	}

	public virtual void GAOIHBNJOGP(string BFJDGHPJCMM)
	{
		CDEIEAGODPG = BFJDGHPJCMM;
	}

	public void ELGBDMANPHM(Action EKKHGACDHMG)
	{
		NKMFKDOKDIB = EKKHGACDHMG;
	}

	public void PKBKGFGNFBL(uint FFKOCPJABGH, IDHAOOPBNPL ILIEJECHCID, bool INGDNGOJBEE, uint APEJLAGPNBJ)
	{
		JDELLKJPCJH = FFKOCPJABGH;
		GKOHGOCPPHH = ILIEJECHCID.LLGJDPHPFBC;
		bool flag = GKOHGOCPPHH <= APEJLAGPNBJ;
		MKHBFHMJFOK = !INGDNGOJBEE && APEJLAGPNBJ + 1 == GKOHGOCPPHH;
		bool active = INGDNGOJBEE && APEJLAGPNBJ + 1 == GKOHGOCPPHH;
		if (MKHBFHMJFOK)
		{
			KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 1);
		}
		else if (flag)
		{
			KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 2);
		}
		else
		{
			KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, 0);
		}
		GIILFALPCEI.gameObject.SetActive(active);
		HDNOCBKKKCH.gameObject.SetActive(MKHBFHMJFOK);
		HGLMGIJFJDH();
		uint num = 0u;
		uint num2 = 0u;
		for (int i = 0; i < ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
		{
			num = ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE[i];
			num2 = ILIEJECHCID.MJBEIBBKNIN.DNKINNAGKKE[i];
			EOGFJGBDLNP = HOMJKCMHFCE.OMFPOKKFHHO(num);
		}
		MGMLILIPNKK.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
		LILHIFCADLB.text = $"×{num2}";
		MHCKECCEIAH.DCCGIKDBLPO(GPDECAHCEJH).onClick = KPNCHBCGONI;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OIAMCGAJGFB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Day");
		MGMLILIPNKK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ItemIcon");
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_ItemName");
		LILHIFCADLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardCount");
		GPDECAHCEJH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mBtn_SignIn");
		GIILFALPCEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TomorrowCanGet");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DMDFFAPJPIB = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_AlreadySignIn");
		FDFLDICCMEP = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_CanSignIn");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ECBBDDMKFKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Day");
	}

	private void KPNCHBCGONI(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(JDELLKJPCJH))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityDialog);
			PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(260007));
		}
		else if (!MKHBFHMJFOK)
		{
			NLMJDPDDGON.JLKLAKGIIAK(EOGFJGBDLNP, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
		else
		{
			NKMFKDOKDIB?.Invoke();
		}
	}

	public uint MHKCMOAAGHP()
	{
		return GKOHGOCPPHH;
	}

	public Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public MMBIAJFGGPB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
