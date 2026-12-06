using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class GJMCJGDHEHA
{
	[CompilerGenerated]
	private sealed class LKPCJCEACAN
	{
		public GJMCJGDHEHA _003C_003E4__this;

		public Action action;

		internal void KKGACJKLKEC(object obj)
		{
			_003C_003E4__this.IGGJIGCDGHA = null;
			_003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: false);
			action?.Invoke();
		}

		public LKPCJCEACAN()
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

	private RectTransform CIKOMNEDFOD;

	private FDIFMILBCJG EKAJDDOFFMD;

	private AJKNCHEJGEA IGGJIGCDGHA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private RectTransform DDKJEHBNIIB;

	public void MHEEICBDOEE()
	{
		EKAJDDOFFMD = null;
	}

	public void KBIEPEIGKDF()
	{
		HHOHPHEFKBK();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IDJOLHPECMD && IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.CMDIPCEEPHO();
			CCCEDIBMMAM();
		}
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JANPNHLNOEB(float DHGMFPJDFNG, bool HNCOOLDLPDC)
	{
		Vector3 eulerAngles = DDKJEHBNIIB.eulerAngles;
		DDKJEHBNIIB.eulerAngles = new Vector3(eulerAngles.x, eulerAngles.y, DHGMFPJDFNG);
	}

	private void AKPGFBCHOBE()
	{
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	public void CJINIBIHACP(LCCMNPBEFNE BLBAOLKJKLI)
	{
		EKAJDDOFFMD = BLBAOLKJKLI.IFOMOCJCIDD;
		PEKELOGCMPI((int)BLBAOLKJKLI.PAKHDKHBEEG);
		JANPNHLNOEB(BLBAOLKJKLI.IONGNCKDGBP, HNCOOLDLPDC: false);
		HHOHPHEFKBK();
	}

	public void PEKELOGCMPI(int BHCGKACPHII)
	{
		IIELBLPBLKC.SetInteger("Intensity", BHCGKACPHII);
	}

	public GJMCJGDHEHA(Transform IIHMKDNGOAA, RectTransform NMMILDIJDLE)
	{
		CIKOMNEDFOD = NMMILDIJDLE;
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void HHOHPHEFKBK()
	{
		Vector3 position = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL.DIMLPEDMIBI.FMFKPIGFEJD.position;
		DDKJEHBNIIB.position = DNGPEKOHODC.MNMEJDLPJMH(position, CIKOMNEDFOD);
	}

	private void CCCEDIBMMAM()
	{
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.SetTrigger("FadeIn");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
	}

	public void KNFFPJOJBEL(Action EKKHGACDHMG)
	{
		LKPCJCEACAN CS_0024_003C_003E8__locals5 = new LKPCJCEACAN();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.action = EKKHGACDHMG;
		float pBJNMIALFIJ = 0.24f;
		AKPGFBCHOBE();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object obj) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.IGGJIGCDGHA = null;
			CS_0024_003C_003E8__locals5._003C_003E4__this.AGHHMENBCAK(IDJOLHPECMD: false);
			CS_0024_003C_003E8__locals5.action?.Invoke();
		});
	}
}
