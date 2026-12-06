using System;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DIOFHLOAAPI : EIJLNOGKPNE
{
	private RepeatedField<uint> AJHJFEHNAAD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HOCBFALEKIO;

	private SuperGridScrollerController NIECIJLGHPK;

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		SuperGridScrollerController nIECIJLGHPK = NIECIJLGHPK;
		nIECIJLGHPK.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(nIECIJLGHPK.FNDPOPNPFMI, new Action<LoopGridViewItem>(IMEGMNLEKDE));
		SuperGridScrollerController nIECIJLGHPK2 = NIECIJLGHPK;
		nIECIJLGHPK2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(nIECIJLGHPK2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		NIECIJLGHPK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperScroll_list");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DIOFHLOAAPI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		KPGKMMCHCDE iMBDBDFDNLH = new KPGKMMCHCDE(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		LBHJEGCHAJJ();
	}

	protected override void FAGHHFMMNLH()
	{
		CABFAEFNFJI(FIHPJMNDLKL.transform);
		SuperGridScrollerController nIECIJLGHPK = NIECIJLGHPK;
		nIECIJLGHPK.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(nIECIJLGHPK.FNDPOPNPFMI, new Action<LoopGridViewItem>(IMEGMNLEKDE));
		SuperGridScrollerController nIECIJLGHPK2 = NIECIJLGHPK;
		nIECIJLGHPK2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(nIECIJLGHPK2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		KPGKMMCHCDE obj = OIAPNLFMIFI.DMLAAAJAFLL as KPGKMMCHCDE;
		uint iHCHOJFOAAJ = AJHJFEHNAAD[JFDBEBMJNEE];
		obj.MNCDGGGKNPH(iHCHOJFOAAJ);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		LBHJEGCHAJJ();
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		LBHJEGCHAJJ();
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LBHJEGCHAJJ()
	{
		DGKCBEFDAPB dataById = LKPKEOCIFAI.JCCKPJABDPG.GetDataById(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM);
		if (dataById != null)
		{
			AJHJFEHNAAD = dataById.BJHIGAPDGBP;
			NIECIJLGHPK.NDHGHLJMJKB = dataById.BJHIGAPDGBP.Count;
			NIECIJLGHPK.FFBODONHIOJ();
		}
	}

	public override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		LBHJEGCHAJJ();
	}
}
