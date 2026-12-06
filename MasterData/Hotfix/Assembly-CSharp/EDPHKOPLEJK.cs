using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDPHKOPLEJK
{
	private static readonly int IDHNKHMOEHN = Animator.StringToHash("Unlock");

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private int FBLOLLOFEGM;

	private Action<int> GPIPHCCKPAL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Animator PLFNHEGCNCP;

	private Image DDPDEFKGGNH;

	private GFButton NILJJOGEGOD;

	private void NIKANBHBPND(GameObject ILBHDFODPJI)
	{
		GPIPHCCKPAL?.Invoke(FBLOLLOFEGM);
	}

	public void MPJLIKCKPBC(Action<int> FAPMMFAGJFE)
	{
		GPIPHCCKPAL = FAPMMFAGJFE;
	}

	public void GLNEKDDNEHC(uint IHCHOJFOAAJ)
	{
		JPABPGHLFBM dataById = LKPKEOCIFAI.MHBLLECOAOF.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById == null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Handbook/Img_Handbook_Collection_Rank00");
			NEKENOLFAJM(OLNJLCGMCGL: false);
			return;
		}
		Image gCLAMIDCKEG = GCLAMIDCKEG;
		Sprite sprite = (DDPDEFKGGNH.sprite = APCFNMEIDEM.OOIALDOLBOF(dataById.HHOIIPEDMKN));
		gCLAMIDCKEG.sprite = sprite;
		PBOAHFAGLBP dataById2 = LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(Singleton<NHMFHBPOCJF>.Instance.IGIFFFCLGGO());
		NEKENOLFAJM(IHCHOJFOAAJ > dataById2.BELBBODPENA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		NILJJOGEGOD.interactable = !JGOFOKFGDKI;
		PLFNHEGCNCP.SetBool(GGKJCGLJEKO, JGOFOKFGDKI);
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		FBLOLLOFEGM = JFDBEBMJNEE;
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = null;
		GPIPHCCKPAL = null;
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		PLFNHEGCNCP.SetBool(IDHNKHMOEHN, OLNJLCGMCGL);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PLFNHEGCNCP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_State");
		DDPDEFKGGNH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconLock");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
	}

	public EDPHKOPLEJK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = NIKANBHBPND;
	}
}
