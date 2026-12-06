using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OKAMLMKPLPG
{
	[CompilerGenerated]
	private sealed class FEGNPKKFDAC
	{
		public uint version;

		public OKAMLMKPLPG _003C_003E4__this;

		public FEGNPKKFDAC()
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

	private const string JJNFMFINDNE = "Complete";

	[CompilerGenerated]
	private NOIBENINIII JHOJJMHEFCC__BackingField;

	public Func<Vector3, Vector3> DIGBPALPCIE;

	private Vector3 MKEMAJFGGCH;

	private bool OFPAMCNLPGA;

	private bool BFBIBKIKMDA;

	private AJKNCHEJGEA LAFMKMOJHDC;

	private Action MKAJOPHLLJL;

	private uint LONBAHPGJLO;

	private static bool PPGFCJEIHGI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Image EKGKGMEMMGK;

	private Image PFDGNLCEPMH;

	private RectTransform ICKJNHOKGKA;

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

	private void KMGHMHKGFJP(bool IDHNLKIIHLM, bool KOIOGLNOFPH = false)
	{
		if ((IDHNLKIIHLM != OFPAMCNLPGA) | KOIOGLNOFPH)
		{
			IIELBLPBLKC.SetBool("Complete", IDHNLKIIHLM);
			OFPAMCNLPGA = IDHNLKIIHLM;
		}
	}

	public void HEIOIBOCHLK()
	{
		IOEKABCKFGD();
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.SetTrigger("FadeIn");
		IIELBLPBLKC.SetBool("Bool", BFBIBKIKMDA);
		IIELBLPBLKC.SetBool("Complete", OFPAMCNLPGA);
		OEDHOLMAHJC();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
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

	public void ENGADFKMDHK(bool LJFMEEHFADN, Action CEKENFBBGCO)
	{
		FEGNPKKFDAC CS_0024_003C_003E8__locals7 = new FEGNPKKFDAC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		IOEKABCKFGD();
		if (!LJFMEEHFADN)
		{
			CEKENFBBGCO?.Invoke();
			return;
		}
		MKAJOPHLLJL = CEKENFBBGCO;
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.SetTrigger("FadeOut");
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

	internal bool OEDHOLMAHJC()
	{
		bool flag = BFHNJOHEMDK.LHINNHIHNPD(((EGPOKHLBGIN != null) ? EGPOKHLBGIN.EECLMFDFDOC : null)?.KDILAFCPNBE ?? 0);
		if (ICKJNHOKGKA == null)
		{
			if (!PPGFCJEIHGI)
			{
				PPGFCJEIHGI = true;
				ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] interact dot ring node missing binding=mTrans_RoundLoop(预制体没有这个绑定,光圈永远亮不了;检查 ESMainInteractDotItem.prefab 的 LuaBindingNew 绑定表)");
			}
			return false;
		}
		ICKJNHOKGKA.KJKHOEOBEPE(flag);
		return flag;
	}

	public void KBIEPEIGKDF()
	{
		KMGHMHKGFJP(EGPOKHLBGIN.DIMLPEDMIBI.FOLIEJIAIGB.CFHCDPHLFGL);
		PKIHKAGABGH();
	}

	public void MLOGMAKDOEA(bool BBIDFCCAKMM)
	{
		BFBIBKIKMDA = BBIDFCCAKMM;
		IIELBLPBLKC.SetBool("Bool", BBIDFCCAKMM);
	}

	private void PKIHKAGABGH()
	{
		Vector3 zero = Vector3.zero;
		if (MKEMAJFGGCH != Vector3.zero || EGPOKHLBGIN.DIMLPEDMIBI.LBHIPPJPBMD == null)
		{
			zero = EGPOKHLBGIN.DIMLPEDMIBI.PECNJHLPLBO.transform.position + MKEMAJFGGCH;
		}
		else
		{
			EGPOKHLBGIN.DIMLPEDMIBI.LBHIPPJPBMD.NKILJLHMNNJ(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE);
			zero = DBJOIDADKOE.position;
		}
		IIOABMACGMK.position = DIGBPALPCIE(zero);
	}

	public OKAMLMKPLPG(Transform IIHMKDNGOAA, Func<Vector3, Vector3> HJFMEKNFHOF)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DIGBPALPCIE = HJFMEKNFHOF;
	}

	public void LLKKLGIOMMI(NOIBENINIII DKCCIKDMMLJ)
	{
		EGPOKHLBGIN = DKCCIKDMMLJ;
		PKIHKAGABGH();
		MLOGMAKDOEA(BBIDFCCAKMM: false);
		KMGHMHKGFJP(DKCCIKDMMLJ.DIMLPEDMIBI.FOLIEJIAIGB.CFHCDPHLFGL);
		OEDHOLMAHJC();
		AGHHMENBCAK(DKCCIKDMMLJ.DIMLPEDMIBI.FOLIEJIAIGB.OBBEFMNDGCK());
		MKEMAJFGGCH = DKCCIKDMMLJ.DIMLPEDMIBI.FOLIEJIAIGB.ADFJIOPPCGK;
		HEIOIBOCHLK();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		EKGKGMEMMGK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Dot");
		PFDGNLCEPMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Complete");
		ICKJNHOKGKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RoundLoop");
	}

	public void MHEEICBDOEE()
	{
		IOEKABCKFGD();
		KMGHMHKGFJP(IDHNLKIIHLM: false, KOIOGLNOFPH: true);
		ICKJNHOKGKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		DIGBPALPCIE = null;
		EGPOKHLBGIN = null;
	}
}
