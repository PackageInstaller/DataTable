using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class CIDDPPHIJKJ
{
	[CompilerGenerated]
	private float MAGILFAAMLL__BackingField;

	[CompilerGenerated]
	private Vector3 BHMMMLJOFFH__BackingField;

	[CompilerGenerated]
	private Vector3 EKIPBJKAMLJ__BackingField;

	[CompilerGenerated]
	private bool NONAIMALODG__BackingField;

	[CompilerGenerated]
	private bool BOFLDMELOOC__BackingField;

	private HashSet<CIDDPPHIJKJ> CEGMLJCKFFK;

	private BDMBBEEBBJP BPNAMLNEDMJ;

	private JCGLMLBPPML EHIJEAIKOCI;

	public Bounds LAKLPDAJBDB;

	[CompilerGenerated]
	private bool PFGJFAMGNLL__BackingField;

	public float EAEOCKOMKAO
	{
		[CompilerGenerated]
		get
		{
			return MAGILFAAMLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MAGILFAAMLL__BackingField = value;
		}
	}

	public Vector3 BEGGJMADLDC
	{
		[CompilerGenerated]
		get
		{
			return BHMMMLJOFFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHMMMLJOFFH__BackingField = value;
		}
	}

	public Vector3 BMNIOPGDFLO
	{
		[CompilerGenerated]
		get
		{
			return EKIPBJKAMLJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKIPBJKAMLJ__BackingField = value;
		}
	}

	public bool BPJPNHDIOGJ
	{
		[CompilerGenerated]
		get
		{
			return NONAIMALODG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NONAIMALODG__BackingField = value;
		}
	}

	public bool HNMCDKGMOMG
	{
		[CompilerGenerated]
		get
		{
			return BOFLDMELOOC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOFLDMELOOC__BackingField = value;
		}
	}

	public bool JHPBPHNNDNB
	{
		[CompilerGenerated]
		get
		{
			return PFGJFAMGNLL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PFGJFAMGNLL__BackingField = value;
		}
	}

	public bool MOBCBGGNBDI(CIDDPPHIJKJ KILFPECINGN)
	{
		return CEGMLJCKFFK?.Contains(KILFPECINGN) ?? false;
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (BPNAMLNEDMJ == null)
		{
			BGJMLJDBPEL();
		}
		else if ((BPNAMLNEDMJ.COAJIAIFHLN.NNIKPDKALCI - BEGGJMADLDC).sqrMagnitude > 0.1f)
		{
			BGJMLJDBPEL();
		}
	}

	public CIDDPPHIJKJ(BDMBBEEBBJP LHNLBNABPBD)
	{
		BPNAMLNEDMJ = LHNLBNABPBD;
		BPJPNHDIOGJ = false;
		BEGGJMADLDC = BPNAMLNEDMJ.COAJIAIFHLN.NNIKPDKALCI;
		BMNIOPGDFLO = BPNAMLNEDMJ.COAJIAIFHLN.EHHBOIHKAOJ;
		LAKLPDAJBDB = LHNLBNABPBD.KEKOHFNFHLG();
		EAEOCKOMKAO = BPNAMLNEDMJ.KKLLNAOJDIL;
		HNMCDKGMOMG = LHNLBNABPBD.BINOPALHLCI;
		DMAIBPDOCDD.JOFCDBFLMNO.BALIKEDDJNO.INAFBJKNNGD(this);
		if (HNMCDKGMOMG)
		{
			CEGMLJCKFFK = new HashSet<CIDDPPHIJKJ>();
		}
	}

	public void LPGHBBNLIFA()
	{
	}

	public void NEIDPFDFIKL(bool PIEJCMLCBBL, CIDDPPHIJKJ KILFPECINGN)
	{
		if (!HNMCDKGMOMG)
		{
			return;
		}
		if (CEGMLJCKFFK == null)
		{
			CEGMLJCKFFK = new HashSet<CIDDPPHIJKJ>();
		}
		_ = CEGMLJCKFFK?.Count;
		if (PIEJCMLCBBL)
		{
			if (CEGMLJCKFFK == null)
			{
				CEGMLJCKFFK = new HashSet<CIDDPPHIJKJ>();
			}
			CEGMLJCKFFK.Add(KILFPECINGN);
		}
		else
		{
			CEGMLJCKFFK?.Remove(KILFPECINGN);
		}
	}

	private void BGJMLJDBPEL()
	{
		BEGGJMADLDC = BPNAMLNEDMJ.COAJIAIFHLN.NNIKPDKALCI;
		BMNIOPGDFLO = new Vector3(BPNAMLNEDMJ.COAJIAIFHLN.NNIKPDKALCI.x, 0f, BPNAMLNEDMJ.COAJIAIFHLN.NNIKPDKALCI.z);
		LAKLPDAJBDB.center = BEGGJMADLDC;
		BOFNHPFILPG();
	}

	public void ANIMILJOMII(JCGLMLBPPML HNFOILAFMFH)
	{
		if (EHIJEAIKOCI != HNFOILAFMFH)
		{
			EHIJEAIKOCI = HNFOILAFMFH;
		}
	}

	private void BOFNHPFILPG()
	{
		EHIJEAIKOCI?.OODEOPKPCEB();
	}

	public void BGEOHDGJPOC()
	{
		BPJPNHDIOGJ = true;
		BOFNHPFILPG();
	}
}
