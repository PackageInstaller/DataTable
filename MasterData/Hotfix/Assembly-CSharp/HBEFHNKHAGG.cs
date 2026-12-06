using System;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HBEFHNKHAGG
{
	public bool BLHAJGGIBFI;

	public Action JCJNNMKICCK;

	public int COACHGFPJNP;

	public RepeatedField<uint> GGMKJGDPEJG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HBEFHNKHAGG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JJMIDHODGFJ();
		};
	}

	public void LIECKMJFODD(bool NMBFAHLNFFF)
	{
		HNPDKPBBNJF.BOCNBCKMHOI(HDNOCBKKKCH, NMBFAHLNFFF);
	}

	public void JJMIDHODGFJ()
	{
		if (!BLHAJGGIBFI)
		{
			JCJNNMKICCK?.Invoke();
		}
	}

	public void BAIMCHGAJMC(Action JJKNCOLEFOO)
	{
		JCJNNMKICCK = JJKNCOLEFOO;
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		JJMIDHODGFJ();
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void KBHKCIHMBBK(bool GFDABLKFBKG)
	{
		BLHAJGGIBFI = GFDABLKFBKG;
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		JCJNNMKICCK = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}
}
