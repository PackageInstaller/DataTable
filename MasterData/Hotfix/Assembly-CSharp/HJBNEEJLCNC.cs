using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

[DefaultMember("Item")]
public class HJBNEEJLCNC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator BKLMJJBPLOF;

	private RectTransform JGGLIHIFAGB;

	private RectTransform ACEEIAPKPFN;

	private RectTransform JKNOKIIIKMO;

	private Image ONFHGFOEOEI;

	private Image NELLACFDGOF;

	private Image MHPPJIJGBMA;

	private Image FLHHJCADPFO;

	private Image LMDBHFMNCEG;

	private Image CKFHPMHEIPC;

	private Image BCCBACOHEEG;

	private Image CELBAIOLMJL;

	private Image CNGDFFGJDDK;

	private Image KKPLGIIEOKF;

	private Image KMAIPJLDOJC;

	private Image MHIEKBCMMCN;

	private Image LKEEJADBHAE;

	private Image NDGDBJNPGMP;

	private Image OCJICBHPLAL;

	private Image NHBMHLCAGMJ;

	private Image HOCMMOHIBNN;

	private Image DLOHCPBNNND;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public RectTransform JOKJKBCBJAG(int COABMBEAKKN)
	{
		return COABMBEAKKN switch
		{
			1 => JGGLIHIFAGB, 
			2 => ACEEIAPKPFN, 
			3 => JKNOKIIIKMO, 
			_ => null, 
		};
	}

	public void BENHMBABFLE(int PEODJENHGPL, int COABMBEAKKN)
	{
		NHBMHLCAGMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		HOCMMOHIBNN.KJKHOEOBEPE(JLDANEKNAAH: false);
		DLOHCPBNNND.KJKHOEOBEPE(JLDANEKNAAH: false);
		CNGDFFGJDDK.KJKHOEOBEPE(JLDANEKNAAH: false);
		CELBAIOLMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHPPJIJGBMA.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (COABMBEAKKN)
		{
		case 3:
			if (PEODJENHGPL == 3)
			{
				DLOHCPBNNND.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			if (PEODJENHGPL == 2)
			{
				NHBMHLCAGMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			if (PEODJENHGPL == 1)
			{
				HOCMMOHIBNN.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			break;
		case 2:
			if (PEODJENHGPL == 2)
			{
				CNGDFFGJDDK.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			if (PEODJENHGPL == 1)
			{
				CELBAIOLMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			break;
		default:
			if (PEODJENHGPL == 1)
			{
				MHPPJIJGBMA.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			break;
		}
	}

	public HJBNEEJLCNC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AJFKDDIAHAD(JFKNMFIILIM DMLAAAJAFLL)
	{
		switch (DMLAAAJAFLL.IHCHOJFOAAJ)
		{
		case 102u:
			BKLMJJBPLOF.SetInteger("Switch", 0);
			break;
		case 104u:
			BKLMJJBPLOF.SetInteger("Switch", 1);
			break;
		case 105u:
			BKLMJJBPLOF.SetInteger("Switch", 2);
			break;
		case 106u:
			BKLMJJBPLOF.SetInteger("Switch", 3);
			break;
		case 107u:
			BKLMJJBPLOF.SetInteger("Switch", 5);
			break;
		case 108u:
			BKLMJJBPLOF.SetInteger("Switch", 6);
			break;
		case 101u:
			BKLMJJBPLOF.SetInteger("Switch", 4);
			break;
		case 103u:
			break;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void NPLNKHJAJGC(float DKNFOKGBJOJ)
	{
		BKLMJJBPLOF.SetFloat("LoadingTime", 1f / DKNFOKGBJOJ);
	}

	public void JCAGGFOAOOJ(int COABMBEAKKN)
	{
		BENHMBABFLE(COABMBEAKKN, COABMBEAKKN);
		BKLMJJBPLOF.SetTrigger("Loading");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BKLMJJBPLOF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_KittyDrinkCupItem");
		JGGLIHIFAGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCup1_1");
		ACEEIAPKPFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCup2_1");
		JKNOKIIIKMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCup3_1");
		ONFHGFOEOEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquid1");
		NELLACFDGOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquidTop1");
		MHPPJIJGBMA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpLiquid1");
		FLHHJCADPFO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquidTop2");
		LMDBHFMNCEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquidTop2_1");
		CKFHPMHEIPC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquid2");
		BCCBACOHEEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquid2_1");
		CELBAIOLMJL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_12");
		CNGDFFGJDDK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpLiquid2");
		KKPLGIIEOKF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquid3");
		KMAIPJLDOJC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquidTop3");
		MHIEKBCMMCN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquidTop3_1");
		LKEEJADBHAE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquid3_1");
		NDGDBJNPGMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquidTop3_2");
		OCJICBHPLAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLiquid3_2");
		NHBMHLCAGMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_23");
		HOCMMOHIBNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_13");
		DLOHCPBNNND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpLiquid3");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
