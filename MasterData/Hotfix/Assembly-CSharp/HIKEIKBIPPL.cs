using System;
using UnityEngine;
using XLua.LuaUiBind;

public class HIKEIKBIPPL : CCPCMLONCBJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animation CANIFMDJDJJ;

	public void NIJCKENBIHJ()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public HIKEIKBIPPL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void OOPICFKCFIK(Action NBMEINEPCOJ)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		CANIFMDJDJJ.Play();
		AnimationWatcher.KDDFGHGBFJK(CANIFMDJDJJ, NBMEINEPCOJ);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CANIFMDJDJJ = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAni_Event");
	}
}
