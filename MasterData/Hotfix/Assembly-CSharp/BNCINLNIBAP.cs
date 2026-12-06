using GF.DarKov.ECS;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.AI;

public class BNCINLNIBAP : global::ABGCCGFOAND<IJKJFKLOLEM>, FJOFMAKEFCG
{
	public const uint CHDHNIMPOAL = 226u;

	public const uint EICNAACMGBM = 702u;

	private const uint MJEMOOBABHA = 227u;

	private const uint MPJOOFAGAJN = 251u;

	private const uint KFHNJBFAMNP = 252u;

	private const float MBJHILAEGLO = 100f;

	private const float KMLBKMBJKPH = 3f;

	private const float BCHLBOINCCL = 0.5f;

	private const float IODOJOBAFEG = 0.5f;

	private const float KJCOFLJDBON = 0.3f;

	private const float HNJNFLKEHIG = 0.1f;

	private uint NCEEAMEJCDE = 226u;

	private float NMEOAPFFPHN;

	private Vector3 DOGGHGBOIFI;

	private float MAMHEBJEOJH = 3f;

	private bool LOPIAIPFIMD;

	private bool MDHHELMDEDB;

	private bool HNLEACFDABN;

	private object IIJHLBECHAG;

	private bool BICOEKNFPJG;

	private bool JPLANBFBEPA;

	private bool BMBFKMJKKOM;

	private bool LLFEINKMHHF;

	private float CDNJPFPNFIP = 0.5f;

	private float EFCPLLLCCGM = 0.5f;

	private Vector3 CPJEFGIOCLA = Vector3.zero;

	private Vector2 MIHLKEHEBEA = new Vector2(1f, 1f);

	private float DLOIGCNOCIO;

	private NavMeshData ONPKDPFBJJM;

	private BLCMKMIGPLB NCHPAAFFODK = BLCMKMIGPLB.All;

	private NDAANICEIEC MKBDOGJKAFK;

	private readonly HFDFNOGFDDL KLCEAKNNHCL = new HFDFNOGFDDL();

	private IEFEMBDAAII EADMCMDHCOH;

	private NOIBENINIII NENCEKIDMEF;

	public bool FOBPJKHOMBP => NCEEAMEJCDE != 226;

	public bool CEMLJLLHLIP
	{
		get
		{
			if (!FOBPJKHOMBP)
			{
				return IIJHLBECHAG != null;
			}
			return true;
		}
	}

	public bool NFNIBKFANJJ
	{
		get
		{
			if (!LOPIAIPFIMD)
			{
				return HNLEACFDABN;
			}
			return false;
		}
	}

	public override void GCOIBHGFMOC()
	{
		LOPIAIPFIMD = true;
		IIJHLBECHAG = null;
		BICOEKNFPJG = false;
		GKJDKLMLKAM(NACEDOMCGAA: false);
		KLCEAKNNHCL.GCOIBHGFMOC();
		base.GCOIBHGFMOC();
	}

	public bool OOBMKIFFBAP(out int LGPOOLNCPPH)
	{
		LGPOOLNCPPH = -1;
		if (FOBPJKHOMBP || DNCPDCJEAIG.COAJIAIFHLN == null || !NJDOFDCODOF(0, out var OPADFCOKLIM) || !NJDOFDCODOF(1, out var OPADFCOKLIM2))
		{
			return false;
		}
		Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
		if (!MJEPONAECEG(vector))
		{
			return false;
		}
		bool flag = (vector - OPADFCOKLIM).sqrMagnitude <= 0.010000001f;
		bool flag2 = (vector - OPADFCOKLIM2).sqrMagnitude <= 0.010000001f;
		if (flag == flag2)
		{
			return false;
		}
		LGPOOLNCPPH = ((!flag) ? 1 : 0);
		return true;
	}

	public void OOJFDJIKOOG(NOIBENINIII KMDOKHHIOOD = null)
	{
		if (!LOPIAIPFIMD && !CEMLJLLHLIP && !DNCPDCJEAIG.PCEENLDJAOB && !DNCPDCJEAIG.CLGIGBJFFBF)
		{
			JFAKBJCOGMA(FOLHFBPHHNC(), KMDOKHHIOOD);
		}
	}

