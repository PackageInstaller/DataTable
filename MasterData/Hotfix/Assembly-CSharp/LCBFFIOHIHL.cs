using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class LCBFFIOHIHL
{
	[CompilerGenerated]
	private sealed class MBJHGCAPBEF
	{
		public uint version;

		public LCBFFIOHIHL _003C_003E4__this;

		public MBJHGCAPBEF()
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

		internal void LLCFAEPBMOI(object data)
		{
			if (version == _003C_003E4__this.LONBAHPGJLO)
			{
				_003C_003E4__this.LAFMKMOJHDC = null;
				Action mKAJOPHLLJL = _003C_003E4__this.MKAJOPHLLJL;
				_003C_003E4__this.MKAJOPHLLJL = null;
				mKAJOPHLLJL?.Invoke();
			}
		}
	}

	private const float KKNGKHIDOMM = 0.17f;

	private const string LEEHFINGAJK = "FadeIn";

	private const string HKDHPAFFEMK = "FadeOut";

	[CompilerGenerated]
	private NOIBENINIII JHOJJMHEFCC__BackingField;

	private Func<Vector3, Vector3> BAIECOEDHLF;

	private readonly Animator IOLNINABNNA;

	private AJKNCHEJGEA LAFMKMOJHDC;

	private Action MKAJOPHLLJL;

	private uint LONBAHPGJLO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	public NOIBENINIII EGPOKHLBGIN
	{
		[CompilerGenerated]
		get
		{
			return JHOJJMHEFCC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHOJJMHEFCC__BackingField = value;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
	}

	public void KBIEPEIGKDF()
	{
		PKIHKAGABGH();
	}

	public void ENGADFKMDHK(bool LJFMEEHFADN, Action CEKENFBBGCO)
	{
		MBJHGCAPBEF CS_0024_003C_003E8__locals7 = new MBJHGCAPBEF();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		IOEKABCKFGD();
		if (!LJFMEEHFADN)
		{
			CEKENFBBGCO?.Invoke();
			return;
		}
		MKAJOPHLLJL = CEKENFBBGCO;
		NBPLKMCDEJB();
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.SetTrigger("FadeOut");
		}
		CS_0024_003C_003E8__locals7.version = LONBAHPGJLO;
		LAFMKMOJHDC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(0.17f, (object data) =>
		{
			if (CS_0024_003C_003E8__locals7.version == CS_0024_003C_003E8__locals7._003C_003E4__this.LONBAHPGJLO)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.LAFMKMOJHDC = null;
				Action mKAJOPHLLJL = CS_0024_003C_003E8__locals7._003C_003E4__this.MKAJOPHLLJL;
				CS_0024_003C_003E8__locals7._003C_003E4__this.MKAJOPHLLJL = null;
				mKAJOPHLLJL?.Invoke();
			}
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HEIOIBOCHLK()
	{
		IOEKABCKFGD();
		NBPLKMCDEJB();
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.SetTrigger("FadeIn");
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	public void LLKKLGIOMMI(NOIBENINIII DKCCIKDMMLJ)
	{
		EGPOKHLBGIN = DKCCIKDMMLJ;
		HEIOIBOCHLK();
		PKIHKAGABGH();
	}

	public void MHEEICBDOEE()
	{
		IOEKABCKFGD();
		BAIECOEDHLF = null;
		EGPOKHLBGIN = null;
	}

	private void IOEKABCKFGD()
	{
		LONBAHPGJLO++;
		if (LAFMKMOJHDC != null)
		{
			LAFMKMOJHDC.OFCHJEBIIKP();
			LAFMKMOJHDC = null;
		}
		MKAJOPHLLJL = null;
	}

	private void PKIHKAGABGH()
	{
		if (EGPOKHLBGIN != null && BAIECOEDHLF != null)
		{
			Vector3 arg = ((EGPOKHLBGIN.DIMLPEDMIBI.LBHIPPJPBMD == null || !EGPOKHLBGIN.DIMLPEDMIBI.LBHIPPJPBMD.NKILJLHMNNJ(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE)) ? EGPOKHLBGIN.DIMLPEDMIBI.PECNJHLPLBO.transform.position : DBJOIDADKOE.position);
			IIOABMACGMK.position = BAIECOEDHLF(arg);
		}
	}

	private void NBPLKMCDEJB()
	{
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.ResetTrigger("FadeIn");
			IOLNINABNNA.ResetTrigger("FadeOut");
		}
	}

	public LCBFFIOHIHL(Transform IIHMKDNGOAA, Func<Vector3, Vector3> AOAKMIFEHGI)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BAIECOEDHLF = AOAKMIFEHGI;
		IOLNINABNNA = IIHMKDNGOAA.GetComponent<Animator>();
	}
}
