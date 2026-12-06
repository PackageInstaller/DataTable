using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LKODBJLPIEC
{
	public delegate GPNIMAEILFH EGEOJODBOOF(LKODBJLPIEC PPJAAMNHMJM, Func<GameObject> GHACMMMMLMJ);

	public delegate void LOBDEJOEIPN(GameObject LLJMDMEOLKJ);

	public delegate void IJMIEBJOPPP(GameObject LLJMDMEOLKJ, uint CGGKBCLLMFM);

	public delegate void GJMALGBCIKD(GameObject LLJMDMEOLKJ);

	[CompilerGenerated]
	private bool HHAKLOGDHJP__BackingField = true;

	[CompilerGenerated]
	private Vector3 OOJNGCGKHIC__BackingField = Vector3.zero;

	[CompilerGenerated]
	private Quaternion GFKHMGOOGIE__BackingField = Quaternion.identity;

	[CompilerGenerated]
	private Vector3 CLIEGGFJECI__BackingField = Vector3.one;

	public float NEBCDGGKCNO;

	[CompilerGenerated]
	private EGEOJODBOOF JDMOOMEPGKA__BackingField;

	[CompilerGenerated]
	private PIMILFHPNJI NHJIBNLHBHO__BackingField;

	[CompilerGenerated]
	private Vector3 BLMJBGALILB__BackingField = Vector3.zero;

	[CompilerGenerated]
	private Transform IENMILEGOPE__BackingField;

	[CompilerGenerated]
	private LOBDEJOEIPN IKECDFJBNEB__BackingField;

	[CompilerGenerated]
	private IJMIEBJOPPP FJLIAJEKJHC__BackingField;

	[CompilerGenerated]
	private GJMALGBCIKD OFNCGOPOBIF__BackingField;

	[CompilerGenerated]
	private PAIJACDGACI GLDEFIBNCPA__BackingField;

	[CompilerGenerated]
	private bool GNGDMLGANNF__BackingField;

	public bool IPLAMBACEFM
	{
		[CompilerGenerated]
		get
		{
			return HHAKLOGDHJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HHAKLOGDHJP__BackingField = value;
		}
	}

	public Vector3 LPNFECJHPAN
	{
		[CompilerGenerated]
		get
		{
			return OOJNGCGKHIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOJNGCGKHIC__BackingField = value;
		}
	}

	public Quaternion ENLOJFHHJKE
	{
		[CompilerGenerated]
		get
		{
			return GFKHMGOOGIE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFKHMGOOGIE__BackingField = value;
		}
	}

	public Vector3 JGBBEONIDIM
	{
		[CompilerGenerated]
		get
		{
			return CLIEGGFJECI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CLIEGGFJECI__BackingField = value;
		}
	}

	public EGEOJODBOOF OCHHDCADEIG
	{
		[CompilerGenerated]
		get
		{
			return JDMOOMEPGKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDMOOMEPGKA__BackingField = value;
		}
	}

	public PIMILFHPNJI MNLEAGCOEAI
	{
		[CompilerGenerated]
		get
		{
			return NHJIBNLHBHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHJIBNLHBHO__BackingField = value;
		}
	}

	public Vector3 ADFJIOPPCGK
	{
		[CompilerGenerated]
		get
		{
			return BLMJBGALILB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLMJBGALILB__BackingField = value;
		}
	}

	public Transform OOOGCOOALJL
	{
		[CompilerGenerated]
		get
		{
			return IENMILEGOPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IENMILEGOPE__BackingField = value;
		}
	}

	public LOBDEJOEIPN HBMPLKCDFJD
	{
		[CompilerGenerated]
		get
		{
			return IKECDFJBNEB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKECDFJBNEB__BackingField = value;
		}
	}

	public IJMIEBJOPPP MBHAFIFIHMN
	{
		[CompilerGenerated]
		get
		{
			return FJLIAJEKJHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FJLIAJEKJHC__BackingField = value;
		}
	}

	public GJMALGBCIKD DDNIPCHIHFH
	{
		[CompilerGenerated]
		get
		{
			return OFNCGOPOBIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OFNCGOPOBIF__BackingField = value;
		}
	}

	public PAIJACDGACI BPPGFOMCOOJ
	{
		[CompilerGenerated]
		get
		{
			return GLDEFIBNCPA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GLDEFIBNCPA__BackingField = value;
		}
	}

	public bool OPOAIHCAGCI
	{
		[CompilerGenerated]
		get
		{
			return GNGDMLGANNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNGDMLGANNF__BackingField = value;
		}
	}

	private GPNIMAEILFH FDPAGAOCAMK(LKODBJLPIEC PPJAAMNHMJM, Func<GameObject> GHACMMMMLMJ)
	{
		GameObject gameObject = GHACMMMMLMJ();
		if ((BPPGFOMCOOJ.FHFJIOILILC?.Invoke() ?? false) | !gameObject | (!OOOGCOOALJL && BPPGFOMCOOJ.MEAONFEGEPP == null))
		{
			return GPNIMAEILFH.BGBEDNPKFLK();
		}
		gameObject.transform.position = (BPPGFOMCOOJ.MEAONFEGEPP?.Invoke() ?? OOOGCOOALJL.position) + ADFJIOPPCGK;
		if (BPPGFOMCOOJ.DONONKGOCEO && (bool)OOOGCOOALJL)
		{
			gameObject.transform.rotation = OOOGCOOALJL.rotation;
		}
		return GPNIMAEILFH.BGBEDNPKFLK();
	}

	public LKODBJLPIEC HJBMIDNHHHF(float NLEPJEHDPIN)
	{
		JGBBEONIDIM = Vector3.one * NLEPJEHDPIN;
		return this;
	}

	public LKODBJLPIEC PCBPCICLONK(EGEOJODBOOF GMKCOONCBIG)
	{
		OCHHDCADEIG = GMKCOONCBIG;
		return this;
	}

	public void JELIKOLHBCM(bool MJGGODBMELI)
	{
		OPOAIHCAGCI = MJGGODBMELI;
	}

	public LKODBJLPIEC OFODMNLFFGO(Vector3 HIBJHKBGELE)
	{
		LPNFECJHPAN = HIBJHKBGELE;
		return this;
	}

	public LKODBJLPIEC HJBMIDNHHHF(Vector3 NLEPJEHDPIN)
	{
		JGBBEONIDIM = NLEPJEHDPIN;
		return this;
	}

	public LKODBJLPIEC IDOJMDGPIGG(float CKMIGLNLFDP)
	{
		NEBCDGGKCNO = CKMIGLNLFDP;
		return this;
	}

	public LKODBJLPIEC HDNJLHOLMJD(PIMILFHPNJI MNLEAGCOEAI)
	{
		this.MNLEAGCOEAI = MNLEAGCOEAI;
		return this;
	}

	public LKODBJLPIEC BHIFBGJNJAE(LOBDEJOEIPN IDIEAIGOGMJ)
	{
		HBMPLKCDFJD = IDIEAIGOGMJ;
		return this;
	}

	public LKODBJLPIEC NFKFLPOIKDB(PAIJACDGACI FKFJGGJJNIP)
	{
		BPPGFOMCOOJ = FKFJGGJJNIP;
		return this;
	}

	public LKODBJLPIEC JDMGIKDBCFG(IJMIEBJOPPP LEIGMIBJIPM)
	{
		MBHAFIFIHMN = LEIGMIBJIPM;
		return this;
	}

	public void NIJCKENBIHJ()
	{
		IPLAMBACEFM = true;
		NEBCDGGKCNO = 0f;
		LPNFECJHPAN = Vector3.zero;
		ENLOJFHHJKE = Quaternion.identity;
		JGBBEONIDIM = Vector3.one;
		OCHHDCADEIG = null;
		MBHAFIFIHMN = null;
		HBMPLKCDFJD = null;
		DDNIPCHIHFH = null;
		OOOGCOOALJL = null;
		BPPGFOMCOOJ = PAIJACDGACI.KFEPNBEHGIC;
		MNLEAGCOEAI = PIMILFHPNJI.None;
		ADFJIOPPCGK = Vector3.zero;
	}

	public LKODBJLPIEC JEMOFFGIFJH(Vector3 MKEMAJFGGCH)
	{
		ADFJIOPPCGK = MKEMAJFGGCH;
		return this;
	}

	public LKODBJLPIEC HHENKMBDAJB(Transform GFNPAGLLMBF)
	{
		OOOGCOOALJL = GFNPAGLLMBF;
		OCHHDCADEIG = FDPAGAOCAMK;
		return this;
	}

	public LKODBJLPIEC IIGGDJBKMMC(bool ECACABAAFDJ)
	{
		IPLAMBACEFM = ECACABAAFDJ;
		return this;
	}

	public LKODBJLPIEC IFDBBJGNGHE(GJMALGBCIKD MMBHNNOPFIP)
	{
		DDNIPCHIHFH = MMBHNNOPFIP;
		return this;
	}

	public LKODBJLPIEC DAJCABMLFJK(Quaternion POBNEHJCFBH)
	{
		ENLOJFHHJKE = POBNEHJCFBH;
		return this;
	}
}
