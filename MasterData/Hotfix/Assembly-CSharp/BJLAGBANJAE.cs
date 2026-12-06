using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BJLAGBANJAE
{
	[CompilerGenerated]
	private sealed class KKLCAECLDMJ
	{
		public Action<BJLAGBANJAE> onClickProperty;

		public BJLAGBANJAE _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			onClickProperty?.Invoke(_003C_003E4__this);
		}

		public KKLCAECLDMJ()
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

	[CompilerGenerated]
	private sealed class EPJPPLDHMBJ
	{
		public BJLAGBANJAE _003C_003E4__this;

		public bool selected;

		internal void GHOBIHLMEMN(object o)
		{
			_003C_003E4__this.KNLOEPNJDIK.SetBool(DKLDMOIJKBG, !selected);
		}

		public EPJPPLDHMBJ()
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

	public uint NIGNAOPNOIE;

	public int EGCOAJNHLFH;

	public bool LNHBGBEAHIP;

	public bool OKJMIKHFDCD;

	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	public void AONJLCPNJDK(uint DONIJOKCEHD, Action<BJLAGBANJAE> PEGKKIKHJPG, bool DIAIGAPGEKG)
	{
		NIGNAOPNOIE = DONIJOKCEHD;
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		PKBKGFGNFBL(PEGKKIKHJPG, kNILHBPDLDO.IOAPGLKFCIM);
		OKJMIKHFDCD = DIAIGAPGEKG;
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(Action<BJLAGBANJAE> PEGKKIKHJPG, string EFAOABPGIJN)
	{
		KKLCAECLDMJ CS_0024_003C_003E8__locals4 = new KKLCAECLDMJ();
		CS_0024_003C_003E8__locals4.onClickProperty = PEGKKIKHJPG;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		JLANDIPLNBF.text = EFAOABPGIJN;
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickProperty?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public BJLAGBANJAE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void HBPPJDDEJNN(int NNHPNPALNBI)
	{
		EGCOAJNHLFH = NNHPNPALNBI;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		EPJPPLDHMBJ CS_0024_003C_003E8__locals5 = new EPJPPLDHMBJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.selected = AEGBDPPNNHC;
		LNHBGBEAHIP = CS_0024_003C_003E8__locals5.selected;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.KNLOEPNJDIK.SetBool(DKLDMOIJKBG, !CS_0024_003C_003E8__locals5.selected);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}
}
