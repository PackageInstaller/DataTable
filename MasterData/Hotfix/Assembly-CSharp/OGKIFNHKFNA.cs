using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OGKIFNHKFNA
{
	[CompilerGenerated]
	private sealed class JLDMBFGELCI
	{
		public Action<OGKIFNHKFNA> onClickProperty;

		public OGKIFNHKFNA _003C_003E4__this;

		internal void FCFKALAHOGJ(GameObject go)
		{
			onClickProperty?.Invoke(_003C_003E4__this);
		}

		public JLDMBFGELCI()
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
	private sealed class NAEDKBPIOBL
	{
		public Action<OGKIFNHKFNA> onClickProperty;

		public OGKIFNHKFNA _003C_003E4__this;

		internal void KEMPAPAGEBD(GameObject go)
		{
			onClickProperty?.Invoke(_003C_003E4__this);
		}

		public NAEDKBPIOBL()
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
	private sealed class PPHBGFMKMFG
	{
		public OGKIFNHKFNA _003C_003E4__this;

		public bool selected;

		public PPHBGFMKMFG()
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

		internal void PJHBMGGOCAJ(object o)
		{
			_003C_003E4__this.KNLOEPNJDIK.SetBool("Bool", !selected);
		}
	}

	public bool LNHBGBEAHIP;

	public uint NIGNAOPNOIE;

	public int OIICIOBFDIN;

	public uint EGCOAJNHLFH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private void ACCIJFAGCJA()
	{
		if (OIICIOBFDIN == 1)
		{
			LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(NIGNAOPNOIE);
			if (dataById != null)
			{
				JLANDIPLNBF.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}
	}

	public void AONJLCPNJDK(uint DONIJOKCEHD, Action<OGKIFNHKFNA> PEGKKIKHJPG, int KAJCKBJBJPD)
	{
		JLDMBFGELCI CS_0024_003C_003E8__locals4 = new JLDMBFGELCI();
		CS_0024_003C_003E8__locals4.onClickProperty = PEGKKIKHJPG;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		NIGNAOPNOIE = DONIJOKCEHD;
		OIICIOBFDIN = KAJCKBJBJPD;
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickProperty?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
		ACCIJFAGCJA();
		PHOEDPEKNAD();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		LNHBGBEAHIP = AEGBDPPNNHC;
		KNLOEPNJDIK.SetBool("Bool", !AEGBDPPNNHC);
	}

	private void PHOEDPEKNAD()
	{
		if (OIICIOBFDIN == 2)
		{
			DevelopProperty nIGNAOPNOIE = (DevelopProperty)NIGNAOPNOIE;
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(nIGNAOPNOIE.ToString());
			if (dOJMNCEFIOO != null)
			{
				JLANDIPLNBF.text = dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE;
			}
		}
	}

	public void HBPPJDDEJNN(uint NNHPNPALNBI, Action<OGKIFNHKFNA> PEGKKIKHJPG, string EFAOABPGIJN)
	{
		NAEDKBPIOBL CS_0024_003C_003E8__locals4 = new NAEDKBPIOBL();
		CS_0024_003C_003E8__locals4.onClickProperty = PEGKKIKHJPG;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		EGCOAJNHLFH = NNHPNPALNBI;
		JLANDIPLNBF.text = EFAOABPGIJN;
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClickProperty?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		};
	}

	public void AAOAEPIBKOI(bool AEGBDPPNNHC)
	{
		PPHBGFMKMFG CS_0024_003C_003E8__locals5 = new PPHBGFMKMFG();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.selected = AEGBDPPNNHC;
		LNHBGBEAHIP = CS_0024_003C_003E8__locals5.selected;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.KNLOEPNJDIK.SetBool("Bool", !CS_0024_003C_003E8__locals5.selected);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public OGKIFNHKFNA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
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
