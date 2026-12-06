using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKKPDFKEJPO
{
	[CompilerGenerated]
	private uint NDOCPGDAOIH__BackingField;

	private Action<IKKPDFKEJPO> LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text PDBODOOLDOD;

	private RectTransform HDNOCBKKKCH;

	public uint LHKBPOGCDIN
	{
		[CompilerGenerated]
		get
		{
			return NDOCPGDAOIH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDOCPGDAOIH__BackingField = value;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint LCHEENAAGGA, Action<IKKPDFKEJPO> JJKNCOLEFOO)
	{
		LHKBPOGCDIN = LCHEENAAGGA;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		OOBMAFNFHCM();
	}

	public void OOBMAFNFHCM()
	{
		bool iDJOLHPECMD = Singleton<ELCLECKEIGP>.Instance.LMMGEHEBNBH(LHKBPOGCDIN);
		MKHOMKGKKHK(iDJOLHPECMD);
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		BHMBNPHKLKN.interactable = !JGOFOKFGDKI;
	}

	public void MKHOMKGKKHK(bool IDJOLHPECMD)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke(this);
	}

	public IKKPDFKEJPO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke(this);
		});
		LIGEKHLIBHL(JGOFOKFGDKI: false);
		MKHOMKGKKHK(IDJOLHPECMD: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}
}
