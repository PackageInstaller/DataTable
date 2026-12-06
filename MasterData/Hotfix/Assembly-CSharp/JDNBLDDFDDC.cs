using System.Runtime.CompilerServices;
using GF2.Audio.Component;
using UnityEngine;

public class JDNBLDDFDDC
{
	[CompilerGenerated]
	private uint ENDPNENHCKO__BackingField;

	[CompilerGenerated]
	private GameObject HIIIIMDKHDA__BackingField;

	private GJOBGFIHDBG JEKBCECGHJP;

	private float OELLPPEOGOG;

	private float NEBCDGGKCNO;

	private float MKLGCENPBKL;

	[CompilerGenerated]
	private LKODBJLPIEC GGKOCFGGGNG__BackingField;

	[CompilerGenerated]
	private bool DOBMPNDGFOC__BackingField = true;

	private bool GAOMNLLFKOC;

	private bool IHFNNGEKEBJ;

	private ParticleSystem[] JHCBBHFNIHJ;

	private EffectAudioComponent PENIDCGNAAH;

	private DDKHKDCPDBL LEJECHJCLNE;

	public uint DCKACMOPKFL
	{
		[CompilerGenerated]
		get
		{
			return ENDPNENHCKO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENDPNENHCKO__BackingField = value;
		}
	}

	private GameObject AIENIJMIGFB
	{
		[CompilerGenerated]
		get
		{
			return HIIIIMDKHDA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HIIIIMDKHDA__BackingField = value;
		}
	}

	public LKODBJLPIEC PPJAAMNHMJM
	{
		[CompilerGenerated]
		get
		{
			return GGKOCFGGGNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGKOCFGGGNG__BackingField = value;
		}
	}

	public bool OGIBJMPHBCJ
	{
		[CompilerGenerated]
		get
		{
			return DOBMPNDGFOC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DOBMPNDGFOC__BackingField = value;
		}
	}

	private void EAAPLENKCDN(DDKHKDCPDBL PLDNADKNAIA)
	{
		if (PLDNADKNAIA != LEJECHJCLNE)
		{
			if (PLDNADKNAIA == DDKHKDCPDBL.Pause)
			{
				AOFGABFONCM();
			}
			LEJECHJCLNE = PLDNADKNAIA;
		}
	}

	public void CAICMOOJMJJ(bool ECACABAAFDJ)
	{
		IHFNNGEKEBJ = ECACABAAFDJ;
	}

	private void HFMFJDMHDNO()
	{
		AIENIJMIGFB = JEKBCECGHJP.KIOMHMGBHLJ();
	}

	public void OOBMAFNFHCM()
	{
		MKLGCENPBKL = OELLPPEOGOG;
	}

	public void FKFFIEMHIBP(uint CGGKBCLLMFM, GJOBGFIHDBG JEKBCECGHJP, float NIIFDJDJMNP, LKODBJLPIEC PPJAAMNHMJM)
	{
		DCKACMOPKFL = CGGKBCLLMFM;
		OGIBJMPHBCJ = false;
		this.JEKBCECGHJP = JEKBCECGHJP;
		HFMFJDMHDNO();
		JHCBBHFNIHJ = AIENIJMIGFB.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		PENIDCGNAAH = AIENIJMIGFB.GetComponent<EffectAudioComponent>();
		if (PPJAAMNHMJM.OPOAIHCAGCI)
		{
			ParticleSystem[] jHCBBHFNIHJ = JHCBBHFNIHJ;
			for (int i = 0; i < jHCBBHFNIHJ.Length; i++)
			{
				ParticleSystem.MainModule main = jHCBBHFNIHJ[i].main;
				main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
			}
		}
		this.PPJAAMNHMJM = PPJAAMNHMJM;
		IHFNNGEKEBJ = false;
		AIENIJMIGFB.transform.position = PPJAAMNHMJM.LPNFECJHPAN + PPJAAMNHMJM.ADFJIOPPCGK;
		AIENIJMIGFB.transform.rotation = PPJAAMNHMJM.ENLOJFHHJKE;
		AIENIJMIGFB.transform.localScale = PPJAAMNHMJM.JGBBEONIDIM;
		NEBCDGGKCNO = PPJAAMNHMJM.NEBCDGGKCNO;
		OELLPPEOGOG = (MKLGCENPBKL = NIIFDJDJMNP + NEBCDGGKCNO);
		GAOMNLLFKOC = NIIFDJDJMNP <= 0f;
		LEJECHJCLNE = DDKHKDCPDBL.Playing;
		Update(0.01f);
	}

