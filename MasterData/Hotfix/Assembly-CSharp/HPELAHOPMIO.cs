using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPELAHOPMIO
{
	private int JFDBEBMJNEE;

	public LDMDBHHNMKH NFNOPMEEKMK;

	private bool INDEIBDCGHP;

	private static readonly int PADJHECFOCO = Animator.StringToHash("Play");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GEILJBDNDMI;

	private Animator KNLOEPNJDIK;

	public uint MFBCIALOFDJ => NFNOPMEEKMK.BJHIGAPDGBP;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public int CMHGEDJMCAC()
	{
		return JFDBEBMJNEE;
	}

	public HPELAHOPMIO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, LDMDBHHNMKH HNMPAHBOBJC)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		NFNOPMEEKMK = HNMPAHBOBJC;
		GEILJBDNDMI.sprite = APCFNMEIDEM.EACMBIGCIAC(HNMPAHBOBJC.BCOCAKLHABK);
	}

	public void MADLMMILBHM(bool AJFOPBEKJPA)
	{
		KNLOEPNJDIK.SetBool(PADJHECFOCO, AJFOPBEKJPA);
	}

	public void BHKOIFOOOLB()
	{
		INDEIBDCGHP = true;
	}

	public void DDAHMDJLEBF()
	{
		INDEIBDCGHP = false;
	}

	public HPELAHOPMIO(Transform NMMILDIJDLE, Transform BPNAMLNEDMJ)
	{
		CABFAEFNFJI((!(BPNAMLNEDMJ == null)) ? BPNAMLNEDMJ : Object.Instantiate(NMMILDIJDLE.gameObject.GetComponent<ScrollListChild>().childItem, NMMILDIJDLE, worldPositionStays: false));
	}

	public bool JOCCKNHMDJA()
	{
		return INDEIBDCGHP;
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GEILJBDNDMI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CD");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}
}
