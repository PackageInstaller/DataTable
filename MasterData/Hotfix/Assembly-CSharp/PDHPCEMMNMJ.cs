using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDHPCEMMNMJ
{
	private static readonly int AJLOEMFCIDN = Animator.StringToHash("Sel");

	private Action<bool> GPIPHCCKPAL;

	private bool JGOFOKFGDKI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton IBLKJPFNKJE;

	private Animator IIELBLPBLKC;

	private Image HJJFKAAPBBD;

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		JGOFOKFGDKI = BBIDFCCAKMM;
		IIELBLPBLKC.SetBool(AJLOEMFCIDN, BBIDFCCAKMM);
	}

	private void COBDAPPKGHM(GameObject ILBHDFODPJI)
	{
		GPIPHCCKPAL?.Invoke(!JGOFOKFGDKI);
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = null;
	}

	public void MEGBENKDIPG(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public void KEKADFLNGOO(Color DEMILDDLMBN)
	{
		DEMILDDLMBN.a = HJJFKAAPBBD.color.a;
		HJJFKAAPBBD.color = DEMILDDLMBN;
	}

	public void BIAOPJMJOEO(Action<bool> JJKNCOLEFOO)
	{
		GPIPHCCKPAL = JJKNCOLEFOO;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IBLKJPFNKJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Select");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
	}

	public PDHPCEMMNMJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = COBDAPPKGHM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