	private GameObject AHNMIJBCNMN()
	{
		if (AIENIJMIGFB == null)
		{
			HFMFJDMHDNO();
		}
		return AIENIJMIGFB;
	}

	internal void Update(float PHLIBECGKMO)
	{
		if (OGIBJMPHBCJ)
		{
			return;
		}
		if (NEBCDGGKCNO >= 0f)
		{
			NEBCDGGKCNO -= PHLIBECGKMO;
			if (NEBCDGGKCNO <= 0f && PPJAAMNHMJM != null)
			{
				PPJAAMNHMJM?.HBMPLKCDFJD?.Invoke(AIENIJMIGFB);
				CAICMOOJMJJ(PPJAAMNHMJM.IPLAMBACEFM);
			}
		}
		if (!GAOMNLLFKOC && MKLGCENPBKL > 0f)
		{
			MKLGCENPBKL -= PHLIBECGKMO;
			if (MKLGCENPBKL <= 0f)
			{
				OGIBJMPHBCJ = true;
				return;
			}
		}
		if (!(NEBCDGGKCNO <= 0f))
		{
			return;
		}
		if (AIENIJMIGFB != null && AIENIJMIGFB.gameObject.activeInHierarchy != IHFNNGEKEBJ)
		{
			bool activeSelf = AIENIJMIGFB.gameObject.activeSelf;
			AIENIJMIGFB.gameObject.SetActive(IHFNNGEKEBJ);
			if (IHFNNGEKEBJ && !activeSelf)
			{
				DKHJHPCBNON();
			}
		}
		DDKHKDCPDBL pLDNADKNAIA = (PPJAAMNHMJM.OCHHDCADEIG?.Invoke(PPJAAMNHMJM, AHNMIJBCNMN))?.LEJECHJCLNE ?? DDKHKDCPDBL.Playing;
		EAAPLENKCDN(pLDNADKNAIA);
	}

	public void DKHJHPCBNON()
	{
		if (PENIDCGNAAH != null)
		{
			PENIDCGNAAH.PADJHECFOCO();
		}
	}

	public void GLEINKOLFOA(string GMNJLOKJGLP)
	{
		int num = AIENIJMIGFB.name.IndexOf('[');
		string text = ((num > 0) ? AIENIJMIGFB.name.Substring(0, num) : AIENIJMIGFB.name);
		AIENIJMIGFB.name = text + "[" + GMNJLOKJGLP + "]";
	}

	public void GBCNPCHKCBF()
	{
		DCKACMOPKFL = 0u;
		PPJAAMNHMJM.DDNIPCHIHFH?.Invoke(AIENIJMIGFB);
		OGIBJMPHBCJ = true;
		AOFGABFONCM();
		JEKBCECGHJP = null;
		MKLGCENPBKL = 0f;
		PPJAAMNHMJM.NIJCKENBIHJ();
		PPJAAMNHMJM = null;
	}

	public bool LFELNGAODKL(out GameObject BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ = AIENIJMIGFB;
		return BPNAMLNEDMJ != null;
	}

	private void AOFGABFONCM()
	{
		if (!(AIENIJMIGFB == null))
		{
			AIENIJMIGFB.gameObject.SetActive(value: false);
			JEKBCECGHJP?.GCOIBHGFMOC(AIENIJMIGFB);
			AIENIJMIGFB = null;
		}
	}
}
