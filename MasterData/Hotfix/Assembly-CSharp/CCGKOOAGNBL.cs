using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CCGKOOAGNBL
{
	private uint IHCHOJFOAAJ;

	private Action<uint> PCFDOOKIFOA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton BHMBNPHKLKN;

	public uint BJHIGAPDGBP => IHCHOJFOAAJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void FNOENKPNKHI(uint IHCHOJFOAAJ)
	{
		this.IHCHOJFOAAJ = IHCHOJFOAAJ;
	}

	public void BIAOPJMJOEO(Action<uint> JJKNCOLEFOO)
	{
		PCFDOOKIFOA = JJKNCOLEFOO;
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = NIKANBHBPND;
	}

	public CCGKOOAGNBL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BAPLPIKFMKH();
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		BHMBNPHKLKN.interactable = !AEGBDPPNNHC;
	}

	public void FNHOIPPPNIL(string JOKMLKMJMFD)
	{
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, JOKMLKMJMFD);
	}

	private void NIKANBHBPND(GameObject ILBHDFODPJI)
	{
		PCFDOOKIFOA?.Invoke(IHCHOJFOAAJ);
	}
}
