using UnityEngine;
using XLua.LuaUiBind;

public class FCLCEEHDEDC
{
	public class MJLCANKAJGA
	{
		public bool DOGHIDEMFJP;

		public bool CHBHOPHEGHL;

		public MJLCANKAJGA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MBMCIEDOFJP;

	private RectTransform LBPCAMJNMLD;

	private RectTransform GMJGMENDLDL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		LBPCAMJNMLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Current");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(MJLCANKAJGA DMLAAAJAFLL)
	{
		DMLAAAJAFLL = DMLAAAJAFLL ?? new MJLCANKAJGA();
		MBMCIEDOFJP.gameObject.JMHGAPHAOEO(!DMLAAAJAFLL.DOGHIDEMFJP && !DMLAAAJAFLL.CHBHOPHEGHL);
		LBPCAMJNMLD.gameObject.JMHGAPHAOEO(DMLAAAJAFLL.DOGHIDEMFJP && !DMLAAAJAFLL.CHBHOPHEGHL);
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(DMLAAAJAFLL.CHBHOPHEGHL);
	}

	public FCLCEEHDEDC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
