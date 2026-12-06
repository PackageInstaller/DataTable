using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONPLHFGAEHP
{
	public EOICOPLMKAL JPCDKDEOKMG;

	public int COACHGFPJNP;

	public Action<ONPLHFGAEHP, bool> PLCGFDNJJPI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton MEIPJGEKKNK;

	private Image JLAOPHIJGLJ;

	private RectTransform COILGLMEDAK;

	private RectTransform NBDJEHCKODH;

	private RectTransform GECOEHONMFC;

	public GFButton AGJDLHJCKHJ => MEIPJGEKKNK;

	public void GHFBIPNAGJM(bool DOPNDNCHIAB)
	{
		MEIPJGEKKNK.interactable = DOPNDNCHIAB;
	}

	public void BAIMCHGAJMC(Action<ONPLHFGAEHP, bool> GLOMABFJPLO)
	{
		PLCGFDNJJPI = GLOMABFJPLO;
	}

	public void DNGPEAAMINJ(GameObject ILBHDFODPJI)
	{
		PLCGFDNJJPI?.Invoke(this, arg2: false);
	}

	public void PKBKGFGNFBL(EOICOPLMKAL MDOEPDEILIN, int JFDBEBMJNEE, int POEOBCOJNLJ)
	{
		JPCDKDEOKMG = MDOEPDEILIN;
		COACHGFPJNP = JFDBEBMJNEE;
		ALECGJNLLNK.text = (COACHGFPJNP + 1).ToString();
		if (JPCDKDEOKMG == null)
		{
			GECOEHONMFC.KJKHOEOBEPE(JLDANEKNAAH: true);
			NBDJEHCKODH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		NBDJEHCKODH.KJKHOEOBEPE(JLDANEKNAAH: true);
		GECOEHONMFC.KJKHOEOBEPE(JLDANEKNAAH: false);
		DNKJAAMJPIM dNKJAAMJPIM = HFGECEDBIFI.PLLLOEIFMGO(JPCDKDEOKMG.OMPKIALFHKL);
		string cLPIBAHMDDP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dNKJAAMJPIM.OKKOOLHAJIJ).CLPIBAHMDDP;
		Sprite sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", cLPIBAHMDDP);
		JLAOPHIJGLJ.sprite = sprite;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(JPCDKDEOKMG.GOPBIHCCKAD.LOFOELMBDBM);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MEIPJGEKKNK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESFormationChrSelectChrPlaceItem");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		COILGLMEDAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNumber");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		GECOEHONMFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnEmpty");
	}

	public ONPLHFGAEHP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(MEIPJGEKKNK).onClick = DNGPEAAMINJ;
	}

	public void MHEEICBDOEE()
	{
	}

	public void FPJAMOLLBHO(bool EPBGDCGFGFC)
	{
		Animator animator = MEIPJGEKKNK.animator;
		if (!(animator == null))
		{
			animator.ResetTrigger("Highlighted");
			animator.ResetTrigger("Disabled");
			animator.ResetTrigger("Normal");
			if (EPBGDCGFGFC)
			{
				animator.SetTrigger("Highlighted");
			}
			else
			{
				animator.SetTrigger(MEIPJGEKKNK.interactable ? "Normal" : "Disabled");
			}
		}
	}
}
