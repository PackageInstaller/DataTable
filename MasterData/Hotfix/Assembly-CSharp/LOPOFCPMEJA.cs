using System;
using System.IO;
using Animancer;
using CommonFrameWork;
using GF.DarKov;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class LOPOFCPMEJA : ONCCJEMAPMK, PFDNDEHBKCH, FPGKNCIGKNG
{
	private readonly int FCJGAJJLPCL;

	private OPJFGALNKKG JJOFEGFJLLF;

	internal bool HDKDHBPMIDN;

	private bool LAMGFJOEMIJ;

	private string AJDDFDIOEFO = string.Empty;

	private GameObject EOOKBGAOKPC;

	private Transform JKGCGJEILDL;

	private string NKILPCHLHJG = string.Empty;

	private GameObject ELEFKMKHLJM;

	private readonly LMAIAIGIEDN EKEADEFJMNE;

	private FNPDOFBLAOC MEGAICGCEKL;

	private BOKOLBABACJ EMGHMMDLHKD;

	private LPPHDHKPMPJ JHHEOGBAOCE;

	private KFPDKMLBJBA PDODLOKIHCM;

	private bool PMDMEFDACKA;

	private bool CHOIPGIOCFJ;

	private Action GDAEADLDFOL;

	private DarKovCutsceneCastData OCPFDHMPKOJ;

	private bool LCLLELNHPFF;

	private Vector2 FELFNMGGCJG;

	internal bool LADOMFNPHAO => LAMGFJOEMIJ;

	public OPJFGALNKKG LLKPMNHPHGD => JJOFEGFJLLF;

	public int MNKMFFOAJKA => FCJGAJJLPCL;

	public INAFPMBCJEN MPGDGALNHOB => INAFPMBCJEN.Spawn;

	public LJEDEACNLEH OBOBKOCLOLG => MCJJAMEHMOC.CCCHNOOEEGB(INAFPMBCJEN.Spawn, BCJLKHJCCAL.Character);

	public bool CBMHAIPELEG
	{
		get
		{
			if (PMDMEFDACKA)
			{
				return JKGCGJEILDL != null;
			}
			return false;
		}
	}

	public bool BFKBGKHGFCM
	{
		get
		{
			if (CHOIPGIOCFJ)
			{
				if (HDKDHBPMIDN)
				{
					if (PDODLOKIHCM != null)
					{
						return PDODLOKIHCM.CJMIODAMPAK;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public Transform MEEDMDMIPFM => JKGCGJEILDL;

	public NOIBENINIII AIFIAHFDKEC
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public Vector3 BMPKMJAHGJB
	{
		get
		{
			if (!(JKGCGJEILDL != null))
			{
				return Vector3.zero;
			}
			return JKGCGJEILDL.position;
		}
	}

	public Vector3 KEDKDBNFCJF
	{
		get
		{
			if (!(JKGCGJEILDL != null))
			{
				return Vector3.forward;
			}
			return JKGCGJEILDL.forward;
		}
	}

	private void IBPDOAOFEGI()
	{
		DarkovAimIK componentInChildren = EOOKBGAOKPC.GetComponentInChildren<DarkovAimIK>(includeInactive: true);
		if (!(componentInChildren == null) && componentInChildren.enabled)
		{
			componentInChildren.enabled = false;
		}
	}

	private static string BBDLGIIOKMF(DarKovCutsceneCastData CPKFOMPAIPO, string IPHKEPIABKB)
	{
		if (!string.IsNullOrEmpty(CPKFOMPAIPO.modelCode))
		{
			return CPKFOMPAIPO.modelCode;
		}
		if (string.IsNullOrEmpty(IPHKEPIABKB))
		{
			return string.Empty;
		}
		return Path.GetFileNameWithoutExtension(IPHKEPIABKB);
	}

	private void GFFCKHFDNKM(FIPJHKEBDCN FPGEFLMBLHH)
	{
		AnimancerComponent componentInChildren = EOOKBGAOKPC.GetComponentInChildren<AnimancerComponent>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.ActionOnDisable = AnimancerComponent.DisableAction.Pause;
			PDODLOKIHCM = new IAOEAJHLNMP();
		}
		else
		{
			PDODLOKIHCM = new FOKONEHGMPK();
		}
		if (!PDODLOKIHCM.PDOAHGJJJAM(EOOKBGAOKPC, FPGEFLMBLHH, out var PGJKIKKCAPJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] spawn actor anim bind failed path=" + AJDDFDIOEFO + " err=" + PGJKIKKCAPJ);
		}
	}

	private void LLNBGDHEKLG(Vector3 DOBNKNJJNNE)
	{
		if (!LCLLELNHPFF || PDODLOKIHCM == null)
		{
			return;
		}
		DOBNKNJJNNE.y = 0f;
		if (!(DOBNKNJJNNE.sqrMagnitude <= Mathf.Epsilon))
		{
			Vector3 vector = Quaternion.Inverse(JKGCGJEILDL.rotation) * DOBNKNJJNNE;
			Vector2 vector2 = new Vector2(vector.x, vector.z);
			if (!(vector2.sqrMagnitude <= Mathf.Epsilon))
			{
				FELFNMGGCJG = vector2.normalized;
				PDODLOKIHCM.MNHNFENKCPP(FELFNMGGCJG);
			}
		}
	}

	private void ICDKABNHGOE(bool ACGIBCAJEEC)
	{
		if (LCLLELNHPFF)
		{
			LCLLELNHPFF = false;
			if (ACGIBCAJEEC && !LAMGFJOEMIJ && PDODLOKIHCM != null && !PDODLOKIHCM.PADJHECFOCO("Idle", 0, 0.25f))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] spawn actor default idle missing castId={FCJGAJJLPCL} path={AJDDFDIOEFO}");
			}
		}
	}

	private static string FFPHFABDPBK(string IPHKEPIABKB)
	{
		if (string.IsNullOrEmpty(IPHKEPIABKB))
		{
			return string.Empty;
		}
		int num = IPHKEPIABKB.LastIndexOf('/');
		if (num < 0)
		{
			return string.Empty;
		}
		return IPHKEPIABKB.Substring(0, num + 1);
	}

	private void INOFJJOEPOJ()
	{
		OCPKOJOMJJE.IBHLNCGFODE(EOOKBGAOKPC, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (!(JKGCGJEILDL == null))
		{
			EMGHMMDLHKD.OKLKJLAPMGP(PHLIBECGKMO);
			if (LCLLELNHPFF && !MEGAICGCEKL.IFAEGHIGJOI)
			{
				ICDKABNHGOE(ACGIBCAJEEC: true);
			}
			Vector3 position = JKGCGJEILDL.position;
			MEGAICGCEKL.OKLKJLAPMGP(PHLIBECGKMO);
			LLNBGDHEKLG(JKGCGJEILDL.position - position);
			if (HDKDHBPMIDN && PDODLOKIHCM != null)
			{
				PDODLOKIHCM.NNANHFAGKBI(PHLIBECGKMO);
				EKEADEFJMNE.IIJHAMPPEMO();
			}
			GEGDGLLELBE();
		}
	}

	private void IAOEIEMFJJN()
	{
		if (PDODLOKIHCM != null && PDODLOKIHCM.CJMIODAMPAK && !PDODLOKIHCM.PADJHECFOCO("Idle", 0, 0f))
		{
			ICGIBJMKKJL.JDBICMFCDPD("[Cutscene] spawn actor default idle missing path=" + AJDDFDIOEFO);
		}
	}

	public bool EFOFNHDAKPN(IHONKHPGNMB JDNMKPCKAOB, DarKovCutsceneCastData CPKFOMPAIPO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (CPKFOMPAIPO == null)
		{
			PGJKIKKCAPJ = "cast is null";
			return false;
		}
		OCPFDHMPKOJ = CPKFOMPAIPO;
		bool flag = CPKFOMPAIPO.actorSource != 0;
		EAKMPEICOGB PDPDNNHGBML = default;
		FIPJHKEBDCN fPGEFLMBLHH = default;
		if (flag)
		{
			if (!FLHHFFPIGBB.LJOPGANNILO(CPKFOMPAIPO, out PDPDNNHGBML, out PGJKIKKCAPJ))
			{
				return false;
			}
			fPGEFLMBLHH.IPHKEPIABKB = PDPDNNHGBML.MKOAPFHOOAG;
			fPGEFLMBLHH.NDLMMNMMFNK = PDPDNNHGBML.CEJGCCNNKCG;
			fPGEFLMBLHH.PPGCGCIKIIF = PDPDNNHGBML.MPFHIJHNEIP;
		}
		else
		{
			fPGEFLMBLHH = DPNGPKHMFPH(CPKFOMPAIPO);
		}
		AJDDFDIOEFO = fPGEFLMBLHH.IPHKEPIABKB;
		if (string.IsNullOrEmpty(AJDDFDIOEFO))
		{
			PGJKIKKCAPJ = "empty prefab path";
			return false;
		}
		Transform transform = NEACHKDENPI();
		GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(AJDDFDIOEFO);
		if (gameObject == null)
		{
			PBBDCHLHEGL.DEAGFOOGAHP(AJDDFDIOEFO);
			PGJKIKKCAPJ = "load failed " + AJDDFDIOEFO;
			AJDDFDIOEFO = string.Empty;
			return false;
		}
		EOOKBGAOKPC = UnityEngine.Object.Instantiate(gameObject, transform, worldPositionStays: false);
		JKGCGJEILDL = EKEADEFJMNE.EGHPPCJIHKA(transform, EOOKBGAOKPC);
		EMGHMMDLHKD = new BPIBALCBOKH(JKGCGJEILDL);
		MEGAICGCEKL = new MEJDKMABMKI(JKGCGJEILDL, EMGHMMDLHKD);
		JHHEOGBAOCE = new LJJOKOHOAPO(EOOKBGAOKPC);
		if (flag && !OLLOPGANGDF(PDPDNNHGBML.HHCCPINIOMA, transform, out PGJKIKKCAPJ))
		{
			return false;
		}
		FMIGCLBEFLP();
		GFFCKHFDNKM(fPGEFLMBLHH);
		IBPDOAOFEGI();
		INOFJJOEPOJ();
		IAOEIEMFJJN();
		if (HDKDHBPMIDN)
		{
			PDODLOKIHCM.OHLHFBOOAHB();
			Collider[] componentsInChildren = EOOKBGAOKPC.GetComponentsInChildren<Collider>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			Rigidbody[] componentsInChildren2 = EOOKBGAOKPC.GetComponentsInChildren<Rigidbody>(includeInactive: true);
			foreach (Rigidbody obj in componentsInChildren2)
			{
				obj.isKinematic = true;
				obj.detectCollisions = false;
			}
		}
		JJOFEGFJLLF = new OPJFGALNKKG(this);
		return JJOFEGFJLLF.EFOFNHDAKPN(EOOKBGAOKPC, CPKFOMPAIPO, flag ? PDPDNNHGBML.EILLOMHNBFD : null, flag ? PDPDNNHGBML.EEOLPEMANPF : null, out PGJKIKKCAPJ);
	}

	public bool JCAGGFOAOOJ(string MCIGEDGMPKK, int DBCJOJGIAGB, float JGKPMLJCJDL, Action AAFICHJBFAP)
	{
		if (LAMGFJOEMIJ)
		{
			return true;
		}
		JJOFEGFJLLF?.ELJPMFFNPDB(DBCJOJGIAGB);
		if (PDODLOKIHCM == null || !PDODLOKIHCM.PADJHECFOCO(MCIGEDGMPKK, DBCJOJGIAGB, JGKPMLJCJDL))
		{
			return false;
		}
		LCLLELNHPFF = false;
		GDAEADLDFOL = AAFICHJBFAP;
		return true;
	}

	public void GHLECOCMHFL()
	{
		if (MEGAICGCEKL != null)
		{
			MEGAICGCEKL.OOAKAOGIKNM();
		}
		ICDKABNHGOE(ACGIBCAJEEC: true);
	}

	public void BECDHHLDAPL()
	{
		EKEADEFJMNE.IIJHAMPPEMO();
	}

	public bool BDMJIKFEPGI(Vector3 KJHBGFCCFCE, float MKLGCENPBKL)
	{
		if (JKGCGJEILDL == null)
		{
			return false;
		}
		if (!ODIHIBEIMKD(KJHBGFCCFCE, out var OALCPDCKBIL))
		{
			return false;
		}
		return EMGHMMDLHKD.Start(OALCPDCKBIL, MKLGCENPBKL);
	}

	public bool JLMICOGNMBA(IHONKHPGNMB JDNMKPCKAOB, DarKovCutsceneCastData CPKFOMPAIPO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (JKGCGJEILDL == null)
		{
			PGJKIKKCAPJ = "actor not prepared";
			return false;
		}
		Vector3 position = CPKFOMPAIPO?.spawnPosition.ToVector3() ?? Vector3.zero;
		Quaternion rotation = Quaternion.Euler(0f, CPKFOMPAIPO?.spawnYaw ?? 0f, 0f);
		if (CPKFOMPAIPO != null && DMAOAHJAFDP.LJOPGANNILO(CPKFOMPAIPO.spawnAnchorName, $"spawnActor castId={FCJGAJJLPCL}", out var HIBJHKBGELE, out var NHLPKFFGLCK))
		{
			position = HIBJHKBGELE;
			rotation = Quaternion.Euler(0f, NHLPKFFGLCK.y, 0f);
		}
		JKGCGJEILDL.SetPositionAndRotation(position, rotation);
		PMDMEFDACKA = true;
		return true;
	}

	public void GCOIBHGFMOC()
	{
		JJOFEGFJLLF?.GCOIBHGFMOC();
		JJOFEGFJLLF = null;
		if (MEGAICGCEKL != null)
		{
			MEGAICGCEKL.OFCHJEBIIKP();
		}
		if (EMGHMMDLHKD != null)
		{
			EMGHMMDLHKD.OFCHJEBIIKP();
		}
		GDAEADLDFOL = null;
		LCLLELNHPFF = false;
		OCPFDHMPKOJ = null;
		if (PDODLOKIHCM != null)
		{
			PDODLOKIHCM.GCOIBHGFMOC();
			PDODLOKIHCM = null;
		}
		PMDMEFDACKA = false;
		CHOIPGIOCFJ = false;
		if (EOOKBGAOKPC != null)
		{
			try
			{
				UnityEngine.Object.Destroy(EOOKBGAOKPC);
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] spawn actor destroy failed castId={FCJGAJJLPCL}: {arg}");
			}
		}
		else if (!string.IsNullOrEmpty(AJDDFDIOEFO))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] spawn actor already destroyed castId={FCJGAJJLPCL} path={AJDDFDIOEFO}");
		}
		if (!string.IsNullOrEmpty(AJDDFDIOEFO))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(AJDDFDIOEFO);
		}
		EOOKBGAOKPC = null;
		JKGCGJEILDL = null;
		AJDDFDIOEFO = string.Empty;
		NCCOACCCPBH();
		EKEADEFJMNE.CMFFJJCDHPH();
		MEGAICGCEKL = null;
		EMGHMMDLHKD = null;
		JHHEOGBAOCE = null;
	}

	public void GMJCHGAKBMG(Vector3 OPADFCOKLIM, Vector3 KJHBGFCCFCE)
	{
		if (!(JKGCGJEILDL == null))
		{
			MEGAICGCEKL.OFCHJEBIIKP();
			EMGHMMDLHKD.OFCHJEBIIKP();
			ICDKABNHGOE(ACGIBCAJEEC: true);
			JKGCGJEILDL.position = OPADFCOKLIM;
			if (ODIHIBEIMKD(KJHBGFCCFCE, out var OALCPDCKBIL))
			{
				JKGCGJEILDL.rotation = Quaternion.LookRotation(OALCPDCKBIL);
			}
		}
	}

	private void NCCOACCCPBH()
	{
		if (ELEFKMKHLJM != null)
		{
			try
			{
				UnityEngine.Object.Destroy(ELEFKMKHLJM);
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] spawn actor weapon destroy failed castId={FCJGAJJLPCL}: {arg}");
			}
		}
		if (!string.IsNullOrEmpty(NKILPCHLHJG))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(NKILPCHLHJG);
		}
		ELEFKMKHLJM = null;
		NKILPCHLHJG = string.Empty;
	}

	private void HIJFKMEMPAC(ILIKLNFHMMN OENDBPCHINK)
	{
		if (PDODLOKIHCM == null)
		{
			return;
		}
		JJOFEGFJLLF?.ELJPMFFNPDB(0);
		if (!PDODLOKIHCM.LIJAHEOMMJB(OENDBPCHINK.FHKAKNIFOIF, 0, 0.25f, OENDBPCHINK.BBKECHPMGFP))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] spawn actor gait clip missing castId={FCJGAJJLPCL} clip={OENDBPCHINK.FHKAKNIFOIF} path={AJDDFDIOEFO}");
			ICDKABNHGOE(ACGIBCAJEEC: true);
			return;
		}
		GDAEADLDFOL = null;
		if (!LCLLELNHPFF)
		{
			FELFNMGGCJG = new Vector2(0f, 1f);
		}
		PDODLOKIHCM.MNHNFENKCPP(FELFNMGGCJG);
		LCLLELNHPFF = true;
	}

	private void FMIGCLBEFLP()
	{
		LODCustomGroup component = EOOKBGAOKPC.GetComponent<LODCustomGroup>();
		if (component == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[Cutscene] spawn actor no LODCustomGroup path=" + AJDDFDIOEFO);
			CHOIPGIOCFJ = true;
		}
		else
		{
			CHOIPGIOCFJ = false;
			component.FMIGCLBEFLP(1, BOGLNCMNGGG: false, EEDDFJCHJJD: false, HCGPHEHLPAF);
			component.FOILKELLMPC(1);
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (JHHEOGBAOCE != null)
		{
			JHHEOGBAOCE.FCHGPGONDMM(KGLHBNLBMMA);
			if ((HDKDHBPMIDN & KGLHBNLBMMA) && PDODLOKIHCM != null)
			{
				PDODLOKIHCM.OHLHFBOOAHB();
			}
		}
	}

	private static string DMEHINMHKDA(string AOOKDDNLFPK, string CLPIBAHMDDP)
	{
		JIHMNDGPNMF jIHMNDGPNMF = Singleton<JIHMNDGPNMF>.Instance;
		if (string.Equals(AOOKDDNLFPK, "Character", StringComparison.OrdinalIgnoreCase))
		{
			return jIHMNDGPNMF.OMBBBJONBJB(CLPIBAHMDDP, CLPIBAHMDDP);
		}
		if (string.Equals(AOOKDDNLFPK, "NPC", StringComparison.OrdinalIgnoreCase))
		{
			return jIHMNDGPNMF.HJCPPFBMDMO(CLPIBAHMDDP, CLPIBAHMDDP);
		}
		if (string.Equals(AOOKDDNLFPK, "Summon", StringComparison.OrdinalIgnoreCase))
		{
			return jIHMNDGPNMF.BBDCHDKFHPP(CLPIBAHMDDP, CLPIBAHMDDP);
		}
		if (string.Equals(AOOKDDNLFPK, "Mirage", StringComparison.OrdinalIgnoreCase))
		{
			return jIHMNDGPNMF.LJPLDDNEOFJ(CLPIBAHMDDP, CLPIBAHMDDP);
		}
		return string.Empty;
	}

	private void GEGDGLLELBE()
	{
		if (GDAEADLDFOL != null && PDODLOKIHCM != null && PDODLOKIHCM.EOLIJKFOMDE)
		{
			Action gDAEADLDFOL = GDAEADLDFOL;
			GDAEADLDFOL = null;
			gDAEADLDFOL();
		}
	}

	internal bool JPOBKIBCMGF(string LPGLJLFKGKP, int MOOIAKONNFG, bool EPHBINBEBOO)
	{
		if (LAMGFJOEMIJ)
		{
			return true;
		}
		if (!JCAGGFOAOOJ(LPGLJLFKGKP, MOOIAKONNFG, 0f, null))
		{
			return false;
		}
		LAMGFJOEMIJ = EPHBINBEBOO;
		if (EPHBINBEBOO)
		{
			MEGAICGCEKL?.OFCHJEBIIKP();
			EMGHMMDLHKD?.OFCHJEBIIKP();
		}
		JJOFEGFJLLF?.ELJPMFFNPDB(EPHBINBEBOO ? (-1) : MOOIAKONNFG);
		return true;
	}

	private void HCGPHEHLPAF()
	{
		CHOIPGIOCFJ = true;
	}

	private static string LCGGJGLHGHE(string AOOKDDNLFPK, string CLPIBAHMDDP)
	{
		return "Assets/ConfigPrefab/Character/DarKov/" + AOOKDDNLFPK + "/" + CLPIBAHMDDP + "/FPS_" + CLPIBAHMDDP + ".prefab";
	}

	private bool OLLOPGANGDF(MBOJDGNMEIC JFAPFGPBLIB, Transform NMMILDIJDLE, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		string text = JFAPFGPBLIB?.KDILHCGDOAC();
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(text);
		if (gameObject == null)
		{
			PBBDCHLHEGL.DEAGFOOGAHP(text);
			PGJKIKKCAPJ = "weapon load failed " + text;
			return false;
		}
		NKILPCHLHJG = text;
		ELEFKMKHLJM = UnityEngine.Object.Instantiate(gameObject, NMMILDIJDLE, worldPositionStays: false);
		Collider[] componentsInChildren = ELEFKMKHLJM.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		try
		{
			if (JFAPFGPBLIB.HGMCBKNLAEM != null)
			{
				WeaponAssembler component = ELEFKMKHLJM.GetComponent<WeaponAssembler>();
				if (component == null)
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] spawn actor weapon has no WeaponAssembler castId={FCJGAJJLPCL} path={text}");
				}
				else
				{
					component.EMLMAJEFOJL(JFAPFGPBLIB.HGMCBKNLAEM);
				}
			}
			new CMHOPOPCEID(ELEFKMKHLJM).ENLBOFHCEDO(EOOKBGAOKPC);
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = "weapon merge failed path=" + text + " model=" + AJDDFDIOEFO + ": " + ex.Message;
			return false;
		}
		LODCustomGroup component2 = EOOKBGAOKPC.GetComponent<LODCustomGroup>();
		if (component2 != null)
		{
			component2.MLMEEEDKBPA();
		}
		return true;
	}

	internal bool PMEANKAEGJI(string MCIGEDGMPKK, int DBCJOJGIAGB)
	{
		if (PDODLOKIHCM != null)
		{
			return PDODLOKIHCM.PMEANKAEGJI(MCIGEDGMPKK, DBCJOJGIAGB);
		}
		return false;
	}

	public LOPOFCPMEJA(int PPOBNPLCMNF)
	{
		FCJGAJJLPCL = PPOBNPLCMNF;
		EKEADEFJMNE = new LMAIAIGIEDN(PPOBNPLCMNF);
	}

	public void OOAKAOGIKNM()
	{
		if (MEGAICGCEKL != null)
		{
			MEGAICGCEKL.OOAKAOGIKNM();
		}
		if (EMGHMMDLHKD != null)
		{
			EMGHMMDLHKD.OOAKAOGIKNM();
		}
		ICDKABNHGOE(ACGIBCAJEEC: true);
		GDAEADLDFOL = null;
		if (PDODLOKIHCM != null)
		{
			PDODLOKIHCM.GLKFBGOLJFK();
		}
	}

	private unsafe Transform NEACHKDENPI()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0015: Invalid comparison between Unknown and F8
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040->IL0040: Incompatible stack heights: 2 vs 0
		if ((int)/*Error near IL_0006: Stack underflow*/ != *(short*)(nint)/*Error near IL_0001: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			if ((int)/*Error near IL_000c: Stack underflow*/ > ~8)
			{
				if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0013: Stack underflow*/ != /*Error near IL_0013: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				double num = *(double*)(nint)/*Error near IL_0014: Stack underflow*/;
				if ((double)/*Error near IL_0017: Stack underflow*/ != num)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001e: Stack underflow*/ >= 943310110)
				{
					if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0025: Stack underflow*/ <= /*Error near IL_0025: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0026: Stack underflow*/& /*Error near IL_0026: Stack underflow*/;
					/*Error near IL_0026: Unknown opcode: 0xFB*/;
				}
				if ((int)/*Error near IL_003a: Stack underflow*/ >= 2)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003d: Stack underflow*/ < 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(ushort*)(nint)/*Error near IL_003e: Stack underflow*/;
				/*Error near IL_003e: ldarga 58 (out-of-bounds)*/;
			}
			if (/*Error near IL_0045: Stack underflow*/ >= /*Error near IL_0045: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0046: Stack underflow*/ == /*Error near IL_0046: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_002e: Stack underflow*/ < /*Error near IL_002e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0031: Stack underflow*/ <= /*Error near IL_0031: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0031: Unknown opcode: 0x24*/;
	}

	public bool PDPOEGBNICF(Vector3 IEELGIJIDAL, float GMLNMKJCLGK, int AAJMLJNPOFE, Action MNPGOAFAJIL)
	{
		if (LAMGFJOEMIJ)
		{
			MNPGOAFAJIL?.Invoke();
			return true;
		}
		if (JKGCGJEILDL == null)
		{
			return false;
		}
		if (GMLNMKJCLGK > 0f)
		{
			return MEGAICGCEKL.Start(IEELGIJIDAL, GMLNMKJCLGK, AAJMLJNPOFE, MNPGOAFAJIL);
		}
		if (!FLHHFFPIGBB.NLIADIIKDHC(OCPFDHMPKOJ, AAJMLJNPOFE, out var OENDBPCHINK, out var PGJKIKKCAPJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] spawn actor gear move rejected castId={FCJGAJJLPCL} gear={AAJMLJNPOFE}: {PGJKIKKCAPJ}");
			return false;
		}
		if (!MEGAICGCEKL.Start(IEELGIJIDAL, OENDBPCHINK.JENMMJFKBCO, AAJMLJNPOFE, MNPGOAFAJIL))
		{
			return false;
		}
		HIJFKMEMPAC(OENDBPCHINK);
		return true;
	}

	private static bool ODIHIBEIMKD(Vector3 MAFGBGEHLBJ, out Vector3 OALCPDCKBIL)
	{
		MAFGBGEHLBJ.y = 0f;
		if (MAFGBGEHLBJ.sqrMagnitude <= Mathf.Epsilon)
		{
			OALCPDCKBIL = Vector3.forward;
			return false;
		}
		OALCPDCKBIL = MAFGBGEHLBJ.normalized;
		return true;
	}

	private static string CKAKFGAJGIC(DarKovCutsceneCastData CPKFOMPAIPO)
	{
		if (!string.IsNullOrEmpty(CPKFOMPAIPO.assetPath))
		{
			return CPKFOMPAIPO.assetPath;
		}
		if (string.IsNullOrEmpty(CPKFOMPAIPO.modelCode))
		{
			return string.Empty;
		}
		string aOOKDDNLFPK = (string.IsNullOrEmpty(CPKFOMPAIPO.modelCategory) ? "Enemy" : CPKFOMPAIPO.modelCategory);
		MOGEFOFGBEF modelFamily = (MOGEFOFGBEF)CPKFOMPAIPO.modelFamily;
		if (modelFamily == MOGEFOFGBEF.DarKov)
		{
			return LCGGJGLHGHE(aOOKDDNLFPK, CPKFOMPAIPO.modelCode);
		}
		string text = DMEHINMHKDA(aOOKDDNLFPK, CPKFOMPAIPO.modelCode);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (modelFamily == MOGEFOFGBEF.Legacy)
		{
			return string.Empty;
		}
		return LCGGJGLHGHE(aOOKDDNLFPK, CPKFOMPAIPO.modelCode);
	}

	private static FIPJHKEBDCN DPNGPKHMFPH(DarKovCutsceneCastData CPKFOMPAIPO)
	{
		FIPJHKEBDCN result = default;
		result.IPHKEPIABKB = CKAKFGAJGIC(CPKFOMPAIPO);
		result.NDLMMNMMFNK = FFPHFABDPBK(result.IPHKEPIABKB);
		result.PPGCGCIKIIF = BBDLGIIOKMF(CPKFOMPAIPO, result.IPHKEPIABKB);
		return result;
	}
}