	private static void HDLAOEAJNJN(NOIBENINIII KMDOKHHIOOD)
	{
		if (KMDOKHHIOOD.PCEENLDJAOB || KMDOKHHIOOD.CLGIGBJFFBF)
		{
			return;
		}
		Vector3 vector = KMDOKHHIOOD.COAJIAIFHLN.NNIKPDKALCI;
		if (EMKDCEAOPID.FMGGODHBDBA(vector, out var DPPELIBFEDH))
		{
			float num = Vector3.Distance(vector, DPPELIBFEDH);
			if (num > 0.5f)
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[Elevator] rider {KMDOKHHIOOD.EJNJEKKMDMC} landed {num:F2}m off the car at {vector} -> {DPPELIBFEDH}");
			}
			KMDOKHHIOOD.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(DPPELIBFEDH.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
			vector = DPPELIBFEDH;
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Elevator] rider {KMDOKHHIOOD.EJNJEKKMDMC} has no navmesh near {vector}");
		}
		EEPFACLAADJ eEPFACLAADJ = KMDOKHHIOOD.DIMLPEDMIBI?.KCIBLBOIOAI;
		if (eEPFACLAADJ != null)
		{
			eEPFACLAADJ.HCJLOIEOMLM(vector);
			eEPFACLAADJ.MFOBBBPJCLH();
		}
	}

	protected override void NDNCBJFDINA(FHKMCLOJIBG CBJNHMPKKCN)
	{
		if (CEMLJLLHLIP)
		{
			CBJNHMPKKCN.MBPPEJKHOEG = false;
			CBJNHMPKKCN.PHFOFABHLKD = false;
			CBJNHMPKKCN.KELBPMLGAHE = false;
		}
	}

	protected override void BDMKGIBHDEE()
	{
		MAMHEBJEOJH = 3f;
		MDHHELMDEDB = APCBFAGFFAM(DNCPDCJEAIG.EECLMFDFDOC?.DDFILLABJKL);
		string text = DNCPDCJEAIG.EECLMFDFDOC?.AKFBPHIKGDJ?.BLBAOLKJKLI;
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string[] array = text.Split(';');
		foreach (string text2 in array)
		{
			int num = text2.IndexOf(':');
			if (num > 0 && !(text2.Substring(0, num).Trim() != "speed") && float.TryParse(text2.Substring(num + 1).Trim(), out var result) && result > 0f && !float.IsInfinity(result))
			{
				MAMHEBJEOJH = result / 100f;
			}
		}
	}

	private void AIEIHPANAID()
	{
		if (!JPLANBFBEPA && DNCPDCJEAIG.DIMLPEDMIBI != null && DNCPDCJEAIG.DIMLPEDMIBI.KABMFOHBPCK<DkElevatorConfig>(out var COAFHLEADCK) && COAFHLEADCK != null && COAFHLEADCK.Length != 0)
		{
			DkElevatorConfig dkElevatorConfig = COAFHLEADCK[0];
			CPJEFGIOCLA = dkElevatorConfig.CarryCenter;
			MIHLKEHEBEA = dkElevatorConfig.CarryHalfExtents;
			DLOIGCNOCIO = dkElevatorConfig.FloorYOffset;
			ONPKDPFBJJM = dkElevatorConfig.CarrierNavData;
			NCHPAAFFODK = dkElevatorConfig.Doors;
			BMBFKMJKKOM = false;
			LLFEINKMHHF = false;
			CDNJPFPNFIP = PDIJCLBOMPL(dkElevatorConfig.CloseDuration);
			EFCPLLLCCGM = PDIJCLBOMPL(dkElevatorConfig.OpenDuration);
			JPLANBFBEPA = true;
		}
	}

	private static bool NOAJACJNIOI(NOIBENINIII FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC != null && FOKCCMBPPMC.BINOPALHLCI && FOKCCMBPPMC.IGIGMFBACPM && FOKCCMBPPMC.COAJIAIFHLN != null && !FOKCCMBPPMC.PCEENLDJAOB && !FOKCCMBPPMC.CLGIGBJFFBF && !FOKCCMBPPMC.ILBCCJGNAGL)
		{
			AGHPFPLIHLN eFNIKCHMADF = FOKCCMBPPMC.EFNIKCHMADF;
			if (eFNIKCHMADF == null || !eFNIKCHMADF.KHPDGHODMFO)
			{
				FNHMGGCMMBG hPMHAMDGPII = FOKCCMBPPMC.HPMHAMDGPII;
				if (hPMHAMDGPII == null)
				{
					return true;
				}
				return !hPMHAMDGPII.EOCNMDCIAOH;
			}
		}
		return false;
	}

	public override bool IOFNGIJONHA(uint DCNCKLOKFJM)
	{
		BICOEKNFPJG = false;
		if (DCNCKLOKFJM != 226 && DCNCKLOKFJM != 702)
		{
			return false;
		}
		DNCPDCJEAIG.EFNIKCHMADF?.KLGHMKENOCC(DCNCKLOKFJM);
		if (!CEMLJLLHLIP)
		{
			return false;
		}
		BICOEKNFPJG = true;
		return true;
	}

	private static float PDIJCLBOMPL(float MKLGCENPBKL)
	{
		if (!float.IsNaN(MKLGCENPBKL) && !float.IsInfinity(MKLGCENPBKL) && !(MKLGCENPBKL < 0f))
		{
			return MKLGCENPBKL;
		}
		return 0.5f;
	}

	public void AFCMLAPEIGL(Vector3 OPADFCOKLIM)
	{
		if (!LOPIAIPFIMD)
		{
			if (FOBPJKHOMBP)
			{
				DOGGHGBOIFI = OPADFCOKLIM;
			}
			else if (!((DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI - OPADFCOKLIM).sqrMagnitude <= 1E-06f))
			{
				KLCEAKNNHCL.IDJIBAKHKNL();
				IKFEKJOELCN(OPADFCOKLIM);
				DNCPDCJEAIG.DIMLPEDMIBI?.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
				KLCEAKNNHCL.MBJEFIAFNJN();
			}
		}
	}

	public Vector3 FOLHFBPHHNC()
	{
		Vector3 vector = DDFILLABJKL.KJBNMNGKGMI / 100f;
		Vector3 vector2 = DDFILLABJKL.AJPPLAIOBDC / 100f;
		Vector3 vector3 = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
		if (!((vector3 - vector).sqrMagnitude <= (vector3 - vector2).sqrMagnitude))
		{
			return vector;
		}
		return vector2;
	}

	private void DLMBMIGAKCA(NOIBENINIII KMDOKHHIOOD)
	{
		if (NOAJACJNIOI(KMDOKHHIOOD))
		{
			Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
			Quaternion quaternion = DNCPDCJEAIG.COAJIAIFHLN.GKNDENADGJN;
			Vector3 vector2 = Quaternion.Inverse(quaternion) * (KMDOKHHIOOD.COAJIAIFHLN.NNIKPDKALCI - vector);
			float num = Mathf.Max(0f, MIHLKEHEBEA.x - 0.3f);
			float num2 = Mathf.Max(0f, MIHLKEHEBEA.y - 0.3f);
			vector2.x = Mathf.Clamp(vector2.x, CPJEFGIOCLA.x - num, CPJEFGIOCLA.x + num);
			vector2.y = 0f;
			vector2.z = Mathf.Clamp(vector2.z, CPJEFGIOCLA.z - num2, CPJEFGIOCLA.z + num2);
			Vector3 pLBJLNMMDCI = vector + quaternion * vector2;
			pLBJLNMMDCI.y = vector.y + DLOIGCNOCIO;
			KMDOKHHIOOD.COAJIAIFHLN.MHMNHHGDGPL();
			KMDOKHHIOOD.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(pLBJLNMMDCI.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
			KMDOKHHIOOD.DIMLPEDMIBI?.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
		}
	}

	public bool HAGGJGFFFMG(object MNDNINPDNKI)
	{
		if (MNDNINPDNKI == null || LOPIAIPFIMD || CEMLJLLHLIP || DNCPDCJEAIG.PCEENLDJAOB || DNCPDCJEAIG.CLGIGBJFFBF)
		{
			return false;
		}
		IIJHLBECHAG = MNDNINPDNKI;
		return true;
	}

	private uint BCOPBDELFKJ(Vector3 OPADFCOKLIM)
	{
		Vector3 vector = DDFILLABJKL.KJBNMNGKGMI / 100f;
		Vector3 vector2 = DDFILLABJKL.AJPPLAIOBDC / 100f;
		if (!((OPADFCOKLIM - vector).sqrMagnitude <= (OPADFCOKLIM - vector2).sqrMagnitude))
		{
			return 702u;
		}
		return 226u;
	}

	public override void DAICJNFOHJJ()
	{
		if (BICOEKNFPJG && !CEMLJLLHLIP)
		{
			DNCPDCJEAIG.KOLPLDHJBPC.LPPAJJGAGKC(DNCPDCJEAIG.EFNIKCHMADF.CAALNAJGKJO);
		}
	}

	private void BPPMNCFGPMO()
	{
		MKBDOGJKAFK.Update(CPJEFGIOCLA, MIHLKEHEBEA, DLOIGCNOCIO, DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL, LLFEINKMHHF);
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (!BMBFKMJKKOM && NOAJACJNIOI(nOIBENINIII) && MKBDOGJKAFK.IFJABGMAMOB(nOIBENINIII) && (NENCEKIDMEF != nOIBENINIII || EADMCMDHCOH != DMAIBPDOCDD.LCCKJLDEKND))
		{
			NBIPMHACBMG();
			NENCEKIDMEF = nOIBENINIII;
			EADMCMDHCOH = DMAIBPDOCDD.LCCKJLDEKND;
			EADMCMDHCOH?.DJJNDACEMIM(this);
		}
	}

	public override void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		base.HKNEPIEJNNK(IMKMEEMFBJP);
		AIEIHPANAID();
		KLCEAKNNHCL.DNGOOEBKGBL(IMKMEEMFBJP.FMFKPIGFEJD, ONPKDPFBJJM, CPJEFGIOCLA, MIHLKEHEBEA, DLOIGCNOCIO, NCHPAAFFODK);
		IMKMEEMFBJP.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
		if (NCEEAMEJCDE != 251)
		{
			KLCEAKNNHCL.MBJEFIAFNJN();
		}
		HNLEACFDABN = true;
	}

	private void JFAKBJCOGMA(Vector3 IEELGIJIDAL, NOIBENINIII KMDOKHHIOOD)
	{
		AIEIHPANAID();
		DOGGHGBOIFI = IEELGIJIDAL;
		if (MKBDOGJKAFK == null)
		{
			MKBDOGJKAFK = new NDAANICEIEC(DNCPDCJEAIG);
		}
		NCEEAMEJCDE = ((BCOPBDELFKJ(IEELGIJIDAL) == 702) ? 227u : 251u);
		NMEOAPFFPHN = ((NCEEAMEJCDE == 227) ? CDNJPFPNFIP : 0f);
		if (KMDOKHHIOOD != null)
		{
			DLMBMIGAKCA(KMDOKHHIOOD);
		}
		BPPMNCFGPMO();
		DNCPDCJEAIG.KOLPLDHJBPC.JKDLHILOFMH(NCEEAMEJCDE);
		if (NCEEAMEJCDE == 251)
		{
			KLCEAKNNHCL.IDJIBAKHKNL();
		}
	}

	private void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		DNCPDCJEAIG.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(OPADFCOKLIM.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
		PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.IEDBOLNCBFK(DNCPDCJEAIG.DECAHODEMEC, DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI, DNCPDCJEAIG.COAJIAIFHLN.GKNDENADGJN);
	}

	private static bool MJEPONAECEG(Vector3 OPADFCOKLIM)
	{
		if (!float.IsNaN(OPADFCOKLIM.x) && !float.IsInfinity(OPADFCOKLIM.x) && !float.IsNaN(OPADFCOKLIM.y) && !float.IsInfinity(OPADFCOKLIM.y) && !float.IsNaN(OPADFCOKLIM.z))
		{
			return !float.IsInfinity(OPADFCOKLIM.z);
		}
		return false;
	}

	private void NBIPMHACBMG()
	{
		EADMCMDHCOH?.CBMFHHABKAD(this);
		EADMCMDHCOH = null;
		NENCEKIDMEF = null;
	}

	public bool NINHFEIFMAI(int EMGOPDNGKBL, object MNDNINPDNKI)
	{
		if (IIJHLBECHAG != null && IIJHLBECHAG != MNDNINPDNKI)
		{
			return false;
		}
		try
		{
			if (!NFNIBKFANJJ || FOBPJKHOMBP || DNCPDCJEAIG.COAJIAIFHLN == null || DNCPDCJEAIG.PCEENLDJAOB || DNCPDCJEAIG.CLGIGBJFFBF || !NJDOFDCODOF(EMGOPDNGKBL, out var OPADFCOKLIM))
			{
				return false;
			}
			Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
			if (!MJEPONAECEG(vector) || (vector - OPADFCOKLIM).sqrMagnitude <= 0.010000001f)
			{
				return false;
			}
			HBCAOGCGLJB(MNDNINPDNKI);
			JFAKBJCOGMA(OPADFCOKLIM, null);
			return true;
		}
		finally
		{
			HBCAOGCGLJB(MNDNINPDNKI);
		}
	}

	private void GKJDKLMLKAM(bool NACEDOMCGAA)
	{
		if (!FOBPJKHOMBP)
		{
			NBIPMHACBMG();
			return;
		}
		try
		{
			IKFEKJOELCN(DOGGHGBOIFI);
			DNCPDCJEAIG.DIMLPEDMIBI?.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
			KLCEAKNNHCL.MBJEFIAFNJN();
			MKBDOGJKAFK?.DFDGLBKDCCA(HDLAOEAJNJN);
		}
		finally
		{
			NCEEAMEJCDE = 226u;
			NMEOAPFFPHN = 0f;
			NBIPMHACBMG();
		}
		if (NACEDOMCGAA)
		{
			DNCPDCJEAIG.KOLPLDHJBPC.JKDLHILOFMH(BCOPBDELFKJ(DOGGHGBOIFI));
		}
	}

	private static bool APCBFAGFFAM(string BLBAOLKJKLI)
	{
		if (string.IsNullOrWhiteSpace(BLBAOLKJKLI))
		{
			return false;
		}
		string[] array = BLBAOLKJKLI.Split(';');
		if (array.Length < 2)
		{
			return false;
		}
		for (int i = 0; i < 2; i++)
		{
			string[] array2 = array[i].Split(',');
			if (array2.Length < 3)
			{
				return false;
			}
			for (int j = 0; j < 3; j++)
			{
				if (!int.TryParse(array2[j], out var _))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool NJDOFDCODOF(int LGPOOLNCPPH, out Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM = Vector3.zero;
		if (LOPIAIPFIMD || !MDHHELMDEDB || (LGPOOLNCPPH != 0 && LGPOOLNCPPH != 1))
		{
			return false;
		}
		Vector3 vector = DDFILLABJKL.KJBNMNGKGMI / 100f;
		Vector3 vector2 = DDFILLABJKL.AJPPLAIOBDC / 100f;
		if (!MJEPONAECEG(vector) || !MJEPONAECEG(vector2) || (vector - vector2).sqrMagnitude <= 1E-06f)
		{
			return false;
		}
		OPADFCOKLIM = ((LGPOOLNCPPH == 0) ? vector : vector2);
		return true;
	}

	public override void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		HNLEACFDABN = false;
		IIJHLBECHAG = null;
		GKJDKLMLKAM(NACEDOMCGAA: false);
		BICOEKNFPJG = false;
		KLCEAKNNHCL.GCOIBHGFMOC();
		JPLANBFBEPA = false;
		base.LBDLCCAFBDM(IMKMEEMFBJP);
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (!FOBPJKHOMBP)
		{
			return;
		}
		if (NENCEKIDMEF != null && !NOAJACJNIOI(NENCEKIDMEF))
		{
			NBIPMHACBMG();
		}
		if (PHLIBECGKMO < 0f || float.IsNaN(PHLIBECGKMO) || float.IsInfinity(PHLIBECGKMO))
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			if (!FOBPJKHOMBP)
			{
				break;
			}
			if (NCEEAMEJCDE == 227)
			{
				BPPMNCFGPMO();
				if (PHLIBECGKMO < NMEOAPFFPHN)
				{
					NMEOAPFFPHN -= PHLIBECGKMO;
					break;
				}
				PHLIBECGKMO -= NMEOAPFFPHN;
				NCEEAMEJCDE = 251u;
				DNCPDCJEAIG.KOLPLDHJBPC.JKDLHILOFMH(251u);
				KLCEAKNNHCL.IDJIBAKHKNL();
			}
			else if (NCEEAMEJCDE == 251)
			{
				BPPMNCFGPMO();
				Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI;
				float num = Vector3.Distance(vector, DOGGHGBOIFI) / MAMHEBJEOJH;
				if (PHLIBECGKMO < num)
				{
					IKFEKJOELCN(Vector3.MoveTowards(vector, DOGGHGBOIFI, MAMHEBJEOJH * PHLIBECGKMO));
					break;
				}
				PHLIBECGKMO -= num;
				if (BCOPBDELFKJ(DOGGHGBOIFI) == 702)
				{
					GKJDKLMLKAM(NACEDOMCGAA: true);
					break;
				}
				IKFEKJOELCN(DOGGHGBOIFI);
				DNCPDCJEAIG.DIMLPEDMIBI?.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
				KLCEAKNNHCL.MBJEFIAFNJN();
				MKBDOGJKAFK.DFDGLBKDCCA(HDLAOEAJNJN);
				NCEEAMEJCDE = 252u;
				NMEOAPFFPHN = EFCPLLLCCGM;
				DNCPDCJEAIG.KOLPLDHJBPC.JKDLHILOFMH(252u);
			}
			else if (NCEEAMEJCDE == 252)
			{
				if (PHLIBECGKMO < NMEOAPFFPHN)
				{
					NMEOAPFFPHN -= PHLIBECGKMO;
					break;
				}
				GKJDKLMLKAM(NACEDOMCGAA: true);
			}
		}
	}

	public void HBCAOGCGLJB(object MNDNINPDNKI)
	{
		if (IIJHLBECHAG == MNDNINPDNKI)
		{
			IIJHLBECHAG = null;
		}
	}
}
