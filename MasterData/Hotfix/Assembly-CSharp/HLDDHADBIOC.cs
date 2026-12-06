using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLDDHADBIOC
{
	[CompilerGenerated]
	private sealed class GFKFJJGBLIE
	{
		public HLDDHADBIOC _003C_003E4__this;

		public bool show;

		public GFKFJJGBLIE()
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

		internal void KAPHKJCBIBL(object o)
		{
			_003C_003E4__this.DAJCDMAMFBD = null;
			_003C_003E4__this.IIOABMACGMK.gameObject.JMHGAPHAOEO(show);
			_003C_003E4__this.NIFEOCHIIDD?.Invoke();
			_003C_003E4__this.NIFEOCHIIDD = null;
		}
	}

	private AJKNCHEJGEA DAJCDMAMFBD;

	private Action NIFEOCHIIDD;

	private bool KKBCBNIJACK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Text CGGEMOFEJLN;

	private Image GCLAMIDCKEG;

	private RectTransform EFOIDMODOFM;

	private RectTransform CMKLGAFEKJI;

	public void ADAPIJOPOJG(Sprite IFECOKPIPNB)
	{
		AGAKLCLLJEN.JCDBOJLIDBB(GCLAMIDCKEG, IFECOKPIPNB);
		AGAKLCLLJEN.FPNPPHIPMGF(EFOIDMODOFM, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(CMKLGAFEKJI, ECACABAAFDJ: true);
		MAKBPEKBKHE();
	}

	private void PBFLHECOFDL()
	{
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.CMDIPCEEPHO();
			DAJCDMAMFBD = null;
		}
	}

	[CompilerGenerated]
	private void GJLBEJOGIGH(object BPNAMLNEDMJ)
	{
		DAJCDMAMFBD = null;
		CBHJCCBEFAG();
		AGHHMENBCAK(IDJOLHPECMD: false, NPCFOODEEHO: true);
	}

	private void CBHJCCBEFAG()
	{
		AGAKLCLLJEN.CIAEDPEJOJI(IIELBLPBLKC, "FadeOut");
	}

	public void GGMBBFPLMHH()
	{
		PBFLHECOFDL();
		AGHHMENBCAK(IDJOLHPECMD: false);
		NIFEOCHIIDD = null;
	}

	public void CAHHANAPPPC(float LMPKNNDBFFF, Action NIFEOCHIIDD)
	{
		PBFLHECOFDL();
		this.NIFEOCHIIDD = NIFEOCHIIDD;
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LMPKNNDBFFF, (object BPNAMLNEDMJ) =>
		{
			DAJCDMAMFBD = null;
			CBHJCCBEFAG();
			AGHHMENBCAK(IDJOLHPECMD: false, NPCFOODEEHO: true);
		});
		FKNEKFGFDML();
	}

	private void FKNEKFGFDML()
	{
		if (DAJCDMAMFBD != null)
		{
			if (KKBCBNIJACK)
			{
				DAJCDMAMFBD.GGEDAFGGFOG();
			}
			else
			{
				DAJCDMAMFBD.IJMGCDPDGDA();
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		CGGEMOFEJLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chat");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EFOIDMODOFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChat");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
	}

	public void LCICEPNFNDK(bool LFPOKKAEMHH)
	{
		if (KKBCBNIJACK != LFPOKKAEMHH)
		{
			KKBCBNIJACK = LFPOKKAEMHH;
			FKNEKFGFDML();
		}
	}

	public void MHEEICBDOEE()
	{
		GGMBBFPLMHH();
	}

	private void MAKBPEKBKHE()
	{
		AGAKLCLLJEN.FPNPPHIPMGF(IIELBLPBLKC, ECACABAAFDJ: false);
		AGAKLCLLJEN.FPNPPHIPMGF(IIELBLPBLKC, ECACABAAFDJ: true);
	}

	public HLDDHADBIOC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD, bool NPCFOODEEHO = false)
	{
		GFKFJJGBLIE CS_0024_003C_003E8__locals9 = new GFKFJJGBLIE();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.show = IDJOLHPECMD;
		if (CS_0024_003C_003E8__locals9.show || !NPCFOODEEHO)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals9.show);
			return;
		}
		PBFLHECOFDL();
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.17f, (object o) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.DAJCDMAMFBD = null;
			CS_0024_003C_003E8__locals9._003C_003E4__this.IIOABMACGMK.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals9.show);
			CS_0024_003C_003E8__locals9._003C_003E4__this.NIFEOCHIIDD?.Invoke();
			CS_0024_003C_003E8__locals9._003C_003E4__this.NIFEOCHIIDD = null;
		});
		FKNEKFGFDML();
	}

	public void ADAPIJOPOJG(string IDEKEJKJHCI)
	{
		AGAKLCLLJEN.MEGBENKDIPG(CGGEMOFEJLN, IDEKEJKJHCI);
		AGAKLCLLJEN.FPNPPHIPMGF(EFOIDMODOFM, ECACABAAFDJ: true);
		AGAKLCLLJEN.FPNPPHIPMGF(CMKLGAFEKJI, ECACABAAFDJ: false);
		MAKBPEKBKHE();
	}
}
