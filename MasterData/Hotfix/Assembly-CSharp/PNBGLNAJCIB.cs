using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PNBGLNAJCIB
{
	[CompilerGenerated]
	private sealed class AAGAEGCDILN
	{
		public PNBGLNAJCIB _003C_003E4__this;

		public bool isUnlock;

		internal void PHIDLEDADIG(object o)
		{
			_003C_003E4__this.IIOABMACGMK.GetComponent<Animator>().SetBool(GMAAODLDPNI, isUnlock);
		}

		public AAGAEGCDILN()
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

	private static readonly int GMAAODLDPNI = Animator.StringToHash("Lock");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DLOHGCHCJOH;

	private RectTransform CAFNCFCJCMD;

	private RectTransform GNFPHGLEBND;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LOMHLJLCIDK(string PAKJPKLJKJK, bool MLAEJJNBIAI)
	{
		AAGAEGCDILN CS_0024_003C_003E8__locals4 = new AAGAEGCDILN();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.isUnlock = MLAEJJNBIAI;
		DLOHGCHCJOH.text = PAKJPKLJKJK;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.IIOABMACGMK.GetComponent<Animator>().SetBool(GMAAODLDPNI, CS_0024_003C_003E8__locals4.isUnlock);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public PNBGLNAJCIB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DLOHGCHCJOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Condition");
		CAFNCFCJCMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgComplete");
		GNFPHGLEBND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgUncomplete");
	}
}
