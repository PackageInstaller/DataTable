using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PKNECNKJECC
{
	private uint JDELLKJPCJH;

	private uint GKOHGOCPPHH;

	private bool MKHBFHMJFOK;

	private OIJFLKHENML EOGFJGBDLNP;

	private Action NKMFKDOKDIB;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ECBBDDMKFKC;

	private Image MGMLILIPNKK;

	private Text EABBMBCPHCK;

	private Text LILHIFCADLB;

	private GFButton GPDECAHCEJH;

	private RectTransform GIILFALPCEI;

	private Animator KNLOEPNJDIK;

	private RectTransform DMDFFAPJPIB;

	private RectTransform FDFLDICCMEP;

	private RectTransform HDNOCBKKKCH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PKNECNKJECC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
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
		ECBBDDMKFKC.text = GKOHGOCPPHH.ToString();
		uint num = 0u;
		uint num2 = 0u;
		for (int i = 0; i < ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
		{
			num = ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE[i];
			num2 = ILIEJECHCID.MJBEIBBKNIN.DNKINNAGKKE[i];
			EOGFJGBDLNP = HOMJKCMHFCE.OMFPOKKFHHO(num);
		}
		MGMLILIPNKK.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
		EABBMBCPHCK.text = EOGFJGBDLNP.MOLMKCBPIAH.EFBNCCHMFCE;
		LILHIFCADLB.text = $"×{num2}";
		MHCKECCEIAH.DCCGIKDBLPO(GPDECAHCEJH).onClick = KPNCHBCGONI;
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ECBBDDMKFKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Day");
		MGMLILIPNKK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ItemIcon");
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemName");
		LILHIFCADLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardCount");
		GPDECAHCEJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn");
		GIILFALPCEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TomorrowCanGet");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DMDFFAPJPIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AlreadySignIn");
		FDFLDICCMEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CanSignIn");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	public uint MHKCMOAAGHP()
	{
		return GKOHGOCPPHH;
	}

	public void ELGBDMANPHM(Action EKKHGACDHMG)
	{
		NKMFKDOKDIB = EKKHGACDHMG;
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
}
