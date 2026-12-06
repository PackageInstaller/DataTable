using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class IDMJPDKAIOJ : NNOCOMOKKFG, OGOOAPNGNEF, OMGFOELOPJF
{
	private static GameObject JKGCGJEILDL;

	private bool DEIKMOAGIAN;

	private PKGPMIOMOAG ECCENDKEECD = new PKGPMIOMOAG();

	private GIDFNBGBEDL BKBECJGLENL = new GIDFNBGBEDL();

	private OJEIOECCPAD GEIMFPKOPJO = new OJEIOECCPAD();

	private MCEHLBKNEFF CFPEOEIKNEJ = new MCEHLBKNEFF();

	private HashSet<string> BGFCEDIIGBA;

	public static Transform MEEDMDMIPFM => JKGCGJEILDL?.transform;

	private MGNMFJGEPLJ EKIFDOHFGPC(string BEDLNMOFOIA, bool BDJPAHOAAIP)
	{
		MGNMFJGEPLJ JEKBCECGHJP = null;
		if (ECCENDKEECD.CDCHNFLEAFH(BEDLNMOFOIA, out JEKBCECGHJP))
		{
			return JEKBCECGHJP;
		}
		if (!BDJPAHOAAIP)
		{
			return null;
		}
		return ECCENDKEECD.OKDEMNGGCML(BEDLNMOFOIA, BKBECJGLENL, MEEDMDMIPFM);
	}

	public void JGAOGPNHHEG(MemoryControl.Config JJDBINEHHEK)
	{
		ECCENDKEECD.DLDDHPBMDOA(JJDBINEHHEK.PoolIdleTime);
	}

	public void IDJLLAONGIH(string BEDLNMOFOIA, int CLAJAFLEIKJ, int AOMCFPFOEJK, Action<FPMAOCPFJND> MHPLHBABBFE = null)
	{
		EKIFDOHFGPC(BEDLNMOFOIA, BDJPAHOAAIP: true).OLBIPIIPIOE(CLAJAFLEIKJ, AOMCFPFOEJK, MHPLHBABBFE);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (DEIKMOAGIAN)
		{
			CFPEOEIKNEJ.GIPCNPLCIAG(PHLIBECGKMO);
			GEIMFPKOPJO.IBHOAMOPHFO(PHLIBECGKMO);
		}
	}

	public void EJMLGJGJEKE(string LJOKKHADJFE, OLOEHHMJKBF DKAEPOJLGIC, NHEGBAKNBNO BLBAOLKJKLI = null)
	{
		CFPEOEIKNEJ.EJMLGJGJEKE(LJOKKHADJFE, DKAEPOJLGIC, BLBAOLKJKLI);
	}

	public void DEPNNPANIPE(HashSet<string> JPFCMHEDDEJ)
	{
		if (BGFCEDIIGBA == null)
		{
			BGFCEDIIGBA = new HashSet<string>();
		}
		foreach (string item in JPFCMHEDDEJ)
		{
			if (!BGFCEDIIGBA.Contains(item))
			{
				BGFCEDIIGBA.Add(item);
			}
		}
	}

	public void FLEEKHBILKG()
	{
		if (JKGCGJEILDL == null)
		{
			JKGCGJEILDL = new GameObject("DarkPoolRoot");
			JKGCGJEILDL.transform.parent = GameRoot.Instance.transform;
			JKGCGJEILDL.SetActive(value: false);
		}
	}

	public void GHPCAEGMIMN()
	{
		DEIKMOAGIAN = true;
	}

	public void HDELDOOIKHG(GameObject BPNAMLNEDMJ, string AIAFJJENNMK)
	{
		MGNMFJGEPLJ jEKBCECGHJP = EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: false);
		GEIMFPKOPJO.NALMLFBHNBK(jEKBCECGHJP, BPNAMLNEDMJ);
	}

	protected override void OONPKLNIDAK()
	{
		CFPEOEIKNEJ.IBGNHIJLALF();
	}

	public void GCOIBHGFMOC()
	{
		ECCENDKEECD.OGCKHFKLGGM(BGFCEDIIGBA);
		if (BGFCEDIIGBA == null)
		{
			if (JKGCGJEILDL != null)
			{
				UnityEngine.Object.Destroy(JKGCGJEILDL);
				JKGCGJEILDL = null;
			}
		}
		else
		{
			BGFCEDIIGBA.Clear();
			BGFCEDIIGBA = null;
		}
	}

	public override void FAGHHFMMNLH()
	{
		CFPEOEIKNEJ.KMHBBECIOIA();
		BKBECJGLENL.JCOAJAHEFHF(CFPEOEIKNEJ);
	}

	public GameObject HNGMIPAOACC(string AIAFJJENNMK, Transform NMMILDIJDLE = null, Action<FPMAOCPFJND> ABLNPFIBLNL = null)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		return EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: true).JCOAMEFCCJG(NMMILDIJDLE, ABLNPFIBLNL);
	}

	public Task<GameObject> KJECGMJALAA(string AIAFJJENNMK, Transform NMMILDIJDLE = null, Action<FPMAOCPFJND> ABLNPFIBLNL = null)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		return EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: true).AJOPPGHIJDH(NMMILDIJDLE, ABLNPFIBLNL);
	}

	public bool MOFKBPKKLMC(string AIAFJJENNMK, out GameObject BPNAMLNEDMJ)
	{
		MGNMFJGEPLJ mGNMFJGEPLJ = EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: true);
		if (mGNMFJGEPLJ == null)
		{
			BPNAMLNEDMJ = null;
			return false;
		}
		if (mGNMFJGEPLJ.ACICCCDGLIF())
		{
			BPNAMLNEDMJ = null;
			return false;
		}
		BPNAMLNEDMJ = mGNMFJGEPLJ.JCOAMEFCCJG();
		return true;
	}

	public void NICOKPIEMHN()
	{
		GCOIBHGFMOC();
	}
}
