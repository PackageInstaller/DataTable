using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JCGMGOKEKBD
{
	public JFNCFDOMGEL JPCDKDEOKMG;

	private Animator EOBHELMIIEL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NLPCPNJJLJF;

	private Text PMCMKHMFFBG;

	private Image INBOFFIJADF;

	private RectTransform KBAKFKGOIFN;

	private GFButton NLADBMCNPAA;

	public JCGMGOKEKBD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIHMKDNGOAA.gameObject.GetComponent<Animator>();
	}

	public void MPCNKJNKGOL(JFNCFDOMGEL DMLAAAJAFLL)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DMLAAAJAFLL.HFECNFHCGGM);
		LAPJKEEMGFK(KAOHPHHGHOD: false);
		NLPCPNJJLJF.text = $"{DMLAAAJAFLL.JIPCCPADALL:00}";
		PMCMKHMFFBG.text = DMLAAAJAFLL.MBDABOECGJH.ToString();
		INBOFFIJADF.sprite = APCFNMEIDEM.IDCLFCHCJHK("Icon/Item", oIJFLKHENML.HJANMMINPGN);
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(IIOABMACGMK.gameObject, oIJFLKHENML, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
		KBAKFKGOIFN.gameObject.SetActive(value: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NLPCPNJJLJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CheckInCount");
		PMCMKHMFFBG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Count");
		INBOFFIJADF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Picture");
		KBAKFKGOIFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AvailableMask");
		NLADBMCNPAA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CheckInItem");
	}

	public void LAPJKEEMGFK(bool KAOHPHHGHOD)
	{
		NLADBMCNPAA.interactable = KAOHPHHGHOD;
	}

	public void IAPMMJGCLGM()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 2 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xAF*/;
	}

	public void BFGEOJCDCFD()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 2 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xAF*/;
	}

	public void MHEEICBDOEE()
	{
	}

	public void FFGCBKGDJDD(Action LBMGENDDBAI)
	{
		KBAKFKGOIFN.gameObject.SetActive(value: true);
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.SetTrigger("Finished");
		}
		LBMGENDDBAI?.Invoke();
	}
}
