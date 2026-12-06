using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using GF.DarKov;
using UnityEngine;

public class CBCLCGLIMIH : NNOCOMOKKFG, EBJHONHIIDB, OMGFOELOPJF
{
	private const float NGICJMFJCDD = 30f;

	private const int FCPJECPFIDN = 4;

	private static GameObject JKGCGJEILDL;

	private bool DEIKMOAGIAN;

	private JJDMLNBIMHC ECCENDKEECD = new JJDMLNBIMHC();

	private EIGMLNFENPE BKBECJGLENL = new EIGMLNFENPE();

	private DJIPPFFIJFI GEIMFPKOPJO = new DJIPPFFIJFI();

	private float ABPDBMFOJPD;

	private HashSet<string> BGFCEDIIGBA;

	[CompilerGenerated]
	private readonly HFFOCKODFLO AKBEHNOODHJ__BackingField = new HFFOCKODFLO();

	public static Transform MEEDMDMIPFM => JKGCGJEILDL?.transform;

	public HFFOCKODFLO LNJDMGMKCOC
	{
		[CompilerGenerated]
		get
		{
			return AKBEHNOODHJ__BackingField;
		}
	}

	public void HDELDOOIKHG(GameObject BPNAMLNEDMJ, string AIAFJJENNMK)
	{
		BPNAMLNEDMJ.transform.SetParent(JKGCGJEILDL.transform);
		JCDMCOJAJFD jEKBCECGHJP = EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: false);
		GEIMFPKOPJO.NALMLFBHNBK(jEKBCECGHJP, BPNAMLNEDMJ);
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

	internal int NOEMGKGCGOF()
	{
		int num = ECCENDKEECD.LHBHOBLJKMP;
		ECCENDKEECD.DLDDHPBMDOA(-1f, 4);
		return num - ECCENDKEECD.LHBHOBLJKMP;
	}

	public Task<GameObject> KJECGMJALAA(string AIAFJJENNMK, Transform NMMILDIJDLE = null, Action<FPMAOCPFJND> ABLNPFIBLNL = null, MDCBNMIPCGE NDADPNBIFNF = null)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		return EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: true).AJOPPGHIJDH(NMMILDIJDLE, ABLNPFIBLNL, NDADPNBIFNF);
	}

	protected override void OONPKLNIDAK()
	{
	}

	public bool MOFKBPKKLMC(string AIAFJJENNMK, out GameObject BPNAMLNEDMJ)
	{
		JCDMCOJAJFD jCDMCOJAJFD = EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: true);
		if (jCDMCOJAJFD == null)
		{
			BPNAMLNEDMJ = null;
			return false;
		}
		if (jCDMCOJAJFD.ACICCCDGLIF())
		{
			BPNAMLNEDMJ = null;
			return false;
		}
		BPNAMLNEDMJ = jCDMCOJAJFD.JCOAMEFCCJG();
		return true;
	}

	internal void IDJLLAONGIH(string BEDLNMOFOIA, int CLAJAFLEIKJ, MKKAIGKJIDE AKPCOGEBAEI, Action<FPMAOCPFJND> KMOBGOBFCLH)
	{
		JCDMCOJAJFD jCDMCOJAJFD = EKIFDOHFGPC(BEDLNMOFOIA, BDJPAHOAAIP: true);
		jCDMCOJAJFD.GFDBFLGJDLA(AKPCOGEBAEI);
		jCDMCOJAJFD.OLBIPIIPIOE(CLAJAFLEIKJ, AKPCOGEBAEI.EKMHDALFAJA, KMOBGOBFCLH);
	}

	public override void FAGHHFMMNLH()
	{
	}

	public void BIAFEHHDHEF()
	{
		JKGCGJEILDL = DarKovGameRoot.Ins.PoolRoot;
		JKGCGJEILDL.SetActive(value: false);
	}

	public GameObject HNGMIPAOACC(string AIAFJJENNMK, Transform NMMILDIJDLE = null, Action<FPMAOCPFJND> ABLNPFIBLNL = null)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			return null;
		}
		return EKIFDOHFGPC(AIAFJJENNMK, BDJPAHOAAIP: true).JCOAMEFCCJG(NMMILDIJDLE, ABLNPFIBLNL);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		LNJDMGMKCOC.BJHOHJIMLGM();
		if (DEIKMOAGIAN)
		{
			GEIMFPKOPJO.IBHOAMOPHFO(PHLIBECGKMO);
			if (Time.realtimeSinceStartup >= ABPDBMFOJPD)
			{
				ABPDBMFOJPD = Time.realtimeSinceStartup + 30f;
				ECCENDKEECD.DLDDHPBMDOA(-1f, 4);
			}
		}
	}

	internal void DNMIPDPJJLH(string BEDLNMOFOIA)
	{
		ECCENDKEECD.FCPGOMPBDOK(BEDLNMOFOIA);
	}

	private JCDMCOJAJFD EKIFDOHFGPC(string BEDLNMOFOIA, bool BDJPAHOAAIP)
	{
		JCDMCOJAJFD JEKBCECGHJP = null;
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

	internal void MKAFMGOINBI(List<GGANFELAHIP> EJAPKFKLGAL)
	{
		ECCENDKEECD.DDFCJMCMKCL(EJAPKFKLGAL);
	}

	public void DMACILDKJIL()
	{
		DEIKMOAGIAN = true;
	}

	public void HFDIIEGCJFF()
	{
		GCOIBHGFMOC();
	}

	public void GCOIBHGFMOC()
	{
		DEIKMOAGIAN = false;
		LNJDMGMKCOC.PCKJLAEIIED();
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

	public void JGAOGPNHHEG(MemoryControl.Config JJDBINEHHEK)
	{
		ECCENDKEECD.DLDDHPBMDOA(JJDBINEHHEK.PoolIdleTime);
	}

	internal JCDMCOJAJFD DAFFNIFCKPD(string BEDLNMOFOIA)
	{
		return EKIFDOHFGPC(BEDLNMOFOIA, BDJPAHOAAIP: false);
	}
}
