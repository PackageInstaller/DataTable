using UnityEngine;
using XLua.LuaUiBind;

public class PJAEHJHFHGE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator CILCOJGNLDJ;

	private RectTransform KOHKHIFGGOE;

	public void FPNPPHIPMGF(bool ECACABAAFDJ, bool CAHNGHENMPE = false)
	{
		KOHKHIFGGOE.KJKHOEOBEPE(ECACABAAFDJ);
		if (ECACABAAFDJ & CAHNGHENMPE)
		{
			CILCOJGNLDJ.NPLHKJDDACM("FadeIn");
		}
	}

	public PJAEHJHFHGE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CILCOJGNLDJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Line");
		KOHKHIFGGOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Full");
	}
}
