using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBGGBKOMPAH
{
	private const float IHIKFBDAHHH = 50f;

	private readonly Sprite JCNGJACKFHA;

	private readonly Vector3 GHHJCLBAHLI;

	private bool HLPNLFIMGKD;

	[CompilerGenerated]
	private bool NFMAGGFENAI__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Image GBPKIOJKBPO;

	private Image DMNCJAGECHH;

	public bool FEBBNCACOOE
	{
		[CompilerGenerated]
		get
		{
			return NFMAGGFENAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFMAGGFENAI__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
		FEBBNCACOOE = false;
		HLPNLFIMGKD = false;
		LHJOGKCFBBF();
		NIEPBAHFJHB();
		DMNCJAGECHH.sprite = JCNGJACKFHA;
	}

	public void NIEPBAHFJHB()
	{
		IIOABMACGMK.localPosition = GHHJCLBAHLI;
	}

	private void LHJOGKCFBBF()
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(FEBBNCACOOE && HLPNLFIMGKD);
	}

	public JBGGBKOMPAH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JCNGJACKFHA = DMNCJAGECHH.sprite;
		GHHJCLBAHLI = IIOABMACGMK.localPosition;
	}

	public void GLIOLBKKDPA(Vector3 PCGKPCBFEPI)
	{
		IIOABMACGMK.position = PCGKPCBFEPI;
		IIOABMACGMK.localPosition += Vector3.up * 50f;
	}

	private Sprite MPKILOAJFAB(string PNGCMDKCJHK)
	{
		if (!string.IsNullOrEmpty(PNGCMDKCJHK))
		{
			Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB(PNGCMDKCJHK);
			if (sprite != null)
			{
				return sprite;
			}
		}
		return JCNGJACKFHA;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		FEBBNCACOOE = IDJOLHPECMD;
		LHJOGKCFBBF();
	}

	public void LPPAJJGAGKC(JNPPBMJHIBP DCNCKLOKFJM, KLHLNPFLBCH JDHFDOCGBMJ, string HBPIEBIEHGL = null)
	{
		if (DCNCKLOKFJM == JNPPBMJHIBP.None)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		bool flag = OOJNGADBFIK.DDKIEOPNEJF(JDHFDOCGBMJ, DCNCKLOKFJM, out var ONKHCFCMHDE) && !string.IsNullOrEmpty(ONKHCFCMHDE.MDNDIBPPOFD);
		if (DCNCKLOKFJM != JNPPBMJHIBP.CanInteract && !flag)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		string pNGCMDKCJHK = ((DCNCKLOKFJM == JNPPBMJHIBP.CanInteract) ? HBPIEBIEHGL : ONKHCFCMHDE.MDNDIBPPOFD);
		GBPKIOJKBPO.color = ONKHCFCMHDE.BBNGAJEBFHD;
		DMNCJAGECHH.color = ONKHCFCMHDE.BBNGAJEBFHD;
		DMNCJAGECHH.sprite = MPKILOAJFAB(pNGCMDKCJHK);
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
	}

	public void GGMBBFPLMHH()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void LIKJEBHKJPC(bool IKJOHEINOBO)
	{
		if (HLPNLFIMGKD != IKJOHEINOBO)
		{
			HLPNLFIMGKD = IKJOHEINOBO;
			LHJOGKCFBBF();
		}
	}

	public bool DINDAGPDFAE(GHCJGELIJML BBBCBJOMFIE)
	{
		if (BBBCBJOMFIE == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return false;
		}
		if (!OOJNGADBFIK.DDKIEOPNEJF(BBBCBJOMFIE, out var ONKHCFCMHDE) || string.IsNullOrEmpty(ONKHCFCMHDE.MDNDIBPPOFD))
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return false;
		}
		string mDNDIBPPOFD = ONKHCFCMHDE.MDNDIBPPOFD;
		GBPKIOJKBPO.color = ONKHCFCMHDE.BBNGAJEBFHD;
		DMNCJAGECHH.color = ONKHCFCMHDE.BBNGAJEBFHD;
		DMNCJAGECHH.sprite = MPKILOAJFAB(mDNDIBPPOFD);
		AGHHMENBCAK(IDJOLHPECMD: true);
		return true;
	}
}
