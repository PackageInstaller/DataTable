using System;
using UnityEngine;
using XLua.LuaUiBind;

public class MFJNDHONHAM : CCPCMLONCBJ
{
	private static readonly int IGMMJGIAPCA = Animator.StringToHash("quality");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	public MFJNDHONHAM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void NIJCKENBIHJ()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void OOPICFKCFIK(uint MFMILBNKCPM, Action NBMEINEPCOJ)
	{
		if (IIELBLPBLKC == null)
		{
			NBMEINEPCOJ?.Invoke();
			return;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		MFMILBNKCPM--;
		if (MFMILBNKCPM > 4)
		{
			MFMILBNKCPM = 4u;
		}
		if (MFMILBNKCPM < 1)
		{
			MFMILBNKCPM = 1u;
		}
		IIELBLPBLKC.SetInteger(IGMMJGIAPCA, (int)MFMILBNKCPM);
		AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, NBMEINEPCOJ);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
