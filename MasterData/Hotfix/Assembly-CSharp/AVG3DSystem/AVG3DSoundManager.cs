using System;
using System.Collections.Generic;
using CriWare;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DSoundManager : MonoBehaviour
{
	public enum EEBJNPFCLND
	{
		Add,
		Replay,
		NotPlaySame
	}

	public const string IdBgm = "BGM";

	public const string IdAmbience = "Ambience";

	public const string IdVoice = "Voice";

	public const string IdSe = "Se";

	private CGHNMOHPFKI HLIPHBIPNJE;

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	private SoundEvent onChangeVoiceCharacter = new SoundEvent();

	private static List<string> AMPNGNAIHPJ = new List<string>();

	[Range(0f, 1f)]
	[SerializeField]
	private float masterVolume = 1f;

	[SerializeField]
	private float defaultFadeTime = 0.2f;

	[SerializeField]
	private float defaultVoiceFadeTime = 0.05f;

	[SerializeField]
	private float defaultFadeOutDelay;

	private string IDAGJOBPCJG = "";

	public CGHNMOHPFKI BJFDOJOFELG
	{
		get
		{
			if (HLIPHBIPNJE == null)
			{
				if (HLIPHBIPNJE == null)
				{
					HLIPHBIPNJE = new CGHNMOHPFKI();
				}
				HLIPHBIPNJE.LPGHBBNLIFA(this, engine);
			}
			return HLIPHBIPNJE;
		}
		set
		{
			HLIPHBIPNJE = value;
		}
	}

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public SoundEvent KOPFMFNGIPO => onChangeVoiceCharacter;

	public float IPJIKGHPDKK
	{
		get
		{
			return masterVolume;
		}
		set
		{
			masterVolume = value;
		}
	}

	public float GHAMIEBONEH
	{
		get
		{
			return BJFDOJOFELG.LNNPDPEIKBE("BGM");
		}
		set
		{
			BJFDOJOFELG.DKINKHBIMJB("BGM", value);
		}
	}

	public float OAJELCGKMLO
	{
		get
		{
			return BJFDOJOFELG.LNNPDPEIKBE("Ambience");
		}
		set
		{
			BJFDOJOFELG.DKINKHBIMJB("Ambience", value);
		}
	}

	public float EAPADKONJHK
	{
		get
		{
			return BJFDOJOFELG.LNNPDPEIKBE("Se");
		}
		set
		{
			BJFDOJOFELG.DKINKHBIMJB("Se", value);
		}
	}

	public float LHOOMAOCKKK
	{
		get
		{
			return defaultFadeTime;
		}
		set
		{
			HJIGDNMNFEK(ref defaultFadeTime, value);
		}
	}

	public float CHGIPKLGPHE
	{
		get
		{
			return defaultVoiceFadeTime;
		}
		set
		{
			HJIGDNMNFEK(ref defaultVoiceFadeTime, value);
		}
	}

	public float BCBAKHADJOH
	{
		get
		{
			return defaultFadeOutDelay;
		}
		set
		{
			HJIGDNMNFEK(ref defaultFadeOutDelay, value);
		}
	}

	public void DEIOFPKNACI(string MHCLLDKNEPE, string HEBLKCKHGKI, float NGIIIJKBPKB, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.LGMOBLADNLB(MHCLLDKNEPE, HEBLKCKHGKI, NGIIIJKBPKB, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void BEFNMNLMCHN(string MHCLLDKNEPE, string NKBLLIDEIHL, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.OFCHJEBIIKP(MHCLLDKNEPE, NKBLLIDEIHL, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void GDABKKONKLA(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.JPBLGBOBBFJ("BGM", CCKHCDELPPB, LDFDKFBCNIF);
	}

	public bool OHINMFJJNOM(string NKBLLIDEIHL)
	{
		return BJFDOJOFELG.GCKEKIHDCJN("BGM", NKBLLIDEIHL);
	}

	private void OnDestroy()
	{
	}

	internal void HEAHGBMBIPL()
	{
		BJFDOJOFELG.FANBMNGPLKC();
	}

	public void AHLADIMICNF(string NKBLLIDEIHL, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.OFCHJEBIIKP("BGM", NKBLLIDEIHL, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void IKBOJEHNEGJ()
	{
		BJFDOJOFELG.IKBOJEHNEGJ();
	}

	public void BDMJNEDNEBM(string DCILFHENEEI, string JLJHBKBMGJD, Action NBMEINEPCOJ)
	{
		BDMJNEDNEBM(new IEHHEHJBPHN(DCILFHENEEI, JLJHBKBMGJD), NBMEINEPCOJ);
	}

	public void NIJCKENBIHJ()
	{
		IDAGJOBPCJG = "";
		GNMNHCFGKOP();
		BJFDOJOFELG.HHBIKEHCDKD();
		BJFDOJOFELG.NIJCKENBIHJ();
	}

	public bool AKNCNKBEOHM(string DCILFHENEEI = "")
	{
		if (DCILFHENEEI == "")
		{
			return BJFDOJOFELG.HPHLHELIIKB();
		}
		return BJFDOJOFELG.AKNCNKBEOHM(DCILFHENEEI);
	}

	public void BDMJNEDNEBM(IEHHEHJBPHN DMLAAAJAFLL, Action NBMEINEPCOJ)
	{
		BJFDOJOFELG.BDMJNEDNEBM(DMLAAAJAFLL, NBMEINEPCOJ);
	}

	public void BMGCBKGGNKO(string MHCLLDKNEPE, JLBBEPHMIJN NLGDJMBOBMP, Action NBMEINEPCOJ = null)
	{
		if (NLGDJMBOBMP != null)
		{
			if (!AMPNGNAIHPJ.Contains(NLGDJMBOBMP.EMBEHNAEIKB))
			{
				AMPNGNAIHPJ.Add(NLGDJMBOBMP.EMBEHNAEIKB);
			}
			BJFDOJOFELG.PADJHECFOCO(MHCLLDKNEPE, NLGDJMBOBMP.CAHGGECFOEM, NLGDJMBOBMP, NLGDJMBOBMP.EOCLGAGKOFJ, NLGDJMBOBMP.KKNGKHIDOMM, NBMEINEPCOJ);
		}
	}

	public void JNOHMIOKFFE()
	{
		BJFDOJOFELG.JNOHMIOKFFE();
	}

	public bool CDOCKMELIGI(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		return BJFDOJOFELG.GCKEKIHDCJN(MHCLLDKNEPE, NKBLLIDEIHL);
	}

	public void GNMNHCFGKOP()
	{
		foreach (string item in AMPNGNAIHPJ)
		{
			CriAtom.RemoveCueSheet(item);
		}
		AMPNGNAIHPJ.Clear();
	}

	private bool HJIGDNMNFEK(ref float NGIIIJKBPKB, float IMBDBDFDNLH)
	{
		if (Mathf.Approximately(NGIIIJKBPKB, IMBDBDFDNLH))
		{
			return false;
		}
		NGIIIJKBPKB = IMBDBDFDNLH;
		return true;
	}

	public void NBHMHMBKFDF(JLBBEPHMIJN NLGDJMBOBMP, Action NBMEINEPCOJ = null)
	{
		if (NLGDJMBOBMP != null)
		{
			BJFDOJOFELG.PADJHECFOCO("BGM", NLGDJMBOBMP.CAHGGECFOEM, NLGDJMBOBMP, NLGDJMBOBMP.EOCLGAGKOFJ, NLGDJMBOBMP.KKNGKHIDOMM, NBMEINEPCOJ);
		}
	}

	public void KNBHKGAKJKM(string MHCLLDKNEPE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.JPBLGBOBBFJ(MHCLLDKNEPE, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void HHBIKEHCDKD()
	{
		BJFDOJOFELG.HHBIKEHCDKD();
	}

	public void OJGPLPGIMMC()
	{
		if (!(IDAGJOBPCJG == ""))
		{
			BJFDOJOFELG.OCNJLECMIPN(IDAGJOBPCJG, null);
			IDAGJOBPCJG = "";
		}
	}

	internal void JNGEEGEOFCI()
	{
		BJFDOJOFELG.EKELMLFAEFL();
	}

	public void LMDKMHLOAPB(string JLJHBKBMGJD, Action NBMEINEPCOJ)
	{
		IDAGJOBPCJG = JLJHBKBMGJD;
		BJFDOJOFELG.LMDKMHLOAPB(JLJHBKBMGJD, NBMEINEPCOJ);
	}

	public bool HKILHFBIHCB(List<string> NMGKLFFKHLN)
	{
		if (NMGKLFFKHLN == null || NMGKLFFKHLN.Count == 0)
		{
			return BJFDOJOFELG.HPHLHELIIKB();
		}
		foreach (string item in NMGKLFFKHLN)
		{
			if (BJFDOJOFELG.AKNCNKBEOHM(item))
			{
				return true;
			}
		}
		return false;
	}

	public void OCNJLECMIPN(string JLJHBKBMGJD, Action NBMEINEPCOJ)
	{
		BJFDOJOFELG.OCNJLECMIPN(JLJHBKBMGJD, NBMEINEPCOJ);
	}

	public void NIFKNICFMKK(string DCILFHENEEI)
	{
		BJFDOJOFELG.NIFKNICFMKK(DCILFHENEEI);
	}

	public void FLJKKDKPDPB(string MHCLLDKNEPE, float NGIIIJKBPKB, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BJFDOJOFELG.FLJKKDKPDPB(MHCLLDKNEPE, NGIIIJKBPKB, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void KLCGGHHIPHJ()
	{
		BJFDOJOFELG.KFLEFBPLAMI();
	}
}
