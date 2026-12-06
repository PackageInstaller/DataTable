using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODFDAAEPAEO
{
	private uint JDELLKJPCJH;

	private uint GKOHGOCPPHH;

	private bool MKHBFHMJFOK;

	private OIJFLKHENML EOGFJGBDLNP;

	private Action NKMFKDOKDIB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ECBBDDMKFKC;

	private Text ALECGJNLLNK;

	private GFButton GPDECAHCEJH;

	private Image MGMLILIPNKK;

	private RectTransform GIILFALPCEI;

	private RectTransform FDFLDICCMEP;

	private Animator EOBHELMIIEL;

	private void KPNCHBCGONI()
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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ECBBDDMKFKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Day");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GPDECAHCEJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn");
		MGMLILIPNKK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ItemIcon");
		GIILFALPCEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TomorrowCanGet");
		FDFLDICCMEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CanSignIn");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	public ODFDAAEPAEO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public uint MHKCMOAAGHP()
	{
		return GKOHGOCPPHH;
	}

	public void ELGBDMANPHM(Action EKKHGACDHMG)
	{
		NKMFKDOKDIB = EKKHGACDHMG;
	}

	[CompilerGenerated]
	private void IIAKIKCFKMP(GameObject PJIBLJBPEAO)
	{
		KPNCHBCGONI();
	}

	public void PKBKGFGNFBL(uint FFKOCPJABGH, BPABOMNDNGC ILIEJECHCID, bool INGDNGOJBEE, uint APEJLAGPNBJ)
	{
		JDELLKJPCJH = FFKOCPJABGH;
		GKOHGOCPPHH = ILIEJECHCID.LLGJDPHPFBC;
		bool flag = GKOHGOCPPHH <= APEJLAGPNBJ;
		MKHBFHMJFOK = !INGDNGOJBEE && APEJLAGPNBJ + 1 == GKOHGOCPPHH;
		bool active = INGDNGOJBEE && APEJLAGPNBJ + 1 == GKOHGOCPPHH;
		if (flag)
		{
			EOBHELMIIEL.SetInteger("Switch", 2);
		}
		else if (MKHBFHMJFOK)
		{
			EOBHELMIIEL.SetInteger("Switch", 1);
		}
		else
		{
			EOBHELMIIEL.SetInteger("Switch", 0);
		}
		FDFLDICCMEP.gameObject.SetActive(MKHBFHMJFOK);
		GIILFALPCEI.gameObject.SetActive(active);
		ECBBDDMKFKC.text = ((GKOHGOCPPHH < 10) ? $"0{GKOHGOCPPHH}" : GKOHGOCPPHH.ToString());
		uint num = 0u;
		uint num2 = 0u;
		for (int i = 0; i < ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
		{
			num = ILIEJECHCID.MJBEIBBKNIN.OMLJOLDNBOE[i];
			num2 = ILIEJECHCID.MJBEIBBKNIN.DNKINNAGKKE[i];
			EOGFJGBDLNP = HOMJKCMHFCE.OMFPOKKFHHO(num);
		}
		MGMLILIPNKK.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
		ALECGJNLLNK.text = $"×{num2}";
		ButtonEventTriggerListener.GMBACJEEACH(GPDECAHCEJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KPNCHBCGONI();
		};
	}
}
